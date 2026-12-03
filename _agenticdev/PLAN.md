# EShopClaude — Build Plan

This plan puts the spec in `_agenticdev/PROJECT.md` (referred to below as "the spec") into build order. **It replaces the spec's §10 build order.** When the two disagree on order, follow this plan. When they disagree on design, follow the spec.

## How to use this plan
- **One step = one feature branch = one PR.** Branch off `main`, which is where foundation work is committed (CLAUDE.md). Name branches `feature/<step-id>-<slug>`, e.g. `feature/1.1-remove-weather`. Each substep below lists its branch.
- A step is done only when **all of its verification passes**. Merge it before starting the next step.
- **Run these on every step, in addition to the step's own checks:**
  - **Build:** `dotnet build src/EshopClaude.sln` succeeds.
  - **Tests:** `dotnet test src/EshopClaude.sln` is green (Docker must be running once integration tests exist).
  - **Run:** `aspire run` (from `src/`) or F5 on the AppHost shows every resource the step adds as Running/Healthy on the dashboard.
- Verification tools named below: **dashboard** (Aspire resources, console logs, env vars, traces), **pgAdmin** (opened from the dashboard), **HTTP checks** (a `.http` file per API or curl against the endpoint URL the dashboard shows), **browser** (manual, or Claude in Chrome).

## Repo facts the spec does not cover
- The tests project already exists at `tests/EshopClaude.Tests` and is already in the sln. It references `EshopClaude.ApiService` and `EshopClaude.Web` and contains `WeatherForecastTemperatureTests.cs`. Both the file and the ApiService reference go in step 1.1.
- The AppHost uses `AddDotnetProject(name, path)` from `Aspire.Hosting.Dotnet` 17.0.0 and has no ProjectReferences. The spec's §4 uses `AddProject<Projects.X>`. Step 1.2 settles which style to use.
- The starter calls `.WithHttpHealthCheck("/health")` on each project. Keep it on every service so that `WaitFor` and the dashboard reflect real health (spec §11).
- Web's `Routes` component has no render mode set (per-page interactivity). The nav basket count needs the layout and pages to share one interactive circuit (see 5.1).

## Assumptions (override at approval if wrong)
1. **Entities, DbContexts, `EnsureCreated` and the Catalog seed belong to Phase 2.** Phase 3 adds endpoints only. This way pgAdmin can show real schemas and seed data in Phase 2.
2. **The Basket Redis store belongs to Phase 2.** Phase 3's Basket.Api covers only the endpoints that need nothing else (GET, PUT, DELETE line, DELETE basket). Add-to-cart (needs Catalog) and checkout (needs Ordering) are Phase 4.
3. **API integration tests use `Aspire.Hosting.Testing`, starting in 1.3.** Each later API step adds tests that call the API through `CreateHttpClient("<resource>")`. Phase 6 adds Playwright on top of the same harness.
4. No data volumes, so every `aspire run` and every test run starts with an empty Redis and freshly created databases.

---

## Phase 1 — Project skeleton

### 1.1 Remove the weather sample
- **Branch:** `feature/1.1-remove-weather`
- **Tasks**
  - Delete the `EshopClaude.ApiService` project and remove it from the sln.
  - Delete `WeatherApiClient.cs`, its `AddHttpClient<WeatherApiClient>` registration in Web `Program.cs`, `Weather.razor` and `Counter.razor`, and their nav links.
  - Delete `WeatherForecastTemperatureTests.cs` and the test project's ApiService reference.
  - Remove the `apiservice` resource from the AppHost.
- **Projects:** AppHost, Web, ApiService (deleted), Tests.
- **Verify**
  - Build passes.
  - `dotnet test` runs (zero tests is fine).
  - A case-insensitive search for "weather" in `src/` and `tests/` finds nothing.
  - `aspire run` shows only `webfrontend`, healthy, and `/` loads in the browser.

### 1.2 Add the three API projects and wire the skeleton in the AppHost
- **Branch:** `feature/1.2-skeleton`
- **Tasks**
  - Create the empty minimal-API projects `EshopClaude.Catalog.Api`, `EshopClaude.Ordering.Api` and `EshopClaude.Basket.Api` in `src/`. Each references ServiceDefaults and calls `AddServiceDefaults()` / `MapDefaultEndpoints()`, with no endpoints yet.
  - Add the three projects to the sln.
  - **Choose the AppHost style:** keep the starter's `AddDotnetProject` path style, or switch to `AddProject<Projects.X>` with AppHost ProjectReferences as in spec §4. Confirm that the choice builds and runs on Aspire 17. Then use it for every resource.
  - Register `catalog-api`, `ordering-api`, `basket-api` and `webfrontend`, each with `.WithHttpHealthCheck("/health")`, using the spec §4 references and `WaitFor`s between projects: Basket → Catalog and Ordering; Web → all three.
  - Only Web keeps `WithExternalHttpEndpoints()`.
