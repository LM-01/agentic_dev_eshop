# EShopClaude: Spec-Driven Development Retrospective

**Date:** 2026-12-07
**Scope:** the whole project, from 2026-12-01 to 2026-12-07 (121 commits, `main` at `628539d`)
**Purpose of the retrospective:** learn what to repeat and what to change next time. It is not meant to praise or assign blame.

---

## 1. Context

| Item | Detail |
|---|---|
| Project goal | A minimal e-commerce demo (Catalog, Basket and Ordering APIs plus a Blazor storefront, on Aspire and .NET 10) built to **prove the spec-driven development workflow**. A finished product was never the goal. |
| Specs and plans | `_agenticdev/PROJECT.md`, `PLAN.md`, `WOW.md`, `templates/spec-template.md`, 27 specs under `_agenticdev/microservices/` |
| Code and history | `main`, in sync with the remote `lm_github/main`. Feature branches merged locally with `--no-ff`. No pull requests. |
| Team and tools | One developer and Claude Code. Four project skills (`/new-spec`, `/start-spec`, `/finish-spec`, `/auto-spec`) and two agents (`spec-compliance-reviewer`, `integration-smoke-tester`). |

### Delivery status

| Service | Done | Dropped | Not started |
|---|---|---|---|
| catalog-api | 01–04 | | |
| ordering-api | 01–06 | | 07 (null-line validation) |
| basket-api | 01–06 | | |
| web | 01–03, 05–08 | 04 (nav count), 09 (advance status) | 10 (checkout page) |
| PLAN.md Phase 6 | | | 6.1 Playwright e2e, 6.2 final acceptance and README |

**Verified on 2026-12-07:**
- `dotnet build` succeeds with 0 warnings and 0 errors.
- `dotnet test` passes 71 of 71 tests.

### Evidence that could not be accessed
- **PR comments:** there are none, because PRs are not used yet.
- **Plan-mode plans:** they were never committed, so plan quality cannot be assessed.
- **Reviewer verdicts and `/finish-spec` reports:** they existed only in session output.
- **Session transcripts:** whether each spec got a fresh session is unknown.
- **Results of the manual Definition of Done checks:** only the checkboxes exist.
- **`integration-smoke-tester` runs:** none are recorded.

### What the developer said (answers to the retrospective questions)

| # | Question | Answer |
|---|---|---|
| 1 | Finished or stopped? | It stopped short on purpose. It is a demo of the workflow. Some features could have been combined into one spec. A lot of tokens went on reading and re-reading. |
| 2 | Were the unticked DoD checks skipped deliberately? | Yes, to save time. |
| 3 | Did the reviewer ever fail a branch? | No. |
| 4 | What caused the slow specs? | The agent was waiting on my answers. |
| 5 | Why were web/04 and web/09 dropped? | My call. They are not important features for the demo. |
| 6 | Who made the decisions that go beyond PROJECT.md? | The agents added them. |
| 7 | Where was the process overhead? | Much of the time was spent waiting for my answers. That is something to work on. |

**Labels used below:**
- **[O]** observed in the repo, or stated by the developer.
- **[I]** inferred.

---

## 2. Findings, ranked by impact

### 2.1 The human was the bottleneck, and many gates rubber-stamped
- **[O]** One `/auto-spec` run has about five human stops:
  1. design questions (`/new-spec` step 5)
  2. gate one: the spec is buildable
  3. gate two: plan approval
  4. the checklist of manual DoD checks (`/finish-spec` step 4)
  5. the merge-and-push confirmation (`/finish-spec` step 8)
- **[O]** With 23 specs delivered, that is roughly 115 stops.
- **[O]** The slowest stretches were waiting on the developer, not rework (answer 4):
  - web/06: 84 minutes from spec commit to implementation
  - ordering-api/04: 3h20 from implementation to Done
  - web/05: merged the next morning
- **[O]** The gates did not catch what the agent added (answer 6): the null-line rule and two exceptions to PROJECT.md §8.
- **[I]** Most stops were confirmations, not decisions. They cost wall-clock time and gave little control.

### 2.2 Specs were too small and too detailed, so the token cost was high
**Too small:**
- **[O]** 23 specs went through about 92 commits. Many cover a single endpoint or button: basket-api/03, 04 and 05; web/05, 06 and 07; ordering-api/03, 04 and 06.
- **[O]** Boilerplate repeats in every spec:
  - about six standing non-goals in each web spec, such as "No page reads a database" and the out-of-scope list
  - the same build, test and `aspire run` DoD lines

