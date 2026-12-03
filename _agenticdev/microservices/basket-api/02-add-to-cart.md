# basket-api 02 — Add to cart

**Status:** Not started

## Goal
Let a caller add a product to the basket, with the name and price taken from Catalog, so the storefront's **Add to cart** button works. The Catalog client and the endpoint are in one spec because the client cannot be exercised without the endpoint.

## Depends on
basket-api/01, catalog-api/04

## Scope
- [ ] Typed `CatalogClient` using `https+http://catalog-api`, with Basket's own product DTO record.
- [ ] `POST /basket/items` with `{productId, quantity}` fetches the product from Catalog and snapshots its name and price. The request never carries a price.
- [ ] Merge rule: adding a product already in the basket adds to its quantity.
- [ ] Catalog 404 returns 404, and quantity < 1 returns 400.
- [ ] Add the request to `EshopClaude.Basket.Api.http`, plus integration tests and a unit test for the merge rule.

## Explicit non-goals
- No update quantity (basket-api/03), remove line (basket-api/04), clear (basket-api/05) or checkout (basket-api/06).
- No stock checks.
- No retries or fallbacks beyond the Aspire defaults.
- No shared contracts project.
- No changes to the AppHost or any other service.

## Definition of Done
- `dotnet build` passes and `dotnet test` is green.
- `aspire run`: every resource healthy.
- Integration tests: adding product 1 twice gives one line with quantity 2 and the Catalog price. Adding product 9999 returns 404. Quantity 0 returns 400.
- Unit test: merging the same product adds to its quantity.
- Dashboard: one trace shows basket-api → catalog-api → postgres for an add.

## References
