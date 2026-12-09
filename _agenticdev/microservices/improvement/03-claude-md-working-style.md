# improvement 03 — CLAUDE.md working style

**Status:** Done (c99215c)
**Branch:** `improvement/03-claude-md-working-style`

## Goal
CLAUDE.md says how work is done and stays the same across projects; PROJECT.md says what is built (source: user). `/new-project` stops rewriting CLAUDE.md, and CLAUDE.md gains a neutral, productive working-style section (source: user).

## Scope
- [x] `CLAUDE.md`: add a **Working style** section; reword the `sample-api` line so it reads the same for any project.
- [x] `.claude/skills/new-project/SKILL.md`: write only `_agenticdev/PROJECT.md`; drop the "Rewrite `CLAUDE.md`" step and renumber; description, Rules and confirm step no longer mention writing CLAUDE.md.

## Explicit non-goals
Other CLAUDE.md rules, commands or conventions; `/plan-project` and the spec skills; editing the merged improvement/02 record.

## Files touched
| Path | Change |
|---|---|
| `CLAUDE.md` | Working style section, project-neutral services line |
| `.claude/skills/new-project/SKILL.md` | writes PROJECT.md only |
| `_agenticdev/microservices/improvement/03-claude-md-working-style.md` | this item |
| `_agenticdev/microservices/README.md` | status row |

## Definition of Done
**Automated (required):** `grep -nE "Rewrite .CLAUDE.md|adapted to it|PROJECT\.md. and .CLAUDE" .claude/skills/new-project/SKILL.md` → nothing. `grep -c "^## Working style" CLAUDE.md` → 1. `git diff --stat main...HEAD` → only the Files touched.

**Manual (optional):** read the Working style section in a fresh session.

## Docs affected
`CLAUDE.md` (this item).
