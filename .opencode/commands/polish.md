---
description: "Stage 6 — Simmons applies C# conventions without changing behavior."
agent: may
---

Stage 6 — Conventions.

Target: $ARGUMENTS

The task status must be `implemented`. If not, report why and stop.

1. Spawn `simmons` with a self-contained prompt naming the task directory, the
   convention source (`Assets/Scripts/AGENTS.md`), her write boundary
   (`Assets/Scripts/**`), and the requirement to defer behavior changes.
2. Do not spawn another editing agent while she runs.
3. Read her report. Set status to `polished`.
4. Report to Coulson: files touched, conventions applied, deferred findings,
   and compile status.

Do not commit. Do not continue to `/audit` until Coulson says so.
