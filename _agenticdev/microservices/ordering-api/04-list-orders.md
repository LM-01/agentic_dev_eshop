# ordering-api 04 — List orders

**Status:** Not started

## Goal
List every order, completing the CRUD read side of Ordering.Api. The storefront does not use it.

## Depends on
ordering-api/03

## Scope
- [ ] `GET /orders` returns all orders.
- [ ] Add the request to `EshopClaude.Ordering.Api.http`.
- [ ] Integration test.

## Explicit non-goals
- No paging, filtering or per-customer lists, and no "my orders" page.
- No PATCH status (ordering-api/05) or DELETE (ordering-api/06).
- No changes to the AppHost or any other service.

## Definition of Done
- `dotnet build` passes and `dotnet test` is green.
- `aspire run`: every resource healthy.
- Integration test: an order created in the test appears in `GET /orders`.
- HTTP check through the `.http` file.

## References
