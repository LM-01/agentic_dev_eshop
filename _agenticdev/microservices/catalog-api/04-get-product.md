# catalog-api 04 — Get product

**Status:** Not started

## Goal
Expose one product by id, so Basket.Api can snapshot a product's name and price at add-to-cart.

## Depends on
catalog-api/03

## Scope
- [ ] `GET /products/{id}` returns one product, or 404 if there is none.
- [ ] Add the request to `EshopClaude.Catalog.Api.http`.
- [ ] Integration tests for the found and not-found cases.

## Explicit non-goals
- No product detail page or extra product fields.
- No write endpoints.
- No changes to the AppHost or any other service.

## Definition of Done
- `dotnet build` passes and `dotnet test` is green.
- `aspire run`: every resource healthy.
- Integration tests: `/products/1` returns 200 with product 1, and `/products/9999` returns 404.
- HTTP check through the `.http` file.

## References