- **Projects:** AppHost, Catalog.Api, Ordering.Api, Basket.Api, sln.
- **Verify**
  - Build passes.
  - The dashboard shows the 4 projects healthy, and the APIs start before Web.
  - HTTP check: `/health` returns Healthy on each API.
  - The basket-api env vars on the dashboard include `services__catalog-api__…` and `services__ordering-api__…`. The webfrontend env vars include all three APIs.

### 1.3 Integration test harness
- **Branch:** `feature/1.3-test-harness`
- **Tasks**
  - Add `Aspire.Hosting.Testing` to `EshopClaude.Tests` and a ProjectReference to the AppHost, so that `Projects.EshopClaude_AppHost` exists.
  - Add a shared fixture that starts the AppHost once per test collection and waits for resources to be healthy.
  - Add a smoke test: every API and Web returns 200 on `/health`.
- **Projects:** Tests.
- **Verify**
  - `dotnet test` starts the app and the smoke test passes.
  - A second run also passes (clean start).

---

## Phase 2 — Data persistence

### 2.1 Infrastructure resources and client packages
- **Branch:** `feature/2.1-data-resources`
- **Scope:** AppHost infrastructure plus the Aspire client packages in the APIs. No service code (no DbContext, entities, seed, `AddNpgsqlDbContext` or `AddRedisClient`), and no `WithReference`/`WaitFor` between the APIs and these resources. That wiring belongs to 2.2–2.4.
- **Sub-steps** (all on this one branch)
  - **2.1.1 Hosting packages.** Add `Aspire.Hosting.PostgreSQL` and `Aspire.Hosting.Redis` (17.0.0) to the AppHost.
    *Check:* build passes.
  - **2.1.2 PostgreSQL and pgAdmin.** Add `postgres` with `WithPgAdmin()`, and `catalogdb` and `orderingdb` with `AddDatabase`. No volume.
    *Check:* the dashboard shows postgres, catalogdb, orderingdb and pgAdmin running. pgAdmin opens already connected and lists both databases.
  - **2.1.3 Redis.** Add `cache` with `AddRedis`. No volume.
    *Check:* the dashboard shows cache running and healthy. The container has no volume mounts.
  - **2.1.4 Client packages.** Add `Aspire.Npgsql.EntityFrameworkCore.PostgreSQL` 13.6.5 to Catalog.Api and Ordering.Api; there is no stable 17.x, and 13.6.5 targets net10.0 on EF Core 10. Add `Aspire.StackExchange.Redis` 17.0.0 to Basket.Api. Package references only, no code.
    *Check:* build passes with no NU1605/NU1608/NU1107 warnings, and `dotnet list package` shows each package in the right project.
- **Projects:** AppHost, Catalog.Api, Ordering.Api, Basket.Api (packages only).
- **Verify**
  - Build passes, and `dotnet test` runs.
  - `aspire run`: postgres, catalogdb, orderingdb, cache and pgAdmin are running and healthy, and the 4 projects stay healthy.
  - pgAdmin opens from the dashboard already connected to the server, and lists `catalogdb` and `orderingdb`.
  - No data volumes: no new Docker volume after a run.
  - The API env vars show no `ConnectionStrings__*` yet. This is expected, because the wiring comes in 2.2–2.4.

### 2.2 Catalog schema and seed data
- **Branch:** `feature/2.2-catalog-data`
- **Tasks**
  - In the AppHost, give `catalog-api` `.WithReference(catalogDb).WaitFor(catalogDb)` (spec §4). The client package was added in 2.1.
  - Add the `Product` entity (`Id`, `Name`, `Description`, `Price` as decimal, `ImageUrl`) and `CatalogDbContext`, registered with `AddNpgsqlDbContext` against `catalogdb`.
  - At startup, call `EnsureCreated()`. Then, only if the table is empty, seed 8 hard-coded products with `https://picsum.photos/seed/{id}/300/200` image URLs.
  - Set the decimal precision for `Price`.
- **Projects:** AppHost, Catalog.Api.
- **Verify**
  - Build passes.
  - catalog-api env vars show `ConnectionStrings__catalogdb`, and catalog-api starts after catalogdb.
  - pgAdmin shows the products table in `catalogdb` with exactly 8 rows.
  - Restarting catalog-api from the dashboard still leaves 8 rows (the seed is idempotent).
  - The catalog-api health check includes the database check and is green.
  - Traces/logs show the EF Core commands at startup.

