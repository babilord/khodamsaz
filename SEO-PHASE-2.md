# Persian SEO and Qazvin search

## Live baseline

The public SEO check passed against 17 sitemap URLs, including six category URLs and six product URLs. It verified canonical URLs, public JSON-LD, page status and private route directives. The HTTPS www homepage redirected permanently to the HTTPS apex. The published homepage and Qazvin page had no Open Graph image at audit time. Field Core Web Vitals and Google index coverage require separate measurements.

| Page | Previous title | Updated title |
| --- | --- | --- |
| Homepage | خودم‌ساز \| خرید و فروش محصولات دست‌ساز و صنایع دستی | خودم‌ساز \| خرید و فروش محصولات دست‌ساز، خانگی و صنایع دستی |
| Qazvin | محصولات دست‌ساز و صنایع دستی قزوین \| خودم‌ساز | صنایع دستی قزوین و محصولات دست‌ساز محلی \| خودم‌ساز |

| Page | Previous description | Updated description |
| --- | --- | --- |
| Homepage | در خودم‌ساز محصولات دست‌ساز، صنایع دستی و آثار هنری سازندگان مستقل را کشف کنید. آگهی‌ها را ببینید و مستقیماً با سازنده در ارتباط باشید. | خودم‌ساز بازار آنلاین آگهی محصولات دست‌ساز، صنایع دستی و محصولات خانگی در قزوین و سراسر ایران است. ساخته‌های خود را معرفی کنید یا مستقیماً با سازندگان در ارتباط باشید. |
| Qazvin | محصولات دست‌ساز ثبت‌شده در شهر قزوین را در خودم‌ساز ببینید. برای شناخت هر ساخته، جزئیات آگهی و صفحه سازنده را بررسی کنید. | آگهی‌های صنایع دستی، محصولات دست‌ساز و محصولات خانگی قزوین را ببینید و برای خرید، مستقیماً با هنرمندان و سازندگان قزوینی در ارتباط باشید. |

The homepage previously used the brand alone as its H1. The Qazvin page shared the generic catalog template and supplied little guidance to local makers. Catalog descriptions were generic, and category discovery depended largely on the filter and categories represented on the current listing page. Product titles lacked city context and repeated the lead photo as a thumbnail.

## Search intent and page ownership

| Canonical page | Queries to monitor |
| --- | --- |
| https://khodamsaz.ir/ | خودم‌ساز، خودم ساز، خودمساز، خرید محصولات دست ساز، فروش محصولات دست‌ساز، بازار آنلاین صنایع دستی |
| https://khodamsaz.ir/qazvin | صنایع دستی قزوین، خرید صنایع دستی قزوین، محصولات دست‌ساز قزوین، محصولات خانگی قزوین، محصولات خونگی قزوین، فروش محصولات دست‌ساز قزوین |
| https://khodamsaz.ir/categories/1 | زیورآلات دست‌ساز، هدیه دست‌ساز |
| https://khodamsaz.ir/categories/3 | محصولات چوبی دست‌ساز، وسایل چوبی |
| https://khodamsaz.ir/categories/5 | پوشاک دست‌دوز، لباس دست‌دوز |
| Other eligible category pages | Actual category name and specific purchase intent, such as خوراکی خانگی or نقاشی و تصویرسازی |
| Approved product URLs | Actual listing name with the maker’s city and category-specific terms |

Confirm category labels against the page before requesting indexing because administrators can update names. The site uses standard Persian spelling in copy and includes brand variants in WebSite structured data. The phrases above are candidates for measurement.

The homepage now describes the marketplace and links to categories with approved inventory. Qazvin stays indexable when its approved inventory temporarily falls to zero because its buyer and maker guidance remains visible. Empty categories stay out of the sitemap and retain noindex. Clean paginated pages carry their own canonical. Search and sort variants retain noindex. The product head uses actual listing data, actual share images where available, and existing JSON-LD prices in IRR when positive. The lead image opens the original and additional thumbnails lazy-load. Homepage and Qazvin sharing may use the existing optional Qazvin artwork when installed.

## Search Console after release

1. Sign into an account with access and choose the existing khodamsaz.ir Domain property or https://khodamsaz.ir/ URL-prefix property. Use the existing property configuration.
2. Open **Indexing → Sitemaps** and submit or review https://khodamsaz.ir/sitemap.xml. Check **Success**, last read and discovered pages.
3. Paste https://khodamsaz.ir/ into **URL Inspection**, select **Test live URL**, and review crawler access and the user-declared canonical.
4. Repeat for https://khodamsaz.ir/qazvin. Once Google reports its selected canonical, compare it with the declared canonical.
5. Select **Request indexing** for those two pages after live verification. Inspect https://khodamsaz.ir/categories/1 and https://khodamsaz.ir/categories/3 when they still show approved inventory. Use the live sitemap to select any updated representative product URL.
6. In **Performance → Search results**, select Web and compare equivalent 28-day periods around the deployment. Record impressions, clicks, CTR and average position. Use page and device filters to isolate the homepage, Qazvin and mobile.
7. Filter **Queries** by the terms above. Group spelling variants in exports, keeping brand, Qazvin and product intent visible separately. Improve impressions by improving real inventory coverage and product details in categories with demand. Improve clicks and CTR by refining titles and intros for high-impression queries when the page already satisfies that intent.
8. Review **Indexing → Pages**, **Settings → Crawl stats** and **Experience → Core Web Vitals**. Investigate unexpected canonical selection, server errors and important pages marked crawled or discovered but currently unindexed. Search filters, auth pages and unavailable inventory can produce expected exclusions. Record field data only if Google has sufficient samples.

Prioritize accurate seller-written dimensions, materials, ordering details and clear photos on approved listings. Add to the Qazvin guide as real recurring buyer or seller questions become known.

[Google canonical guidance](https://developers.google.com/search/docs/crawling-indexing/consolidate-duplicate-urls) · [Google sitemap guidance](https://developers.google.com/search/docs/crawling-indexing/sitemaps/build-sitemap) · [Google pagination guidance](https://developers.google.com/search/docs/specialty/ecommerce/pagination-and-incremental-page-loading) · [URL Inspection](https://support.google.com/webmasters/answer/9012289) · [Performance report](https://support.google.com/webmasters/answer/7576553)

## Release from the personal laptop

Apply the supplied patch to a feature branch and run the README checks against disposable PostgreSQL 17 with Development fake SMS. Push through the personal account, review the complete diff and successful verification, then merge through GitHub. Deploy the reviewed main revision from the existing production release directory using its established Compose project and private runtime configuration.

Before replacing the app, validate a database dump and backups of uploads, keys and release configuration. Tag the running image using `docker image tag "$(docker inspect --format '{{.Image}}' "$(docker compose ps -q app)")" khodamsaz:pre-persian-seo`. Build with `docker compose build app`, then replace the app alone with `docker compose up -d --no-deps app`. Check `docker compose logs --tail=100 app`, confirm HTTPS and host redirects, run the SEO smoke suite against production, then open the homepage, Qazvin, a populated category, a public product and the login form. Use the retained image and existing app service configuration to roll back if verification fails. This revision requires no migration.
