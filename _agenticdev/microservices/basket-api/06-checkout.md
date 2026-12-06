# basket-api 06 — Checkout

**Status:** Done (fc1dfcf)

## Goal
Turn the basket into an order in Ordering.Api and then empty the basket, so the storefront can place orders. The Ordering client and the checkout endpoint are in one spec because the client cannot be exercised without the endpoint.

## Depends on
basket-api/05, ordering-api/02, ordering-api/03

## Context
- **Today (Basket.Api):** `Program.cs` maps `GET /basket`, `POST /basket/items`, `PUT`/`DELETE /basket/items/{productId:int}` and `DELETE /basket`. `BasketStore` has `LoadAsync` and `DeleteAsync`. `CatalogClient.cs` is a typed client with Basket's own `CatalogProduct` record, registered with `AddHttpClient<CatalogClient>(... "https+http://catalog-api")`.
- **Today (Ordering.Api):** `POST /orders` takes `{customerName, customerEmail, shippingAddress, lines: [{productId, name, unitPrice, quantity}]}` and returns 201 `{id}`. `GET /orders/{id}` returns the full order with `status`, `total` and `lines`.
- **AppHost today:** `basket-api` already has `.WithReference(ordering).WaitFor(ordering)`, so nothing changes.
- **Tests today:** `BasketApiTests.cs` (16 tests, `AppHost` collection) has `ResetBasketAsync`, `AddLineAsync`, `AssertBasketIsEmptyAsync` and a private `BasketResponse` record.
- **Decisions:**
  - Basket validates only presence: `name`, `email` and `address` must not be null or whitespace. It has no length or email-format checks. Ordering owns those, and its 400 surfaces as a 500.
  - Order of checks: fields first, with no Redis read. Then load the basket; an empty basket is a 400. Every 400 is `Results.ValidationProblem`, with keys `name`, `email`, `address` or `basket`.
  - Mapping: `name→customerName`, `email→customerEmail`, `address→shippingAddress`. Each `BasketItem` maps to a line `{productId, name, unitPrice, quantity}`. No total is sent.
  - `OrderingClient.cs` mirrors `CatalogClient.cs`. It holds Basket's own records `OrderRequest`, `OrderLineRequest` and `CreatedOrder(Guid Id)`, and a `CreateOrderAsync(OrderRequest, ct)` that POSTs `orders`, calls `EnsureSuccessStatusCode()` and returns the `Id`. It is registered with `AddHttpClient<OrderingClient>(c => c.BaseAddress = new Uri("https+http://ordering-api"))`.
  - Failure: the endpoint does not catch. Any non-2xx or connection failure throws, which gives a 500, and the basket is not deleted. The Aspire standard resilience handler stays as it is.
  - Success: only after `CreateOrderAsync` returns, call `store.DeleteAsync(ct)`, then `Results.Ok(new CheckoutResponse(orderId))`, which gives 200 `{"orderId":"<guid>"}`.

## Scope
- [x] Typed `OrderingClient` using `https+http://ordering-api`, with Basket's own create-order DTO records.
- [x] `POST /basket/checkout` with `{name, email, address}`. A missing field returns 400, and an empty basket returns 400.
- [x] Trust the snapshot: no call to Catalog.
- [x] POST the order to Ordering and read back `orderId`. Only then delete the basket, and return `{orderId}`.
- [x] If Ordering fails, the error propagates as 500 and the basket stays.
- [x] Add the request to `EshopClaude.Basket.Api.http`, plus integration tests.

## Data model
No new stored data. The new records:

| Record | Properties |
|---|---|
| `CheckoutRequest` | `Name`, `Email`, `Address` (all `string?`) |
| `CheckoutResponse` | `OrderId` (`Guid`) |
| `OrderRequest` | `CustomerName`, `CustomerEmail`, `ShippingAddress` (`string`), `Lines` (`List<OrderLineRequest>`) |
| `OrderLineRequest` | `ProductId` (`int`), `Name` (`string`), `UnitPrice` (`decimal`), `Quantity` (`int`) |
| `CreatedOrder` | `Id` (`Guid`) |

## Explicit non-goals
- No re-query of Catalog prices at checkout.
- No length or email-format checks in Basket, and no mapping of Ordering's 400 to a Basket 400.
- No try/catch, retries, compensation or idempotency key beyond the Aspire defaults.
- No new method on the `Basket` record and no `BasketTests.cs` unit test.
- No changes to the AppHost or any other service.

