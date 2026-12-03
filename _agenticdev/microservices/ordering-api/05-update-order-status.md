# ordering-api 05 — Update order status

**Status:** Not started

## Goal
Let a caller set an order's status, so the storefront's **Advance status** button can move an order along for the demo.

## Depends on
ordering-api/04

## Scope
- [ ] `PATCH /orders/{id}/status` with `{status}` sets any valid `OrderStatus` value.
- [ ] An unknown status value returns 400, and an unknown id returns 404.
- [ ] Add the request to `EshopClaude.Ordering.Api.http`.
- [ ] Integration tests.

## Explicit non-goals
- No transition rules: any valid value is accepted from any status.
- No fulfilment or payment logic.
- No DELETE (ordering-api/06).
- No changes to the AppHost or any other service.

## Definition of Done
- `dotnet build` passes and `dotnet test` is green.
- `aspire run`: every resource healthy.
- Integration tests: PATCH to `Shipped` succeeds and a following GET shows `Shipped`. PATCH to `Bogus` returns 400. PATCH on an unknown id returns 404.
- pgAdmin: the status column shows the readable string after a manual PATCH.

## References
