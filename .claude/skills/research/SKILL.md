---
name: research
description: Research a topic (an API, library, protocol, legal or compliance question) from primary sources and save a cited note to _research/<slug>/REPORT.md. Default is a technical guide (about 3 pages); --brief gives a 1-page high-level report. Notes are skill-ready for later import.
argument-hint: <topic> [--brief] [--focus "<text>"]
disable-model-invocation: true
---

Research `$ARGUMENTS`.

## Rules
- Write only `_research/<slug>/REPORT.md` (through the `researcher` agent) and `_research/README.md`. Never create a branch, commit, or touch any other path. The user commits notes when they choose.
- Notes are reference material, not scope. Never copy a finding into `_agenticdev/PROJECT.md` or a spec unless the user asks.

## Steps
1. **Parse the arguments.**
   - If `$ARGUMENTS` is empty, ask "What should I research? Add --brief for a 1-page report, --focus \"…\" for what it is for." and stop.
   - Mode: `brief` if `--brief` is present, otherwise `guide`.
   - Focus: the text after `--focus`, if any.
   - Topic: the rest.
   - Slug: the topic in lowercase kebab-case, ASCII only, at most 50 characters (e.g. `stripe-payment-intents-api`).
2. **Check for an existing note.** If `_research/<slug>/REPORT.md` exists, say the note will be updated, not replaced.
3. **Delegate.** Launch the `researcher` agent with the topic, mode, slug and focus. Do the research only through the agent, not in this session.
4. **Index.** In `_research/README.md`, add a row for the note, or update its row if one exists: `| <Topic> | <mode> | <researched date> | [REPORT.md](<slug>/REPORT.md) |`. Keep the rows sorted by topic.
5. **Report.** Print the agent's final reply as it came: the path, the key findings and the open questions.
