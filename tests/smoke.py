"""Run against a locally hosted InventoryHub with Python, Playwright and Chromium."""
import os
from playwright.sync_api import sync_playwright, expect

base = os.environ.get("INVENTORY_URL", "http://127.0.0.1:5188")
with sync_playwright() as pw:
    browser = pw.chromium.launch(executable_path=os.getenv("CHROMIUM_PATH"))
    page = browser.new_page()
    page.on("pageerror", lambda error: print(error))
    api = base + "/api/productlist"
    data = page.request.get(api).json()
    assert page.request.get(base + "/api/products").json() == data
    assert len(data) == 8 and data[0]["category"]["name"] == "Audio"
    assert page.request.get(base + "/api/products/101").json() == data[0]
    assert page.request.get(base + "/api/products/999").status == 404
    calls = []
    page.on("request", lambda r: calls.append(r.url) if r.url == api else None)
    page.goto(base + "/fetchproducts")
    rows = page.locator("tbody tr")
    expect(rows).to_have_count(8, timeout=30000)
    page.get_by_label("Search products").fill("usb")
    expect(rows).to_have_count(2)
    page.get_by_label("Search products").fill("")
    page.get_by_label("Category").select_option(label="Audio")
    expect(rows).to_have_count(2)
    page.get_by_role("checkbox").check()
    expect(rows).to_have_count(1)
    assert len(calls) == 1
    refresh = page.get_by_role("button", name="Refresh stock")
    for status, payload in [(503, {}), (200, [{"id": 1}])]:
        page.route(api, lambda route: route.fulfill(status=status, json=payload))
        refresh.click()
        expect(page.get_by_role("alert")).to_be_visible()
        expect(rows).to_have_count(1)
        page.unroute(api)
        refresh.click()
        expect(page.get_by_role("alert")).to_have_count(0)
        expect(refresh).to_be_enabled()
    page.set_viewport_size({"width": 390, "height": 844})
    assert page.evaluate("document.documentElement.scrollWidth <= innerWidth")
    browser.close()
    print("InventoryHub smoke tests passed")
