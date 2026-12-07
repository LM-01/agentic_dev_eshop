# web 07 — Clear basket

**Status:** Done (b3911d0)

## Goal
Let a visitor empty the whole basket with one button on the basket page, and see the empty state.

## Depends on
web/06, basket-api/05

## Context
- **Today:** `BasketClient.cs` holds the request/response records (`AddItemRequest`, `UpdateQuantityRequest`, `BasketLine`, `BasketResponse`) and `AddItemAsync`, `GetBasketAsync`, `UpdateQuantityAsync` and `RemoveItemAsync`, registered against `https+http://basket-api`.
- `Basket.razor` at `/basket` loads a `BasketResponse basket` field in `OnInitializedAsync` and, in its non-empty branch, renders the table (`basket-line`, `basket-line-*`, `basket-line-remove`) and a `basket-total` paragraph; the empty branch renders `basket-empty` with a link to `/` when `basket.Items.Count == 0`. `App.razor` sets `InteractiveServer` globally.
- `DELETE /basket` on `basket-api` takes no body and no route parameter and returns `200 OK` with the empty `{items, total}` shape; it is idempotent, with no 404 (basket-api/05).
- **Decisions:**
  - `ClearAsync(CancellationToken ct = default)` in `BasketClient.cs` sends `DELETE basket`, calls `EnsureSuccessStatusCode()` (no 404 branch — clear is idempotent, unlike `RemoveItemAsync`), and returns the response body read as `BasketResponse` (`?? new([], 0m)`). The page assigns it to `basket`, so no second `GET /basket` follows.
  - The **Clear basket** button lives in the non-empty branch, after the `basket-total` paragraph (a page-level action, not a per-line column). `data-testid="basket-clear"`. Because it is only in the non-empty branch, an empty basket shows no button.
  - `OnClearClicked()` sets `basket = await Client.ClearAsync()`, so the `basket-empty` branch re-renders from Basket's answer with no extra code.
  - No automated tests: the Playwright test is Phase 6, so verification is manual.

## Scope
- [x] `BasketClient.ClearAsync`, which calls `DELETE /basket`.
- [x] `/basket` has a **Clear basket** button (`data-testid`) when the basket has lines.
- [x] After the call the page shows the empty state.

## Data model
None. `DELETE /basket` has no body and no route parameter, so no new record is added. The response is the existing `BasketResponse`, and Web stores nothing of its own.

## Explicit non-goals
- No quantity input (web/05), no per-line remove (web/06), and no Checkout link (web/10).
- No confirmation dialog and no undo.
- Every amount shown comes from Basket's response. No page asks Catalog for a price again and no price is sent to any service.
- Checkout is one call to Basket. No page calls Ordering to create anything.
- No page reads a database.
- Nothing from the PROJECT.md "Out of scope" list is added: no login or identity, no payments, no deployment.
- No change to Catalog.Api, Basket.Api, Ordering.Api or any project other than `EshopClaude.Web`.

## Tasks
1. **Client:** in `BasketClient.cs`, add `ClearAsync(CancellationToken ct = default)` returning `Task<BasketResponse>`, built from `http.DeleteAsync("basket", ct)`: `EnsureSuccessStatusCode()`, then return the body read as `BasketResponse` (`?? new([], 0m)`). No 404 branch.
2. **Button:** in `Basket.razor`, after the `basket-total` paragraph and still inside the non-empty branch, add `<button class="btn btn-outline-danger" @onclick="OnClearClicked" data-testid="basket-clear">Clear basket</button>`.
3. **Handler:** add `OnClearClicked()` in `@code`: `basket = await Client.ClearAsync()`, so the empty state re-renders from Basket's answer.
4. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` and commit them on the branch, before the merge (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Web/BasketClient.cs` | Modified: `ClearAsync` |
| `src/EshopClaude.Web/Components/Pages/Basket.razor` | Modified: clear button, click handler |
| `_agenticdev/microservices/web/07-clear-basket.md` | Status only |
| `_agenticdev/microservices/README.md` | Status only |

No AppHost change and no csproj change are expected.

## Definition of Done
- [x] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [x] Docker running, `dotnet test src/EshopClaude.sln --no-build` → all existing tests pass.
- [x] `aspire run` from `src/` → every resource Running and Healthy on the dashboard.
- [x] Setup: `DELETE http://localhost:5202/basket`, then add product 1 × 2 and product 3 × 1 with `POST http://localhost:5202/basket/items`. Browser, `/basket`: click **Clear basket** → the empty state shows with its link to `/`, with no page reload.
- [x] `GET http://localhost:5202/basket` → `{"items":[],"total":0}`. Reload `/basket` → still the empty state.
- [x] Browser: with an empty basket, `/basket` shows no **Clear basket** button.
- [x] Dashboard → Traces: the click shows `webfrontend` → `DELETE /basket` on `basket-api`, and no `catalog-api` or `ordering-api` span.
- [x] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Web/` and `_agenticdev/`. `src/EshopClaude.AppHost/` is untouched.

## References
- PROJECT.md §5.2 (`DELETE /basket` clears the basket), §7 (basket page: clear basket; empty state links back to `/`), §8 (records for DTOs, `decimal` money formatted `C`, no failure handling beyond Aspire defaults).
- PLAN.md 5.2 (Basket page: a clear-basket button that DELETEs the basket; the empty state shows the link). The Checkout link is web/10.
- web/06 (the previous web spec: `BasketClient`, `Basket.razor`, the `basket-*` testids and the "assign the returned basket" pattern this builds on). web/04 is Dropped.
- basket-api/05 (the `DELETE /basket` endpoint: idempotent `200 OK` with `{"items":[],"total":0}`, no 404).
