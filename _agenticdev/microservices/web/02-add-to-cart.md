# web 02 — Add to cart

**Status:** Done (036c682)

## Goal
Let a visitor add a product to the shared basket from the Products page, without a page reload. This is the first web spec with a button, so it turns on interactive server rendering for the whole app so that later specs share one circuit. It is the first page to call Basket, so it adds that reference.

## Depends on
web/01, basket-api/02

## Context
- **Today:** `Home.razor` renders the product cards statically from `CatalogClient`. `Program.cs` already calls `AddInteractiveServerComponents()` and `AddInteractiveServerRenderMode()`, and `_Imports.razor` has `@using static ...RenderMode`. `App.razor` sets no render mode. `POST /basket/items` on `basket-api` takes `{productId, quantity}`, returns `200` with the basket or `404` for an unknown product. `webfrontend` references only `catalog` in the AppHost.
- **Decisions:**
  - Render mode: `@rendermode="InteractiveServer"` on both `<Routes />` and `<HeadOutlet />`, prerender left on. `Home.razor` has no `@rendermode` of its own. Prerender runs `OnInitializedAsync` twice on first load, so the trace shows two `GET /products` calls.
  - Client: `src/EshopClaude.Web/BasketClient.cs`, registered in `Program.cs` with `AddHttpClient<BasketClient>(c => c.BaseAddress = new Uri("https+http://basket-api"))`. Web's only new record is `AddItemRequest(int ProductId, int Quantity)`. `AddItemAsync` returns `Task`, ignores the response body and calls `EnsureSuccessStatusCode()`; web/03 adds the basket response records.
  - Failure: no handling. A non-success response throws and Blazor's error UI shows, as in web/01 (PROJECT.md §8).
  - Button: inside each card, `data-testid="add-to-cart"`, `@onclick` calls `AddItemAsync(product.Id, 1)`.
  - No automated tests: the Playwright test is Phase 6, so verification is manual.

## Scope
- [x] Interactive server render mode set globally (`Routes` and `HeadOutlet` in `App.razor`).
- [x] Typed `BasketClient` (`https+http://basket-api`) with Web's own `AddItemRequest` record and `AddItemAsync(productId, quantity)`, which calls `POST /basket/items` with `{productId, quantity}` only.
- [x] Each product card has an **Add to cart** button (`data-testid`) that adds quantity 1 without a page reload.
- [x] AppHost: `webfrontend` adds `WithReference(basket).WaitFor(basket)`.

## Data model
`AddItemRequest` is Web's own request record for `POST /basket/items`; nothing is stored.

| Field | Type | Notes |
|---|---|---|
| `ProductId` | `int` | The card's `CatalogProduct.Id` |
| `Quantity` | `int` | Always 1 from this page |

There is no price or name field: Basket snapshots both from Catalog.

## Explicit non-goals
- No basket count, toast or other feedback after the click.
- No basket page, quantity picker or other basket controls.
- No price taken from Catalog by this page for the request; no page asks Catalog for a price again.
- Checkout is one call to Basket. No page calls Ordering to create anything.
- No page reads a database.
- Nothing from the PROJECT.md "Out of scope" list is added: no login or identity, no payments, no deployment.
- No change to Catalog.Api, Basket.Api, Ordering.Api or any project other than `EshopClaude.Web`, apart from the `webfrontend` registration in the AppHost.

## Tasks
1. **Interactivity:** in `App.razor`, add `@rendermode="InteractiveServer"` to `<HeadOutlet />` and `<Routes />`.
2. **Client:** add `AddItemRequest` and `BasketClient` (`AddItemAsync(int productId, int quantity)` posts to `basket/items` as JSON and calls `EnsureSuccessStatusCode()`) in `BasketClient.cs`, and register it in `Program.cs`.
3. **Button:** in `Home.razor`, inject `BasketClient` and add an **Add to cart** button to each card with `data-testid="add-to-cart"`, whose `@onclick` adds quantity 1.
4. **AppHost:** `webfrontend` gets `.WithReference(basket).WaitFor(basket)` after the catalog reference; leave every other registration unchanged.
5. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` and commit them on the branch, before the merge (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Web/BasketClient.cs` | New: `AddItemRequest` record and typed client |
| `src/EshopClaude.Web/Program.cs` | Modified: registers `BasketClient` |
| `src/EshopClaude.Web/Components/App.razor` | Modified: render mode on `Routes` and `HeadOutlet` |
| `src/EshopClaude.Web/Components/Pages/Home.razor` | Modified: Add to cart button |
| `src/EshopClaude.AppHost/AppHost.cs` | Modified: `webfrontend` registration only |
| `_agenticdev/microservices/web/02-add-to-cart.md` | Status only |
| `_agenticdev/microservices/README.md` | Status only |

## Definition of Done
- [x] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [x] Docker running, `dotnet test src/EshopClaude.sln --no-build` → all existing tests pass.
- [x] `aspire run` from `src/` → every resource Running and Healthy on the dashboard.
- [x] Dashboard → `webfrontend` → Environment variables: `services__catalog-api__…` and `services__basket-api__…` are present, and there is no `services__ordering-api__…`.
- [x] Setup: `DELETE http://localhost:5202/basket`. Browser, `/`: click **Add to cart** on product 1. DevTools → Network shows no new document request after the click, and a WebSocket connection to `/_blazor` is open.
- [x] `GET http://localhost:5202/basket` → one line for product 1, quantity 1, with the name and price Catalog returns for product 1. Click it again → quantity 2. Click **Add to cart** on product 3 → two lines, and `total` equals the sum of unit price × quantity.
- [x] Dashboard → Traces: the click shows `webfrontend` → `POST /basket/items` on `basket-api` → `GET /products/{id}` on `catalog-api`.
- [x] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Web/`, `src/EshopClaude.AppHost/` and `_agenticdev/`. `git diff main...HEAD -- src/EshopClaude.AppHost` changes only the `webfrontend` registration.

## References
- PROJECT.md §5.2 (`POST /basket/items`, caller never supplies a price), §7 (Storefront: Products page), §8 (cross-cutting rules), §9 (`data-testid` for the e2e test).
- PLAN.md 5.1 (global interactivity, `BasketClient`, Add to cart) and the Phase 5 `data-testid` note. The nav and basket count in 5.1 are dropped (web/04).
- basket-api/02 (the endpoint this page calls).
