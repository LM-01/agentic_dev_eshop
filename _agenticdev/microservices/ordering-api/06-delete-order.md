# ordering-api 06 — Delete order

**Status:** Not started

## Goal
Delete an order by id, the last CRUD operation of Ordering.Api. The storefront does not use it.

## Depends on
ordering-api/05

## Scope
- [ ] `DELETE /orders/{id}` deletes the order and its lines, returning 204, or 404 for an unknown id.
- [ ] Add the request to `EshopClaude.Ordering.Api.http`.
- [ ] Integration tests.

## Explicit non-goals
- No order cancel or delete in the UI.
- No soft delete or audit trail.
- No changes to the AppHost or any other service.

## Definition of Done
- `dotnet build` passes and `dotnet test` is green.
- `aspire run`: every resource healthy.
- Integration tests: delete returns 204, then get returns 404. Delete on an unknown id returns 404.
- pgAdmin: the order and its lines are gone after a manual delete.

## References
