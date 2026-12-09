---
name: start-spec
description: Start one spec per WOW.md cycle steps 2-4. Checks the repo is ready, creates the feature branch from main, commits the spec as the first commit, then plans the implementation in plan mode and stops for approval.
argument-hint: <service> <NN>
disable-model-invocation: true
allowed-tools:
  - Read
  - Glob
  - Edit
  - Bash(git status:*)
  - Bash(git branch:*)
  - Bash(git checkout:*)
  - Bash(git add:*)
  - Bash(git commit:*)
---

Repository state at invocation (empty working tree means clean):
- Current branch: !`git branch --show-current`
- Working tree: !`git status --porcelain`

Start spec `$ARGUMENTS` (`<service> <NN>`), following `_agenticdev/WOW.md` cycle steps 2 to 4.

## Rules
- Never push, merge, delete or rewrite anything. Feature branches stay local.
- Never invent a branch name and never ask me for one.
- When you refuse, print `Refused: <check that failed>. Next: <what I should do>` and change nothing.

## Steps
1. **Resolve.** Glob `_agenticdev/microservices/<service>/<NN>-*.md`. Not exactly one match: refuse (next: `/new-spec <service> <NN>`).
2. **Preflight.** Read the spec and `_agenticdev/microservices/README.md`. Refuse if any of these is true:
   - Current branch is not `main` (next: switch to main).
   - Working tree has changes other than the spec file and `_agenticdev/microservices/README.md` (a new spec's status row lives there; next: commit or stash the rest).
   - Any `Depends on` entry (`<service>/NN`) is not Done in the README table (next: finish that spec first).
   - The spec has a missing, empty or placeholder section (italic template text, `<...>` markers, "TBD"; "None" is valid), a Definition of Done line with no command and expected result, Open questions other than "None", or a decision tagged `agent: needs confirmation` (next: run `/new-spec <service> <NN>`).
   - The spec's Status is not `Not started` (Done, or In progress, which means it was already started; next: `/finish-spec <service> <NN>`).
   - The branch from step 3 already exists (`git branch --list <name>`; next: switch to it, or delete it if it is stale).
3. **Branch name.** Apply WOW.md: `feature/<service>-<NN>-<short-name>`, where `<short-name>` is the spec filename without `NN-` and `.md`.
4. **Create the branch** from main: `git checkout -b <branch>`. Uncommitted spec changes come along.
5. **Mark In progress.** On the new branch, Edit the spec's `**Status:**` to `In progress` and this spec's row in `_agenticdev/microservices/README.md` to `In progress`. These are the only edits you make.
6. **Commit the spec** as the branch's first commit: `git add` the spec file and the README (explicit paths), then `git commit` with subject `Spec <service>/<NN> <title>: spec commit before implementation` and a body naming the spec file. Nothing else goes in this commit.
7. **Plan.** Plan review `required` (also when the line is missing or says anything but `skip`): enter plan mode. `skip`: do not enter plan mode; write the plan in your reply. Use the spec as read in step 2 (only the Status line changed since; do not read it again) and plan only its Tasks, bounded by its Explicit non-goals and Files touched. If the plan would touch another service, stop and say the spec needs splitting or fixing (WOW.md step 4).
8. **Stop at the plan.** Present it (for my approval when Plan review is `required`) and end your turn. Implement nothing; that is WOW.md step 5, which I start separately. Print the branch name and commit hash.
