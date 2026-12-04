---
description: "Stage 3 — Mack checks the plan for over-engineering and hallucinated paths."
agent: may
---

Stage 3 — Critique.

Target: $ARGUMENTS

If the argument names a `docs/tasks/<slug>` directory, use it. Otherwise use the
newest task whose status is `planned`.

1. Spawn `mack` with a self-contained prompt naming the task directory, its
   read-only boundary, and the required deliverable (`critique.md`).
2. Read `critique.md` and extract the verdict.
3. Set status to `critique-approved` or `critique-revised` accordingly.
4. Report to Coulson: verdict, blocking count, and the critique path.

**Stop here.** If the verdict is `REVISE`, do not implement. Send the critique
back to Fitz only if Coulson asks for a revision round. The human gate is
Coulson invoking `/implement`.
