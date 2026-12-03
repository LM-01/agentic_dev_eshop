# basket-api 05 — Clear basket

**Status:** Not started

## Goal
Let a caller empty the whole basket, so the storefront's basket page can clear it.

## Depends on
basket-api/04

## Scope
- [ ] `DELETE /basket` deletes the `basket:demo` key.
- [ ] Add the request to `EshopClaude.Basket.Api.http`, plus an integration test.

## Explicit non-goals
- No checkout (basket-api/06).
- No changes to the AppHost or any other service.

## Definition of Done
- `dotnet build` passes and `dotnet test` is green.
- `aspire run`: every resource healthy.
- Integration test: after adding lines and calling `DELETE /basket`, `GET /basket` returns an empty basket with total 0.

## References
