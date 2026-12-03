# basket-api 03 — Update quantity

**Status:** Not started

## Goal
Let a caller set a line's quantity, so the storefront's basket page can change quantities.

## Depends on
basket-api/02

## Scope
- [ ] `PUT /basket/items/{productId}` with `{quantity}` sets that line's quantity.
- [ ] Quantity < 1 returns 400, and a missing line returns 404.
- [ ] Add the request to `EshopClaude.Basket.Api.http`, plus integration tests and a unit test for the set-quantity rule.

## Explicit non-goals
- No remove line (basket-api/04), clear (basket-api/05) or checkout (basket-api/06).
- No price refresh from Catalog: the snapshot stays.
- No changes to the AppHost or any other service.

## Definition of Done
- `dotnet build` passes and `dotnet test` is green.
- `aspire run`: every resource healthy.
- Integration tests, with lines added through `POST /basket/items`: PUT updates the quantity and the total, quantity 0 returns 400, and a product not in the basket returns 404.
- Unit test: setting the quantity replaces it on the matching line only.

## References
