"""Exercise the production price-input script in Chromium."""
import os
from pathlib import Path

from playwright.sync_api import sync_playwright


with sync_playwright() as playwright:
    browser = playwright.chromium.launch(channel=os.getenv("BROWSER_CHANNEL", "chromium"))
    page = browser.new_page()
    page.set_content('<form dir="rtl"><input name="Price" data-price></form>')
    page.add_script_tag(path=Path(__file__).resolve().parents[1] /
                        "src/HandmadeMarketplace.Web/wwwroot/js/site.js")
    price = page.locator("[data-price]")
    for localized in ("1234567", "۱۲۳۴۵۶۷", "١٢٣٤٥٦٧", "١٬٢٣٤٬٥٦٧"):
        price.fill(localized)
        assert price.input_value() == "۱٬۲۳۴٬۵۶۷"
        assert price.evaluate("(e) => new FormData(e.form).get(e.name)") == "1234567"

    price.fill("")
    price.press_sequentially("1234567")
    assert price.input_value() == "۱٬۲۳۴٬۵۶۷"
    assert price.evaluate("(e) => e.selectionStart") == 9
    price.evaluate("(e) => e.setSelectionRange(3, 3)")
    price.press("Backspace")
    assert price.input_value() == "۱۳۴٬۵۶۷"
    assert price.evaluate("(e) => e.selectionStart") == 1

    price.fill("-123")
    assert price.evaluate("(e) => new FormData(e.form).get(e.name)") == "-123"
    browser.close()
    print("Price input checks passed.")
