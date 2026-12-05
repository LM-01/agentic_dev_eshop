# ordering-api 06 — Delete order

**Status:** Done (14e27e3)

## Goal
Delete an order by id, the last CRUD operation of Ordering.Api. PROJECT.md §5.3 lists `DELETE /orders/{id}` as "not used by the storefront": it exists to complete the CRUD surface, and nothing in Web or Basket calls it.

## Depends on
ordering-api/05

## Context
- **Today:** Ordering.Api maps `GET /`, `POST /orders`, `GET /orders/{id:guid}`, `GET /orders`, `PATCH /orders/{id:guid}/status` and `MapDefaultEndpoints()` in `Program.cs` (ordering-api/02–05). There is no DELETE endpoint. `OrderingDbContext` configures `Order.Lines` with `OnDelete(DeleteBehavior.Cascade)`, and the schema is created by `EnsureCreated()`, so the `OrderLines` foreign key is `ON DELETE CASCADE` in Postgres: deleting an `Orders` row removes its lines in the same statement.
- **Tests:** `tests/EshopClaude.Tests/OrderingApiTests.cs` is in the `AppHost` collection, which shares one running AppHost with every other test class, so `orderingdb` is not empty when a test runs. It has the private `OrderResponse` record and the `CreateOrderAsync(client, order)` and `ValidOrderFields()` helpers. The tests only go through HTTP; none reads the database.
- **Consumer:** none. The storefront has no order delete or cancel (PROJECT.md §1).
- **Decisions:**
  - Endpoint: `app.MapDelete("/orders/{id:guid}", ...)` in `Program.cs`, after the PATCH endpoint. It takes `Guid id`, `OrderingDbContext` and `CancellationToken`. As for the GET and PATCH routes, the `:guid` constraint makes a non-GUID id a 404 from routing, so there is no 400 path.
  - Delete method: `await db.Orders.Where(o => o.Id == id).ExecuteDeleteAsync(ct)`: one SQL `DELETE`, no entity loaded. The database cascade removes the lines. Do not load the order or its lines first.
  - Result: the number of affected rows is 0 → `Results.NotFound()` (404); otherwise → `Results.NoContent()` (204, empty body). Deleting the same id a second time is therefore a 404.
  - No request body, no query string, no validation: the id is the only input.
  - `.http` file: after the PATCH requests, add two DELETE requests (success, unknown id). The success one uses `{{createOrder.response.body.$.id}}`, so `createOrder` must be sent first.
  - Tests: the AppHost is shared, so each test creates its own orders and asserts only on those ids. Never assert on the whole list's size.
  - Proof that the lines are gone: a manual pgAdmin check in the Definition of Done (count of `OrderLines` for the order id, before and after). No test reads the database, and none is added to do so.

## Scope
- [x] `DELETE /orders/{id}` deletes the order and, through the existing cascade, its lines, and returns 204 with an empty body.
- [x] An unknown id returns 404, and so does deleting the same id a second time. A non-GUID id returns 404 from routing.
- [x] Deleting one order leaves every other order untouched.
- [x] Add the requests to `EshopClaude.Ordering.Api.http`.
- [x] Integration tests through the AppHost fixture.

## Data model
None. The `Order` and `OrderLine` schema is unchanged (ordering-api/01). The `OrderLines` cascade delete is already configured; nothing is added to the model. No new request or response type.

## Explicit non-goals
- No order cancel or delete in the UI.
- No soft delete, no audit trail, no deleted-orders table, no `DeletedAt` column.
- No status rule on delete: an order can be deleted in any status, including `Shipped` and `Delivered`.
- No bulk delete, no `DELETE /orders` (delete all), no delete of a single line.
- No response body on success, and no `Location` or other custom headers.
- No concurrency token, no schema change, no migration, no seed.
- No test code that reads the database directly.
- No changes to the AppHost or any other service.

## Tasks
1. **Endpoint:** in `Program.cs` map `DELETE /orders/{id:guid}` after `PATCH /orders/{id:guid}/status`, as described in Decisions: `ExecuteDeleteAsync` on `db.Orders` filtered by id, `Results.NotFound()` when 0 rows were deleted, `Results.NoContent()` otherwise. Leave the other endpoints, startup and the DTOs unchanged.
2. **HTTP file:** in `EshopClaude.Ordering.Api.http`, before the final `###`, add two requests under `###` comments:
   - "Delete the `createOrder` order (send that one first): expect 204 with no body; sending it again, or a GET of the same id, expects 404": `DELETE {{Ordering_HostAddress}}/orders/{{createOrder.response.body.$.id}}`.
   - "Unknown id: expect 404": `DELETE {{Ordering_HostAddress}}/orders/00000000-0000-0000-0000-000000000000`.