### 2.3 Ordering schema
- **Branch:** `feature/2.3-ordering-data`
- **Tasks**
  - In the AppHost, give `ordering-api` `.WithReference(orderDb).WaitFor(orderDb)` (spec §4). The client package was added in 2.1.
  - Add the `Order` entity (`Id` as Guid, `CreatedAt` in UTC, customer fields, `Status`, `Lines`, `Total`), `OrderLine` (product snapshot, no FK to Catalog) and the `OrderStatus` enum (`Submitted`, `Processing`, `Shipped`, `Delivered`).
  - Add `OrderingDbContext` and call `EnsureCreated()` at startup. No seed.
  - Store the status as a readable string, and set the decimal precision for money.
- **Projects:** AppHost, Ordering.Api.
- **Verify**
  - Build passes.
  - ordering-api env vars show `ConnectionStrings__orderingdb`, and ordering-api starts after orderingdb.
  - pgAdmin shows the order and order-line tables in `orderingdb`, empty.
  - ordering-api is healthy.

### 2.4 Basket Redis store
- **Branch:** `feature/2.4-basket-store`
- **Tasks**
  - In the AppHost, give `basket-api` `.WithReference(cache).WaitFor(cache)`. Call `AddRedisClient("cache")`; the package was added in 2.1.
  - Add the `Basket` / `BasketItem` records (`ProductId`, `Name`, `UnitPrice`, `Quantity`) with a computed total.
  - Add a small basket store that loads, saves and deletes the JSON value under the fixed key `basket:demo`. A missing key means an empty basket.
  - Put the pure basket rules (merge quantity on the same product, set quantity, remove line, total) where unit tests can reach them.
- **Projects:** AppHost, Basket.Api, Tests.
- **Verify**
  - Build passes.
  - basket-api env vars show `ConnectionStrings__cache`, and basket-api starts after cache.
  - Unit tests cover merge, set quantity, remove and total.
  - The dashboard shows basket-api healthy with the Redis health check green.

---

## Phase 3 — Microservices

### 3.1 Catalog.Api endpoints
- **Branch:** `feature/3.1-catalog-api`
- **Tasks**
  - Add `GET /products` (all products) and `GET /products/{id}` (one product, or 404), with record DTOs.
  - Add `EshopClaude.Catalog.Api.http` for manual checks.
- **Projects:** Catalog.Api, Tests.
- **Verify**
  - Integration tests:
    - `/products` returns 8 products with non-empty names and prices above 0.
    - `/products/1` returns 200.
    - `/products/9999` returns 404.
  - HTTP check through the `.http` file.
  - The dashboard trace for a request shows the HTTP span with a child database span.

### 3.2 Ordering.Api endpoints
- **Branch:** `feature/3.2-ordering-api`
- **Tasks**
  - `POST /orders`: takes customer fields and lines, and creates the order as `Submitted` with `CreatedAt` set to UTC now. `Total` is computed from the lines; any total the caller sends is ignored. Returns 201 with `{id}`.
  - `GET /orders/{id}` (full order, or 404) and `GET /orders` (all orders).
  - `PATCH /orders/{id}/status` `{status}`: sets any valid enum value; an unknown value returns 400; an unknown id returns 404.
  - `DELETE /orders/{id}`: returns 204, or 404.
  - Basic validation: required customer fields, at least one line, quantity ≥ 1.
  - Add `EshopClaude.Ordering.Api.http`.
- **Projects:** Ordering.Api, Tests.
- **Verify**
  - Integration tests:
    - Create, then get, round-trips the lines; the total equals the sum of the lines; the status is `Submitted`.
    - PATCH to `Shipped` succeeds; PATCH to `Bogus` returns 400.
    - The list contains the order.
    - Delete returns 204, then get returns 404.
  - pgAdmin shows the rows after a manual create.
  - Traces show the HTTP and database spans.

### 3.3 Basket.Api endpoints (Redis only)
- **Branch:** `feature/3.3-basket-api`
- **Tasks**
  - `GET /basket`: returns the basket with its computed total, or an empty basket.
  - `PUT /basket/items/{productId}` `{quantity}`: quantity must be ≥ 1, otherwise 400; a missing line returns 404.
  - `DELETE /basket/items/{productId}` removes the line.
  - `DELETE /basket` clears the basket.
  - Add `EshopClaude.Basket.Api.http`.
