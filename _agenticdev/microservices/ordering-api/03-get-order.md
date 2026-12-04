# ordering-api 03 — Get order

**Status:** Done (ce1f28e)

## Goal
Read one order back by id, so the storefront's order page and the checkout tests can show and check an order.

## Depends on
ordering-api/02

## Context
- **Today:** Ordering.Api maps `GET /`, `POST /orders` and `MapDefaultEndpoints()` in `Program.cs` (ordering-api/02). It has `Order`, `OrderLine`, `OrderStatus`, `OrderingDbContext`, the create DTOs and validator, and `EshopClaude.Ordering.Api.http` with four create requests. `Order.Total` is a computed property with no column (`order.Ignore(o => o.Total)`). There is no read endpoint and no response DTO. The create endpoint already returns `Location: /orders/{id}`, which this spec makes resolvable.
- **Tests:** `tests/EshopClaude.Tests/OrderingApiTests.cs` is in the `AppHost` collection with 9 test cases for create (private `CreateOrderResponse` record, `ValidOrderFields()` and `Line(...)` helpers). `Create_order_ignores_a_total_sent_by_the_caller` defers the check of the stored total to this spec's round-trip test.
- **Consumers:** the storefront order page (PLAN.md 5.4) and the Phase 6 e2e test read an order through this endpoint, each with its own copy of the DTO records (no shared contracts project).
- **Decisions:**
  - Endpoint: `app.MapGet("/orders/{id:guid}", ...)` in `Program.cs`, right after `POST /orders`. It takes `Guid id`, `OrderingDbContext` and `CancellationToken`, loads the order with `AsNoTracking()` and `Include(o => o.Lines.OrderBy(l => l.Id))`, and returns `Results.Ok(OrderDto.From(order))` or `Results.NotFound()`.
  - The `:guid` route constraint means a non-GUID id is a 404 from routing; there is no 400 path. An unknown but well-formed GUID is a 404 from the endpoint.
  - Response DTOs are records in a new `OrderDto.cs`: `OrderDto(Guid Id, DateTime CreatedAt, string CustomerName, string CustomerEmail, string ShippingAddress, string Status, decimal Total, List<OrderLineDto> Lines)` and `OrderLineDto(int ProductId, string Name, decimal UnitPrice, int Quantity)`. A static `OrderDto.From(Order)` does the mapping, so ordering-api/04 can reuse it.
  - `Status` is a string from `order.Status.ToString()`, so the body shows `"Submitted"`. No global JSON options change; ordering-api/05 decides how PATCH parses a status.
  - Line `Name` is mapped from `OrderLine.ProductName`, mirroring the create request's `name`. A line has no database `Id` and no per-line total. Lines come back in insertion order (by `Id`).
  - `Total` is read from `Order.Total` (computed from the loaded lines), never recomputed in the endpoint and never stored.
  - JSON property names are the default camelCase. `CreatedAt` is UTC and serializes with a `Z` suffix.
  - Example body: `{ "id": "<guid>", "createdAt": "2026-12-04T09:30:00Z", "customerName": "Ada Lovelace", "customerEmail": "ada@example.com", "shippingAddress": "1 Analytical Way, London", "status": "Submitted", "total": 52.48, "lines": [ { "productId": 1, "name": "Classic Cotton T-Shirt", "unitPrice": 19.99, "quantity": 2 }, { "productId": 3, "name": "Ceramic Coffee Mug", "unitPrice": 12.50, "quantity": 1 } ] }`.
  - `.http` file: name the existing valid create request (`# @name createOrder`) and add `GET {{Ordering_HostAddress}}/orders/{{createOrder.response.body.$.id}}`, plus `GET {{Ordering_HostAddress}}/orders/00000000-0000-0000-0000-000000000000` for the 404.

## Scope
- [x] `GET /orders/{id}` returns the full order with its lines, or 404.
- [x] The response is a record DTO: customer fields, `status` as a string, computed `total`, and lines as `{productId, name, unitPrice, quantity}` in insertion order.
- [x] A non-GUID id and an unknown GUID both return 404.
- [x] Add the requests to `EshopClaude.Ordering.Api.http`.
- [x] Integration tests, including the create-then-get round trip that checks the stored total.

## Data model
None. The `Order` and `OrderLine` schema is unchanged (ordering-api/01). The response DTOs are the only new types:

| Record | Properties |
|---|---|
| `OrderDto` | `Id` (`Guid`), `CreatedAt` (`DateTime`, UTC), `CustomerName` (`string`), `CustomerEmail` (`string`), `ShippingAddress` (`string`), `Status` (`string`), `Total` (`decimal`), `Lines` (`List<OrderLineDto>`) |
| `OrderLineDto` | `ProductId` (`int`), `Name` (`string`), `UnitPrice` (`decimal`), `Quantity` (`int`) |

