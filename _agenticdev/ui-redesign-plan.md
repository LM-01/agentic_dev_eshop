# UI redesign plan: from flat Blazor to a sales-driven storefront

Status: direction chosen (Hybrid, see `design/storefront-direction.md`). `chore/ui-direction` and `chore/playwright-baseline` are done. No web spec is drafted yet; numbering below is still a proposal.

## 1. Why, and what "done" looks like

The storefront is the Blazor starter template with Bootstrap tables: purple sidebar, `h1` over a table, no add-to-cart feedback, random picsum photos. The goal is a modern, sales-focused shop, **and for you to understand how each design decision is produced** by skills and captured in specs.

Decisions already made (source: `user`):
- **UI-only now, data later.** Web specs only, using existing data (name, description, price, image, basket lines). Categories, ratings, stock, badges, sale prices and a product detail page are a parking lot (section 8), each needing your explicit `PROJECT.md` exception before any spec.
- **Think outside specs, build inside.** Direction work produces documents. Any skill that writes code runs only inside a spec's implement step.
- **Playwright first**, so every redesign spec has an automated safety net.

Constraints that shape every spec:
- Specs are `web/12+` (web/11 is the last existing one), one service (`src/EshopClaude.Web`), at most 4 KB, following `_agenticdev/templates/spec-template.md`.
- Every existing `data-testid` is a contract. Redesign changes markup and CSS, not these hooks. Full list from the code:
  - Layout: `nav-basket`, `nav-orders`.
  - Home: `product-card`, `product-name`, `product-price`, `add-to-cart`.
  - Basket: `basket-empty`, `basket-line`, `basket-line-name`, `basket-line-unit-price`, `basket-line-quantity`, `basket-line-total`, `basket-line-remove`, `basket-total`, `basket-checkout`, `basket-clear`.
  - Checkout: `checkout-empty`, `checkout-line`, `checkout-line-name`, `checkout-line-unit-price`, `checkout-line-quantity`, `checkout-line-total`, `checkout-total`, `checkout-name`, `checkout-email`, `checkout-address`, `checkout-error`, `checkout-submit`.
  - Orders and Order: `orders-empty`, `orders-row`, `order-not-found`, `order-id`, `order-status`, `order-date`, `order-customer`, `order-line`, `order-total`.
  - New in web/12 (user): `nav-basket-count`.
- No new behaviour a spec does not ask for. Anything beyond restyling (for example a free-shipping bar) is a named decision with a source.
- Stale sections go in each spec's Docs affected: `PROJECT.md` §7 ("Grid of cards", sidebar nav) and `PLAN.md` 5.1.

## 2. Which skill does what (so you know why we reach for each)

| Stage | Skill | Use it for | Writes code? |
|---|---|---|---|
| Discover | `impeccable shape` | Interview-style brief for a surface | No |
| Direction | `frontend-design` + `ui-ux-pro-max` (`--design-system`) | Pick the aesthetic, palette, type pairing | No |
| Diverge | `prototype` | 3 to 5 different versions of one piece behind a picker | Throwaway |
| Decompose | `plan-ui-change` + `blazor` | Component tree, render mode, state ownership | **Plan only** (tell it not to implement) |
| Build | `impeccable` (layout, typeset, colorize) | Implement inside a spec | Yes |
| Critique | `impeccable critique` / `audit`, `web-design-guidelines`, `emil-design-eng` | UX review, technical checks, `file:line` lint, feel | No |
| Motion | `animate`, `choreograph`; verify with `interrupt-ui`, `review-animations`, `animation-performance` | Purposeful, interruptible, cheap animation | Yes |
| Harden | `break-ui`, `fix-layout-shift`, `mobile-native`, `impeccable harden/adapt` | Worst-case data, CLS, phone feel | Yes |
| Capture | `impeccable document`, `learn-taste` | `DESIGN.md` from shipped code, corrections become rules | Docs only |

Overlaps to settle once: `impeccable shape` owns *task* discovery, `frontend-design` + `ui-ux-pro-max` own *visual* direction, and `impeccable document` (not `learn-taste`) owns `DESIGN.md`; `learn-taste` feeds corrections into it.

Known friction (verify in the first spec, do not assume):
- impeccable has no Razor awareness. Its design-detector hook may need `.razor` registered as an HTML-engine extension, and `live` may not hot-swap Blazor markup. Test early; fall back to `critique`/`audit` on the running app.
- `plan-ui-change` implements right after planning. Always say "plan only".
- `break-ui` and `prototype` add temporary code (toggle, `/prototypes/...` route). Run them only inside a spec and delete what they add before the merge.
- `ui-ux-pro-max` has no Blazor stack data; use its `--design-system` and `--domain` outputs, not `--stack`.

## 3. Spec series (proposed)

