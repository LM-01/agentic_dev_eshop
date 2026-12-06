# basket-api 02 — Add to cart

**Status:** Done (7c928c9)

## Goal
Let a caller add a product to the basket, with the name and price taken from Catalog, so the storefront's **Add to cart** button works. The Catalog client and the endpoint are in one spec because the client cannot be exercised without the endpoint.

## Depends on
basket-api/01, catalog-api/04

## Context
- **Today:** Basket.Api maps `GET /` and `GET /basket` in `Program.cs`. `BasketStore` (singleton, key `basket:demo`) has `LoadAsync`, `SaveAsync` and `DeleteAsync`; `SaveAsync` and `DeleteAsync` have no caller yet. `Basket(List<BasketItem> Items)` and `BasketItem(ProductId, Name, UnitPrice, Quantity)` are public records, and `BasketDto.From(Basket)` computes the total.
- **AppHost today:** `basket-api` already has `.WithReference(catalog).WaitFor(catalog)`, so it receives `services__catalog-api__http__0` and `https+http://catalog-api` resolves. This spec does not touch the AppHost.
- **Catalog today:** `GET /products/{id}` returns `ProductDto(Id, Name, Description, Price, ImageUrl)` as camelCase JSON, or 404. The seed gives products 1–8 on every clean run; product 1 is "Classic Cotton T-Shirt" at 19.99.
- **Tests today:** `tests/EshopClaude.Tests` has `BasketApiTests` (collection `AppHost`, one test that asserts an empty basket) and `BasketDtoTests`. The Tests project already references `EshopClaude.Basket.Api`. All tests in the collection share one Redis and its single key `basket:demo`, and there is no `DELETE /basket` until basket-api/05.
- **Decisions:**
  - Success response: `200 OK` with the updated `BasketDto` (`{items, total}`).
  - Merge: adding a product already in the basket adds to its quantity only. The line keeps the name and price snapshotted at its first add (PROJECT.md §5.2); they are not refreshed from Catalog.
  - Merge seam: a pure method `Basket.Add(BasketItem item)` that returns a new `Basket` and touches no Redis or HTTP. The endpoint calls it and the unit test calls it directly.
  - Catalog client: a typed `CatalogClient` registered with `AddHttpClient<CatalogClient>` and base address `https+http://catalog-api`. Basket owns its own product record with only the fields it needs (`Id`, `Name`, `Price`); there is no shared contracts project (CLAUDE.md).
  - Failure handling: a Catalog 404 becomes `404 Not Found` from Basket. Any other Catalog failure is not handled and surfaces as a 500, with only the Aspire default resilience (PROJECT.md §8).
  - Test isolation: a helper in `BasketApiTests` reads the `cache` connection string from the fixture (`fixture.App.GetConnectionStringAsync("cache")`) and deletes `basket:demo` at the start of every test, including the existing empty-basket test. It uses StackExchange.Redis, which flows into the Tests project through the Basket.Api `ProjectReference`, so no new package is expected.
  - `.http` file: add `POST {{Basket_HostAddress}}/basket/items` requests to the existing `EshopClaude.Basket.Api.http`.

## Scope
- [x] Typed `CatalogClient` using `https+http://catalog-api`, with Basket's own product DTO record.
- [x] `POST /basket/items` with `{productId, quantity}` fetches the product from Catalog and snapshots its name and price. The request never carries a price.
- [x] Merge rule: adding a product already in the basket adds to its quantity (`Basket.Add`).
- [x] The endpoint returns `200 OK` with the updated basket and its total.
- [x] Catalog 404 returns 404, and quantity < 1 returns 400.
- [x] Add the requests to `EshopClaude.Basket.Api.http`, plus integration tests (with a per-test Redis reset) and a unit test for the merge rule.

## Data model
No new stored data. The stored value stays `Basket { Items: [BasketItem] }` under `basket:demo` (basket-api/01). New request and client records, none of them stored:

`AddItemRequest` (the `POST /basket/items` body):

