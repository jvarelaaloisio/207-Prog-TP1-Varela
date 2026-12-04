---
description: "Daisy → Simmons → Enoch in one automatic run. Presents the final diff and audit for Coulson's commit decision."
agent: may
---

Post-gate pipeline: Daisy → Simmons → Enoch, in one run. Do not ask Coulson for
input between those steps. He sees one report, at Gate 2.

Gate check first: `critique.md` must say `APPROVE` and `task.md` status must be
`critique-approved`. Coulson invoking this command is the approval; do not ask
again. If the gate fails, report why and stop.

The task card status is the pipeline state machine. At the start of every turn,
including after a background agent result, read `docs/tasks/<slug>/task.md` and
act on its status.

## 1. Build — `critique-approved` → `implementing`

Set status `implementing`. Spawn `daisy` with: task directory, approved plan,
critique required changes, her write boundary (`Assets/**`), the confirmed scope
constraints from the task card, and the rule that every edit must be saved to
disk before verification.

When Daisy reports:

- Check `git status --short` and `git diff --name-only`. Every changed file must
  be in scope. Report out-of-scope changes; do not revert them.
- If she hit her step cap with unsaved work or an unfinished plan step, resume
  the same session once with the exact remaining work (save, verify, report).
- If a blocker leaves an acceptance criterion unmet, stop and report. Do not
  hand a broken tree to Simmons.
- Otherwise set status `implemented`, then spawn `simmons`. Do not report yet.

## 2. Conventions — `implemented` → `polishing`

Set status `polishing`. Spawn `simmons` with: task directory, convention source
(`Assets/Scripts/AGENTS.md`), write boundary (`Assets/Scripts/**`), and the rule
to defer behavior changes. Remind her that "nothing to apply" is a valid result
when the task changed no scripts.

When Simmons reports:

- If `unity recompile` fails because of her edits, resume the same session once
  to fix the compile error. If it still fails, stop and report.
- Set status `polished`, then spawn `enoch`. Do not report yet.

## 3. Audit — `polished` → `auditing`

Set status `auditing`. Spawn `enoch` with: task directory, read-only boundary,
deliverable (`audit.md`), and the instruction to read Simmons' deferred findings
before forming his own.

When Enoch reports:

- Verify `audit.md` exists and is non-empty. If not, resume the same session
  once: "Write audit.md now from the findings you already have."
- Set status `audited`.
- Go to Gate 2.

## 4. Gate 2 — stop

Present:

- verdict and finding counts by severity, with the audit path;
- the consolidated diff: in-scope and out-of-scope files, from `git status`;
- what could not be verified;
- your own independent check of the agents' claims (compile, console, scene or
  asset state).

End with the decision Coulson has to make: commit, split the commit, or revert
out-of-scope files.

Do not fix anything yourself. Do not commit.
