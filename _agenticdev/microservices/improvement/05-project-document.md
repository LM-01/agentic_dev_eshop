# improvement 05 — Project document

**Status:** Done (7485e2b)
**Branch:** `improvement/05-project-document`

## Goal
Record the Data Vault scope that `/new-project` produced, so `/plan-project` and the first specs have a committed source (source: user). Data Vault is Lightning-wallet sign-in (LNURL-auth) over folder and file storage, deployed to Vercel.

## Scope
- [x] `_agenticdev/PROJECT.md`: §1–§10 filled with no `_TBD_` left, plus §11 Decision log (D-01–D-12) and Open questions.

## Explicit non-goals
The sign-in UX review (D-12, later); the CLAUDE.md "no volumes" wording (open question); PLAN.md and specs (`/plan-project`); any code.

## Files touched
| Path | Change |
|---|---|
| `_agenticdev/PROJECT.md` | Data Vault project document |
| `_agenticdev/microservices/improvement/05-project-document.md` | this item |
| `_agenticdev/microservices/README.md` | status row |

## Definition of Done
**Automated (required):** `grep -c "_TBD_" _agenticdev/PROJECT.md` → 0. `git diff --stat main...HEAD` → only the Files touched. This item is docs-only, so it has no build or test line.

**Manual (optional):** None.

## Docs affected
`PROJECT.md` (this item).
