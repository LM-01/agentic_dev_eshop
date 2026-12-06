# web 01 — Products page

**Status:** Not started

## Goal
Show the seeded products at `/` so a visitor can browse the catalog. This is the first web page that calls a service, so it is also the first to register a `webfrontend` reference, and it replaces the starter template content.

## Depends on
catalog-api/03

## Context

## Scope
- [ ] Typed `CatalogClient` (`https+http://catalog-api`) with Web's own product record, calling `GET /products`.
- [ ] `/` shows a grid of product cards: image, name, description and price formatted `C`. `data-testid` on the card and on its name and price.
- [ ] Remove the template Home content and the About link. The nav shows the brand and Products.
- [ ] AppHost: `webfrontend` keeps only `WithReference(catalog).WaitFor(catalog)`. The unused basket and ordering references and waits are removed.

## Data model

## Explicit non-goals
- No Add to cart button, basket client or basket page (web/02 onward).
- Prices on the grid are Catalog's list prices, shown for display only. No page asks Catalog for a price again and no price is sent to any service. Later pages show only the amounts Basket and Ordering return.
- Checkout is one call to Basket. No page calls Ordering to create anything.
- No page reads a database.
- Nothing from the PROJECT.md "Out of scope" list is added: no login or identity, no payments, no deployment.
- No product detail page, search, paging or categories.
- No change to Catalog.Api, Basket.Api, Ordering.Api or any project other than `EshopClaude.Web`, apart from the `webfrontend` registration in the AppHost.

## Tasks

## Files touched

## Definition of Done
- [ ] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [ ] Docker running, `dotnet test src/EshopClaude.sln --no-build` → all existing tests pass.
- [ ] `aspire run` from `src/` → `postgres`, `catalogdb`, `orderingdb`, `cache`, pgAdmin, `catalog-api`, `ordering-api`, `basket-api` and `webfrontend` all Running and Healthy on the dashboard.
- [ ] Dashboard → `webfrontend` → Environment variables: `services__catalog-api__…` is present, and there is no `services__basket-api__…` or `services__ordering-api__…`.
- [ ] Browser, `/` on the `webfrontend` URL from the dashboard: 8 product cards, each with an image, name, description and a price like `$19.99`. The names and prices match `GET http://localhost:5201/products`.
- [ ] Browser: no "Hello, world!" and no About link. The nav shows the brand and Products.
- [ ] Dashboard → Traces: the `GET /` trace of `webfrontend` shows a child call to `catalog-api` `GET /products`.
- [ ] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Web/`, `src/EshopClaude.AppHost/` and `_agenticdev/`. `git diff main...HEAD -- src/EshopClaude.AppHost` changes only the `webfrontend` registration.

## References
