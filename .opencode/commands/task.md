---
description: "Stage 1 — write a task card under docs/tasks. May owns this stage."
agent: may
---

Stage 1 — Task.

If `$ARGUMENTS` is empty or does not describe a goal, ask Coulson for the
objective and stop. Do not create a directory, invent a slug, or write a card.

Create a task card for: $ARGUMENTS

1. Read `AGENTS.md` and `Assets/Scripts/AGENTS.md`.
2. Once the goal is known, use a supplied `YYYY-MM-DD-short-name` slug if present.
      Otherwise derive one from today's date and a short kebab-case name based on the goal.
3. Copy `docs/tasks/TASK_TEMPLATE.md` to `docs/tasks/<slug>/task.md` and fill it
   in. State the goal, testable acceptance criteria, explicit non-goals, the
   files in scope, and the verification commands.
4. Set status to `awaiting-plan`.
5. Report the slug and the path to Coulson.

Do not spawn any subagent at this stage. Do not touch code.
