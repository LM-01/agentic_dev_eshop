# basket-api 04 — Remove item

**Status:** Done (8fddab8)

## Goal
Let a caller remove one line from the basket, so the storefront's basket page can remove items.

## Depends on
basket-api/03

## Context
- **Today:** Basket.Api maps `GET /`, `GET /basket`, `POST /basket/items` and `PUT /basket/items/{productId:int}` in `Program.cs`. `Basket(List<BasketItem> Items)` has a pure `Add(BasketItem)` and a pure `SetQuantity(int productId, int quantity)` returning `Basket?`, plus `Basket.Empty`. `BasketStore` has `LoadAsync`, `SaveAsync` and `DeleteAsync` over the key `basket:demo`, and `BasketDto.From(Basket)` computes the total. `POST /basket/items` and `PUT /basket/items/{productId}` both return `200 OK` with the `BasketDto`; `PUT` validates quantity first (400 via `Results.ValidationProblem`), then returns 404 when no line matches.
- **AppHost today:** unchanged by this spec. Remove needs no Catalog or Ordering call, so `basket-api` needs nothing new.
- **Tests today:** `tests/EshopClaude.Tests/BasketApiTests.cs` is in the `AppHost` collection and has a private `ResetBasketAsync` helper (deletes `basket:demo`, called first in every test), a private `BasketResponse` record and an `AssertBasketIsEmptyAsync` helper; it holds 11 integration tests. `BasketTests.cs` holds the plain xUnit tests for `Basket.Add` and `Basket.SetQuantity` (4 tests) and uses the `BasketModel` alias and `BasketModel.Empty`. There is no `DELETE /basket` (clear the whole basket) until basket-api/05, so lines are added through `POST /basket/items`.
- **Seed:** product 1 is "Classic Cotton T-Shirt" at 19.99 and product 3 is "Ceramic Coffee Mug" at 12.50. Product 2 ("Canvas Backpack") exists in Catalog and is used as the not-in-basket case.
- **Decisions:**
  - Success response: `200 OK` with the updated `BasketDto` (`{items, total}`), as `POST /basket/items` and `PUT /basket/items/{productId}` do.
  - Rule seam: a pure method `Basket.Remove(int productId)` returning `Basket?`. It returns a new `Basket` with the matching line removed and the other lines kept in order, or `null` when no line matches. The endpoint maps `null` to 404.
  - Missing line: `DELETE` for a product not in the basket returns `404 Not Found` (the same as `PUT`); the delete is not treated as idempotent.
  - Last line: when the removed line was the last one, the endpoint saves the now-empty basket with `SaveAsync`, so there is one code path. `DeleteAsync` stays reserved for clear-basket (basket-api/05) and checkout (basket-api/06).
  - Route: `app.MapDelete("/basket/items/{productId:int}", ...)`, the same `:int` constraint as `PUT`. A non-numeric id is a 404 from routing.
  - No request body: the product id comes from the route only.
  - No Catalog call: the snapshotted name and price of the other lines stay as they are (PROJECT.md §5.2).
  - `.http` file: add `DELETE {{Basket_HostAddress}}/basket/items/{id}` requests to the existing `EshopClaude.Basket.Api.http`.

## Scope
- [x] `DELETE /basket/items/{productId}` removes that line and returns `200 OK` with the updated basket and its total.
- [x] A pure `Basket.Remove` rule: it removes the matching line only (the other lines kept in order) and returns `null` for a missing line.
- [x] A product not in the basket returns 404; removing the last line leaves an empty basket (`total` 0).
- [x] Add the requests to `EshopClaude.Basket.Api.http`, plus integration tests and a unit test for the remove rule.

## Data model
No new stored data and no request record (`DELETE` has no body). The stored value stays `Basket { Items: [BasketItem] }` under `basket:demo` (basket-api/01). `productId` comes from the route as an `int`; a line must already exist for it, otherwise 404.

Remove rule on `Basket.Remove(int productId)`: if a line with that `ProductId` exists, a new `Basket` is returned with that line removed and every other line kept in its original order, with `Name`, `UnitPrice` and `Quantity` untouched. If no line matches it returns `null`. Removing the only line returns a `Basket` with an empty `Items` list (not `null`). Example: lines 1 × 2 and 3 × 1, `Remove(3)` gives just 1 × 2; `Remove(2)` returns `null`.

## Explicit non-goals
- No clear basket (basket-api/05) or checkout (basket-api/06).
- No `DeleteAsync` of the `basket:demo` key: an empty basket is saved, not deleted.
- No idempotent delete: a missing line is 404, not a silent success.
- No request body, and no price refresh from Catalog: the remaining lines keep their snapshot.
- No concurrency control on the load, remove, save sequence; the demo has one shared basket and one user.
- No changes to the AppHost or any other service.

