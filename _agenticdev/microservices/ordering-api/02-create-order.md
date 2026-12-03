# ordering-api 02 — Create order

**Status:** Not started

## Goal
Let a caller create an order, so Basket.Api's checkout has somewhere to send the basket.

## Depends on
ordering-api/01

## Scope
- [ ] `POST /orders` takes the customer fields and the lines, as record DTOs.
- [ ] The order is created as `Submitted`, with `CreatedAt` set to UTC now.
- [ ] `Total` is computed from the lines. Any total the caller sends is ignored.
- [ ] Validation: required customer fields, at least one line, quantity ≥ 1. Failures return 400.
- [ ] Returns 201 with `{id}`.
- [ ] `EshopClaude.Ordering.Api.http` with a create request, plus integration tests.

## Explicit non-goals
- No `GET /orders/{id}` (ordering-api/03), `GET /orders` (ordering-api/04), PATCH status (ordering-api/05) or DELETE (ordering-api/06).
- No checkout logic, and no calls to Catalog or Basket.
- No validation beyond the basics listed above.
- No changes to the AppHost or any other service.

## Definition of Done
- `dotnet build` passes and `dotnet test` is green.
- `aspire run`: every resource healthy.
- Integration tests: a valid create returns 201 with an id. A missing customer field, no lines, or a quantity of 0 each return 400.
- pgAdmin: after a manual create through the `.http` file, the order and its lines are in `orderingdb`, with status `Submitted` and the total computed from the lines.
- Dashboard: traces show the HTTP and database spans.

## References
