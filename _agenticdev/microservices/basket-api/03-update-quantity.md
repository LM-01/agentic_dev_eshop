# basket-api 03 — Update quantity

**Status:** Done (10fdb2d)

## Goal
Let a caller set a line's quantity, so the storefront's basket page can change quantities.

## Depends on
basket-api/02

## Context
- **Today:** Basket.Api maps `GET /`, `GET /basket` and `POST /basket/items` in `Program.cs`. `Basket(List<BasketItem> Items)` has a pure `Add(BasketItem)` that returns a new `Basket`. `BasketStore` has `LoadAsync`, `SaveAsync` and `DeleteAsync` over the key `basket:demo`, and `BasketDto.From(Basket)` computes the total. `POST /basket/items` returns `200 OK` with the `BasketDto`, validates quantity before anything else, and returns a 400 through `Results.ValidationProblem`.
- **AppHost today:** unchanged by this spec. Update quantity needs no Catalog call, so `basket-api` needs nothing new.
- **Tests today:** `tests/EshopClaude.Tests/BasketApiTests.cs` is in the `AppHost` collection and has a private `ResetBasketAsync` helper that deletes `basket:demo` (called first in every test), a private `BasketResponse` record and the `AssertBasketIsEmptyAsync` helper. `BasketTests.cs` holds the plain xUnit tests for `Basket.Add` and uses the `BasketModel` alias. There is no `DELETE /basket` until basket-api/05, so lines are added through `POST /basket/items`.
- **Seed:** product 1 is "Classic Cotton T-Shirt" at 19.99 and product 3 is "Ceramic Coffee Mug" at 12.50. Product 2 ("Canvas Backpack") exists in Catalog and is used as the not-in-basket case.
- **Decisions:**
  - Success response: `200 OK` with the updated `BasketDto` (`{items, total}`), as `POST /basket/items` does.
  - Check order: quantity is validated first (`Quantity < 1` returns 400 through `Results.ValidationProblem`, with no Redis call), then the line is looked up (404 when absent). Quantity 0 on a product that is not in the basket therefore returns 400.
  - Rule seam: a pure method `Basket.SetQuantity(int productId, int quantity)` returning `Basket?`. It returns a new `Basket` with only the matching line's `Quantity` replaced (name, price and position kept), or `null` when no line matches. It does not validate the quantity; the endpoint does. The endpoint maps `null` to 404.
  - Route: `app.MapPut("/basket/items/{productId:int}", ...)`, the same `:int` constraint as `catalog-api/04`. A non-numeric id is a 404 from routing, with no 400 path.
  - Request body: a new `UpdateQuantityRequest(int Quantity)`. The product id comes from the route and the body has no price field.
  - No Catalog call: the snapshotted name and price stay as they are (PROJECT.md §5.2).
  - `.http` file: add `PUT {{Basket_HostAddress}}/basket/items/1` requests to the existing `EshopClaude.Basket.Api.http`.

## Scope
- [x] `PUT /basket/items/{productId}` with `{quantity}` sets that line's quantity and returns `200 OK` with the updated basket and its total.
- [x] A pure `Basket.SetQuantity` rule: it replaces the quantity on the matching line only and returns `null` for a missing line.
- [x] Quantity < 1 returns 400, and a missing line returns 404.
- [x] Add the requests to `EshopClaude.Basket.Api.http`, plus integration tests and a unit test for the set-quantity rule.

## Data model
No new stored data. The stored value stays `Basket { Items: [BasketItem] }` under `basket:demo` (basket-api/01). One new request record, not stored:

`UpdateQuantityRequest` (the `PUT /basket/items/{productId}` body):

| Field | Type | Rules |
|---|---|---|
| `Quantity` | `int` | Must be ≥ 1, otherwise 400 |

`productId` comes from the route as an `int`. A line must already exist for it, otherwise 404.

Set-quantity rule on `Basket.SetQuantity(int productId, int quantity)`: if a line with that `ProductId` exists, a new `Basket` is returned in which only that line's `Quantity` is replaced (not added to); `Name`, `UnitPrice` and the line order are kept. If no line matches it returns `null`. Example: lines 1 × 2 and 3 × 1, `SetQuantity(1, 5)` gives 1 × 5 and 3 × 1.

## Explicit non-goals
- No remove line (basket-api/04), clear (basket-api/05) or checkout (basket-api/06).
- No price refresh from Catalog: the snapshot stays.
- No changes to the AppHost or any other service.
- No upsert: a PUT never creates a line. Adding is `POST /basket/items` only.
- No concurrency control on the load, set, save sequence; the demo has one shared basket and one user.

