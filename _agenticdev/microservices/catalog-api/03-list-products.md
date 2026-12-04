# catalog-api 03 — List products

**Status:** Not started

## Goal
Expose the whole catalog over HTTP, so the storefront's Products page has something to call.

## Depends on
catalog-api/02

## Context
- **Today:** Catalog.Api registers `CatalogDbContext` with `AddNpgsqlDbContext<CatalogDbContext>("catalogdb")`, which also wires EF Core tracing into OpenTelemetry. At startup it calls `EnsureCreated()` and `CatalogSeed.Seed(db)`, so every clean run has 8 products. `Product` has `Id`, `Name`, `Description`, `Price`, `ImageUrl`. The only endpoint besides `/health` and `/alive` is `GET /`.
- **Tests:** `tests/EshopClaude.Tests` already has `AppHostFixture` and the `AppHost` collection, which start the whole AppHost once and wait for every project resource to be healthy. `SmokeTests` is the pattern to follow.
- **Decisions:**
  - DTO: `public record ProductDto(int Id, string Name, string Description, decimal Price, string ImageUrl);` in a new `ProductDto.cs`. The entity is never serialized directly.
  - Endpoint: `app.MapGet("/products", ...)` in `Program.cs` takes `CatalogDbContext` and `CancellationToken`. It runs `AsNoTracking().OrderBy(p => p.Id).Select(p => new ProductDto(...)).ToListAsync(ct)`, so the order is deterministic and the SQL selects only the DTO columns. It returns `200 OK` with a JSON array, camelCase by default.
  - `.http` file: `@Catalog_HostAddress = http://localhost:5201` (the launchSettings `http` profile), with one request `GET {{Catalog_HostAddress}}/products` and `Accept: application/json`.
  - Test: a new `CatalogApiTests` class in the `AppHost` collection, so it shares the single AppHost instance. It defines its own `ProductResponse` record (no shared contracts project).

## Scope
- [ ] `GET /products` returns all products as a record DTO.
- [ ] `EshopClaude.Catalog.Api.http` with a request for `GET /products`.
- [ ] Integration test through the AppHost fixture.

## Explicit non-goals
- No `GET /products/{id}` (catalog-api/04).
- No paging, search, filtering or categories.
- No write endpoints.
- No changes to the AppHost or any other service.

## Tasks
1. **DTO:** add `ProductDto.cs` to Catalog.Api with the record above.
2. **Endpoint:** in `Program.cs`, map `GET /products` next to the existing `/` endpoint as described in Decisions. Leave the startup scope and the seed unchanged.
3. **HTTP file:** add `EshopClaude.Catalog.Api.http` with the host address variable and the `GET /products` request.
4. **Integration test:** add `tests/EshopClaude.Tests/CatalogApiTests.cs` with `Get_products_returns_the_8_seeded_products`. It calls `fixture.App.CreateHttpClient("catalog-api")` and `GetFromJsonAsync<List<ProductResponse>>("/products")`, then asserts the count is 8, every name is non-empty and every price is above 0.
5. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Catalog.Api/ProductDto.cs` | New |
| `src/EshopClaude.Catalog.Api/Program.cs` | Modified: maps `GET /products` |
| `src/EshopClaude.Catalog.Api/EshopClaude.Catalog.Api.http` | New |
| `tests/EshopClaude.Tests/CatalogApiTests.cs` | New |
| `_agenticdev/microservices/catalog-api/03-list-products.md` | Status only |
| `_agenticdev/microservices/README.md` | Status only |

## Definition of Done
- [ ] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [ ] Docker running, `dotnet test src/EshopClaude.sln` → all tests pass, including `CatalogApiTests.Get_products_returns_the_8_seeded_products`.
- [ ] `dotnet test src/EshopClaude.sln --filter "FullyQualifiedName~CatalogApiTests"` → 1 test passed. It asserts that `GET /products` returns 8 products with non-empty names and prices above 0.
- [ ] `aspire run` from `src/` → the dashboard Resources page shows `postgres`, `catalogdb`, `orderingdb`, `cache`, pgAdmin, `catalog-api`, `ordering-api`, `basket-api` and `webfrontend` all Running and Healthy.
- [ ] `EshopClaude.Catalog.Api.http` → send `GET {{Catalog_HostAddress}}/products` → `200 OK` with a JSON array of 8 objects, ids 1–8. Each has a `name`, a `description`, a `price` above 0 and an `imageUrl`. The first is `"Classic Cotton T-Shirt"` at `19.99`. The host address matches catalog-api's `http` endpoint on the dashboard. CLI equivalent: `curl -s http://localhost:5201/products`.
- [ ] Dashboard → Traces → the catalog-api `GET /products` trace shows the HTTP server span with a child database span on postgres / `catalogdb` whose statement is a `SELECT` on `"Products"`.
- [ ] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Catalog.Api/`, `tests/EshopClaude.Tests/` and `_agenticdev/`.

## References
- PROJECT.md §5.1 (Catalog.Api: `GET /products`).
- PLAN.md 3.1 (Catalog.Api specs).
