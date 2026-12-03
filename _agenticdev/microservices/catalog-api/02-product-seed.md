# catalog-api 02 — Product seed

**Status:** Not started

## Goal
Fill the catalog with 8 known products on startup, so the read endpoints and the storefront have data to show on every clean run.

## Depends on
catalog-api/01

## Scope
- [ ] After `EnsureCreated()`, seed 8 hard-coded products only if the products table is empty.
- [ ] Each `ImageUrl` is `https://picsum.photos/seed/{id}/300/200`.

## Explicit non-goals
- No endpoints (catalog-api/03, catalog-api/04).
- No admin or CRUD for products, no categories, no stock.
- No changes to the AppHost or any other service.

## Definition of Done
- `dotnet build` passes and `dotnet test` is green.
- `aspire run`: every resource healthy.
- pgAdmin: the products table in `catalogdb` has exactly 8 rows with names, prices above 0 and image URLs.
- Restarting catalog-api from the dashboard still leaves exactly 8 rows (the seed is idempotent).
- Dashboard logs or traces show the EF Core commands at startup.

## References
