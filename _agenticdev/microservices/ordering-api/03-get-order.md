# ordering-api 03 — Get order

**Status:** Not started

## Goal
Read one order back by id, so the storefront's order page and the checkout tests can show and check an order.

## Depends on
ordering-api/02

## Scope
- [ ] `GET /orders/{id}` returns the full order with its lines, or 404.
- [ ] Add the request to `EshopClaude.Ordering.Api.http`.
- [ ] Integration tests.

## Explicit non-goals
- No `GET /orders` (ordering-api/04), PATCH status (ordering-api/05) or DELETE (ordering-api/06).
- No changes to the AppHost or any other service.

## Definition of Done
- `dotnet build` passes and `dotnet test` is green.
- `aspire run`: every resource healthy.
- Integration tests: create then get round-trips the lines, the total equals the sum of the lines, and the status is `Submitted`. An unknown id returns 404.
- HTTP check through the `.http` file.

## References
