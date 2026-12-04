---
description: "Stage 5 — Daisy builds the first version from the approved plan."
agent: may
---

Stage 5 — Implement.

Target: $ARGUMENTS

**Gate check first.** The task must have a `critique.md` with verdict `APPROVE`
and status `critique-approved`. Coulson invoking this command is the approval;
do not ask again. If the gate fails, report why and stop.

1. Spawn `daisy` with a self-contained prompt naming the task directory, the
   approved plan, the critique changes to apply, and the files she owns.
2. Only one editing agent may work in this worktree. Do not spawn anyone else
   while Daisy is running.
3. Read Daisy's report. Set status to `implemented`.
4. Report to Coulson: changed files, verification result, deviations, blockers.

Do not commit. Do not continue to `/polish` until Coulson says so.
