# web 06 — Remove line

**Status:** Done (758152a)

## Goal
Let a visitor remove one product line from the basket on the basket page, and see the total and the empty state follow.

## Depends on
web/05, basket-api/04

## Context
- **Today:** `BasketClient.cs` holds `AddItemRequest`, `UpdateQuantityRequest`, `BasketLine`, `BasketResponse`, `AddItemAsync`, `GetBasketAsync` and `UpdateQuantityAsync`, registered against `https+http://basket-api`.
- `Basket.razor` at `/basket` loads a `BasketResponse basket` field in `OnInitializedAsync` and renders a four-column table with `basket-line`, `basket-line-name`, `basket-line-unit-price`, `basket-line-quantity` (on the `<input>`), `basket-line-total` and `basket-total`, plus a `basket-empty` branch when `basket.Items.Count == 0`. `App.razor` sets `InteractiveServer` globally.
- `DELETE /basket/items/{productId}` on `basket-api` takes no body and returns `200 OK` with the same `{items, total}` shape as `GET /basket`, or `404 Not Found` when no line matches (basket-api/04).
- **Decisions:**
  - `RemoveItemAsync(int productId, CancellationToken ct = default)` in `BasketClient.cs` sends `DELETE basket/items/{productId}` with no body and returns the response body read as `BasketResponse` (`?? new([], 0m)`), as `UpdateQuantityAsync` does. The page assigns it to `basket`, so no second `GET /basket` follows.
  - **404 is handled, by my decision, as a narrow exception to PROJECT.md §8.** When the response status is `HttpStatusCode.NotFound` the client returns `await GetBasketAsync(ct)` instead, treating the line as already gone. That check comes before `EnsureSuccessStatusCode()`, so every other status still throws. It applies to this method only. `System.Net` is not in the Web SDK's implicit usings, so the file needs `using System.Net;`.
  - The button gets its own fifth column with an empty `<th>`, after the line total, so `basket-line-total` keeps holding only the total text the Phase 6 e2e test reads.
  - `data-testid="basket-line-remove"`, matching the existing `basket-line-*` family; one per row, scoped by the `basket-line` row.
  - Removing the last line leaves `basket.Items` empty, so the existing `basket-empty` branch renders the empty state with no extra code.
  - No automated tests: the Playwright test is Phase 6, so verification is manual.

## Scope
- [x] `BasketClient.RemoveItemAsync(productId)`, which calls `DELETE /basket/items/{productId}`.
- [x] Each line on `/basket` has a **Remove** button (`data-testid`).
- [x] After the call the page shows the basket Basket returns (the line gone, a new total, or the empty state).

## Data model
None. `DELETE` has no body and the product id goes in the route, so no new record is added. The response is the existing `BasketResponse`, and Web stores nothing of its own.

## Explicit non-goals
- No clear-all (web/07) and no Checkout link (web/10). The quantity input is web/05 and already exists; this spec does not change it.
- No confirmation dialog and no undo.
- No handling of any status other than 404, and none in `AddItemAsync`, `GetBasketAsync` or `UpdateQuantityAsync`. The 404 decision above is for `RemoveItemAsync` only and is not a pattern for later specs.
- Every amount shown comes from Basket's response. No page asks Catalog for a price again and no price is sent to any service.
- Checkout is one call to Basket. No page calls Ordering to create anything.
- No page reads a database.
- Nothing from the PROJECT.md "Out of scope" list is added: no login or identity, no payments, no deployment.
- No change to Catalog.Api, Basket.Api, Ordering.Api or any project other than `EshopClaude.Web`.

## Tasks
1. **Client:** in `BasketClient.cs`, add `using System.Net;` and `RemoveItemAsync(int productId, CancellationToken ct = default)` returning `Task<BasketResponse>`, built from `http.DeleteAsync` as the Decisions describe.
2. **Column:** in `Basket.razor`, add an empty `<th></th>` after the Total header and a `<td>` after the line-total cell holding `<button class="btn btn-sm btn-outline-danger" @onclick="() => OnRemoveClicked(line)" data-testid="basket-line-remove">Remove</button>`.
3. **Handler:** add `OnRemoveClicked(BasketLine line)` in `@code`: `basket = await Client.RemoveItemAsync(line.ProductId)`, so the table, the total and the empty state re-render from Basket's answer.
4. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` and commit them on the branch, before the merge (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Web/BasketClient.cs` | Modified: `RemoveItemAsync`, `using System.Net` |
| `src/EshopClaude.Web/Components/Pages/Basket.razor` | Modified: remove column, button, click handler |
| `_agenticdev/microservices/web/06-remove-line.md` | Status only |
| `_agenticdev/microservices/README.md` | Status only |

No AppHost change and no csproj change are expected.

## Definition of Done
- [x] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [x] Docker running, `dotnet test src/EshopClaude.sln --no-build` → all existing tests pass.
- [x] `aspire run` from `src/` → every resource Running and Healthy on the dashboard.
- [x] Setup: `DELETE http://localhost:5202/basket`, then add product 1 × 2 and product 3 × 1 with `POST http://localhost:5202/basket/items`. Browser, `/basket`: click **Remove** on product 3 → the line disappears, the basket total drops to 2 × the price of product 1, with no page reload.
- [x] `GET http://localhost:5202/basket` → only product 1 remains and `total` matches the screen.
- [x] Browser: click **Remove** on product 1 → the empty state shows with its link to `/`. `GET http://localhost:5202/basket` → `{"items":[],"total":0}`.
- [x] 404 path. Setup: `DELETE http://localhost:5202/basket`, then add product 1 × 1 and product 3 × 1, and open `/basket`. Outside the browser send `DELETE http://localhost:5202/basket/items/3` → 200. Back in the browser click **Remove** on product 3 → the line disappears, the basket total equals the `total` from `GET http://localhost:5202/basket`, and the Blazor error bar (`#blazor-error-ui`) does not appear.
- [x] Dashboard → Traces: the happy-path click shows `webfrontend` → `DELETE /basket/items/3` on `basket-api`, and no `catalog-api` span. The 404-path click shows `DELETE /basket/items/3` → 404 followed by `GET /basket` on `basket-api`.
- [x] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Web/` and `_agenticdev/`. `src/EshopClaude.AppHost/` is untouched.

## References
- PROJECT.md §5.2 (`DELETE /basket/items/{productId}` removes the line), §7 (basket page: remove per line; empty state links back to `/`), §8 (records for DTOs, `decimal` money formatted `C`; the 404 decision above is a named exception to its failure-handling rule), §9 (step 4 of the e2e test removes product B through a `data-testid`), §12.1 J7 and N3.
- PLAN.md 5.2 (Basket page: a remove button that DELETEs the line; traces show the DELETE to basket-api). Clear and the Checkout link are web/07 and web/10.
- web/05 (the previous web spec: `BasketClient`, `Basket.razor` and the `basket-line-*` testids this builds on; web/04 is Dropped).
- basket-api/04 (the `DELETE /basket/items/{productId}` endpoint: 200 with the updated basket, 404 for a line that is not there).