## Tasks
1. **Remove rule:** add `public Basket? Remove(int productId)` to the `Basket` record in `Basket.cs`, as described in Data model. It returns a new `Basket`, never mutates `Items`, and returns `null` when no line has that `ProductId`.
2. **Endpoint:** map `DELETE /basket/items/{productId:int}` in `Program.cs`, after `PUT /basket/items/{productId}`. It takes `(int productId, BasketStore store, CancellationToken ct)`. It loads the basket, calls `Remove`, returns `Results.NotFound()` when the result is `null`, otherwise saves the updated basket with `SaveAsync` and returns `Results.Ok(BasketDto.From(updated))`.
3. **HTTP file:** add to `EshopClaude.Basket.Api.http`, after the existing requests, two `###`-separated requests: `DELETE /basket/items/3` (expect 200, with a comment to add products 1 and 3 first) and `DELETE /basket/items/2` (expect 404, product 2 is not in the basket).
4. **Integration tests:** in `BasketApiTests.cs` add (each calls `ResetBasketAsync` first and adds its lines through `POST /basket/items`):
   - `Remove_item_removes_the_line_and_recomputes_total`: add product 1 × 2 and product 3 × 1, then `DELETE /basket/items/3` gives 200, and both the response and `GET /basket` show only product 1 at quantity 2 (19.99) with `total` 39.98.
   - `Remove_item_for_product_not_in_basket_returns_404`: with only product 1 in the basket, `DELETE /basket/items/3` returns 404 and `GET /basket` still shows product 1 at its original quantity and no other line.
   - `Remove_last_item_leaves_empty_basket`: with only product 1 × 2 in the basket, `DELETE /basket/items/1` gives 200 with no items and `total` 0, and `GET /basket` is empty (use `AssertBasketIsEmptyAsync`).
5. **Unit tests:** in `BasketTests.cs` add `Remove_removes_matching_line_and_keeps_others` (lines 1 × 2 at 19.99 and 3 × 1 at 12.50, `Remove(3)`: one line left, product 1 at quantity 2 and price 19.99, order kept, and the original basket still has both lines) and `Remove_for_missing_line_returns_null` (`BasketModel.Empty.Add(...)` with product 1, then `Remove(2)` is `null`).
6. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Basket.Api/Basket.cs` | Modified: `Basket.Remove` |
| `src/EshopClaude.Basket.Api/Program.cs` | Modified: maps `DELETE /basket/items/{productId:int}` |
| `src/EshopClaude.Basket.Api/EshopClaude.Basket.Api.http` | Modified: two requests |
| `tests/EshopClaude.Tests/BasketApiTests.cs` | Modified: three new tests |
| `tests/EshopClaude.Tests/BasketTests.cs` | Modified: two new unit tests |
| `_agenticdev/microservices/basket-api/04-remove-item.md` | Status only (after this expansion) |
| `_agenticdev/microservices/README.md` | Status only |

No AppHost change and no csproj change are expected. No new `.cs` file, because `DELETE` has no request body.

## Definition of Done
- [x] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [x] Docker running, `dotnet test src/EshopClaude.sln` → all tests pass.
- [x] `dotnet test src/EshopClaude.sln --filter "FullyQualifiedName~BasketApiTests"` → 14 tests passed: the 11 from basket-api/03 plus the remove, not-in-basket and remove-last-line cases.
- [x] `dotnet test src/EshopClaude.sln --filter "FullyQualifiedName~BasketTests"` → 6 tests passed (the 4 from basket-api/03 plus `Basket.Remove` keeps-others and missing-line).
- [x] `aspire run` from `src/` → the dashboard Resources page shows `postgres`, `catalogdb`, `orderingdb`, `cache`, pgAdmin, `catalog-api`, `ordering-api`, `basket-api` and `webfrontend` all Running and Healthy.
- [x] On that fresh run, add two lines: `POST {{Basket_HostAddress}}/basket/items` with `{"productId":1,"quantity":2}` and then `{"productId":3,"quantity":1}` → `200 OK` each. CLI equivalent: `curl -s -X POST http://localhost:5202/basket/items -H "Content-Type: application/json" -d '{"productId":1,"quantity":2}'`.
- [x] `EshopClaude.Basket.Api.http` → `DELETE {{Basket_HostAddress}}/basket/items/3` → `200 OK` with only product 1 at `quantity` 2 and `unitPrice` 19.99, and `total` 39.98. CLI equivalent: `curl -s -i -X DELETE http://localhost:5202/basket/items/3`.
- [x] Same file, `DELETE .../basket/items/2` → `404 Not Found` (product 2 is not in the basket), and `GET {{Basket_HostAddress}}/basket` afterwards still shows product 1 at quantity 2 with `total` 39.98. Then `DELETE .../basket/items/1` → `200 OK` with no items and `total` 0, and `GET /basket` returns an empty basket.
- [x] Dashboard → Traces → the `DELETE /basket/items/3` trace shows a `basket-api` span and no `catalog-api` span, because the snapshot is not refreshed.
- [x] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Basket.Api/`, `tests/EshopClaude.Tests/` and `_agenticdev/`. `git diff --stat main...HEAD -- src/EshopClaude.AppHost` prints nothing.

## References
- PROJECT.md §5.2 (Basket.Api: `DELETE /basket/items/{productId}` removes the line; the snapshot stays), §8 (cross-cutting rules: records, `decimal` money, Aspire defaults only).
- PLAN.md 3.3 (Basket.Api specs), 5.2 (the basket page's remove button is the DELETE caller).
