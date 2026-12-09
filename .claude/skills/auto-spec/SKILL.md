---
name: auto-spec
description: Run one spec end to end by sequencing /new-spec, /start-spec and /finish-spec. It stops for a human only on open questions, on Plan review `required`, and before pushing main. It only sequences; the three skills hold the procedures.
argument-hint: <service> <NN>
disable-model-invocation: true
allowed-tools:
  - Agent
  - Read
  - Write
  - Edit
  - Glob
  - Grep
  - Bash(git status:*)
  - Bash(git branch:*)
  - Bash(git log:*)
  - Bash(git diff:*)
  - Bash(git rev-parse:*)
  - Bash(git remote:*)
  - Bash(git checkout:*)
  - Bash(git add:*)
  - Bash(git commit:*)
  - Bash(git merge:*)
  - Bash(git push:*)
  - Bash(npm run build:*)
  - Bash(npm run typecheck:*)
  - Bash(npm test:*)
---

Run spec `$ARGUMENTS` (`<service> <NN>`) end to end.

## How a phase runs
The three skills are manual-only, so you cannot invoke them by name. For each phase, Read `.claude/skills/<name>/SKILL.md`, run its injected state commands (the `!` lines) yourself, then follow its Rules and Steps exactly as written, with `<service> <NN>` as its arguments. Do not paraphrase, skip, or add steps; the skill file is the only source of truth.

All phases run in this one session, so a file already read or written here is in context: when a skill step says to read a file you already hold (the spec, the README, PROJECT.md, PLAN.md), use what you have and do not read it again, unless it changed on disk since (a commit, a branch switch, an edit). This includes the spec, which you wrote in phase 1.

## Phases
1. **/new-spec.** Follow `new-spec`.
2. **Gate one, only on open questions.** These checks are mechanical; never skip one on your own judgement. If Open questions is not "None" or a decision is tagged `agent: needs confirmation`: show me the spec path and those items, and stop. Otherwise print one line (path, Covers, Plan review, count of Automated and Manual DoD lines) and go on.
3. **/start-spec.** Follow `start-spec`, up to its plan.
4. **Gate two, only on Plan review `required`.** `required` (also when the line is missing or says anything but `skip`): the plan is the gate; present it for my approval. On no, stop; the branch and spec commit stay. `skip`: print the plan and go on.
5. **/finish-spec.** Follow `finish-spec`, including its confirmation before the push.
6. **Refusals.** If any phase refuses (a `Refused:` line, a failed preflight, or a stop on a Done or ambiguous spec), stop at once. Report which skill refused and why. Never work around it, and never run the next phase.
7. **Close-out.** Print the report from `finish-spec` step 9 unchanged.

## When not to use this
Run the skills by hand, one at a time, when:
- The spec touches more than one service. Split it first (WOW.md: one spec, one service).
- The spec's Definition of Done has a check nobody can actually run. Fix the spec before building.