| # | Name | Covers | Lead skills |
|---|---|---|---|
| improvement 07 | `chore/add-ui-skills` | Commit the skills/agents already on this branch, `skills-lock.json` | none |
| improvement 09 | `chore/playwright-baseline` | `Microsoft.Playwright` in the test project, buyer-journey test, viewport and overflow checks, screenshot helper (PROJECT.md §9). Tests only. | blazor |
| improvement 08 | `chore/ui-direction` | `PRODUCT.md` (short: users, tone, mode, pointer to `PROJECT.md`), a design brief, chosen direction. **No code.** | shape, ui-ux-pro-max, frontend-design, prototype |
| web/12 | Design foundation and shell | Tokens (color, type scale, spacing, radius), replace the sidebar with a top bar with basket count badge, restyled buttons and forms, footer, 404/error (the `.razor` detector extension is a separate `improvement/11-impeccable-razor`) | impeccable layout/typeset/colorize |
| web/13 | Storefront home | Hero with value props, product card redesign, loading skeletons, add-to-cart feedback | plan-ui-change, impeccable |
| web/14 | Basket | Line cards, quantity stepper, order summary (no free-shipping bar, decided) | impeccable, emil-design-eng |
| web/15 | Checkout and confirmation | Form polish, inline validation, trust signals, order summary beside the form | impeccable harden/clarify |
| web/16 | Orders and order page | Orders list as cards, short ids, status timeline | impeccable |
| web/17 | Motion pass | Purposeful transitions, add-to-cart animation, reduced motion | animate, choreograph, interrupt-ui, animation-performance |
| web/18 | QA and polish | Worst-case data, CLS, mobile feel, a11y, final audit, `DESIGN.md` | break-ui, fix-layout-shift, mobile-native, audit, document |

Open questions to settle before drafting specs (`agent: needs confirmation`):
1. ~~Playwright as web/12 or a chore?~~ **Decided (user): a chore**, `chore/playwright-baseline`. It runs before `chore/ui-direction`'s successors so every web spec has the safety net.
2. ~~Nav basket count~~ **Decided (user): reinstate it** as a count badge in the top bar, built in web/12 as a named decision.
3. ~~Free-shipping threshold~~ **Decided (user): drop the bar.** No threshold, no shipping promise.
4. ~~Product images~~ **Decided (user): accept picsum for now.** Consistent crop, skeleton and fallback tile only. Real photography stays in the parking lot.
5. ~~Brand name and hero copy~~ **Decided (user): keep "EshopClaude", no tagline, facts-only hero.** The exact hero wording is `agent: needs confirmation` in the brief.
6. **Visual direction.** **Decided (user): Hybrid** (chalk page, white cards, cobalt action, Young Serif names, Hanken Grotesk prices, soft multiply tint on photos). Values are in `design/storefront-direction.md`.

## 4. The loop for every design spec (what you learn)

1. **Spec first** (`/new-spec web NN`): Goal, decisions with sources, `data-testid` contract, Automated DoD.
2. **Direction check**: read `PRODUCT.md` and the brief. Ask: what is this surface's job, and which mode (Operate for shop pages)?
3. **Plan** (`/start-spec`, Plan review `required`): the component plan comes from `plan-ui-change` + `blazor`, plan-only. You approve it.
4. **Implement**: the lead skills write code against the approved plan.
5. **Critique**: run `impeccable critique`, `web-design-guidelines`, and `emil-design-eng` as separate passes. Fix what is material.
6. **Verify**: Playwright test, screenshots at 375, 768 and 1280 px, build, `dotnet test`.
7. **Capture** (`/learn-taste`): turn your corrections into rules. Ask "why did we decide that?" and read the rule's reason.
8. **Close** (`/finish-spec`): spec compliance review, merge `--no-ff`.

## 5. Prompts, in order

Run each in a fresh session unless noted. Replace bracketed parts.

**Housekeeping (this session)**
```
Commit the untracked skills, agents and skills-lock.json on chore/add-ui-skills,
merge to main with --no-ff, and delete the branch. No co-author trailer.
```

**chore/ui-direction (documents only)**
```
Read _agenticdev/PROJECT.md §1 and §7 and the Home, Basket, Checkout, Orders and
Order pages. Run /impeccable shape for the whole storefront. Interview me about
users, what a buyer must feel in the first 5 seconds, and brand tone. Do not
write code. Output a brief, not files, until I approve it.
```
```
Run ui-ux-pro-max: python .claude/skills/ui-ux-pro-max/scripts/search.py
"ecommerce lifestyle accessories modern conversion" --design-system -p "EshopClaude".
Then use frontend-design to propose 3 distinct directions (palette, type pairing,
layout character, one signature detail each) and explain the trade-offs for sales.
Do not pick for me.
```
```
/prototype a product card for the Home grid, x4. Use the real product data and the
existing data-testid values. Isolated route only; I will choose one and you will
delete the prototype surface.
```
```
Write PRODUCT.md (short, links to _agenticdev/PROJECT.md for scope) and record the
chosen direction as a brief in _agenticdev/design/. Mark each choice with its
source (user, or agent: needs confirmation). Do not create DESIGN.md yet.
```

