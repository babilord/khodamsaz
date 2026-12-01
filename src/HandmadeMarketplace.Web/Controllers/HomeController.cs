using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using HandmadeMarketplace.Web.Models;
using HandmadeMarketplace.Application;

namespace HandmadeMarketplace.Web.Controllers;

public class HomeController : Controller
{
    private const string LocalArtwork = "/images/qazvin.jpg";
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public async Task<IActionResult> Index([FromServices] IMarketplace marketplace,
        [FromServices] IWebHostEnvironment hosting, [FromQuery] Search search)
    {
        ViewBag.Categories = await marketplace.Categories();
        ViewBag.Search = search;
        // Installations can supply privately managed artwork without checking it into source.
        var hasArtwork = hosting.WebRootFileProvider.GetFileInfo(LocalArtwork).Exists;
        if (hasArtwork) ViewData["HomeArtwork"] = LocalArtwork;
        var result = await marketplace.Search(search);
        var clean = Seo.CleanQuery(Request.Query, search.Page) && search.Page == result.Page && ModelState.IsValid;
        if (clean && result.Page == 1) ViewData["BrowseCategories"] = await marketplace.PublicCategories();
        ViewData["Seo"] = new SeoPage(Seo.PageTitle(Seo.HomeTitle, result.Page), Seo.HomeDescription,
            clean ? Seo.PagePath("/", result.Page) : null, clean, hasArtwork ? Seo.Absolute(LocalArtwork) : null,
            Schema: clean && result.Page == 1 ? Seo.HomeSchema() : null);
        return View(result);
    }

    [HttpGet("/categories/{id:int}")]
    public async Task<IActionResult> Category(int id, int page, [FromServices] IMarketplace marketplace)
    {
        var category = (await marketplace.Categories()).FirstOrDefault(x => x.Id == id);
        if (category is null) return NotFound();
        var name = category.Name;
        var introduction = CategoryIntroduction(name);
        return await Catalog(marketplace, new Search(CategoryId: id, Page: page == 0 ? 1 : page),
            name, introduction, Seo.CategoryPath(id), $"آگهی‌های {name} | {Seo.Brand}");
    }

    [HttpGet("/qazvin")]
    public Task<IActionResult> Qazvin(int page, [FromServices] IMarketplace marketplace, [FromServices] IWebHostEnvironment hosting) =>
        Catalog(marketplace, new Search(City: Seo.Qazvin, Page: page == 0 ? 1 : page),
            "آگهی‌های صنایع دستی و محصولات دست‌ساز قزوین",
            "آگهی‌های صنایع دستی، محصولات دست‌ساز و محصولات خانگی قزوین را ببینید و برای خرید، مستقیماً با هنرمندان و سازندگان قزوینی در ارتباط باشید.",
            Seo.QazvinPath, $"صنایع دستی قزوین و محصولات دست‌ساز محلی | {Seo.Brand}",
            hosting.WebRootFileProvider.GetFileInfo(LocalArtwork).Exists ? Seo.Absolute(LocalArtwork) : null);

    private async Task<IActionResult> Catalog(IMarketplace marketplace, Search search, string heading,
        string description, string path, string title, string? image = null)
    {
        var result = await marketplace.Search(search);
        if (search.Page != result.Page && Seo.CleanQuery(Request.Query, search.Page)) return NotFound();
        var index = (result.Total > 0 || path == Seo.QazvinPath)
            && ModelState.IsValid && Seo.CleanQuery(Request.Query, search.Page);
        if (index && result.Page == 1)
        {
            var categories = await marketplace.PublicCategories();
            ViewData["BrowseCategories"] = categories.Where(category => Seo.CategoryPath(category.Id) != path).ToList();
        }
        var canonical = Seo.PagePath(path, result.Page);
        ViewData["Seo"] = new SeoPage(Seo.PageTitle(title, result.Page), description,
            canonical, index, image, Schema: index ? Seo.Breadcrumbs((Seo.Brand, "/"), (heading, canonical)) : null);
        ViewData["CatalogPath"] = path;
        ViewData["Title"] = heading;
        ViewData["CatalogDescription"] = description;
        ViewBag.Search = search;
        return View("Catalog", result);
    }

    private static string CategoryIntroduction(string name) => name switch
    {
        "زیورآلات" => "زیورآلات ساختهٔ هنرمندان مستقل را برای استفادهٔ روزمره یا هدیه پیدا کنید. جنس و اندازهٔ هر قطعه را در آگهی بررسی کنید.",
        "خوراکی خانگی" => "آگهی‌های خوراکی خانگی را بر اساس شهر و توضیحات هر محصول بررسی کنید. دربارهٔ مواد اولیه و شیوهٔ تحویل از تهیه‌کننده بپرسید.",
        "چوب و دکور" => "ساخته‌های چوبی و وسایل دکور را برای خانه یا هدیه ببینید. پیش از سفارش، ابعاد و جنس را با سازنده بررسی کنید.",
        "ربات و الکترونیک" => "ساخته‌های الکترونیکی و ربات‌های آموزشی را مرور کنید و شیوهٔ استفاده و قطعات همراه را از سازنده بپرسید.",
        "پوشاک" => "آگهی‌های پوشاک سازندگان مستقل را ببینید و برای انتخاب لباس، اندازه، جنس پارچه و شرایط سفارش را بررسی کنید.",
        "هنر و نقاشی" => "آثار هنری و نقاشی سازندگان مستقل را مرور کنید. اندازه و شیوهٔ اجرای آثار را در آگهی بررسی کنید.",
        "شمع" => "شمع دست‌ساز، شمع تزئینی و شمع دکوری سازندگان مستقل را پیدا کنید و برای خرید شمع دست‌ساز مستقیماً با هنرمند ارتباط بگیرید.",
        _ => $"آگهی‌های {name} را در خودم‌ساز مرور کنید. در صفحهٔ هر ساخته می‌توانید توضیحات، شهر و راه ارتباط با سازنده را ببینید."
    };

    public IActionResult Privacy()
    {
        return View("Privacy.fa");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
