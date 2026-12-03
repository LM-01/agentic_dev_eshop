# basket-api 04 — Remove item

**Status:** Not started

## Goal
Let a caller remove one line from the basket, so the storefront's basket page can remove items.

## Depends on
basket-api/03

## Scope
- [ ] `DELETE /basket/items/{productId}` removes the line.
- [ ] Add the request to `EshopClaude.Basket.Api.http`, plus an integration test and a unit test for the remove rule.

## Explicit non-goals
- No clear basket (basket-api/05) or checkout (basket-api/06).
- No changes to the AppHost or any other service.

## Definition of Done
- `dotnet build` passes and `dotnet test` is green.
- `aspire run`: every resource healthy.
- Integration test, with two lines added through `POST /basket/items`: after removing one, `GET /basket` has only the other line and the total is recomputed.
- Unit test: removing a line leaves the other lines unchanged.

## References
