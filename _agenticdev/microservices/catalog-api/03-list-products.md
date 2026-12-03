# catalog-api 03 — List products

**Status:** Not started

## Goal
Expose the whole catalog over HTTP, so the storefront's Products page has something to call.

## Depends on
catalog-api/02

## Scope
- [ ] `GET /products` returns all products as a record DTO.
- [ ] `EshopClaude.Catalog.Api.http` with a request for `GET /products`.
- [ ] Integration test through the AppHost fixture.

## Explicit non-goals
- No `GET /products/{id}` (catalog-api/04).
- No paging, search, filtering or categories.
- No write endpoints.
- No changes to the AppHost or any other service.

## Definition of Done
- `dotnet build` passes and `dotnet test` is green.
- `aspire run`: every resource healthy.
- Integration test: `GET /products` returns 8 products with non-empty names and prices above 0.
- HTTP check through the `.http` file returns the 8 products.
- Dashboard: the trace for the request shows the HTTP span with a child database span.

## References
