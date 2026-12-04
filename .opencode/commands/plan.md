---
description: "Manual stage — Fitz plans a task card. Normally run automatically by /task."
agent: may
---

Manual plan stage. `/task` already runs this; use this command to re-run or
retry planning on its own.

Target: $ARGUMENTS

If the argument names a `docs/tasks/<slug>` directory, use it. Otherwise use the
newest task card whose status is `planning`; say which one you picked.

1. Spawn `fitz` with a self-contained prompt naming the task directory, the
   files it owns, and the required deliverable (`plan.md`).
2. Read the resulting `plan.md`. Check it is non-empty and contains
   `## Steps` and `## Verification`. If it is missing or partial, resume the
   same session once to finish the deliverable.
3. Set the task status to `planned` and report to Coulson: the plan path, the
   step count, and any claims Fitz marked unverified.

Do not spawn anyone else. Do not edit code. Do not continue to critique; that
is `/critique` or the automatic `/task` run.
