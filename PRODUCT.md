# Product

<!-- impeccable:product-schema 1 -->

Scope, architecture and out-of-scope list live in `_agenticdev/PROJECT.md`. This file records product truth for design work only. Sources: `user` unless marked.

## Platform

web

## Users

A casual shopper browsing a small shop on phone or laptop, deciding quickly and buying one to three items. There is no login, so every visitor is anonymous. (source: user)

## Product Purpose

EshopClaude is a small online shop for everyday-carry goods. The buyer browses the catalog, adds items to a basket, checks out with name, email and address, and sees their order. Success is a buyer who understands what is sold, trusts the prices, and completes checkout without friction. (source: user, journey from PROJECT.md §7)

## Positioning

A curated edit of a few useful daily objects (the seed has 8: a tee, backpack, mug, mouse, keyboard, water bottle, notebook, desk lamp), presented with confidence rather than as a long catalog. (source: user)

## Capabilities and Constraints

- Pages: Home `/`, Basket `/basket`, Checkout `/checkout`, Orders `/orders`, Order `/orders/{id}`. (PROJECT.md §7)
- Product data is name, description, price and image URL only. No categories, ratings, stock, badges, sale prices, search, or product detail page. (PROJECT.md §1, "Deliberately left out")
- Money is USD, formatted `C`. No payment step; the order status is changed manually, for show. (PROJECT.md §8)
- The storefront is Blazor Server with Interactive Server rendering. Every existing `data-testid` is a contract and must survive any redesign.
- Decision: the top bar shows a basket item count, reinstating the behaviour dropped in web/04. It is built in web/12 as a named decision. (source: user)
- Decision: no free-shipping bar and no shipping promise. Shipping is not in scope. (source: user)
- Decision: brand name stays "EshopClaude", with no tagline. (source: user)

## Brand Commitments

The name "EshopClaude" and no tagline. Nothing else is binding.

## Evidence on Hand

- Eight seeded products with descriptions and prices (`src/EshopClaude.Catalog.Api/CatalogSeed.cs`).
- Product images are random `picsum.photos` placeholders keyed by product id and unrelated to the product. Treat them as a known weakness. Do not fabricate photography, reviews, testimonials, customer counts or press.

## Product Principles

1. Trust and clarity first: a buyer sees what is sold, what it costs and where to act within five seconds. (source: user)
2. Curated, not exhaustive: few products, presented with confidence.
3. Say only what the data supports: no badges, ratings, urgency or stock claims, because the system has none of that data.
4. The path to purchase stays short: Home, Basket, Checkout, Order, with no detours.