3. **Integration tests:** in `OrderingApiTests.cs` add the tests below, reusing `OrderResponse`, `CreateOrderAsync` and `ValidOrderFields()`. Use `client.DeleteAsync(url)`.
   - `Delete_order_returns_204_then_get_and_list_no_longer_contain_it`: create an order; DELETE `/orders/{id}` → 204 with an empty body; GET `/orders/{id}` → 404; GET `/orders` → 200, and the list, read as `List<OrderResponse>`, contains no order with that id.
   - `Delete_order_with_unknown_id_returns_404`: DELETE `/orders/{Guid.NewGuid()}` → 404.
   - `Delete_order_twice_returns_404_the_second_time`: create an order; DELETE → 204; DELETE again → 404.
   - `Delete_order_leaves_other_orders_intact`: create two orders; DELETE the first → 204; GET the second → 200 with its own id and the same lines as before the delete (`ValidOrderFields()` builds one line); GET the first → 404.
   - `Delete_order_with_non_guid_id_returns_404`: DELETE `/orders/not-a-guid` → 404.
4. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Ordering.Api/Program.cs` | Modified: maps `DELETE /orders/{id:guid}` |
| `src/EshopClaude.Ordering.Api/EshopClaude.Ordering.Api.http` | Modified: two DELETE requests |
| `tests/EshopClaude.Tests/OrderingApiTests.cs` | Modified: five tests |
| `_agenticdev/microservices/ordering-api/06-delete-order.md` | Status only (after this spec) |
| `_agenticdev/microservices/README.md` | Status only |

No AppHost change: the `ordering-api` registration from ordering-api/01 is enough.

## Definition of Done
- [x] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [x] Docker running, `dotnet test src/EshopClaude.sln` → all tests pass.
- [x] `dotnet test src/EshopClaude.sln --filter "FullyQualifiedName~OrderingApiTests"` → 34 test cases passed: the 29 existing ones plus 5 new ones (delete then get and list, unknown id, second delete, other orders intact, non-GUID id).
- [x] `aspire run` from `src/` → `postgres`, `catalogdb`, `orderingdb`, `cache`, pgAdmin, `catalog-api`, `ordering-api`, `basket-api` and `webfrontend` all Running and Healthy on the dashboard.
- [x] `EshopClaude.Ordering.Api.http` → send `createOrder`, then the first DELETE: `204 No Content` with an empty body. Sending it a second time returns `404 Not Found`, and the second DELETE (all-zero GUID) returns `404 Not Found`. CLI equivalent of the first: `curl -s -i -X DELETE http://localhost:5203/orders/<id>` → `HTTP/1.1 204 No Content`.
- [x] `GET {{Ordering_HostAddress}}/orders/{{createOrder.response.body.$.id}}` after the successful DELETE → `404 Not Found`.
- [x] pgAdmin Query Tool on `orderingdb`, with `<id>` the order created by `createOrder`: `SELECT COUNT(*) FROM "OrderLines" WHERE "OrderId" = '<id>';` before the DELETE → 2, after → 0. `SELECT COUNT(*) FROM "Orders" WHERE "Id" = '<id>';` before → 1, after → 0.
- [x] Dashboard → `ordering-api` → Traces: the DELETE trace shows the HTTP span and one Npgsql span for the `DELETE FROM "Orders"` statement.
- [x] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Ordering.Api/`, `tests/EshopClaude.Tests/` and `_agenticdev/`; `src/EshopClaude.AppHost/` is untouched.

## References
- PROJECT.md §5.3 (Ordering.Api: `DELETE /orders/{id}` deletes the order, 204, not used by the storefront; plain CRUD with no business workflow), §1 "Deliberately left out" (order cancel/delete in the UI).
- PLAN.md 3.2 (Ordering.Api specs, `06-delete-order.md`).
- `ordering-api/01` (the `OrderLines` cascade delete and the `EnsureCreated()` schema); `ordering-api/03` (the `:guid` route behaviour this spec reuses); `ordering-api/05` (`.http` and test style).