## Tasks
1. **Set rule:** add `public Basket? SetQuantity(int productId, int quantity)` to the `Basket` record in `Basket.cs`, as described in Data model. It returns a new `Basket`, never mutates `Items`, and returns `null` when no line has that `ProductId`.
2. **Request record:** add `UpdateQuantityRequest(int Quantity)` in `UpdateQuantityRequest.cs`.
3. **Endpoint:** map `PUT /basket/items/{productId:int}` in `Program.cs`, after `POST /basket/items`. It takes `(int productId, UpdateQuantityRequest request, BasketStore store, CancellationToken ct)`. It returns `Results.ValidationProblem` (400, key `quantity`) when `Quantity < 1`; otherwise it loads the basket, calls `SetQuantity`, returns `Results.NotFound()` when the result is `null`, saves the updated basket, and returns `Results.Ok(BasketDto.From(updated))`.
4. **HTTP file:** add to `EshopClaude.Basket.Api.http`, after the existing requests, three `###`-separated requests: `PUT /basket/items/1` with `{ "quantity": 5 }` (expect 200), `PUT /basket/items/2` with `{ "quantity": 2 }` (expect 404, product 2 is not in the basket) and `PUT /basket/items/1` with `{ "quantity": 0 }` (expect 400). The comment for the first request says to add products 1 and 3 first.
5. **Integration tests:** in `BasketApiTests.cs` add (each calls `ResetBasketAsync` first, and adds its lines through `POST /basket/items`):
   - `Update_quantity_replaces_quantity_and_updates_total`: add product 1 × 2 and product 3 × 1, then `PUT /basket/items/1` with quantity 5 gives 200, and both the response and `GET /basket` show product 1 at quantity 5 (19.99), product 3 at quantity 1 (12.50) and `total` 112.45.
   - `Update_quantity_for_product_not_in_basket_returns_404`: with only product 1 in the basket, `PUT /basket/items/3` with quantity 2 returns 404 and `GET /basket` still shows product 1 at its original quantity and no other line.
   - `Update_quantity_below_one_returns_400` (`[Theory]`, quantities 0 and -1): with product 1 × 2 in the basket, the PUT returns 400 and `GET /basket` still shows quantity 2.
   - `Update_quantity_below_one_for_missing_line_returns_400`: with an empty basket, `PUT /basket/items/1` with quantity 0 returns 400 (not 404), because quantity is validated first.
6. **Unit tests:** in `BasketTests.cs` add `SetQuantity_replaces_quantity_on_matching_line_only` (lines 1 × 2 at 19.99 and 3 × 1 at 12.50, `SetQuantity(1, 5)`: line 1 has quantity 5 and price 19.99, line 3 is unchanged, order is kept, and the original basket still has quantity 2) and `SetQuantity_for_missing_line_returns_null`.
7. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Basket.Api/Basket.cs` | Modified: `Basket.SetQuantity` |
| `src/EshopClaude.Basket.Api/UpdateQuantityRequest.cs` | New |
| `src/EshopClaude.Basket.Api/Program.cs` | Modified: maps `PUT /basket/items/{productId:int}` |
| `src/EshopClaude.Basket.Api/EshopClaude.Basket.Api.http` | Modified: three requests |
| `tests/EshopClaude.Tests/BasketApiTests.cs` | Modified: four new tests (five cases) |
| `tests/EshopClaude.Tests/BasketTests.cs` | Modified: two new unit tests |
| `_agenticdev/microservices/basket-api/03-update-quantity.md` | Status only (after this expansion) |
| `_agenticdev/microservices/README.md` | Status only |

No AppHost change and no csproj change are expected.

## Definition of Done
- [x] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [x] Docker running, `dotnet test src/EshopClaude.sln` → all tests pass.
- [x] `dotnet test src/EshopClaude.sln --filter "FullyQualifiedName~BasketApiTests"` → 11 tests passed: the 6 from basket-api/02 plus the update, not-in-basket, quantity 0 and -1, and invalid-quantity-on-missing-line cases.
- [x] `dotnet test src/EshopClaude.sln --filter "FullyQualifiedName~BasketTests"` → 4 tests passed (`Basket.Add` merge and append, `Basket.SetQuantity` replace and missing line).
- [x] `aspire run` from `src/` → the dashboard Resources page shows `postgres`, `catalogdb`, `orderingdb`, `cache`, pgAdmin, `catalog-api`, `ordering-api`, `basket-api` and `webfrontend` all Running and Healthy.
- [x] On that fresh run, add two lines: `POST {{Basket_HostAddress}}/basket/items` with `{"productId":1,"quantity":2}` and then `{"productId":3,"quantity":1}` → `200 OK` each. CLI equivalent: `curl -s -X POST http://localhost:5202/basket/items -H "Content-Type: application/json" -d '{"productId":1,"quantity":2}'`.
- [x] `EshopClaude.Basket.Api.http` → `PUT {{Basket_HostAddress}}/basket/items/1` with `{"quantity":5}` → `200 OK` with product 1 at `quantity` 5 and `unitPrice` 19.99, product 3 unchanged at `quantity` 1 and `unitPrice` 12.50, and `total` 112.45. CLI equivalent: `curl -s -i -X PUT http://localhost:5202/basket/items/1 -H "Content-Type: application/json" -d '{"quantity":5}'`.
- [x] Same file, `PUT .../basket/items/2` with `{"quantity":2}` → `404 Not Found` (product 2 is not in the basket). `PUT .../basket/items/1` with `{"quantity":0}` → `400 Bad Request`. `GET {{Basket_HostAddress}}/basket` afterwards still shows product 1 at quantity 5 and product 3 at quantity 1, with `total` 112.45.
- [x] Dashboard → Traces → the `PUT /basket/items/1` trace for the successful update shows a `basket-api` span and no `catalog-api` span, because the snapshot is not refreshed.
- [x] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Basket.Api/`, `tests/EshopClaude.Tests/` and `_agenticdev/`. `git diff --stat main...HEAD -- src/EshopClaude.AppHost` prints nothing.

## References
- PROJECT.md §5.2 (Basket.Api: `PUT /basket/items/{productId}` sets quantity, ≥ 1; the snapshot stays), §8 (cross-cutting rules: records, `decimal` money, Aspire defaults only).
- PLAN.md 3.3 (Basket.Api specs), 5.2 (the basket page's quantity input is the PUT caller).
