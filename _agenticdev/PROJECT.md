# EShopClaude — Project Document

A minimal e-commerce demo that shows agentic coding with microservices: small scope, few tokens, fast delivery. Built on the Aspire starter solution in `src/` (.NET 10).

## 1. Scope
**Services:** `Catalog.Api`, `Basket.Api`, `Ordering.Api`, and a Blazor Server storefront (`Web`), orchestrated by Aspire.
**Data:** one PostgreSQL server with two databases (`catalogdb`, `orderingdb`); Basket uses Redis.
**Communication:** synchronous HTTP via Aspire service discovery only. No gateway, broker, or events.
**Use cases and pages:** list products (Catalog, `/`), add to cart (Basket, button on `/`; `/basket` is where the cart is reviewed), checkout (Basket, `/checkout`), see the order (Ordering, `/orders/{id}`).
**Out of scope:** login/identity, payments, deployment.

### Deliberately left out
Users/sessions; per-visitor baskets; stock; categories, search, paging; product detail page; admin/CRUD for products; "my orders" page; order cancel/delete in the UI; currency handling (USD implied); payment/fulfillment logic (status is changed manually, for show); EF migrations; shared contracts library; API gateway/CORS; retries, circuit breakers, fallbacks, compensation (Aspire `ServiceDefaults` resilience only); input validation beyond basics (required form fields, quantity ≥ 1, valid status value); auth on any endpoint.

## 2. Architecture
```
Browser ──► Web (Blazor Server, only external endpoint)
              ├─► Catalog.Api  ──► postgres / catalogdb
              ├─► Basket.Api   ──► redis ("cache")
              │      ├─► Catalog.Api   (GET product, on add-to-cart)
              │      └─► Ordering.Api  (POST order, on checkout)
              └─► Ordering.Api ──► postgres / orderingdb
```
- The Web server calls the APIs through typed `HttpClient`s using service discovery (`https+http://catalog-api` etc.). The browser never calls an API, so there is no CORS.
- APIs have no external endpoints (`WithExternalHttpEndpoints()` only on Web).
- Dependencies: Web→Catalog, Web→Basket, Web→Ordering (read order, advance status), Basket→Catalog, Basket→Ordering. Ordering and Catalog call nobody.
- Each consumer defines its own DTO records. No shared contracts project.

## 3. Solution layout (`src/`, prefix kept from the starter)
| Project | Type | Notes |
|---|---|---|
| `EshopClaude.AppHost` | existing | Wires resources (see §4) |
| `EshopClaude.ServiceDefaults` | existing | Referenced by every service |
| `EshopClaude.Catalog.Api` | new, minimal API | EF Core + Npgsql |
| `EshopClaude.Basket.Api` | new, minimal API | Redis (Aspire `AddRedisClient`) |
| `EshopClaude.Ordering.Api` | new, minimal API | EF Core + Npgsql |
| `EshopClaude.Web` | existing, reworked | Blazor Server |
| `EshopClaude.Tests` | new, xUnit | Aspire + Playwright e2e |
| `EshopClaude.ApiService` | **delete** | Weather sample, plus `WeatherApiClient.cs` and weather page in Web |

