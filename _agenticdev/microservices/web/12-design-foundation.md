# web 12 — Design foundation and shell

**Status:** Done (0ca94c7)
**Covers:** Design tokens and fonts, a top bar with a basket count badge, a footer, restyled base controls, and 404 and error pages.
**Plan review:** required

## Goal
The storefront is still the starter template. This lays the Hybrid foundation later web specs build on and reinstates the basket count dropped in web/04. Page content is not redesigned here.

## Depends on
web/11

## Context
- **Today:** `MainLayout.razor` and `NavMenu.razor` render a sidebar; `Routes.razor` has no not-found view; `Error.razor` is the starter page.
- **Today:** `BasketClient` returns line quantities; `Home`, `Basket` and `Checkout` call its changing methods.
- **Decisions:**
  - Tokens (colour, type, shape, motion) are the values in `design/storefront-direction.md` §3, as given: `user`.
  - Tokens are CSS variables; Bootstrap stays, restyled with them: `user`.
  - Young Serif and Hanken Grotesk are self-hosted in `wwwroot`, no CDN: `user`.
  - Top bar replaces the sidebar per the brief §4: `user`.
  - Badge `nav-basket-count` shows the sum of line quantities, hidden at 0: `user`.
  - A scoped state service owns the count, refreshed after every basket change (add, quantity, remove, clear, checkout): `user`.
  - Footer: brand name and the three nav links, no copy: `user`.
  - 404 "Page not found" and error "Something went wrong", each linking to `/`; the starter's Development-mode text goes: `user`.
  - The `.razor` detector extension is a separate `chore/impeccable-razor`: `user`.

## Open questions
None.

## Scope
- [x] Tokens, self-hosted fonts, base styles for headings, buttons, forms and tables.
- [x] Top bar (`nav-basket`, `nav-orders` kept) replacing the sidebar; footer.
- [x] Scoped count state and badge, refreshed from Home, Basket and Checkout.
- [x] 404 view and error page.
- [x] A UI test for the badge; the stale docs below.

## Data model
None.

## Explicit non-goals
- No page content redesign (hero, cards, tables, steppers) and no motion beyond the brief's.
- No dark mode, logo or tagline.

## Tasks
1. Add tokens, fonts and base styles; build the top bar and footer; drop the sidebar styles and script.
2. Add the count state and call its refresh from the basket actions.
3. Add the 404 view and restyle the error page.
4. Add the badge test; fix each section under Docs affected.
5. **Verify and close:** run the Definition of Done, set Status to Done here and in `_agenticdev/microservices/README.md`, commit on the branch, then merge (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Web/wwwroot/` | `app.css` tokens and base styles; `fonts/` |
| `src/EshopClaude.Web/Components/Layout/` | Top bar, footer; sidebar removed |
| `src/EshopClaude.Web/` | `BasketState.cs`, `Program.cs`, pages: count, 404, error |
| `tests/EshopClaude.Tests/Ui/` | Badge test |
| `_agenticdev/` | Docs below; README status |

## Definition of Done
**Automated (required):**
- [x] `dotnet test src/EshopClaude.sln --no-build --filter "FullyQualifiedName~Ui"` → buyer journey and overflow tests pass at 375, 768 and 1280 px; the badge test passes (shows the quantity sum after an add, follows a quantity change, absent after clear).
- [x] `git grep -ohE 'data-testid="[a-z-]+"' -- src/EshopClaude.Web | sort -u` → every id in `ui-redesign-plan.md` §1 plus `nav-basket-count`.
- [x] `git grep -nE "fonts\.(googleapis|gstatic)" -- src/EshopClaude.Web` → no match.
- [x] `git diff main...HEAD -- src/EshopClaude.AppHost src/EshopClaude.Catalog.Api src/EshopClaude.Basket.Api src/EshopClaude.Ordering.Api .impeccable` → empty.

**Manual (optional, demo):**
- Browser: Tab through the top bar → focus ring; `/nope` → 404 view.

## Docs affected
- PROJECT.md §7 (nav line: add the count); PLAN.md 5.1 (nav line).
- `design/storefront-direction.md` §2, §3, §5; `ui-redesign-plan.md` §1, §3.

## References
- PROJECT.md §7, §8; PLAN.md 5.1; `design/storefront-direction.md`; `ui-redesign-plan.md` §1, §3, §6; `web/04`, `web/11`.