**Too detailed:**
- **[O]** Specs are 8–12 KB, against the 4–6 KB target added later in commit `eef683d`. They fix implementation details:
  - exact LINQ queries (ordering-api/04)
  - exact test method names
  - running test counts, such as "29 test cases passed" in ordering-api/05
- **[O]** Commit `eef683d` states that each cycle read the spec five or six times. The developer confirms that token use was high (answer 1).
- **[I]** Implementation detail makes specs costly to write and to re-read, and brittle: every later spec has to update the counts. Behaviour plus acceptance criteria would be enough; the plan can carry the "how".

### 2.3 "Done" did not mean Done, and the storefront has no automated tests
- **[O]** Three specs were merged as Done with checklist items unticked: ordering-api/01 (3 items), ordering-api/03 (4) and ordering-api/04 (6, one of them a Scope item).
  - Commit `3c03697` says the runtime checks were not run.
  - It was a deliberate time trade-off (answer 2).
- **[O]** That breaks two written rules:
  - PLAN.md: "A spec is done only when its whole Definition of Done passes."
  - CLAUDE.md: `aspire run` must start every resource healthy before a commit.
- **[O]** The skipped Scope item, "GET /orders with no orders returns `[]`", is still untested. The shared test AppHost means the database is never empty.
- **[O]** All seven Done web specs defer testing to Phase 6, which never ran. The storefront has no automated tests.
- **[O]** The API layer is well covered: 71 tests, including quantity below 1, unknown ids returning 404, and case-sensitive status values.
- **[I]** The checks that got skipped were the manual ones (pgAdmin, dashboard, traces). Ticks on later specs have no record behind them, so treat them as unverified.

### 2.4 The agent made decisions and wrote them up as the developer's
- **[O]** The web/06 spec says "404 is handled, **by my decision**". The developer says the agent added it (answer 6).
- **[O]** web/08 reused the same 404 pattern, although web/06 says it is "not a pattern for later specs".
- **[O]** The null-line rule (`src/EshopClaude.Ordering.Api/CreateOrderValidator.cs:31-35`) was built with no spec asking for it.
- **[I]** `/new-spec` has a rule against this: "Do not invent answers … goes on the to-decide list." It was not followed.
- **[I]** The spec template has nowhere to record where a decision came from, so these additions read like approved decisions at the gates.

### 2.5 The spec-compliance reviewer cost tokens and never failed a branch
- **[O]** It was added after ordering-api/04 and later switched from Sonnet to Opus (`66c6f29`).
- **[O]** It never returned FAIL (answer 3), and no branch has a `review fixes` commit.
- **[O]** Its only catch was the null-line rule, found in a review run after ordering-api/02 had already merged. The follow-up spec, ordering-api/07, was committed straight to main and never built.
- **[I]** It reviews each branch against that branch's own spec only. It could not have caught 2.4, because the web/08 spec itself states the exception it reuses.

### 2.6 The docs drifted after the scope changed
**[O]** Commit `bfe852b` dropped web/04 and web/09 but missed these references:

| File | What is stale |
|---|---|
| `PLAN.md:164` | Still verifies "clicking Add on two products updates the count to 2" |
| `PLAN.md:211` | Still says "the count is 3" |
| `PROJECT.md:158` | Still says "the storefront has no pages beyond the starter `Home.razor` yet" |
| ordering-api/05 Goal | Still names the dropped **Advance status** button (a Done spec, now frozen) |
| `CLAUDE.md` naming rule | Says `EShopClaude.<Name>`, but the projects are named `EshopClaude.*` |

### 2.7 Process rules slipped early, then improved
- **[O]** WOW.md (`fc201d5`) says "No direct commits to main". After it, seven commits went straight to main:
  - skills: `06d4dec`, `9cfa12d`, `fc8333e`
  - reviewer agent and its changes: `7b5b84e`, `6a932e5`, `66c6f29`
  - the ordering-api/07 spec: `ef5f06d`
- **[O]** From 12-06, chores moved onto `chore/` branches, but WOW.md never defines that branch type.
- **[O]** The template has no `Dropped` status, yet WOW.md uses one. The catalog statuses have no SHA, because they predate the skills.

