---
description: "Manual stage — Simmons applies C# conventions. Normally run automatically by /implement."
agent: may
---

Manual conventions stage. `/implement` already runs this; use this command to
re-run or retry it on its own.

Target: $ARGUMENTS

The task status must be `implemented`. If not, report why and stop.

1. Set status `polishing`. Spawn `simmons` with a self-contained prompt naming
   the task directory, the convention source (`Assets/Scripts/AGENTS.md`), her
   write boundary (`Assets/Scripts/**`), and the requirement to defer behavior
   changes. "Nothing to apply" is a valid result.
2. Do not spawn another editing agent while she runs.
3. Read her report. Set status `polished`.
4. Report to Coulson: files touched, conventions applied, deferred findings,
   and compile status.

Do not commit. Do not continue to audit; that is `/audit` or the automatic
`/implement` run.
