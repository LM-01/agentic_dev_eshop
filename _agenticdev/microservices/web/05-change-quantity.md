# web 05 — Change quantity

**Status:** Done (9e5aac5)

## Goal
Let a visitor change a line's quantity on the basket page and see the line total and the basket total update.

## Depends on
web/03, basket-api/01, basket-api/03

## Context
- **Today:** `BasketClient.cs` holds `AddItemRequest`, `BasketLine`, `BasketResponse`, `AddItemAsync` and `GetBasketAsync`, registered against `https+http://basket-api`. `Basket.razor` at `/basket` loads into a `BasketResponse basket` field in `OnInitializedAsync` and renders a table with `basket-line`, `basket-line-name`, `basket-line-unit-price`, `basket-line-quantity` (on the `<td>`), `basket-line-total` and `basket-total`. `App.razor` sets `InteractiveServer` globally. `PUT /basket/items/{productId}` on `basket-api` takes `{quantity}` and returns `200 OK` with the same `{items, total}` shape as `GET /basket` (basket-api/03).
- **Decisions:**
  - Web's own `UpdateQuantityRequest(int Quantity)` record in `BasketClient.cs` (no shared contracts). `UpdateQuantityAsync(int productId, int quantity, CancellationToken)` PUTs it to `basket/items/{productId}`, calls `EnsureSuccessStatusCode()` like `AddItemAsync`, and returns the response body read as `BasketResponse` (`?? new([], 0m)`, as `GetBasketAsync` does). The page assigns that to `basket`, so no second `GET /basket` follows the change.
  - `@bind` cannot target `line.Quantity`: positional record properties are init-only. The input uses `@onchange` with a handler `OnQuantityChanged(BasketLine line, ChangeEventArgs e)`.
  - Guard in the handler: when `int.TryParse` fails or the value is `< 1`, it returns without calling Basket. Sending it would be a 400 and `EnsureSuccessStatusCode` would throw, which PROJECT.md §8 leaves unhandled. Nothing on the page changes, so the box keeps showing what was typed until the next load; the line total, the basket total and Redis all keep the previous quantity.
  - `data-testid="basket-line-quantity"` moves onto the `<input>` and leaves the `<td>`: with an input inside it the cell's text is empty, and the Phase 6 e2e test needs one selector it can both fill and read (`toHaveValue`).
  - No automated tests: the Playwright test is Phase 6, so verification is manual.

## Scope
- [x] `BasketClient.UpdateQuantityAsync(productId, quantity)`, which calls `PUT /basket/items/{productId}` with `{quantity}` only.
- [x] Each line on `/basket` has a quantity input (minimum 1) that sends the PUT on change. `data-testid` on the input.
- [x] After the call, the line total and basket total shown are the ones Basket returns.

## Data model
Nothing is stored in Web. One new request record, Web's own copy of the `PUT /basket/items/{productId}` body:

`UpdateQuantityRequest`

| Field | Type | Notes |
|---|---|---|
| `Quantity` | `int` | ≥ 1; the page never sends less |

The product id goes in the route, not the body, and no price is sent. The response is the existing `BasketResponse`.

## Explicit non-goals
- No remove or clear (web/06, 07), and no Checkout link (web/10).
- No plus and minus buttons, and no quantity of 0 meaning remove. Removing a line is web/06.
- No price in the request. The new line total and basket total come from what Basket returns, and no page asks Catalog for a price again.
- Checkout is one call to Basket. No page calls Ordering to create anything.
- No page reads a database.
- Nothing from the PROJECT.md "Out of scope" list is added: no login or identity, no payments, no deployment.
- No change to Catalog.Api, Basket.Api, Ordering.Api or any project other than `EshopClaude.Web`.

## Tasks
1. **Client:** in `BasketClient.cs`, add `UpdateQuantityRequest(int Quantity)` and `UpdateQuantityAsync(int productId, int quantity, CancellationToken ct = default)` returning `Task<BasketResponse>`, as described in Context.
2. **Input:** in `Basket.razor`, replace the quantity cell's text with `<input type="number" min="1" value="@line.Quantity" @onchange="e => OnQuantityChanged(line, e)" data-testid="basket-line-quantity" />`, and take `data-testid` off the `<td>`.
3. **Handler:** add `OnQuantityChanged(BasketLine line, ChangeEventArgs e)` in `@code`: parse `e.Value?.ToString()`, return on a failed parse or a value `< 1`, otherwise `basket = await Client.UpdateQuantityAsync(line.ProductId, quantity)` so the line totals and basket total re-render from Basket's response.
4. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` and commit them on the branch, before the merge (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Web/BasketClient.cs` | Modified: `UpdateQuantityRequest` and `UpdateQuantityAsync` |
| `src/EshopClaude.Web/Components/Pages/Basket.razor` | Modified: quantity input, change handler, testid moved |
| `_agenticdev/microservices/web/05-change-quantity.md` | Status only |
| `_agenticdev/microservices/README.md` | Status only |

No AppHost change and no csproj change are expected.

## Definition of Done
- [x] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [x] Docker running, `dotnet test src/EshopClaude.sln --no-build` → all existing tests pass.
- [x] `aspire run` from `src/` → every resource Running and Healthy on the dashboard.
- [x] Setup: `DELETE http://localhost:5202/basket`, then add product 1 × 2 and product 3 × 1 with `POST http://localhost:5202/basket/items`. Browser, `/basket`: set product 1's quantity to 3 → its line total and the basket total update with no page reload.
- [x] `GET http://localhost:5202/basket` → product 1 has quantity 3 and `total` equals the basket total on screen. Reload `/basket` → same values.
- [x] Browser: enter 0 in product 1's quantity input and leave the box → the box still shows 0, its line total and the basket total are unchanged, and `GET http://localhost:5202/basket` still shows quantity 3. Reload `/basket` → the box shows 3 again. Same with the box cleared.
- [x] Dashboard → Traces: the change shows `webfrontend` → `PUT /basket/items/1` on `basket-api`, and no `catalog-api` span.
- [x] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Web/` and `_agenticdev/`. `src/EshopClaude.AppHost/` is untouched.

## References
- PROJECT.md §5.2 (`PUT /basket/items/{productId}` sets quantity, ≥ 1; the snapshot stays), §7 (basket page: lines with a qty input that PUTs), §8 (records for DTOs, `decimal` money formatted `C`, no failure handling beyond Aspire defaults), §9 (the e2e test sets A's quantity to 3 through a `data-testid`).
- PLAN.md 5.2 (Basket page: quantity input, PUT on change; traces show the PUT to basket-api). Remove, clear and the Checkout link are web/06, 07 and 10.
- web/03 (the `/basket` page, `BasketClient`, `BasketResponse` and the `data-testid` values this spec builds on). web/04 is Dropped, so web/03 is the previous web spec.
- basket-api/03 (the `PUT /basket/items/{productId}` endpoint: 200 with the updated basket, 400 below 1, 404 for a missing line).