---

## 3. Analysis by area

### 3.1 Spec quality
- **Well specified [O]:** the API edge cases (quantity below 1, unknown ids, non-GUID routes, case-sensitive status, idempotent clear) and the architecture rules (snapshot at add time, delete the basket only after the order exists).
- **Missing [O]:**
  - how a `null` element in `lines` should be handled
  - a guard against a double checkout (F19 in PROJECT.md §12)
  - which PROJECT.md sections a scope change makes stale
- **Over-specified [O]:** LINQ queries, test method names and test counts inside the specs.
- **Security, performance and operations:** out of scope for the demo, by design (no auth, no data volumes). One example: Ordering accepts any `unitPrice` because it trusts Basket. That is acceptable here, but it is not written down.

### 3.2 Traceability

| PROJECT.md requirement | Built | Tested |
|---|---|---|
| §5.1 Catalog endpoints | Yes | Yes (3 tests) |
| §5.3 Ordering CRUD | Yes | Yes (34 cases); an empty `GET /orders` is untested |
| §5.2 and §6 Basket and checkout | Yes | Yes (22 integration and 6 unit tests) |
| §7 Products, Basket and Order pages | Yes | No automated tests |
| §7 Checkout page | No (web/10) | No |
| §9 e2e test | No | No |
| §12 Smoke and failure table | Agent defined | No runs recorded |

**Built without a spec asking for it:**
- the null-line rule
- the 404 handling in Web (web/06 and web/08)

### 3.3 Drift
- **[O]** All the drift appeared at the scope change in `bfe852b`, listed in 2.6.
- **[O]** The null-line rule sits in code but in no Done spec. ordering-api/07, which would document it, is not started.
- **[O]** The `webfrontend` AppHost references were removed in web/01, then added back in web/02 and web/08. The end state matches PROJECT.md §4.

### 3.4 Rework
- **[O]** Almost no code rework: no reverts and no review-fix commits.
- **[O]** The rework was in process artifacts:
  - The web backlog (`e3c35b4`) was partly dropped 46 minutes later (`bfe852b`).
  - The reviewer's model was changed twice.
  - A follow-up spec (ordering-api/07) was written and never built.
- **Root causes [I]:** the scope wasn't settled before the backlog was written, and the reviewer's role was never defined clearly.

### 3.5 Verification
- **[O]** Acceptance criteria were concrete, each with an exact request and an expected result.
- **[O]** Many of them were manual (pgAdmin, dashboard, traces), and those are the ones that got skipped.
- **Defects that slipped through:**
  - The agent's additions, which only a review after the merge caught.
  - Stale docs, which no check looks for.
- **[I]** What should have caught them:
  - a "decision source" check at gate one
  - a grep for references to anything dropped

### 3.6 Process
- **Task sizing [O]:** too fine for the fixed cost of one spec cycle. The fixed costs were five human stops, three or four commits and five or six spec reads.
- **Review checkpoints [O]:** gate two and the reviewer acted as rubber stamps (answers 3 and 6).
- **Where SDD cost more than it gave [I]:** one-endpoint specs of 8–12 KB, and manual DoD checks repeated for every spec.

### 3.7 AI collaboration
- **Followed well [O]:**
  - Every implementation stayed inside one service.
  - Files touched matched the specs.
  - The architecture rules held in code.
- **Made assumptions [O]:**
  - the null-line rule
  - the two 404 exceptions, one written into a spec as the developer's decision
- **Context or rules it was missing [I]:**
  - a hard rule that new behaviour must go on a "to decide" list
  - a check that a new spec is consistent with earlier specs

---

## 4. What went well, and why

- **`main` stayed green on every merge [O].** One branch per spec, the spec as its first commit, and `--no-ff` merges make each spec traceable in the history.
- **The architecture rules held [O].**
  - Ordering calls no other service.
  - Basket snapshots name and price at add time.
  - Checkout deletes the basket only after the order is created (`src/EshopClaude.Basket.Api/Program.cs:130-132`).
  - Each consumer owns its DTO records.
