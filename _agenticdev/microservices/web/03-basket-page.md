# web 03 — Basket page

**Status:** Done (9252ce6)

## Goal
Let a visitor review what is in the shared basket at `/basket`. It is read-only, so the controls that change the basket can each be built and verified on their own afterwards.

## Depends on
web/02, basket-api/01

## Context
- **Today:** `BasketClient.cs` holds `AddItemRequest` and `AddItemAsync` only, registered in `Program.cs` against `https+http://basket-api`. `App.razor` sets `InteractiveServer` globally. `NavMenu.razor` has brand plus one Products `NavLink`. `GET /basket` on `basket-api` returns `{items: [{productId, name, unitPrice, quantity}], total}`.
- **Decisions:**
  - Records: `BasketLine(int ProductId, string Name, decimal UnitPrice, int Quantity)` and `BasketResponse(List<BasketLine> Items, decimal Total)` in `BasketClient.cs`, Web's own copies. Not named `Basket`, which the page's own class already takes.
  - The page file is `Basket.razor`, so its class is `Basket`; it injects as `@inject BasketClient Client`. Injecting it as `Basket` would be CS0542, a member named like its enclosing type.
  - `GetBasketAsync` returns `BasketResponse`, `?? new([], 0m)` on a null body (as `CatalogClient` returns `?? []`), and throws on failure like `AddItemAsync` (PROJECT.md §8, no handling beyond Aspire defaults).
  - Line total is computed in the page as `UnitPrice * Quantity`; the basket total is `Total` from the response, never re-summed. Lines render as a table.
  - Amounts format `C` (PROJECT.md §8), as on the Products page.
  - `data-testid`: `basket-line` per row, with `basket-line-name`, `basket-line-unit-price`, `basket-line-quantity`, `basket-line-total` inside it; `basket-total` on the total; `basket-empty` on the empty state.
  - Nav: a second `NavLink` to `basket` under Products, `data-testid="nav-basket"`, default prefix match.
  - The page loads in `OnInitializedAsync`. Prerender runs it twice on first load, so the trace shows two `GET /basket` calls (as web/02).
  - No automated tests: the Playwright test is Phase 6, so verification is manual.

## Scope
- [x] `BasketClient.GetBasketAsync`, which calls `GET /basket` and reads it into Web's own records.
- [x] `/basket` lists each line: name, unit price, quantity and line total (unit price × quantity from Basket's response), plus the basket total from Basket's response. `data-testid` on the lines, their quantity and the total.
- [x] Empty state with a link back to `/`.
- [x] A Basket link in the nav.

## Data model
Web's own read records for the `GET /basket` response. Nothing is stored in Web.

`BasketLine`

| Field | Type | Notes |
|---|---|---|
| `ProductId` | `int` | From Basket's snapshot |
| `Name` | `string` | Snapshotted by Basket at add time |
| `UnitPrice` | `decimal` | Snapshotted by Basket at add time |
| `Quantity` | `int` | ≥ 1 |

`BasketResponse`

| Field | Type | Notes |
|---|---|---|
| `Items` | `List<BasketLine>` | Empty list when the basket is empty |
| `Total` | `decimal` | Computed by Basket; displayed as-is |

## Explicit non-goals
- No quantity input, remove button or clear button (web/05, 06, 07).
- No Checkout link (web/10 adds it with the checkout page).
- No nav count.
- Every amount shown comes from Basket's response. No page asks Catalog for a price again and no price is sent to any service.
- Checkout is one call to Basket. No page calls Ordering to create anything.
- No page reads a database.
- Nothing from the PROJECT.md "Out of scope" list is added: no login or identity, no payments, no deployment.
- No change to Catalog.Api, Basket.Api, Ordering.Api or any project other than `EshopClaude.Web`.

## Tasks
1. **Records and client:** in `BasketClient.cs`, add `BasketLine` and `BasketResponse`, and `GetBasketAsync(CancellationToken)` that calls `GetFromJsonAsync<BasketResponse>("basket")`.
2. **Page:** add `Components/Pages/Basket.razor` at `/basket`, `@inject BasketClient Client`, loading in `OnInitializedAsync`. With lines: a table of name, unit price, quantity and line total, plus the basket total, with the `data-testid` values from Context. Empty: the `basket-empty` message with a link to `/`.
3. **Nav:** add the Basket `NavLink` to `NavMenu.razor` under Products.
4. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` and commit them on the branch, before the merge (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Web/BasketClient.cs` | Modified: response records and `GetBasketAsync` |
| `src/EshopClaude.Web/Components/Pages/Basket.razor` | New: the `/basket` page |
| `src/EshopClaude.Web/Components/Layout/NavMenu.razor` | Modified: Basket link |
| `_agenticdev/microservices/web/03-basket-page.md` | Status only |
| `_agenticdev/microservices/README.md` | Status only |

## Definition of Done
- [x] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [x] Docker running, `dotnet test src/EshopClaude.sln --no-build` → all existing tests pass.
- [x] `aspire run` from `src/` → every resource Running and Healthy on the dashboard.
- [x] Dashboard → `webfrontend` → Environment variables: unchanged from web/02 (catalog-api and basket-api, no ordering-api).
- [x] Setup: `DELETE http://localhost:5202/basket`. Browser, `/basket`: the empty state shows with a link that goes to `/`.
- [x] Browser: on `/`, click **Add to cart** on product 1 twice and product 3 once. Click the Basket link in the nav → `/basket` shows two lines (quantities 2 and 1) with unit prices, line totals and a basket total equal to `total` from `GET http://localhost:5202/basket`.
- [x] Browser: the page has no quantity input, remove button, clear button or Checkout link.
- [x] Dashboard → Traces: the `GET /basket` page load shows `webfrontend` → `basket-api`, and no `catalog-api` span.
- [x] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Web/` and `_agenticdev/`. `src/EshopClaude.AppHost/` is untouched.

## References
- PROJECT.md §5.2 (`GET /basket` shape, snapshotted name and price), §7 (nav: brand, Products, Basket; Basket page and its empty state), §8 (money as `decimal`, formatted `C`; no failure handling beyond Aspire defaults), §9 (`data-testid` for the e2e test, which asserts lines, quantity and total).
- PLAN.md 5.2 (Basket page). Its quantity input, remove, clear and Checkout link are split out to web/05, 06, 07 and 10; this spec is the read-only list.
- web/02 (`BasketClient`, global render mode, the `webfrontend` → `basket` reference this page reuses).
- basket-api/01 (the `GET /basket` endpoint this page calls).
