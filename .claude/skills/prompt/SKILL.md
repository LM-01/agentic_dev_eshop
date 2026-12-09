---
name: prompt
description: Turn a vague idea into a sharp, copy-ready prompt (goal, context, requirements, constraints, out of scope, done-when, output format). Asks at most 3 questions when key info is missing, grounds coding prompts in this repo, then offers to run the prompt.
argument-hint: <vague idea>
disable-model-invocation: true
model: haiku
allowed-tools: Read Glob Grep
---

Turn the idea `$ARGUMENTS` into the best prompt possible, ready to copy.

## Rules
- Generate only. Change no files and run nothing before step 7.
- Use only real names. Never invent a path, project, endpoint or spec; if you could not find it, don't cite it.
- Never propose anything `CLAUDE.md` or `_agenticdev/PROJECT.md` puts out of scope (login, identity, payments, deployment, and the PROJECT.md "Out of scope" and "Deliberately left out" lists).

## Steps
1. **Input.** If `$ARGUMENTS` is empty, ask "What do you want the prompt to do?" and stop.
2. **Classify.** Decide whether the idea is a coding/repo task or something else (writing, analysis, research, email, ...).
3. **Ground it (coding only).** `CLAUDE.md` is already in context; don't read it again. Glob/Grep for the services, files and specs (`_agenticdev/microservices/**`) the idea touches, and grep `_agenticdev/PROJECT.md` headings (`^#{1,4} `) to find the relevant section. Read only what you need, by line range. Skip this step for non-code ideas.
4. **Gap check.** A strong prompt needs: goal, audience or executor, inputs, constraints, scope limits, success criteria, output format. If a missing piece would change the result a lot, ask at most 3 numbered questions, each with a suggested default, and stop. Otherwise fill gaps with sensible defaults and record them as assumptions.
5. **Write the prompt.** Use these sections; omit any that don't apply:
   - **Goal:** one or two sentences: the outcome and why it matters.
   - **Context / Role:** what the executor must know, with real file paths and doc sections to read first.
   - **Requirements:** numbered, concrete, testable.
   - **Constraints:** the rules that apply (for this repo: one service per change plus its AppHost registration, TypeScript strict ESM, Hono APIs with `/health`, request/response types owned by each consumer, no shared contracts package, no data volumes).
   - **Out of scope:** what a builder might plausibly add but must not.
   - **Done when:** checks with the exact command or request and the expected result (for code: `npm run build` exits 0, `npm test` passes with every resource healthy, an HTTP request and its expected response).
   - **Output format:** what the executor should return.
   - Coding tasks end with: "Start in plan mode; propose a plan and wait for approval."

   Style: imperative and specific; no filler, flattery or "please"; placeholders like `[TARGET LATENCY]` only when a value truly cannot be inferred; as short as possible while complete.
6. **Deliver.** Print the prompt in a single ```` ```text ```` block containing only the prompt. Below it, at most two lines: `Assumptions: ...`. Then ask: "Run this prompt now?" and end your turn.
7. **Run (only on yes).** Treat the prompt as my request and carry it out in this session, following `CLAUDE.md` and `_agenticdev/WOW.md`. If the prompt says to start in plan mode, enter plan mode first.