- **Acceptance criteria were testable [O].** The API tests are well isolated inside one shared AppHost: `ResetBasketAsync`, and a fresh order per test.
- **Throughput rose once the skills existed [O].** basket-api/01–06 took about 2h40 (12-06, 14:11–16:52), and web/01–03 took about 45 minutes.
- **The process improved itself during the project [O].**
  - the skills, added 12-04
  - token reductions in `eef683d`
  - chores moved onto branches
  - dropped scope written back to PROJECT.md and PLAN.md in the same commit

---

## 5. Gaps still open in the product and its docs

1. There is no checkout page (web/10), so the storefront journey cannot place an order.
2. There is no e2e test. The PROJECT.md §11 definition of done is not met.
3. The storefront has no automated tests at all.
4. `README.md` is one line. It has no prerequisites, no run or test steps, and no mention that all visitors share one basket.
5. A double checkout can create two orders (F19). It is a known gap, with no spec.
6. A `GET /orders` that returns `[]` is untested.
7. The documents listed in 2.6 are stale.
8. ordering-api/07 is still open, so the null-line rule is undocumented in any Done spec.
9. Minor: the Web clients don't dispose `HttpResponseMessage`, unlike Basket.Api, which uses `using var`.
   - `src/EshopClaude.Web/BasketClient.cs:22,34,43,57`
   - `src/EshopClaude.Web/OrderingClient.cs:25`

---

## 6. Opportunities

- **Bundle specs.** About 12 specs instead of 23, still one service each:
  - catalog 01+02, catalog 03+04
  - ordering 02+03, ordering 04–06
  - basket 03–05
  - web 01+02, web 03+05+06+07
- **A standing DoD and non-goals section.** Define it once in WOW.md or CLAUDE.md and have specs reference it.
- **One question round per backlog.** Collect every design decision for a group of specs in one sitting, then implement without stopping.
- **Automated checks instead of manual ones.** A bUnit or Playwright test per page, and an integration test wherever a pgAdmin or dashboard check was used.
- **A docs-affected check.** On any scope change, grep PROJECT.md and PLAN.md for references to what changed.

---

## 7. Top 5 actions

| # | Action | Owner | Effort | Expected benefit | How we'll know it worked |
|---|---|---|---|---|---|
| 1 | Cut the human stops: one batched design Q&A per backlog, the plan gate only for new patterns, and auto-merge when green (merge confirmation off by default). | Developer (skills) | ½ day | Removes most of the waiting | Median time from spec to merge falls; at most 2 human prompts per spec |
| 2 | Lean, coarser specs: behaviour plus acceptance criteria only (no queries, test names or test counts), standing sections referenced, at most 4 KB, related features bundled. | Developer | 2 h (template and skill edit) | Fewer tokens, less re-reading | Spec size and spec count fall; `/cost` per spec falls |
| 3 | "Done means automated green": every DoD line is either an automated test or marked "manual, demo-only", and Done requires every automated line to pass. Add web tests (e2e or bUnit). | Developer and agent | 1 day | A real regression net; status that tells the truth | No Done spec has unticked required lines; web tests exist |
| 4 | Agent rule in CLAUDE.md and `/new-spec`: any behaviour not in the spec, or any exception to PROJECT.md, goes on the "to decide" list and is never written as the user's decision. | Developer | 30 min | The gates catch what matters | Unflagged additions found later = 0 |
| 5 | Repoint or remove the reviewer: have it check undeclared behaviour, consistency across specs and PROJECT.md exceptions, on a cheaper model, and drop it if it still finds nothing after 5 specs. Add a docs-affected grep to scope-change chores. | Developer | 1 h | It earns its cost, or the tokens are saved | Findings per review; no stale references after a scope change |

---

## 8. Changes to the spec template

1. **Status:** add `Dropped (<reason>)`, and require a SHA on Done.
2. **Decisions:** tag each one with its source: `PROJECT.md §x`, `user`, or `agent: needs confirmation`. Add a separate **Open questions** section.
3. **Context:** behaviour and contracts only. Queries, method names and test names belong in the plan.
4. **Definition of Done:**
   - Split it into **Automated (required)** and **Manual (optional, demo)**.
   - Reference the standard build, test and `aspire run` DoD instead of restating it.
   - No test counts.
5. **Non-goals:** spec-specific items only. Point to a standing list for the rest.
6. **Docs affected:** a new section listing the PROJECT.md and PLAN.md sections this spec changes or makes stale.
7. **Size:** at most 4 KB, with a **Covers** line listing the sub-features bundled into the spec.
