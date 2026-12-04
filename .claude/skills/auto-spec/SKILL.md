---
name: auto-spec
description: Run one spec end to end by sequencing /new-spec, /start-spec and /finish-spec, with two human gates (spec buildable, plan approved). It only sequences; the three skills hold the procedures.
argument-hint: <service> <NN>
disable-model-invocation: true
allowed-tools:
  - Read
  - Write
  - Edit
  - Glob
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
  - Bash(dotnet build:*)
  - Bash(dotnet test:*)
---

Run spec `$ARGUMENTS` (`<service> <NN>`) end to end.

## How a phase runs
The three skills are manual-only, so you cannot invoke them by name. For each phase, Read `.claude/skills/<name>/SKILL.md`, run its injected state commands (the `!` lines) yourself, then follow its Rules and Steps exactly as written, with `<service> <NN>` as its arguments. Do not paraphrase, skip, or add steps; the skill file is the only source of truth.

## Phases
1. **/new-spec.** Follow `new-spec`.
2. **Gate one.** Read the finished spec and show it to me in full. Ask me to confirm it is buildable. On no, stop; the spec stays as written.
3. **/start-spec.** Follow `start-spec`, up to its plan.
4. **Gate two.** The plan is the gate: present it for my approval. On no, stop; the branch and spec commit stay.
5. **/finish-spec.** Follow `finish-spec`, including its own confirmation before the merge and push.
6. **Refusals.** If any phase refuses (a `Refused:` line, a failed preflight, or a stop on a Done or ambiguous spec), stop at once. Report which skill refused and why. Never work around it, and never run the next phase.
7. **Close-out.** Print the report from `finish-spec` step 8 unchanged.

## When not to use this
Run the skills by hand, one at a time, when:
- The spec introduces a pattern this repository has not built before. The plan needs a closer review than one gate gives.
- The spec touches more than one service. Split it first (WOW.md: one spec, one service).
- The spec's Definition of Done has a check nobody can actually run. Fix the spec before building.
