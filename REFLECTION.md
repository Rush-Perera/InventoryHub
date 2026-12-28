# Development reflection

The four Copilot activities informed this project. This repository contains a fresh implementation prepared with ChatGPT Codex. It does not reproduce the original Copilot sessions.

## Connecting the client

I used Copilot to draft and refine the integration code. The key decision was where to load the catalog. Fetching it when the component initializes lets the UI render a loading state and avoids a request on every render.

## Debugging

Copilot helped me trace requests and responses across the integration. One concrete issue in the course materials is the change from /api/products to /api/productlist. The final API supports both paths. Hosting the client alongside the API also removes the need for hard-coded development ports. A successful status alone is insufficient, so the browser tests include an invalid record returned with HTTP 200.

## JSON

I used Copilot to structure and validate the JSON. A category has its own ID and display name. Keeping those together makes it possible to render the category without a second lookup. The UI checks for missing categories and duplicate product IDs before rendering keyed rows.

## Performance

I used Copilot to review opportunities to consolidate repeated work. For this small catalog, filtering in memory avoids network traffic as the user types. The test counts requests to check this behavior. A short server cache reduces repeated serialization at the cost of freshness. For a large or rapidly changing inventory I would move filtering and paging to the server and invalidate cached data after writes.
