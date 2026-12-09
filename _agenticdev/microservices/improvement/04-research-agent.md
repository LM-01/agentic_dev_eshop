# improvement 04 — Research agent

**Status:** Done (374321d)
**Branch:** `improvement/04-research-agent`

## Goal
Research any topic (an API, a library, a legal or compliance question) from its primary sources and keep a cited note in the repo that can later become a skill (source: user). `/research <topic>` runs a `researcher` subagent that writes `_research/<slug>/REPORT.md`.

## Scope
- [x] `.claude/agents/researcher.md`: tools WebSearch, WebFetch, Read, Write, Edit, Glob, Grep (no Bash); writes only under `_research/<slug>/`; cites every claim.
- [x] `.claude/skills/research/SKILL.md`: `disable-model-invocation: true`; modes `guide` (≤ ~1,500 words) and `--brief` (≤ ~500 words) (source: user); never branches or commits.
- [x] `_research/README.md`: note index; notes are reference, not scope.
- [x] Notes have skill-ready frontmatter (`name`, `description`) (source: user).
- [x] One CLAUDE.md bullet on `_research/`.

## Explicit non-goals
`/research-to-skill` conversion (later item, source: user); scheduled re-research; running research on this branch; any service, AppHost or test change.

## Files touched
| Path | Change |
|---|---|
| `.claude/agents/researcher.md` | new agent |
| `.claude/skills/research/SKILL.md` | new skill |
| `_research/README.md` | note index |
| `CLAUDE.md` | one Workflow bullet |
| `_agenticdev/microservices/improvement/04-research-agent.md` | this item |
| `_agenticdev/microservices/README.md` | status row |

## Definition of Done
**Automated (required):** `grep -c "disable-model-invocation: true" .claude/skills/research/SKILL.md` → 1. `grep "^tools:" .claude/agents/researcher.md` → no `Bash`. `git diff --stat main...HEAD` → only the Files touched.

**Manual (optional):** in a new session, `/research "Stripe Payment Intents API" --focus "webhooks"` and `/research "GDPR data retention for user logs" --brief`; each REPORT.md has every section, official source URLs, and is under its cap.

## Docs affected
`CLAUDE.md` (one bullet).
