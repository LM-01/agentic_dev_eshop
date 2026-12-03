# catalog-api 01 — Product schema

**Status:** Not started

## Goal
Give Catalog.Api its own database schema in `catalogdb`, so later specs have a place to seed and read products. The AppHost wiring and the DbContext are in one spec because `AddNpgsqlDbContext` fails at startup without the `catalogdb` connection string, so neither can be verified alone.

## Depends on
nothing

## Scope
- [ ] AppHost: `catalog-api` gets `.WithReference(catalogDb).WaitFor(catalogDb)`.
- [ ] `Product` entity: `Id` (int), `Name`, `Description`, `Price` (decimal, explicit precision), `ImageUrl`.
- [ ] `CatalogDbContext`, registered with `AddNpgsqlDbContext` against `catalogdb`.
- [ ] `EnsureCreated()` at startup.

## Explicit non-goals
- No seed data (catalog-api/02).
- No endpoints (catalog-api/03, catalog-api/04).
- No EF migrations and no data volume.
- No changes to any other service or its AppHost registration.

## Definition of Done
- `dotnet build` passes and `dotnet test` is green.
- `aspire run`: every resource healthy, and catalog-api starts after catalogdb.
- Dashboard: catalog-api env vars show `ConnectionStrings__catalogdb`.
- The catalog-api health check includes the database check and is green.
- pgAdmin: `catalogdb` has an empty products table.

## References
