---
description: "Manual stage — Mack critiques a plan. Normally run automatically by /task."
agent: may
---

Manual critique stage. `/task` already runs this; use this command to re-run or
retry a critique on its own.

Target: $ARGUMENTS

If the argument names a `docs/tasks/<slug>` directory, use it. Otherwise use the
newest task whose status is `planned`.

1. Set status `critiquing`. Spawn `mack` with a self-contained prompt naming the
   task directory, its read-only boundary, and the required deliverable
   (`critique.md`).
2. Read `critique.md` and extract the verdict.
3. Set status to `critique-approved` or `critique-revised` accordingly.
4. Report to Coulson: verdict, blocking count, and the critique path.

**Stop here.** If the verdict is `REVISE`, do not implement. Send the critique
back to Fitz only if Coulson asks for a revision round. The human gate is
Coulson invoking `/implement`.
