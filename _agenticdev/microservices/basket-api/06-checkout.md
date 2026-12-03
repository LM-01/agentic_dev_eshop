# basket-api 06 — Checkout

**Status:** Not started

## Goal
Turn the basket into an order in Ordering.Api and then empty the basket, so the storefront can place orders. The Ordering client and the checkout endpoint are in one spec because the client cannot be exercised without the endpoint.

## Depends on
basket-api/05, ordering-api/02, ordering-api/03

## Scope
- [ ] Typed `OrderingClient` using `https+http://ordering-api`, with Basket's own create-order DTO records.
- [ ] `POST /basket/checkout` with `{name, email, address}`. A missing field returns 400, and an empty basket returns 400.
- [ ] Trust the snapshot: no call to Catalog.
- [ ] POST the order to Ordering and read back `orderId`. Only then delete the basket, and return `{orderId}`.
- [ ] If Ordering fails, the error propagates as 500 and the basket stays.
- [ ] Add the request to `EshopClaude.Basket.Api.http`, plus integration tests.

## Explicit non-goals
- No re-query of Catalog prices at checkout.
- No retries, compensation or fallbacks beyond the Aspire defaults.
- No payment, no login.
- No shared contracts project.
- No changes to the AppHost or any other service.

## Definition of Done
- `dotnet build` passes and `dotnet test` is green.
- `aspire run`: every resource healthy.
- Integration tests:
  - Checkout returns an `orderId`.
  - `GET /orders/{orderId}` on ordering-api has the same lines, the correct total and status `Submitted`.
  - `GET /basket` is then empty.
  - Checkout on an empty basket returns 400, and a missing field returns 400.
- Dashboard: the checkout trace shows basket-api → ordering-api → postgres, then the Redis delete, with no call to catalog-api.
- Manual failure check: stop ordering-api in the dashboard and check out. Expect 500 with the basket intact. Restart ordering-api afterwards.
- pgAdmin: the new order is in `orderingdb`.

## References
