# improvement 02 — Project bootstrap skills

**Status:** Done (ecdc522)
**Branch:** `improvement/02-project-bootstrap-skills`

## Goal
Start a new project from this template in one sitting (source: user). `/new-project <idea>` writes CLAUDE.md and PROJECT.md; `/plan-project` writes WOW.md, PLAN.md and the first spec of each service, so no `_TBD_` is filled by hand.

## Scope
- [x] `.claude/skills/new-project/SKILL.md`: up to 5 questions, then PROJECT.md §1–§10 and the project lines of CLAUDE.md.
- [x] `.claude/skills/plan-project/SKILL.md`: refuses while PROJECT.md has `_TBD_`; writes PLAN.md, adapts WOW.md, drafts the first specs via `/new-spec` backlog mode.
- [x] Both user-invoked only (`disable-model-invocation: true`), no `allowed-tools` (source: user); both confirm before writing and never branch or commit.

## Explicit non-goals
Running the skills on this repo; service code, AppHost or tests; changes to `/new-spec`, `/start-spec`, `/finish-spec`, `/auto-spec`.

## Files touched
| Path | Change |
|---|---|
| `.claude/skills/new-project/SKILL.md` | new skill |
| `.claude/skills/plan-project/SKILL.md` | new skill |
| `_agenticdev/microservices/improvement/02-project-bootstrap-skills.md` | this item |
| `_agenticdev/microservices/README.md` | status row |

## Definition of Done
**Automated (required):** `grep -c "disable-model-invocation: true"` on both SKILL.md → 1 each. `grep -l "allowed-tools"` on both → nothing. `git diff --stat main...HEAD` → only the Files touched.

**Manual (optional):** on a throwaway branch, `/new-project "<idea>"` then `/plan-project`; `grep -n "_TBD_" _agenticdev/PROJECT.md _agenticdev/PLAN.md` → nothing.

## Docs affected
None.
