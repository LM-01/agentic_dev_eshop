# EShopClaude — Build Plan

This plan puts the spec in `_agenticdev/PROJECT.md` (referred to below as "the spec") into build order. **It replaces the spec's §10 build order.** When the two disagree on order, follow this plan. When they disagree on design, follow the spec.

## How to use this plan
- **One spec = one feature branch**, as set out in `WOW.md`.
  - Branch from `main` and name the branch `feature/<service>-<NN>-<short-name>` after the spec file, e.g. `_agenticdev/microservices/catalog-api/01-product-schema.md` → `feature/catalog-api-01-product-schema`.
  - Merge back with `git merge --no-ff`, then delete the branch. Feature branches stay local and are never pushed.
- Steps 1.1–1.3 and 2.1 are done. They keep the `feature/<step-id>-<slug>` branch names they were built on, as history.
- A spec is done only when **its whole Definition of Done passes**. Merge it before starting the next spec.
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
1. **Each service's schema, seed and Redis store are built in that service's own specs** (Phase 3), not in a separate data phase. Phase 2 provides only the infrastructure resources and client packages (2.1).
2. **Basket.Api's calls to other services are Basket specs:** add to cart (Basket → Catalog) and checkout (Basket → Ordering) are in Phase 3, not in a separate phase.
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
- **Scope:** AppHost infrastructure plus the Aspire client packages in the APIs. No service code (no DbContext, entities, seed, `AddNpgsqlDbContext` or `AddRedisClient`), and no `WithReference`/`WaitFor` between the APIs and these resources. That wiring belongs to the first spec of each service in Phase 3.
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
  - The API env vars show no `ConnectionStrings__*` yet. This is expected, because the wiring comes in Phase 3 (`catalog-api/01`, `ordering-api/01`, `basket-api/01`).

---

## Phase 3 — Microservices

Each service is built as a series of small specs, one feature branch per spec (see `WOW.md`).
- The specs under `_agenticdev/microservices/` are the single source of truth for each spec's scope, non-goals, branch name and Definition of Done.
- Status is tracked in `_agenticdev/microservices/README.md`.
- Integration and unit tests for every spec go in `tests/EshopClaude.Tests`.

**Build order:** Catalog, then Ordering, then Basket.
- Inside a service, specs run in number order.
- `basket-api/02` needs `catalog-api/04`.
- `basket-api/06` needs `ordering-api/02` and `ordering-api/03`.

### 3.1 Catalog.Api
- **Owns:** `catalogdb` and the product catalog: the schema, the 8 seeded products, and the read-only product endpoints.
- **Specs:** `_agenticdev/microservices/catalog-api/`
  - `01-product-schema.md`
  - `02-product-seed.md`
  - `03-list-products.md`
  - `04-get-product.md`

### 3.2 Ordering.Api
- **Owns:** `orderingdb` and orders: the schema plus plain CRUD over orders. No checkout logic, and no calls to other services.
- **Specs:** `_agenticdev/microservices/ordering-api/`
  - `01-order-schema.md`
  - `02-create-order.md`
  - `03-get-order.md`
  - `04-list-orders.md`
  - `05-update-order-status.md`
  - `06-delete-order.md`

### 3.3 Basket.Api
- **Owns:** the single shared Redis basket (`basket:demo`), add to cart (name and price taken from Catalog), and checkout (creates the order in Ordering).
- **Specs:** `_agenticdev/microservices/basket-api/`
  - `01-basket-store.md`
  - `02-add-to-cart.md`
  - `03-update-quantity.md`
  - `04-remove-item.md`
  - `05-clear-basket.md`
  - `06-checkout.md`

---

## Phase 4 — Service communication
This is now part of Basket.Api (see 3.3):
- `basket-api/02-add-to-cart.md` covers Basket → Catalog.
- `basket-api/06-checkout.md` covers Basket → Ordering.

---

## Phase 5 — Storefront pages
These steps apply to all pages:
- Every page uses typed clients registered in Web `Program.cs` with `https+http://<api>` base addresses.
- Every element the Phase 6 test touches gets a `data-testid` in the step that creates the element, per spec §9: product cards, add buttons, nav count, basket lines and their quantity, remove, total, form fields, place order, order id, lines, total, status badge, advance button.

### 5.1 Layout, basket state and the Products page (`/`)
- **Branch:** set by its spec (`WOW.md` naming), written when the step starts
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
- **Branch:** set by its spec (`WOW.md` naming), written when the step starts
- **Tasks**
  - List the lines with a quantity input (PUT on change), a remove button (DELETE line), clear basket (DELETE basket), the total, and a **Checkout** link to `/checkout`.
  - Empty state links back to `/`.
  - Every change refreshes `BasketState`.
- **Projects:** Web.
- **Verify**
  - Browser: changing a quantity updates the line total, the basket total and the nav count. Remove and clear work. The empty state shows the link.
  - Traces show the matching PUT/DELETE calls to basket-api.

### 5.3 Checkout page (`/checkout`)
- **Branch:** set by its spec (`WOW.md` naming), written when the step starts
- **Tasks**
  - Show a basket summary and a form with name, email and address (all required), plus **Place order**.
  - On success, refresh `BasketState` and navigate to `/orders/{orderId}`. On error, show a message.
  - With an empty basket, show a message and a link to `/`.
- **Projects:** Web.
- **Verify**
  - Browser: submitting with empty fields shows validation. A valid submit redirects to `/orders/{guid}`, and the nav count drops to 0.
  - Trace: webfrontend → basket-api → ordering-api.

### 5.4 Order page (`/orders/{id}`)
- **Branch:** set by its spec (`WOW.md` naming), written when the step starts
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
- **Branch:** set by its spec (`WOW.md` naming), written when the step starts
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
- **Branch:** set by its spec (`WOW.md` naming), written when the step starts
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
| 3.1 | one per spec, see `microservices/README.md` | Catalog.Api + its AppHost registration | per spec: `catalog-api/01`–`04` |
| 3.2 | one per spec, see `microservices/README.md` | Ordering.Api + its AppHost registration | per spec: `ordering-api/01`–`06` |
| 3.3 | one per spec, see `microservices/README.md` | Basket.Api + its AppHost registration | per spec: `basket-api/01`–`06` |
| 5.1 | set by its spec (`WOW.md` naming) | Web | browser, nav count |
| 5.2 | set by its spec (`WOW.md` naming) | Web | browser |
| 5.3 | set by its spec (`WOW.md` naming) | Web | browser, redirect |
| 5.4 | set by its spec (`WOW.md` naming) | Web | browser, advance status |
| 6.1 | set by its spec (`WOW.md` naming) | Tests | Playwright e2e ×2 |
| 6.2 | set by its spec (`WOW.md` naming) | README | spec §11 checklist |
