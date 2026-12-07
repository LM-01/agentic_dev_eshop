# web 01 — Products page

**Status:** Done (3d8d852)

## Goal
Show the seeded products at `/` so a visitor can browse the catalog. This is the first web page that calls a service, so it replaces the starter template content and trims the `webfrontend` registration to what the page needs.

## Depends on
catalog-api/03

## Context
- **Today:** `EshopClaude.Web` is the Blazor template: `Home.razor` (Hello, world), `MainLayout.razor` (sidebar plus About top row), `NavMenu.razor` (brand, Home), and no typed clients. The AppHost registers `webfrontend` with references and waits for all three APIs. `GET /products` on `catalog-api` returns `ProductDto(Id, Name, Description, Price, ImageUrl)`; the seed gives 8 products with picsum image URLs.
- **Decisions:**
  - Typed client in `src/EshopClaude.Web/CatalogClient.cs`, registered in `Program.cs` with `AddHttpClient<CatalogClient>(c => c.BaseAddress = new Uri("https+http://catalog-api"))`, as `Basket.Api` does. Its own record `CatalogProduct(int Id, string Name, string Description, decimal Price, string ImageUrl)`; no shared contracts project.
  - Static server rendering: `Home.razor` loads products in `OnInitializedAsync` with no render mode. web/02 turns on interactive rendering globally; this spec does not touch `App.razor`.
  - Layout: keep the template sidebar. Delete the About top row in `MainLayout.razor`; `NavMenu.razor` keeps the brand and its one link becomes Products (`href=""`, `Match=All`).
  - Page: a Bootstrap `row` of `card` columns. `data-testid` values: `product-card` on each card, `product-name` and `product-price` inside it. Price is `@product.Price.ToString("C")`.
  - No error handling: if `catalog-api` is down the call throws and Blazor's error UI shows (PROJECT.md §8).
  - No automated tests: the Playwright test is Phase 6, so verification is manual.

## Scope
- [x] Typed `CatalogClient` (`https+http://catalog-api`) with Web's own product record, calling `GET /products`.
- [x] `/` shows a grid of product cards: image, name, description and price formatted `C`. `data-testid` on the card and on its name and price.
- [x] Remove the template Home content and the About link. The nav shows the brand and Products.
- [x] AppHost: `webfrontend` keeps only `WithReference(catalog).WaitFor(catalog)`. The unused basket and ordering references and waits are removed.

## Data model
`CatalogProduct` is a read-only DTO record; nothing is stored.

| Field | Type | Notes |
|---|---|---|
| `Id` | `int` | Catalog product id |
| `Name` | `string` | |
| `Description` | `string` | |
| `Price` | `decimal` | Display only, formatted `C` |
| `ImageUrl` | `string` | Used as the card `<img src>` |

## Explicit non-goals
- No Add to cart button, basket client or basket page (web/02 onward).
- Prices on the grid are Catalog's list prices, shown for display only. No page asks Catalog for a price again and no price is sent to any service. Later pages show only the amounts Basket and Ordering return.
- Checkout is one call to Basket. No page calls Ordering to create anything.
- No page reads a database.
- Nothing from the PROJECT.md "Out of scope" list is added: no login or identity, no payments, no deployment.
- No product detail page, search, paging or categories.
- No change to Catalog.Api, Basket.Api, Ordering.Api or any project other than `EshopClaude.Web`, apart from the `webfrontend` registration in the AppHost.

## Tasks
1. **Client:** add `CatalogProduct` and `CatalogClient` (`GetProductsAsync` calls `GET /products`) and register it in `Program.cs`.
2. **Products page:** replace `Home.razor` with the product grid (`PageTitle` Products, `h1`), with the `data-testid` values from Context.
3. **Layout and nav:** remove the About top row from `MainLayout.razor`; `NavMenu.razor` shows the brand and Products.
4. **AppHost:** reduce `webfrontend` to `.WithReference(catalog).WaitFor(catalog)`; leave every other registration unchanged.
5. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` and commit them on the branch, before the merge (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Web/CatalogClient.cs` | New: `CatalogProduct` record and typed client |
| `src/EshopClaude.Web/Program.cs` | Modified: registers `CatalogClient` |
| `src/EshopClaude.Web/Components/Pages/Home.razor` | Modified: product grid replaces template content |
| `src/EshopClaude.Web/Components/Layout/MainLayout.razor` | Modified: About top row removed |
| `src/EshopClaude.Web/Components/Layout/NavMenu.razor` | Modified: Home link becomes Products |
| `src/EshopClaude.AppHost/AppHost.cs` | Modified: `webfrontend` registration only |
| `_agenticdev/microservices/web/01-products-page.md` | Status only |
| `_agenticdev/microservices/README.md` | Status only |

## Definition of Done
- [x] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [x] Docker running, `dotnet test src/EshopClaude.sln --no-build` → all existing tests pass.
- [x] `aspire run` from `src/` → `postgres`, `catalogdb`, `orderingdb`, `cache`, pgAdmin, `catalog-api`, `ordering-api`, `basket-api` and `webfrontend` all Running and Healthy on the dashboard.
- [x] Dashboard → `webfrontend` → Environment variables: `services__catalog-api__…` is present, and there is no `services__basket-api__…` or `services__ordering-api__…`.
- [x] Browser, `/` on the `webfrontend` URL from the dashboard: 8 product cards, each with an image, name, description and a price like `$19.99`. The names and prices match `GET http://localhost:5201/products`.
- [x] Browser: no "Hello, world!" and no About link. The nav shows the brand and Products.
- [x] Dashboard → Traces: the `GET /` trace of `webfrontend` shows a child call to `catalog-api` `GET /products`.
- [x] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Web/`, `src/EshopClaude.AppHost/` and `_agenticdev/`. `git diff main...HEAD -- src/EshopClaude.AppHost` changes only the `webfrontend` registration.

## References
- PROJECT.md §7 (Storefront: Products page), §8 (cross-cutting rules), §9 (`data-testid` for the e2e test).
- PLAN.md 5.1 (Products page; the basket client, Add to cart and global interactivity move to web/02).