| Field | Type | Rules |
|---|---|---|
| `ProductId` | `int` | Looked up in Catalog; an unknown id returns 404 |
| `Quantity` | `int` | Must be ≥ 1, otherwise 400 |

The request has no price or name field. A price sent by the caller is ignored.

`CatalogProduct` (Basket's own copy of the Catalog response; extra Catalog fields are ignored):

| Field | Type | Rules |
|---|---|---|
| `Id` | `int` | Becomes `BasketItem.ProductId` |
| `Name` | `string` | Snapshotted into `BasketItem.Name` |
| `Price` | `decimal` | Snapshotted into `BasketItem.UnitPrice` |

Merge rule on `Basket.Add(BasketItem item)`: if a line with the same `ProductId` exists, its `Quantity` becomes the sum and its `Name` and `UnitPrice` are kept, in the same position; otherwise the item is appended. Example: add product 1 × 1, then product 1 × 1 gives one line with quantity 2.

## Explicit non-goals
- No update quantity (basket-api/03), remove line (basket-api/04), clear (basket-api/05) or checkout (basket-api/06).
- No stock checks.
- No retries or fallbacks beyond the Aspire defaults.
- No shared contracts project.
- No changes to the AppHost or any other service.
- No concurrency control on the load, merge, save sequence; the demo has one shared basket and one user.
- No re-query of Catalog for lines already in the basket, and no price refresh on merge.
- No handling of Catalog failures other than the 404 mapping.

## Tasks
1. **Merge rule:** add `public Basket Add(BasketItem item)` to the `Basket` record in `Basket.cs`, as described in Data model. It returns a new `Basket` and does not mutate `Items`.
2. **Request record:** add `AddItemRequest(int ProductId, int Quantity)` in `AddItemRequest.cs`.
3. **Catalog client:** add `CatalogProduct(int Id, string Name, decimal Price)` and `CatalogClient` in `CatalogClient.cs`. `CatalogClient` takes an `HttpClient` and has `GetProductAsync(int id, CancellationToken ct)`, which calls `GET products/{id}` and returns `null` on 404. It throws on any other non-success status.
4. **Registration:** in `Program.cs`, register `builder.Services.AddHttpClient<CatalogClient>(c => c.BaseAddress = new Uri("https+http://catalog-api"))`.
5. **Endpoint:** map `POST /basket/items` in `Program.cs`, after `GET /basket`. It returns `400` when `Quantity < 1` and `404` when `GetProductAsync` returns `null`. Otherwise it loads the basket, calls `Add` with `new BasketItem(product.Id, product.Name, product.Price, request.Quantity)`, saves it, and returns `Results.Ok(BasketDto.From(updated))`.
6. **HTTP file:** add to `EshopClaude.Basket.Api.http` three requests separated by `###`: `POST` product 1 quantity 2 (expect 200), `POST` product 9999 quantity 1 (expect 404) and `POST` product 1 quantity 0 (expect 400).
7. **Integration tests:** in `BasketApiTests.cs` add a private `ResetBasketAsync` helper (connection string from `fixture.App.GetConnectionStringAsync("cache")`, `KeyDelete("basket:demo")`) and call it at the start of every test, including `Get_basket_on_fresh_run_returns_empty_basket`. Add:
   - `Add_item_twice_merges_into_one_line_with_catalog_price`: product 1 added twice with quantity 1 gives 200 each time, and then one line with `productId` 1, name "Classic Cotton T-Shirt", `unitPrice` 19.99, `quantity` 2 and `total` 39.98, in both the second response and `GET /basket`.
   - `Add_item_ignores_a_price_sent_by_the_caller`: a body with an extra `"unitPrice": 0.01` still stores 19.99.
   - `Add_unknown_product_returns_404`: product 9999 returns 404 and `GET /basket` is still empty.
   - `Add_item_with_quantity_below_one_returns_400` (`[Theory]`, quantities 0 and -1): returns 400 and `GET /basket` is still empty.
8. **Unit tests:** add `tests/EshopClaude.Tests/BasketTests.cs` (plain xUnit, no fixture, using the same `BasketModel` alias as `BasketDtoTests`). `Add_same_product_adds_quantity_and_keeps_snapshot` adds product 1 × 2 at 19.99 and then product 1 × 3 at 25.00 and expects one line, quantity 5, price 19.99. `Add_new_product_appends_a_line` expects two lines in order.
9. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Basket.Api/Basket.cs` | Modified: `Basket.Add` |
| `src/EshopClaude.Basket.Api/AddItemRequest.cs` | New |
| `src/EshopClaude.Basket.Api/CatalogClient.cs` | New: `CatalogProduct` and `CatalogClient` |
| `src/EshopClaude.Basket.Api/Program.cs` | Modified: `AddHttpClient<CatalogClient>`, `POST /basket/items` |
| `src/EshopClaude.Basket.Api/EshopClaude.Basket.Api.http` | Modified: three requests |
| `tests/EshopClaude.Tests/BasketApiTests.cs` | Modified: reset helper and four new tests |
| `tests/EshopClaude.Tests/BasketTests.cs` | New: unit tests for `Basket.Add` |
| `_agenticdev/microservices/basket-api/02-add-to-cart.md` | Status only (after this expansion) |
| `_agenticdev/microservices/README.md` | Status only |

No AppHost change and no csproj change are expected. If the Tests project cannot resolve `StackExchange.Redis` transitively, stop and amend this spec before adding a package reference.

## Definition of Done
- [x] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [x] Docker running, `dotnet test src/EshopClaude.sln` → all tests pass.
- [x] `dotnet test src/EshopClaude.sln --filter "FullyQualifiedName~BasketApiTests"` → 6 tests passed: the empty basket, the merge, the ignored price, the unknown product, and quantity 0 and -1.
- [x] `dotnet test src/EshopClaude.sln --filter "FullyQualifiedName~BasketTests"` → 2 tests passed (`Basket.Add` merge and append).
- [x] `aspire run` from `src/` → the dashboard Resources page shows `postgres`, `catalogdb`, `orderingdb`, `cache`, pgAdmin, `catalog-api`, `ordering-api`, `basket-api` and `webfrontend` all Running and Healthy.
- [x] Dashboard → `basket-api` → Details → Environment variables contains `services__catalog-api__http__0`.
- [x] `EshopClaude.Basket.Api.http` → `POST {{Basket_HostAddress}}/basket/items` with `{"productId":1,"quantity":2}` → `200 OK` with one line `productId` 1, `"Classic Cotton T-Shirt"`, `unitPrice` 19.99, `quantity` 2 and `total` 39.98. CLI equivalent: `curl -s -i -X POST http://localhost:5202/basket/items -H "Content-Type: application/json" -d '{"productId":1,"quantity":2}'`.
- [x] Same file, `{"productId":1,"quantity":1}` sent again → `200 OK` with the same line at `quantity` 3 (merged, still one line).
- [x] Same file, `{"productId":9999,"quantity":1}` → `404 Not Found`. `{"productId":1,"quantity":0}` → `400 Bad Request`. `GET {{Basket_HostAddress}}/basket` afterwards still shows the one merged line.
- [x] Dashboard → Traces → the `POST /basket/items` trace for a successful add shows spans in `basket-api` and then `catalog-api` (`GET /products/1`), and a PostgreSQL query span under `catalog-api`.
- [x] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Basket.Api/`, `tests/EshopClaude.Tests/` and `_agenticdev/`. `git diff --stat main...HEAD -- src/EshopClaude.AppHost` prints nothing.

## References
- PROJECT.md §2 (Basket → Catalog dependency), §5.2 (Basket.Api: `POST /basket/items`, snapshot at add time, merge, 404 for an unknown product, caller never supplies a price), §8 (cross-cutting rules: records, `decimal` money, Aspire defaults only).
- PLAN.md 3.3 (Basket.Api specs), Phase 4 (Basket → Catalog is `basket-api/02`) and the build-order note that `basket-api/02` needs `catalog-api/04`.