- **Projects:** Basket.Api, Tests.
- **Verify**
  - Integration tests:
    - GET on a fresh run returns an empty basket with total 0.
    - Seed the `basket:demo` key directly. The test gets the `cache` connection string from the test app and writes the JSON. Then check that PUT updates the quantity and the total, quantity 0 returns 400, DELETE line removes it, and DELETE basket empties it.
  - HTTP check: GET /basket.

---

## Phase 4 — Service communication

### 4.1 Basket → Catalog: add to cart
- **Branch:** `feature/4.1-add-to-cart`
- **Tasks**
  - Add a typed `CatalogClient` in Basket.Api using `https+http://catalog-api`, with Basket's own product DTO record.
  - `POST /basket/items` `{productId, quantity}`:
    - Fetches the product from Catalog and snapshots its name and price. The request never carries a price.
    - Merges the quantity if the product is already in the basket.
    - Returns 404 if Catalog returns 404, and 400 if quantity < 1.
- **Projects:** Basket.Api, Tests.
- **Verify**
  - Integration tests:
    - Adding product 1 twice gives one line with quantity 2 and the Catalog price.
    - Adding product 9999 returns 404.
    - PUT and DELETE work end to end on lines added this way (no more direct Redis seeding needed).
  - Trace: the add-to-cart request shows basket-api → catalog-api → postgres spans in one trace.

### 4.2 Basket → Ordering: checkout
- **Branch:** `feature/4.2-checkout`
- **Tasks**
  - Add a typed `OrderingClient` in Basket.Api using `https+http://ordering-api`, with Basket's own create-order DTOs.
  - `POST /basket/checkout` `{name, email, address}`, following spec §6:
    - Required fields; missing ones return 400.
    - An empty basket returns 400.
    - Trust the snapshot: no call to Catalog.
    - POST the order to Ordering, read back `orderId`, and only then delete the basket. Return `{orderId}`.
    - If Ordering fails, the error propagates as 500 and the basket stays.
- **Projects:** Basket.Api, Tests.
- **Verify**
  - Integration tests:
    - Checkout returns an `orderId`. `GET /orders/{orderId}` on ordering-api has the same lines, the correct total and status `Submitted`. `GET /basket` is then empty.
    - Checkout on an empty basket returns 400.
  - Trace: checkout shows basket-api → ordering-api → postgres, then the Redis delete, with no call to catalog-api.
  - Manual failure check: stop ordering-api in the dashboard and check out; expect a 500, and the basket is still intact. Restart it afterwards.
  - pgAdmin shows the new order.

---

## Phase 5 — Storefront pages
These steps apply to all pages:
- Every page uses typed clients registered in Web `Program.cs` with `https+http://<api>` base addresses.
- Every element the Phase 6 test touches gets a `data-testid` in the step that creates the element, per spec §9: product cards, add buttons, nav count, basket lines and their quantity, remove, total, form fields, place order, order id, lines, total, status badge, advance button.

### 5.1 Layout, basket state and the Products page (`/`)
- **Branch:** `feature/5.1-products-page`
- **Tasks**
  - Add `CatalogClient` and `BasketClient` with Web's own DTO records.
  - Add a scoped `BasketState` service that holds the item count, refreshes it from Basket.Api and raises a change event.
  - Make the app interactive server-side globally (render mode on `Routes` / `HeadOutlet` in `App.razor`), so that the layout and pages share one circuit and one `BasketState`.
  - Nav: brand, Products, and Basket with the item count.
  - Home page: a grid of product cards (image, name, description, price formatted `C`) with **Add to cart**, which adds quantity 1 and updates the nav count.
  - Remove the template's leftover home content.
- **Projects:** Web.
- **Verify**
  - Build passes.
  - Browser: 8 products render; clicking Add on two products updates the count to 2 without a page reload.
  - Trace: the add click shows webfrontend → basket-api → catalog-api.

### 5.2 Basket page (`/basket`)
- **Branch:** `feature/5.2-basket-page`
- **Tasks**
  - List the lines with a quantity input (PUT on change), a remove button (DELETE line), clear basket (DELETE basket), the total, and a **Checkout** link to `/checkout`.
  - Empty state links back to `/`.
  - Every change refreshes `BasketState`.
- **Projects:** Web.
- **Verify**
  - Browser: changing a quantity updates the line total, the basket total and the nav count. Remove and clear work. The empty state shows the link.
  - Traces show the matching PUT/DELETE calls to basket-api.

### 5.3 Checkout page (`/checkout`)
- **Branch:** `feature/5.3-checkout-page`
- **Tasks**
  - Show a basket summary and a form with name, email and address (all required), plus **Place order**.
  - On success, refresh `BasketState` and navigate to `/orders/{orderId}`. On error, show a message.
  - With an empty basket, show a message and a link to `/`.
