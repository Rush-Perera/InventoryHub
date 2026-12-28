# InventoryHub

A read-only inventory dashboard for identifying stock shortages. Blazor WebAssembly displays eight sample products from an ASP.NET Core Minimal API. The data lives in memory. Prices are in USD.

## Run locally

Install the .NET 8 SDK. From the repository root run the following commands.

```sh
dotnet publish Server -c Release -o ./bin/site
cd bin/site
dotnet Server.dll --urls http://127.0.0.1:5188
```

Open [the product list](http://127.0.0.1:5188/fetchproducts). The API and client share one origin and one process. No database, API key or separate client server is needed. To deploy, copy the published directory to a host with the ASP.NET Core 8 runtime and start Server.dll there. Use HTTPS for a public deployment.

## Review in two minutes

1. Check that the dashboard shows 138 units and three products needing restocking.
2. Search for USB. Both the hub and the cable should appear.
3. Clear the search, select Audio and enable Stock ≤ 5. Only Desktop speakers should remain. The summary cards continue to describe the full inventory.
4. In developer tools, check that filtering adds no HTTP requests. Refresh stock makes one request. Block that request and refresh again to see a recoverable alert. Unblock it and retry.

## API contract

| GET route | Response |
| --- | --- |
| /api/productlist | Array with a nested category for each product |
| /api/products | Same data for clients using the original activity route |
| /api/products/101 | One product. Unknown integer IDs return HTTP 404 |

```json
{"id":101,"name":"Studio headphones","price":129.00,"stock":14,"category":{"id":1,"name":"Audio"}}
```

[FetchProducts.razor](Client/FetchProducts.razor) loads data asynchronously on initialization. The server and client share [typed records](Client/Product.cs). The component validates the entire response before replacing the visible list. A ten-second timeout, cancellation on disposal and a busy guard prevent abandoned or duplicate loads. [The server](Server/Program.cs) caches each collection response for 30 seconds. Refresh may therefore return cached data during that window.

## Verification

With the published server running, open another terminal at the repository root.

```sh
python -m pip install playwright
python -m playwright install chromium
python tests/smoke.py
```

The [browser tests](tests/smoke.py) verify both collection URLs, nested data, item lookup, 404 handling, filters, request counts, simulated HTTP 503 and malformed records, recovery and mobile page width. Set INVENTORY_URL to change the base address or CHROMIUM_PATH to use an existing Chromium binary.

See [the development reflection](REFLECTION.md) for the four activity outcomes.
