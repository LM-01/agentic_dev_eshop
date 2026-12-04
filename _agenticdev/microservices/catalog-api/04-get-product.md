# catalog-api 04 — Get product

**Status:** In progress

## Goal
Expose one product by id, so Basket.Api can snapshot a product's name and price at add-to-cart.

## Depends on
catalog-api/03

## Context
- **Today:** Catalog.Api maps `GET /` and `GET /products` in `Program.cs`. `GET /products` returns `ProductDto` records via `AsNoTracking().OrderBy(...).Select(...)`. The seed gives 8 products with ids 1–8 on every clean run.
- **Tests:** `tests/EshopClaude.Tests/CatalogApiTests.cs` is in the `AppHost` collection and already defines a private `ProductResponse` record (no shared contracts project).
- **Decisions:**
  - Endpoint: `app.MapGet("/products/{id:int}", ...)` in `Program.cs`, right after `/products`. It takes `int id`, `CatalogDbContext` and `CancellationToken`, runs `AsNoTracking().Where(p => p.Id == id).Select(p => new ProductDto(...)).FirstOrDefaultAsync(ct)`, and returns `Results.Ok(product)` or `Results.NotFound()`.
  - The `:int` route constraint means a non-numeric id is a 404 from routing; no 400 path.
  - Reuse the existing `ProductDto`; no new fields.
  - `.http` file: add `GET {{Catalog_HostAddress}}/products/1` and `GET {{Catalog_HostAddress}}/products/9999`.

## Scope
- [ ] `GET /products/{id}` returns one product, or 404 if there is none.
- [ ] Add the request to `EshopClaude.Catalog.Api.http`.
- [ ] Integration tests for the found and not-found cases.

## Explicit non-goals
- No product detail page or extra product fields.
- No write endpoints.
- No changes to the AppHost or any other service.

## Tasks
1. **Endpoint:** map `GET /products/{id:int}` in `Program.cs` as described in Decisions.
2. **HTTP file:** add the `/products/1` and `/products/9999` requests, separated by `###`.
3. **Integration tests:** in `CatalogApiTests.cs` add `Get_product_by_id_returns_product_1` (200, id 1, "Classic Cotton T-Shirt", price 19.99) and `Get_product_by_unknown_id_returns_404` (`/products/9999` → 404).
4. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Catalog.Api/Program.cs` | Modified: maps `GET /products/{id:int}` |
| `src/EshopClaude.Catalog.Api/EshopClaude.Catalog.Api.http` | Modified: two requests |
| `tests/EshopClaude.Tests/CatalogApiTests.cs` | Modified: two tests |
| `_agenticdev/microservices/catalog-api/04-get-product.md` | Status only (after this expansion) |
| `_agenticdev/microservices/README.md` | Status only |

## Definition of Done
- [ ] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [ ] Docker running, `dotnet test src/EshopClaude.sln` → all tests pass.
- [ ] `dotnet test src/EshopClaude.sln --filter "FullyQualifiedName~CatalogApiTests"` → 3 tests passed. `/products/1` returns 200 with product 1, and `/products/9999` returns 404.
- [ ] `aspire run` from `src/` → every resource Running and Healthy on the dashboard.
- [ ] `EshopClaude.Catalog.Api.http` → `GET {{Catalog_HostAddress}}/products/1` → `200 OK` with `"Classic Cotton T-Shirt"` at `19.99`; `/products/9999` → `404 Not Found`. CLI equivalent: `curl -s -i http://localhost:5201/products/1`.
- [ ] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Catalog.Api/`, `tests/EshopClaude.Tests/` and `_agenticdev/`.

## References
- PROJECT.md §5.1 (Catalog.Api: `GET /products/{id}`).
- PLAN.md 3.1 (Catalog.Api specs).
