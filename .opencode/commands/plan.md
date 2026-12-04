---
description: "Stage 2 — Fitz turns the task card into a plan."
agent: may
---

Stage 2 — Plan.

Target: $ARGUMENTS

If the argument names a `docs/tasks/<slug>` directory, use it. Otherwise use the
newest task card whose status is `awaiting-plan`; say which one you picked.

1. Spawn `fitz` with a self-contained prompt naming the task directory, the
   files it owns, and the required deliverable (`plan.md`).
2. Read the resulting `plan.md`. Check it is non-empty and contains the
   verification section.
3. Set the task status to `planned` and report to Coulson: the plan path, the
   step count, and any claims Fitz marked unverified.

Do not spawn anyone else. Do not edit code. Do not continue to stage 3.
