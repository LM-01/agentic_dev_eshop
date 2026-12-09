# Storefront design brief and chosen direction

Status: direction chosen, web specs not yet drafted. Product truth lives in `PRODUCT.md`; scope in `PROJECT.md`; build order in `ui-redesign-plan.md`. Every line names its source: `user`, or `agent: needs confirmation`.

## 1. Job and mode

- Visitor: a casual anonymous shopper buying one to three everyday-carry items. (user)
- Mode: Operate for Basket, Checkout, Orders, Order. Home is Operate with a shallow hero: the grid and the Add to cart button start within the first screen. (agent: needs confirmation)
- First five seconds: trust and clarity. (user)
- Anti-goals: no fake urgency or social proof, no generic template look, no dense or cluttered pages. (user)

## 2. Decisions

| Decision | Source |
|---|---|
| Direction: **Hybrid** (Counter structure, Plinth serif names, Blocks big prices, soft photo tint) | user |
| Brand name "EshopClaude", no tagline | user |
| Basket count badge in the top bar, built in web/12 | user |
| No free-shipping bar, no shipping promise (drops it from web/14) | user |
| Product images stay random picsum for now: consistent crop, skeleton, fallback tile only | user |
| Hero is facts only (name, one plain line, three true facts) | user |
| Hero wording: "Everyday carry", "N useful things for your bag, desk and day.", "No account needed", "Check out with a name, email and address", "Your order gets its own page" | agent: needs confirmation |
| Badge `data-testid` `nav-basket-count`; the sum of line quantities, hidden at 0, refreshed after every basket change (web/12) | user |
| Self-host the two fonts in `wwwroot` (no CDN) | user |

## 3. Visual tokens (values from the approved prototype, adopted as given in web/12: user)

- Colour: chalk page `#F2F4F5`, card `#FFFFFF`, border `#D3D9DD`, ink `#14202B`, slate `#5B6672`, cobalt action `#2447D6` (hover `#1B38B0`), photo tint `#DDE5F5`, hover wash `#E6EAED`. Cobalt is the only action colour. White on cobalt is 7.1:1.
- Type: **Young Serif** for brand, h1 and product names only. **Hanken Grotesk** for everything else. Prices are Hanken Grotesk 700, 1.5rem, tabular figures.
- Never set prices in Young Serif: its zero reads as a lowercase "o" (`$49.9o`).
- Photo: 3:2 crop with `mix-blend-mode: multiply` on the tint. Colour is kept; photos are pulled toward one cool ground. No greyscale or duotone, because a tint that hides real product colour is a trust risk.
- Shape: card radius 10px, 1px border, button radius 8px, min touch target 44px. Spacing in 0.25rem steps.
- Motion: colour change 150ms, press scale 0.97 at 120ms, reduced-motion respected. Nothing else without a spec.

## 4. Layout

- Top bar: white, brand left, nav right (Products, Basket with count badge, Orders). Below 600px the nav wraps to its own row, spaced evenly. A single row overflowed at 375px.
- Intro: h1 (serif, clamp 1.75 to 2.5rem), one line, three facts with check ticks. Left aligned.
- Grid: 2 columns below 768px, 3 from 768px, 4 from 1100px. Max width 80rem.
- Card: photo, name, description (hidden below 768px), then a bar with price left and **Add to cart** right. Below 768px the bar stacks price over a full-width button.
- Add feedback: the button label changes to "Added" for about 1.4s (prototype behaviour; web/13 decides the final feedback).

## 5. Constraints for the builders

- Every existing `data-testid` is a contract. The plan's section 1 list was incomplete; the full list is in `ui-redesign-plan.md`.
- No `.razor` coverage in the impeccable design hook yet. Add `{ "ext": ".razor", "engine": "html" }` under `detector.extensions` in `.impeccable/config.json` in a separate `improvement/11-impeccable-razor` (not web/12, because it is outside the web diff scope) and check it fires.
- The seed images are 300x200, so they look soft when large. Keep cards at or below a 3:2 crop of about 320px wide.
- Do not invent badges, ratings, stock, sale prices or urgency. The system has no data for them.
