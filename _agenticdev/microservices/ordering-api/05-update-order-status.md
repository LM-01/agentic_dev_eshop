# ordering-api 05 — Update order status

**Status:** Done (7318530)

## Goal
Let a caller set an order's status, so the storefront's **Advance status** button can move an order along for the demo. PROJECT.md §1 says status is changed manually, for show: this is the only endpoint that changes it, and it has no workflow behind it.

## Depends on
ordering-api/04

## Context
- **Today:** Ordering.Api maps `GET /`, `POST /orders`, `GET /orders/{id:guid}`, `GET /orders` and `MapDefaultEndpoints()` in `Program.cs` (ordering-api/02–04). `OrderStatus` is the enum `Submitted`, `Processing`, `Shipped`, `Delivered`. `OrderingDbContext` stores `Order.Status` as a string (`HasConversion<string>()`, max length 20), so pgAdmin shows the name, not a number. `OrderDto.From(Order)` in `OrderDto.cs` already maps an order with its lines to the response shape. There is no PATCH endpoint yet.
- **Tests:** `tests/EshopClaude.Tests/OrderingApiTests.cs` is in the `AppHost` collection, which shares one running AppHost with every other test class, so `orderingdb` is not empty when a test runs. It has the private `CreateOrderResponse`, `OrderResponse` and `OrderLineResponse` records and the `CreateOrderAsync(client, order)`, `ValidOrderFields()` and `Line(...)` helpers.
- **Consumer:** the storefront order page (web, later) calls this endpoint through `OrderingClient` with the next enum value's name, and hides the button once the status is `Delivered`. It defines its own DTO records; nothing here is shared.
- **Decisions:**
  - Endpoint: `app.MapPatch("/orders/{id:guid}/status", ...)` in `Program.cs`, after `GET /orders`. It takes `Guid id`, `UpdateOrderStatusRequest request`, `OrderingDbContext` and `CancellationToken`. As for `GET /orders/{id:guid}`, the `:guid` constraint makes a non-GUID id a 404 from routing.
  - Request body: `{ "status": "<name>" }`, bound to the record `UpdateOrderStatusRequest(string? Status)`. The property is nullable so a missing or `null` status is a 400 and not a silent default. A missing or malformed JSON body is rejected with 400 by the framework, as in ordering-api/02.
  - Matching: the status must be exactly one of the four `OrderStatus` names, case-sensitive: `Submitted`, `Processing`, `Shipped`, `Delivered`. `shipped`, `SHIPPED`, `2`, `Shipped,Delivered`, an empty or blank string and `null` are all invalid. Do not rely on `Enum.TryParse` alone, because it accepts numeric strings and comma lists; check the value against `Enum.GetNames<OrderStatus>()` with an ordinal comparison, then parse.
  - Validation failure: `Results.ValidationProblem(...)` (400 `application/problem+json`) with the single error key `status` and a message naming the valid values, for example `Status must be one of: Submitted, Processing, Shipped, Delivered.` No DataAnnotations, no `AddValidation()`, no new validator class; the check lives in the endpoint.
  - Order of checks: validate the body first, then look the order up. An invalid status on an unknown id is therefore 400, and a valid status on an unknown id is 404.
  - Update: load the order tracked, with its lines (`db.Orders.Include(o => o.Lines.OrderBy(l => l.Id)).FirstOrDefaultAsync(o => o.Id == id, ct)`), set `order.Status`, `await db.SaveChangesAsync(ct)`. A null order is `Results.NotFound()`.
  - Success: `200 OK` with the full `OrderDto` via `OrderDto.From(order)`, with the new status. No new response type. `Id`, `CreatedAt`, the customer fields, `Total` and the lines are untouched.
  - No transition rules: any valid status is accepted from any status, including going backwards (`Delivered` to `Submitted`) and setting the status the order already has (200, not an error).
  - `.http` file: after the `GET /orders` request, add three PATCH requests (success, invalid status, unknown id). The success one uses `{{createOrder.response.body.$.id}}`, so `createOrder` must be sent first.
  - Tests: the AppHost is shared, so each test creates its own order and asserts only on that order's id.

