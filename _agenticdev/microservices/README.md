# Microservices spec status

One row per spec or agile improvement item. Update the status in the spec file and here when one is Done (WOW.md, cycle step 8). `improvement` rows are work outside any service (WOW.md, Agile improvement).

**Reviewer trial** (retrospective 2026-12-07, action 5): 3 of 5 specs reviewed, 3 findings (web/12: 3 in the first round, all fixed). `/finish-spec` updates this line; at 5 specs with 0 findings, drop the review step.

| Service | Spec | Branch | Status |
|---|---|---|---|
| catalog-api | [01 — Product schema](catalog-api/01-product-schema.md) | `feature/catalog-api-01-product-schema` | Done |
| catalog-api | [02 — Product seed](catalog-api/02-product-seed.md) | `feature/catalog-api-02-product-seed` | Done |
| catalog-api | [03 — List products](catalog-api/03-list-products.md) | `feature/catalog-api-03-list-products` | Done |
| catalog-api | [04 — Get product](catalog-api/04-get-product.md) | `feature/catalog-api-04-get-product` | Done |
| ordering-api | [01 — Order schema](ordering-api/01-order-schema.md) | `feature/ordering-api-01-order-schema` | Done (d16a275) |
| ordering-api | [02 — Create order](ordering-api/02-create-order.md) | `feature/ordering-api-02-create-order` | Done (1709e29) |
| ordering-api | [03 — Get order](ordering-api/03-get-order.md) | `feature/ordering-api-03-get-order` | Done (ce1f28e) |
| ordering-api | [04 — List orders](ordering-api/04-list-orders.md) | `feature/ordering-api-04-list-orders` | Done (4fb0eae) |
| ordering-api | [05 — Update order status](ordering-api/05-update-order-status.md) | `feature/ordering-api-05-update-order-status` | Done (7318530) |
| ordering-api | [06 — Delete order](ordering-api/06-delete-order.md) | `feature/ordering-api-06-delete-order` | Done (14e27e3) |
| ordering-api | [07 — Null order line validation](ordering-api/07-null-order-line-validation.md) | `feature/ordering-api-07-null-order-line-validation` | Not started |
| basket-api | [01 — Basket store](basket-api/01-basket-store.md) | `feature/basket-api-01-basket-store` | Done (afb2cf1) |
| basket-api | [02 — Add to cart](basket-api/02-add-to-cart.md) | `feature/basket-api-02-add-to-cart` | Done (7c928c9) |
| basket-api | [03 — Update quantity](basket-api/03-update-quantity.md) | `feature/basket-api-03-update-quantity` | Done (10fdb2d) |
| basket-api | [04 — Remove item](basket-api/04-remove-item.md) | `feature/basket-api-04-remove-item` | Done (8fddab8) |
| basket-api | [05 — Clear basket](basket-api/05-clear-basket.md) | `feature/basket-api-05-clear-basket` | Done (ff68856) |
| basket-api | [06 — Checkout](basket-api/06-checkout.md) | `feature/basket-api-06-checkout` | Done (fc1dfcf) |
| web | [01 — Products page](web/01-products-page.md) | `feature/web-01-products-page` | Done (3d8d852) |
| web | [02 — Add to cart](web/02-add-to-cart.md) | `feature/web-02-add-to-cart` | Done (036c682) |
| web | [03 — Basket page](web/03-basket-page.md) | `feature/web-03-basket-page` | Done (9252ce6) |
| web | [04 — Nav basket count](web/04-nav-basket-count.md) | `feature/web-04-nav-basket-count` | Dropped |
| web | [05 — Change quantity](web/05-change-quantity.md) | `feature/web-05-change-quantity` | Done (9e5aac5) |
| web | [06 — Remove line](web/06-remove-line.md) | `feature/web-06-remove-line` | Done (758152a) |
| web | [07 — Clear basket](web/07-clear-basket.md) | `feature/web-07-clear-basket` | Done (b3911d0) |
| web | [08 — Order page](web/08-order-page.md) | `feature/web-08-order-page` | Done (fb0ba82) |
| web | [09 — Advance status](web/09-advance-status.md) | `feature/web-09-advance-status` | Dropped |
| web | [10 — Checkout page](web/10-checkout-page.md) | `feature/web-10-checkout-page` | Done (b4ac37f) |
| web | [11 — Dedicated order page](web/11-dedicated-order-page.md) | `feature/web-11-dedicated-order-page` | Done (4393179) |
| web | [12 — Design foundation and shell](web/12-design-foundation.md) | `feature/web-12-design-foundation` | Done (0ca94c7) |
| improvement | 01 — Spec skills token cost | `chore/spec-skills-token-cost` | Done (eef683d) |
| improvement | 02 — Integration smoke-tester agent | `chore/integration-smoke-tester-agent` | Done (72657e4) |
| improvement | 03 — Integration journey and failure table | `chore/integration-journey-and-failure-table` | Done (40327e7) |
| improvement | 04 — Web spec backlog | `chore/web-spec-backlog` | Done (e3c35b4) |
| improvement | 05 — Drop web 04 and 09 | `chore/drop-web-04-09` | Done (bfe852b) |
| improvement | 06 — Retrospective actions (2026-12-07) | `chore/retro` | Done (713099e) |
| improvement | 07 — Add UI skills | `chore/add-ui-skills` | Done (ec5a699) |
| improvement | 08 — UI direction (Hybrid) | `chore/ui-direction` | Done (5fff9e1) |
| improvement | 09 — Playwright baseline | `chore/playwright-baseline` | Done (59b551a) |
| improvement | 10 — Agile improvement track | `chore/improvement-track` | Done (49ac2f9) |
| improvement | 11 — Impeccable razor detector | `improvement/11-impeccable-razor` | Not started (spec not yet written) |

Improvement rows 01 to 10 were started before the `improvement` folder existed, so they have no spec file; the sha is the branch tip and the branch kept its old `chore/` name.