## 4. AppHost wiring
```csharp
var postgres  = builder.AddPostgres("postgres").WithPgAdmin();   // pgAdmin to browse catalogdb and orderingdb
var catalogDb = postgres.AddDatabase("catalogdb");
var orderDb   = postgres.AddDatabase("orderingdb");
var cache     = builder.AddRedis("cache");

var catalog  = builder.AddProject<Projects.EshopClaude_Catalog_Api>("catalog-api")
                      .WithReference(catalogDb).WaitFor(catalogDb);
var ordering = builder.AddProject<Projects.EshopClaude_Ordering_Api>("ordering-api")
                      .WithReference(orderDb).WaitFor(orderDb);
var basket   = builder.AddProject<Projects.EshopClaude_Basket_Api>("basket-api")
                      .WithReference(cache).WaitFor(cache)
                      .WithReference(catalog).WaitFor(catalog)
                      .WithReference(ordering).WaitFor(ordering);

builder.AddProject<Projects.EshopClaude_Web>("webfrontend")
       .WithExternalHttpEndpoints()
       .WithReference(catalog).WithReference(basket).WithReference(ordering)
       .WaitFor(catalog).WaitFor(basket).WaitFor(ordering);
```
No data volumes on Postgres or Redis, so every run starts clean (the e2e test relies on this). Add hosting packages `Aspire.Hosting.PostgreSQL` and `Aspire.Hosting.Redis`. `WithPgAdmin()` starts a pgAdmin container (shown in the Aspire dashboard) that is pre-connected to the PostgreSQL server, so both databases can be inspected. It is a dev-time tool only; no service references it. Services use `Aspire.Npgsql.EntityFrameworkCore.PostgreSQL` and `Aspire.StackExchange.Redis`.

## 5. Service design

### 5.1 Catalog.Api (owns `catalogdb`)
**Entity `Product`:** `Id` (int), `Name`, `Description`, `Price` (decimal), `ImageUrl`.
**Startup:** `EnsureCreated()` then seed 8 hard-coded products if the table is empty (no migrations). `ImageUrl` uses placeholder images, e.g. `https://picsum.photos/seed/{id}/300/200`.
| Method | Route | Returns |
|---|---|---|
| GET | `/products` | all products |
| GET | `/products/{id}` | one product, or 404 |
Read-only. No other endpoints.

### 5.2 Basket.Api (owns the Redis basket)
**Identity:** there is no login and a single hard-coded basket, key `basket:demo`. No ID in any route; all visitors share it. Documented demo limitation.
**Stored (JSON in Redis):** `Basket { Items: [ BasketItem { ProductId, Name, UnitPrice, Quantity } ] }`. Name and price are **snapshotted at add time** from Catalog.Api.
| Method | Route | Behaviour |
|---|---|---|
| GET | `/basket` | the basket (empty if none) with computed total |
| POST | `/basket/items` `{productId, quantity}` | Basket.Api calls Catalog `GET /products/{id}`, snapshots name and price, merges quantity if the product is already there. The caller never supplies a price. 404 if the product is unknown. |
| PUT | `/basket/items/{productId}` `{quantity}` | sets quantity (≥1) |
| DELETE | `/basket/items/{productId}` | removes the line |
| DELETE | `/basket` | clears the basket |
| POST | `/basket/checkout` `{name, email, address}` | see §6 |

### 5.3 Ordering.Api (owns `orderingdb`)
**Entities:**
- `Order`: `Id` (Guid), `CreatedAt` (UTC), `CustomerName`, `CustomerEmail`, `ShippingAddress`, `Status`, `Lines`, `Total` (computed by Ordering from lines, never trusted from the caller).
- `OrderLine`: `ProductId`, `ProductName`, `UnitPrice`, `Quantity` (an immutable snapshot, no FK to Catalog).
- `OrderStatus` enum: `Submitted`, `Processing`, `Shipped`, `Delivered`. Created as `Submitted`.

**Startup:** `EnsureCreated()`. No seed.
| Method | Route | Behaviour |
|---|---|---|
| POST | `/orders` `{customer…, lines[]}` | creates the order as `Submitted`, returns `201` with `{id}` |
| GET | `/orders/{id}` | full order, or 404 |
| GET | `/orders` | all orders (CRUD list; not used by the storefront) |
| PATCH | `/orders/{id}/status` `{status}` | sets status to a valid enum value (no transition rules); 400 on an unknown value |
| DELETE | `/orders/{id}` | deletes the order, 204 (not used by the storefront) |
Ordering.Api stays simple: plain CRUD over orders with no business workflow. It contains no checkout logic and never calls Catalog or Basket. The storefront has no "my orders" page; the GUID in the URL is its only way to reach an order.