## Scope
- [x] `PATCH /orders/{id}/status` with `{status}` sets any valid `OrderStatus` value and returns `200 OK` with the full updated order (`OrderDto`).
- [x] The status must be an exact, case-sensitive `OrderStatus` name. Anything else, including a missing or `null` status, returns 400 with an error under `status`.
- [x] An unknown id returns 404. An invalid status on an unknown id returns 400 (the body is validated first).
- [x] Any valid status is accepted from any status: no transition rules.
- [x] Add the requests to `EshopClaude.Ordering.Api.http`.
- [x] Integration tests through the AppHost fixture.

## Data model
None. The `Order` and `OrderLine` schema is unchanged (ordering-api/01): `Order.Status` is already stored as a string. The only new type is the request record, and the response reuses `OrderDto` from ordering-api/03.

| Record | Properties |
|---|---|
| `UpdateOrderStatusRequest` | `Status` (`string?`) |

## Explicit non-goals
- No transition rules: any valid value is accepted from any status.
- No fulfilment or payment logic.
- No DELETE (ordering-api/06).
- No case-insensitive or numeric status values, and no other fields patched (only `status`).
- No new response type, no validator class, no DataAnnotations or `AddValidation()`.
- No concurrency token, no audit or status-history table, no `UpdatedAt` column.
- No schema change, no migration, no seed.
- No changes to the AppHost or any other service.

## Tasks
1. **Request record:** add `UpdateOrderStatusRequest.cs` to Ordering.Api with `public record UpdateOrderStatusRequest(string? Status);` in the `EshopClaude.Ordering.Api` namespace.
2. **Endpoint:** in `Program.cs` map `PATCH /orders/{id:guid}/status` after `GET /orders`, as described in Decisions: validate the status (exact name check), return `Results.ValidationProblem` with key `status` on failure, load the order with its lines, return `Results.NotFound()` if missing, set `Status`, save, and return `Results.Ok(OrderDto.From(order))`. Leave the other endpoints, startup and `OrderDto.cs` unchanged.
3. **HTTP file:** in `EshopClaude.Ordering.Api.http`, before the final `###`, add three requests under `###` comments, each with `Content-Type: application/json`:
   - "Set the status of the `createOrder` order (send that one first): expect 200 with `"status": "Shipped"`": `PATCH {{Ordering_HostAddress}}/orders/{{createOrder.response.body.$.id}}/status` with `{ "status": "Shipped" }`.
   - "Invalid status: expect 400 with an error for status": the same URL with `{ "status": "Bogus" }`.
   - "Unknown id: expect 404": `PATCH {{Ordering_HostAddress}}/orders/00000000-0000-0000-0000-000000000000/status` with `{ "status": "Shipped" }`.
4. **Integration tests:** in `OrderingApiTests.cs` add the tests below, reusing `OrderResponse`, `CreateOrderAsync`, `ValidOrderFields()`. Send the PATCH with `client.PatchAsync(url, JsonContent.Create(new { status }))` (`System.Net.Http.Json` is already imported). Add a small private `PatchStatusAsync(client, url, status)` helper for it.
   - `Update_status_returns_the_updated_order_and_get_shows_it`: create an order, GET it, PATCH `Shipped` → 200 with an `OrderResponse` whose `status` is `"Shipped"` and whose `id`, `createdAt`, customer fields, `total` and lines equal the earlier GET; a following GET shows `"Shipped"`.
   - `Update_status_accepts_every_status_from_any_status` (`[Theory]` over `Submitted`, `Processing`, `Shipped`, `Delivered`): create an order, PATCH `Delivered`, then PATCH the theory value → 200 with that `status`. Going from `Delivered` back to `Submitted` proves there are no transition rules; `Delivered` to `Delivered` proves setting the same value is accepted.
   - `Update_status_with_invalid_value_returns_400` (`[Theory]` over `"Bogus"`, `"shipped"`, `"2"`, `"Shipped,Delivered"`, `" "` and `null`): create an order, PATCH the value → 400 with media type `application/problem+json` and an `errors` object with a `status` property (parse with `JsonDocument`); a following GET still shows `"Submitted"`.
   - `Update_status_without_status_property_returns_400`: PATCH the body `{}` → 400 with an `errors` object with a `status` property.
   - `Update_status_with_unknown_id_returns_404`: PATCH `Shipped` on `Guid.NewGuid()` → 404.
   - `Update_status_with_invalid_value_and_unknown_id_returns_400`: PATCH `Bogus` on `Guid.NewGuid()` → 400.
   - `Update_status_with_non_guid_id_returns_404`: PATCH `Shipped` on `/orders/not-a-guid/status` → 404.
5. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Ordering.Api/Program.cs` | Modified: maps `PATCH /orders/{id:guid}/status` |
| `src/EshopClaude.Ordering.Api/UpdateOrderStatusRequest.cs` | New |
| `src/EshopClaude.Ordering.Api/EshopClaude.Ordering.Api.http` | Modified: three PATCH requests |
| `tests/EshopClaude.Tests/OrderingApiTests.cs` | Modified: seven tests (15 cases) |
| `_agenticdev/microservices/ordering-api/05-update-order-status.md` | Status only (after this expansion) |
| `_agenticdev/microservices/README.md` | Status only |

No AppHost change: the `ordering-api` registration from ordering-api/01 is enough.

## Definition of Done
- [x] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [x] Docker running, `dotnet test src/EshopClaude.sln` → all tests pass.
- [x] `dotnet test src/EshopClaude.sln --filter "FullyQualifiedName~OrderingApiTests"` → 29 test cases passed: the 14 existing ones plus 15 new ones (1 for the round trip, 4 for every-status, 6 for invalid values, 1 for a missing `status`, 1 for an unknown id, 1 for invalid value on an unknown id, 1 for a non-GUID id).
- [x] `aspire run` from `src/` → `postgres`, `catalogdb`, `orderingdb`, `cache`, pgAdmin, `catalog-api`, `ordering-api`, `basket-api` and `webfrontend` all Running and Healthy on the dashboard.
- [x] `EshopClaude.Ordering.Api.http` → send `createOrder`, then the three PATCH requests: the first returns `200 OK` with the full order and `"status": "Shipped"`; the second returns `400 Bad Request` with `application/problem+json` and an `errors` object with the key `status`; the third returns `404 Not Found`. CLI equivalent of the first: `curl -s -i -X PATCH http://localhost:5203/orders/<id>/status -H "Content-Type: application/json" -d '{"status":"Shipped"}'`.
- [x] `GET {{Ordering_HostAddress}}/orders/{{createOrder.response.body.$.id}}` after the successful PATCH → `200 OK` with `"status": "Shipped"` and the same `total` (52.48) and two lines as before.
- [x] pgAdmin Query Tool on `orderingdb`: `SELECT "Id", "Status" FROM "Orders" WHERE "Id" = '<id>';` after the successful PATCH → one row with `Status` equal to the text `Shipped`, not a number. After the invalid-status request, the same query still shows the previous value.
- [x] Dashboard → `ordering-api` → Traces: the PATCH trace shows the HTTP span and Npgsql database spans for the select and the update of `"Orders"`.
- [x] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Ordering.Api/`, `tests/EshopClaude.Tests/` and `_agenticdev/`; `src/EshopClaude.AppHost/` is untouched.

## References
- PROJECT.md §5.3 (Ordering.Api: `PATCH /orders/{id}/status` sets the status to a valid enum value, no transition rules, 400 on an unknown value; `OrderStatus` enum), §1 "Deliberately left out" (status changed manually, for show; input validation limited to a valid status value), §7 (the order page's **Advance status** button, the consumer).
- PLAN.md 3.2 (Ordering.Api specs, `05-update-order-status.md`) and 5.4 (storefront advance status, which calls this endpoint later).
- `ordering-api/03` (the `OrderDto` mapping and the `:guid` route behaviour this spec reuses); `ordering-api/02` (validation style, `Results.ValidationProblem`); `ordering-api/04` (`.http` and test style).
