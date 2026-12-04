---
description: "Stage 7 — Enoch audits the polished code and writes an edge-case report."
agent: may
---

Stage 7 — Edge audit.

Target: $ARGUMENTS

The task status must be `polished`. If not, report why and stop.

1. Spawn `enoch` with a self-contained prompt naming the task directory, the
   read-only boundary, and the required deliverable (`audit.md`). Tell him to
   read Simmons' deferred findings before forming his own.
2. Read `audit.md`. Set status to `audited`.
3. Report to Coulson: verdict, finding counts by severity, and the audit path.

This is the last stage. Present the consolidated diff and `audit.md` to
Coulson. Do not fix anything yourself and do not commit.