## Explicit non-goals
- No `GET /orders` (ordering-api/04), PATCH status (ordering-api/05) or DELETE (ordering-api/06).
- No query parameters, paging, or extra fields (line ids, line totals).
- No global JSON options and no `JsonStringEnumConverter`.
- No schema change, no migration, no seed.
- No changes to the AppHost or any other service.

## Tasks
1. **DTOs:** add `OrderDto.cs` to Ordering.Api with the `OrderDto` and `OrderLineDto` records and the static `OrderDto.From(Order)` mapping, as described in Decisions.
2. **Endpoint:** in `Program.cs` map `GET /orders/{id:guid}` after `POST /orders`: load the order with its lines as described in Decisions, return `Results.Ok(OrderDto.From(order))`, or `Results.NotFound()` when there is none.
3. **HTTP file:** in `EshopClaude.Ordering.Api.http` add `# @name createOrder` above the valid create request, then add two requests separated by `###`: a GET of `/orders/{{createOrder.response.body.$.id}}` (expect 200) and a GET of `/orders/00000000-0000-0000-0000-000000000000` (expect 404).
4. **Integration tests:** in `OrderingApiTests.cs` add private `OrderResponse` and `OrderLineResponse` records mirroring the DTOs, and three tests:
   - `Get_order_returns_the_created_order`: create with two lines (19.99 × 2 and 12.50 × 1) and `"total": 1`, then GET the `Location` path. Assert 200; `id` equals the created id; the three customer fields match; `status` is `"Submitted"`; `createdAt` is within five minutes of `DateTime.UtcNow`; `lines` has two entries in the sent order with `productId`, `name`, `unitPrice` and `quantity` matching; `total` is `52.48`, equal to the sum of the sent lines and not the ignored `1`.
   - `Get_order_with_unknown_id_returns_404`: `/orders/{Guid.NewGuid()}` → 404.
   - `Get_order_with_non_guid_id_returns_404`: `/orders/not-a-guid` → 404.
5. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Ordering.Api/Program.cs` | Modified: maps `GET /orders/{id:guid}` |
| `src/EshopClaude.Ordering.Api/OrderDto.cs` | New |
| `src/EshopClaude.Ordering.Api/EshopClaude.Ordering.Api.http` | Modified: `@name` on the valid create, two GET requests |
| `tests/EshopClaude.Tests/OrderingApiTests.cs` | Modified: two response records, three tests |
| `_agenticdev/microservices/ordering-api/03-get-order.md` | Status only (after this expansion) |
| `_agenticdev/microservices/README.md` | Status only |

No AppHost change: the `ordering-api` registration from ordering-api/01 is enough.

## Definition of Done
- [x] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [x] Docker running, `dotnet test src/EshopClaude.sln` → all tests pass.
- [x] `dotnet test src/EshopClaude.sln --filter "FullyQualifiedName~OrderingApiTests"` → 12 test cases passed: the 9 create cases plus the create-then-get round trip (lines round-trip in order, `total` `52.48` although `1` was sent, status `Submitted`), an unknown GUID → 404, and `not-a-guid` → 404.
- [ ] `aspire run` from `src/` → every resource Running and Healthy on the dashboard.
- [ ] `EshopClaude.Ordering.Api.http` → send the valid create, then `GET {{Ordering_HostAddress}}/orders/{{createOrder.response.body.$.id}}` → `200 OK` with a body shaped like the example in Context: `"status": "Submitted"`, `"total": 52.48`, two lines, `createdAt` ending in `Z`. `GET {{Ordering_HostAddress}}/orders/00000000-0000-0000-0000-000000000000` → `404 Not Found`. CLI equivalents: `curl -s -i http://localhost:5203/orders/<id from the create response>` and `curl -s -i http://localhost:5203/orders/not-a-guid` (404).
- [ ] pgAdmin Query Tool on `orderingdb`: `SELECT o."Id", SUM(l."UnitPrice" * l."Quantity") AS total FROM "Orders" o JOIN "OrderLines" l ON l."OrderId" = o."Id" GROUP BY o."Id";` → the row for the manually created order shows `52.48`, matching `total` in the GET body.
- [ ] Dashboard → `ordering-api` → Traces: the `GET /orders/{id}` trace shows the HTTP span and an Npgsql database span for the read.
- [x] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Ordering.Api/`, `tests/EshopClaude.Tests/` and `_agenticdev/`; `src/EshopClaude.AppHost/` is untouched.

## References
- PROJECT.md §5.3 (Ordering.Api: `GET /orders/{id}` returns the full order, or 404; `Total` computed from the lines), §7 (the Order page that consumes it), §9 (the e2e test that reads an order).
- PLAN.md 3.2 (Ordering.Api specs), 5.4 (Order page).
- `catalog-api/04` (endpoint, route-constraint, `.http` and test style); `ordering-api/02` (the create endpoint, DTOs and tests this spec reads back).
