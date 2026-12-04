---
description: "Manual stage — Enoch audits the final code. Normally run automatically by /implement."
agent: may
---

Manual audit stage. `/implement` already runs this; use this command to re-run
or retry the audit on its own.

Target: $ARGUMENTS

The task status must be `polished`. If not, report why and stop.

1. Set status `auditing`. Spawn `enoch` with a self-contained prompt naming the
   task directory, the read-only boundary, and the required deliverable
   (`audit.md`). Tell him to read Simmons' deferred findings before forming his
   own.
2. Verify `audit.md` is non-empty; resume the same session once if it is
   missing.
3. Set status to `audited`.
4. Report to Coulson: verdict, finding counts by severity, and the audit path.

Present the consolidated diff and `audit.md` to Coulson. Do not fix anything
yourself and do not commit.
