# ordering-api 04 — List orders

**Status:** Done (4fb0eae)

## Goal
List every order, completing the CRUD read side of Ordering.Api. It was built for the API's completeness and for inspection; the storefront Orders page (web/11) now uses it (PROJECT.md §5.3: "CRUD list; used by the storefront Orders page"). Each item has the same shape as `GET /orders/{id}`.

## Depends on
ordering-api/03

## Context
- **Today:** Ordering.Api maps `GET /`, `POST /orders`, `GET /orders/{id:guid}` and `MapDefaultEndpoints()` in `Program.cs` (ordering-api/02 and 03). `OrderDto.cs` already holds `OrderDto`, `OrderLineDto` and the static `OrderDto.From(Order)` mapping, which ordering-api/03 built so this spec can reuse it. `Order.Total` is computed from the loaded lines (no column), so the list must load the lines too. There is no `GET /orders` yet.
- **Tests:** `tests/EshopClaude.Tests/OrderingApiTests.cs` is in the `AppHost` collection, which shares one running AppHost with every other test class, so `orderingdb` is not empty when a test runs. It has the private `CreateOrderResponse`, `OrderResponse` and `OrderLineResponse` records and the `ValidOrderFields()` and `Line(...)` helpers.
- **Decisions:**
  - Endpoint: `app.MapGet("/orders", ...)` in `Program.cs`, right after `GET /orders/{id:guid}`. It takes `OrderingDbContext` and `CancellationToken`, and returns `Results.Ok(...)` with a JSON array of `OrderDto`. It never returns 404: no orders is `200 OK` with `[]`.
  - Item shape: the full `OrderDto` with its lines, mapped by `OrderDto.From`. No new DTO and no summary record.
  - Query: `db.Orders.AsNoTracking().Include(o => o.Lines.OrderBy(l => l.Id)).OrderByDescending(o => o.CreatedAt).ThenBy(o => o.Id).ToListAsync(ct)`, then `.Select(OrderDto.From).ToList()` in memory, because `Total` is computed and has no column. Newest order first; `Id` breaks ties so the order is deterministic. Lines inside an order stay in insertion order, as in ordering-api/03.
  - JSON: default camelCase, `status` a string, `createdAt` UTC with a `Z` suffix, all as in ordering-api/03. No global JSON options change.
  - No query parameters. A request with `?page=2` or similar is ignored, not rejected.
  - `.http` file: add `GET {{Ordering_HostAddress}}/orders` after the existing get requests. Send the `createOrder` request first so the list has at least one order.
  - Tests: the AppHost is shared, so no test may assert the list's count or that it is empty. Tests assert that the orders they created are present, and the ordering is checked on the whole list.

## Scope
- [x] `GET /orders` returns all orders as a JSON array of `OrderDto` (full order with lines), newest first.
- [ ] No orders returns `200 OK` with `[]`, never 404.
- [x] Add the request to `EshopClaude.Ordering.Api.http`.
- [x] Integration tests through the AppHost fixture.

## Data model
None. The `Order` and `OrderLine` schema is unchanged (ordering-api/01), and the response reuses `OrderDto` and `OrderLineDto` from ordering-api/03. No new types.

## Explicit non-goals
- No paging, filtering, sorting options or per-customer lists, and no "my orders" page.
- No new DTO and no summary record.
- No PATCH status (ordering-api/05) or DELETE (ordering-api/06).
- No schema change, no migration, no seed.
- No changes to the AppHost or any other service.

## Tasks
1. **Endpoint:** in `Program.cs` map `GET /orders` after `GET /orders/{id:guid}`, with the query and mapping described in Decisions. Leave the other endpoints, startup and `OrderDto.cs` unchanged.
2. **HTTP file:** in `EshopClaude.Ordering.Api.http` add, before the final `###`, a request `GET {{Ordering_HostAddress}}/orders` under a `###` comment: "List all orders (send `createOrder` first): expect 200 with a JSON array, newest order first".
3. **Integration tests:** in `OrderingApiTests.cs` add two tests, reusing `OrderResponse`, `ValidOrderFields()` and `Line(...)`:
   - `List_orders_includes_created_orders_newest_first`: create order A (customer name "Ada Lovelace", lines 19.99 × 2 and 12.50 × 1), `await Task.Delay(50)`, then create order B (a different customer name). `GET /orders` → 200 with a `List<OrderResponse>`. Assert both ids are present and B comes before A; `createdAt` is non-increasing across the whole list; and the item for A has `status` `"Submitted"`, `total` `52.48`, and its two lines in the sent order.
   - `List_orders_item_matches_get_order_by_id`: create an order, read it from `GET /orders` and from `GET /orders/{id}`, and assert the item's `id`, customer fields, `status`, `total` and each line's `productId`, `name`, `unitPrice` and `quantity` are equal.
4. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Ordering.Api/Program.cs` | Modified: maps `GET /orders` |
| `src/EshopClaude.Ordering.Api/EshopClaude.Ordering.Api.http` | Modified: one `GET /orders` request |
| `tests/EshopClaude.Tests/OrderingApiTests.cs` | Modified: two tests |
| `_agenticdev/microservices/ordering-api/04-list-orders.md` | Status only (after this expansion) |
| `_agenticdev/microservices/README.md` | Status only |

No AppHost change: the `ordering-api` registration from ordering-api/01 is enough.

## Definition of Done
- [x] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [x] Docker running, `dotnet test src/EshopClaude.sln` → all tests pass.
- [x] `dotnet test src/EshopClaude.sln --filter "FullyQualifiedName~OrderingApiTests"` → 14 test cases passed: the 12 existing ones plus `List_orders_includes_created_orders_newest_first` and `List_orders_item_matches_get_order_by_id`.
- [ ] `aspire run` from `src/` → `postgres`, `catalogdb`, `orderingdb`, `cache`, pgAdmin, `catalog-api`, `ordering-api`, `basket-api` and `webfrontend` all Running and Healthy on the dashboard.
- [ ] `EshopClaude.Ordering.Api.http` → send the `createOrder` request twice, then `GET {{Ordering_HostAddress}}/orders` → `200 OK` with a JSON array of 2 objects, the second order created first in the array. Each object has `id`, `createdAt` ending in `Z`, the three customer fields, `"status": "Submitted"`, `"total": 52.48` and two lines. CLI equivalent: `curl -s http://localhost:5203/orders`.
- [ ] On a clean `aspire run`, before any order is created, `curl -s -i http://localhost:5203/orders` → `200 OK` with body `[]`.
- [ ] pgAdmin Query Tool on `orderingdb`: `SELECT COUNT(*) FROM "Orders";` → the count equals the length of the `GET /orders` array.
- [ ] Dashboard → `ordering-api` → Traces: the `GET /orders` trace shows the HTTP span and an Npgsql database span reading `"Orders"`.
- [x] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Ordering.Api/`, `tests/EshopClaude.Tests/` and `_agenticdev/`; `src/EshopClaude.AppHost/` is untouched.

## References
- PROJECT.md §5.3 (Ordering.Api: `GET /orders` returns all orders, a CRUD list used by the storefront Orders page; `Total` computed from the lines), §8 (records for DTOs).
- PLAN.md 3.2 (Ordering.Api specs).
- `ordering-api/03` (the `OrderDto` mapping and the test records this spec reuses); `catalog-api/03` (list endpoint, `.http` and test style).