**chore/playwright-baseline**
```
On a new branch chore/playwright-baseline from main: add Microsoft.Playwright to
tests/EshopClaude.Tests, install the browsers, and write the buyer journey (browse,
add, change quantity, checkout, see order) plus a no-horizontal-overflow check at
375, 768 and 1280 px, using AppHostFixture's webfrontend URL and the data-testid
contract. Tests project only; no changes to src/. Then run the standard DoD.
```

**web/12 Design foundation**
```
/new-spec web 12 Design foundation and shell, from the approved direction brief.
List design tokens as decisions, with sources. Keep every data-testid.
```
Then in the implement step:
```
Read PRODUCT.md and the brief. Use blazor for scoped CSS and layout structure.
Use /impeccable typeset, colorize and layout to implement the tokens and the top-bar
shell. Replace the starter sidebar. Do not touch page content yet.
```

**web/13 to 16 (page specs, same shape)**
```
Use plan-ui-change on [Home | Basket | Checkout | Orders] to decompose it into
components. Plan only; do not implement. Show parent/child, parameters, render mode,
state owner.
```
```
Implement the approved plan with /impeccable. Mode: Operate. Keep the data-testid
contract. Show [add-to-cart feedback | quantity stepper | status timeline] as specified,
and nothing else.
```
```
/impeccable critique [page]. Then run /web-design-guidelines on the changed .razor
and .css files. Then use emil-design-eng to review press, hover and focus states.
Give me one ordered list of material fixes, not a rewrite.
```

**web/17 Motion**
```
/find-animation-opportunities src/EshopClaude.Web. Read-only. Reject anything that
does not serve a purpose. Keyboard actions and high-frequency actions stay still.
```
```
/animate the add-to-cart confirmation. Decide first whether it should animate at all,
then purpose, properties, curve, duration, interrupt and exit. CSS only.
```
```
/choreograph the Home product grid entrance. /interrupt-ui on every animation we
added. /animation-performance on anything that drops frames. /review-animations last.
```

**web/18 QA and polish**
```
/break-ui Home, Basket, Checkout and Orders. Report first; I choose what to fix.
Remove the demo toggle before merge.
```
```
/fix-layout-shift audit only, then fix all. Install Playwright tooling in the
scratchpad, not in the repo.
```
```
/mobile-native review the storefront for 100dvh, input zoom, tap highlight, safe-area
and sticky hover problems. /impeccable audit, then /impeccable polish.
```
```
/impeccable document to derive DESIGN.md from the shipped code. Then /learn-taste
and show me proposed rules before writing any.
```

## 6. Automated Definition of Done for design specs

Required: standard DoD (build, `dotnet test --no-build`, `git diff --stat` scoped), plus:
- Playwright buyer-journey test passes (from `chore/playwright-baseline`).
- Overflow check passes at 375, 768 and 1280 px. Known baseline defect (found by `chore/playwright-baseline`): `/basket` and `/orders` overflow at 375 px with the starter tables. `LayoutTests.KnownOverflowAt375` skips them; web/14 removes `"/basket"`, web/16 removes `"/orders"`, and the set must be empty by web/18.
- `git grep` finds every `data-testid` in the contract.
- `git diff main...HEAD -- src/EshopClaude.AppHost src/EshopClaude.Catalog.Api src/EshopClaude.Basket.Api src/EshopClaude.Ordering.Api` is empty.

Manual (optional demo): before/after screenshots at the three widths, `impeccable critique` snapshot, a 20-second screen recording of the add-to-cart flow.

## 7. Risks

- **Skills are React/CSS-biased.** Expect to translate examples to Blazor and scoped CSS. `blazor` is the corrective.
- **Hook and live-mode gaps for `.razor`.** Test in `chore/ui-direction` before depending on them.
- **Random product photos undermine any design.** A good layout will still look wrong. Treat that as the first data-later item.
- **Scope creep.** "Sales-driven" invites badges, ratings and urgency timers. Those need data we do not have; refuse them in specs.
- **4 KB limit.** Each spec lists decisions and the `data-testid` contract, not design prose. The prose lives in the brief and `DESIGN.md`.

## 8. Parking lot: data later (not built, needs your PROJECT.md exception first)

Categories and filtering; search; product detail page with `CatalogClient.GetProductAsync` (the API already has `GET /products/{id}`); badges (New, Best seller); ratings; stock ("only 3 left"); sale and compare-at prices; product-relevant images; image URL on basket lines for thumbnails (Basket contract change). If you want any of these, each becomes a catalog-api or basket-api spec plus an exception recorded in `PROJECT.md`.

## 9. First actions after you approve

1. ~~Commit the skills chore and merge it.~~ Done.
2. ~~`chore/ui-direction`; resolve open questions 2 to 5.~~ Done (this chore).
3. ~~Run `chore/playwright-baseline`.~~ Done. Then draft web/12 with `/new-spec`.