- **Projects:** Web.
- **Verify**
  - Browser: submitting with empty fields shows validation. A valid submit redirects to `/orders/{guid}`, and the nav count drops to 0.
  - Trace: webfrontend → basket-api → ordering-api.

### 5.4 Order page (`/orders/{id}`)
- **Branch:** `feature/5.4-order-page`
- **Tasks**
  - Add `OrderingClient`.
  - Show the order id, date, customer, lines, total and a status badge. An unknown id shows a "not found" state.
  - **Advance status** sends a PATCH with the next enum value and is hidden once the status is `Delivered`.
- **Projects:** Web.
- **Verify**
  - Browser: the order placed in 5.3 renders correctly. Advance steps through Processing → Shipped → Delivered, and then the button disappears. An unknown GUID shows not found.
  - Trace: webfrontend → ordering-api PATCH.

---

## Phase 6 — End-to-end verification

### 6.1 Playwright e2e test
- **Branch:** `feature/6.1-e2e`
- **Prerequisites**
  - Docker running.
  - The `Microsoft.Playwright` package added to Tests.
  - Chromium installed once, by running the `playwright.ps1 install chromium` script from the Tests build output.
- **Tasks**
  - Implement the happy path from spec §9 against the `webfrontend` endpoint, reusing the 1.3 fixture and the `data-testid` selectors:
    - Products render.
    - Add A twice and B once; the count is 3.
    - On the basket page, check the lines and total, set A to 3 and remove B.
    - Check out.
    - On the order page: only A × 3, the matching total, status `Submitted`.
    - Advance; the status is `Processing`.
    - The basket is empty.
- **Projects:** Tests.
- **Verify**
  - `dotnet test` passes, and passes again on a second consecutive run (clean Redis and databases each run).

### 6.2 Final acceptance (spec §11) and docs
- **Branch:** `feature/6.2-acceptance`
- **Tasks**
  - Check every item of the definition of done.
  - Update `README.md`: prerequisites (.NET 10, Docker, Aspire CLI, Playwright Chromium), how to run and test, and the demo limitation that all visitors share one basket.
- **Projects:** README, with fixes in any project if a check fails.
- **Verify**
  - Build passes, and the full `dotnet test` is green.
  - `aspire run`: the dashboard shows postgres, catalogdb, orderingdb, cache, pgAdmin, the 3 APIs and web, all healthy.
  - Walk the journey manually in the browser.
  - One checkout trace shows the full chain: web → basket → ordering → postgres.
  - pgAdmin shows the order.
  - No "weather" references remain.

---

## Step summary
| Step | Branch | Main projects | Key verification |
|---|---|---|---|
| 1.1 | `feature/1.1-remove-weather` | AppHost, Web, Tests | build, no "weather", web runs |
| 1.2 | `feature/1.2-skeleton` | 3 APIs, AppHost | dashboard healthy, `/health`, env vars |
| 1.3 | `feature/1.3-test-harness` | Tests | smoke test |
| 2.1 | `feature/2.1-data-resources` | AppHost, 3 APIs (packages) | dashboard, pgAdmin, no volumes |
| 2.2 | `feature/2.2-catalog-data` | AppHost, Catalog.Api | pgAdmin 8 rows |
| 2.3 | `feature/2.3-ordering-data` | AppHost, Ordering.Api | pgAdmin tables |
| 2.4 | `feature/2.4-basket-store` | AppHost, Basket.Api | unit tests, Redis health |
| 3.1 | `feature/3.1-catalog-api` | Catalog.Api | integration tests, `.http`, traces |
| 3.2 | `feature/3.2-ordering-api` | Ordering.Api | integration tests, pgAdmin |
| 3.3 | `feature/3.3-basket-api` | Basket.Api | integration tests (seeded Redis) |
| 4.1 | `feature/4.1-add-to-cart` | Basket.Api | tests, Basket→Catalog trace |
| 4.2 | `feature/4.2-checkout` | Basket.Api | tests, trace, failure check |
| 5.1 | `feature/5.1-products-page` | Web | browser, nav count |
| 5.2 | `feature/5.2-basket-page` | Web | browser |
| 5.3 | `feature/5.3-checkout-page` | Web | browser, redirect |
| 5.4 | `feature/5.4-order-page` | Web | browser, advance status |
| 6.1 | `feature/6.1-e2e` | Tests | Playwright e2e ×2 |
| 6.2 | `feature/6.2-acceptance` | README | spec §11 checklist |