## Tasks
1. **DTOs:** add `CheckoutRequest.cs` with `CheckoutRequest` and `CheckoutResponse`.
2. **Ordering client:** add `OrderingClient.cs` with the records and `CreateOrderAsync` from Decisions, and register it in `Program.cs` next to `CatalogClient`.
3. **Endpoint:** map `POST /basket/checkout` after `DELETE /basket`. It takes `(CheckoutRequest, OrderingClient, BasketStore, CancellationToken)` and does, in order: field checks, load, empty check, `CreateOrderAsync`, `DeleteAsync`, `Results.Ok(new CheckoutResponse(id))`.
4. **HTTP file:** add a `###`-separated `POST {{Basket_HostAddress}}/basket/checkout` with `{"name":"Ada Lovelace","email":"ada@example.com","address":"1 Analytical Way, London"}`, with a comment to add a line first.
5. **Integration tests** in `BasketApiTests.cs`. Each calls `ResetBasketAsync` first. Order round-trips use `fixture.App.CreateHttpClient("ordering-api")` and a private `OrderResponse` record:
   - `Checkout_creates_order_and_empties_basket`: add product 1 × 2 and product 3 × 1, then check out. Expect 200 with a non-empty `orderId`. `GET /orders/{orderId}` on ordering-api shows `Submitted`, the three customer fields, two lines (`1`, "Classic Cotton T-Shirt", 19.99, 2 and `3`, "Ceramic Coffee Mug", 12.50, 1) and total `52.48`. `GET /basket` is then empty.
   - `Checkout_on_empty_basket_returns_400`: 400 with a `basket` error key.
   - `Checkout_with_missing_field_returns_400`: a `[Theory]` over `name`, `email` and `address`, each sent blank. Expect 400 with that error key, and the basket keeps its line.
   - `Checkout_when_ordering_rejects_the_order_returns_500_and_keeps_basket`: a 101-character `name` makes Ordering return 400. Expect 500 from Basket, and `GET /basket` still has the line.
6. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Basket.Api/Program.cs` | Modified: registers `OrderingClient`, maps `POST /basket/checkout` |
| `src/EshopClaude.Basket.Api/CheckoutRequest.cs` | New |
| `src/EshopClaude.Basket.Api/OrderingClient.cs` | New |
| `src/EshopClaude.Basket.Api/EshopClaude.Basket.Api.http` | Modified: one request |
| `tests/EshopClaude.Tests/BasketApiTests.cs` | Modified: four tests (6 cases) |
| `_agenticdev/microservices/basket-api/06-checkout.md` | Status only (after this expansion) |
| `_agenticdev/microservices/README.md` | Status only |

## Definition of Done
- [x] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [x] Docker running, `dotnet test src/EshopClaude.sln --no-build` → all tests pass.
- [x] `dotnet test src/EshopClaude.sln --no-build --filter "FullyQualifiedName~BasketApiTests"` → 22 tests passed: the 16 from basket-api/05 plus the 6 checkout cases.
- [x] `aspire run` from `src/` → every resource Running and Healthy on the dashboard.
- [x] On that run, `POST {{Basket_HostAddress}}/basket/items` with `{"productId":1,"quantity":2}` → 200. Then the `.http` checkout request → `200 OK` with `{"orderId":"<guid>"}`, and `GET {{Basket_HostAddress}}/basket` returns `{"items":[],"total":0}`.
- [x] `GET http://localhost:5203/orders/<orderId>` → 200, `Submitted`, one line of product 1 × 2, total `39.98`.
- [x] (Manual) Dashboard → Traces → the `POST /basket/checkout` trace shows a Redis read, a `POST` to ordering-api with its postgres spans, then a Redis delete, and no `catalog-api` span. If the Redis spans don't appear, note it.
- [x] (Manual) pgAdmin Query Tool on `orderingdb`: `SELECT "CustomerName", "Status" FROM "Orders";` → includes `Ada Lovelace`, `Submitted`.
- [x] (Manual) Add a line, stop `ordering-api` in the dashboard, then send the checkout request → `500` after the resilience retries give up, which may take a while. `GET /basket` still has the line. Restart `ordering-api` afterwards.
- [x] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Basket.Api/`, `tests/EshopClaude.Tests/` and `_agenticdev/`. `git diff --stat main...HEAD -- src/EshopClaude.AppHost` prints nothing.

## References
- PROJECT.md §5.2 (Basket.Api: `POST /basket/checkout`), §6 (checkout flow and failure rule), §5.3 (the Ordering endpoints called), §8 (records, `decimal`, Aspire defaults only).
- PLAN.md 3.3 (Basket.Api specs; basket-api/06 needs ordering-api/02 and 03), Phase 4 (Basket → Ordering), 5.3 (the checkout page that calls this endpoint).
- `basket-api/05` and `ordering-api/02` (endpoint, `.http` and test style).