## 6. Checkout flow (owned by Basket.Api)
1. Web `/checkout` form posts `{name, email, address}` (all required) to `POST /basket/checkout`.
2. Basket.Api loads the basket from Redis. If it is empty, return 400.
3. It **trusts the snapshot**: it does not re-query Catalog. (Basket.Api calls Catalog.Api only when it needs product data, which is at add-to-cart.)
4. It builds the order request: customer fields plus lines `{productId, name, unitPrice, quantity}`.
5. It calls `POST /orders` (create-order) on Ordering.Api and reads the `orderId`.
6. Only after the order is created, it deletes the basket from Redis and returns `{orderId}`.
7. Web redirects to `/orders/{orderId}`.
Failure: if Ordering fails, the error propagates (500), the basket stays, and nothing is compensated or retried beyond the Aspire default resilience handler.

## 7. Storefront (Blazor Server, Interactive Server)
Layout nav: brand, Products, Basket (with item count).
| Page | Route | Content / actions |
|---|---|---|
| Products | `/` | Grid of cards (image, name, description, price) with **Add to cart** (adds quantity 1). Updates the nav count through a scoped `BasketState` service shared by the layout and pages. |
| Basket | `/basket` | Lines with qty input (PUT), remove (DELETE), clear basket, total, **Checkout** button. Empty state links back to `/`. |
| Checkout | `/checkout` | Name, email, address; **Place order**. Shows the basket summary. Redirects on success. |
| Order | `/orders/{id}` | Order id, date, customer, lines, total, status badge, and an **Advance status** button that calls the PATCH endpoint with the next enum value (demo control; hidden once the status is Delivered). |
Journey: Products → Add (repeat) → Basket (adjust) → Checkout → Order. Typed clients: `CatalogClient`, `BasketClient`, `OrderingClient`. Delete `WeatherApiClient.cs` and the weather/counter pages if unused.

## 8. Cross-cutting rules
- Minimal APIs in `Program.cs`, records for DTOs, `AddServiceDefaults()` / `MapDefaultEndpoints()` in every service (health, telemetry, service discovery, standard resilience).
- Money is `decimal`. Currency is implicit USD, formatted `C` in the UI.
- Nothing beyond Aspire defaults for retries, fallbacks, or failure handling.

## 9. End-to-end test (`EshopClaude.Tests`)
xUnit + `Aspire.Hosting.Testing` (`DistributedApplicationTestingBuilder.CreateAsync<Projects.EshopClaude_AppHost>()`) + `Microsoft.Playwright`. It needs Docker, and `playwright install chromium` once.
Happy path through the real UI against the `webfrontend` endpoint:
1. Wait for all resources healthy.
2. Open `/`, assert the seeded products render.
3. Add product A twice and product B once → basket count shows 3.
4. Open `/basket`, assert lines (A qty 2, B qty 1) and total, set A's quantity to 3, remove B.
5. Go to `/checkout`, fill the form, **Place order**.
6. Assert the redirect to `/orders/{guid}` with only A × 3, the matching total, and status `Submitted`. Use `data-testid` attributes for selectors.
7. Click **Advance status**, assert `Processing`.
8. Open `/basket`, assert it is empty.
Because the basket is a single shared key, the test is the only user and must start from a clean Redis (a fresh container per run covers this).

## 10. Build order (agent task list)
1. Remove ApiService and weather code. Add the three API projects and Tests project to the sln.
2. AppHost wiring and packages.
3. Catalog.Api (model, seed, 2 endpoints).
4. Ordering.Api (model, 5 CRUD endpoints).
5. Basket.Api (Redis store, Catalog client, Ordering client, endpoints, checkout).
6. Web: typed clients, layout, 4 pages.
7. Playwright e2e test.
8. Manual run via `aspire run` / F5, then `dotnet test`.

## 11. Verification (definition of done)
- `dotnet build src/EshopClaude.sln` succeeds.
- AppHost starts and the Aspire dashboard shows all resources healthy (postgres, both dbs, redis, 3 APIs, web).
- The §9 e2e test passes.
- No code calls the weather sample anywhere.

