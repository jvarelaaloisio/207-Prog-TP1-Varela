---
description: "Task → plan → critique in one automatic run. Stops at Gate 1 for Coulson's approval."
agent: may
---

Pre-gate pipeline: May → Fitz → Mack → Gate 1, in one run. Do not stop for
Coulson between those steps. He sees one report, at the gate.

The task card status is the pipeline state machine. At the start of every turn,
including after a background agent result, read `docs/tasks/<slug>/task.md` and
act on its status instead of relying on conversation memory.

If `$ARGUMENTS` is empty or does not describe a goal, ask Coulson for the
objective and stop. Do not create a directory, invent a slug, or write a card.

## 1. Task card — status `planning`

1. Read `AGENTS.md` and `Assets/Scripts/AGENTS.md`.
2. Use a supplied `YYYY-MM-DD-short-name` slug if present. Otherwise derive one
   from today's date and a short kebab-case name based on the goal.
3. Copy `docs/tasks/TASK_TEMPLATE.md` to `docs/tasks/<slug>/task.md` and fill it
   in: goal, testable acceptance criteria, explicit non-goals, files in scope,
   and the verification commands.
4. Set status `planning`. Do not report yet.
5. Continue immediately to step 2.

## 2. Plan — `planning` → `planned`

Spawn `fitz` with a self-contained prompt naming the task directory, the files
he owns, the deliverable (`plan.md`), and the project rule files. Do not paste
the task card into the prompt; he reads it himself.

When Fitz reports:

- Verify `plan.md` exists, is non-empty, and contains `## Steps` and
  `## Verification`.
- If the deliverable is missing or partial (for example, he hit his step cap),
  resume the same session once: "Finish plan.md now. Write the deliverable from
  the evidence you already have; no further investigation." Do not restart the
  stage with a fresh session unless the resume also fails.
- If `plan.md` still cannot be produced, stop and report the failure.
- Set status `planned`, then immediately spawn `mack`. Do not report yet.

## 3. Critique — `planned` → `critiquing` → verdict

Set status `critiquing` when you spawn Mack. Prompt: task directory, read-only
boundary, deliverable (`critique.md`), the confirmed scope from the task card,
and an instruction to verify every path, type, GUID and fileID the plan names.

When Mack reports:

- `APPROVE` → set status `critique-approved`. Go to Gate 1.
- `REVISE` → run exactly one revision round:
  1. Resume the same `fitz` session with the critique's required changes and
     the instruction to rewrite `plan.md`. Verify the file changed.
  2. Set status `planned`, then resume the same `mack` session: re-check the
     revised plan and rewrite `critique.md`.
  3. `APPROVE` → `critique-approved`, go to Gate 1.
  4. `REVISE` again → set `critique-revised`, stop, and report.
- Never run more than one revision round. Never implement on `REVISE`.

## 4. Gate 1 — stop

Report to Coulson, in this order:

- slug and task path;
- plan path and step count;
- critique verdict and blocking count, with the critique path;
- claims the plan or critique marked unverified;
- the scope contract: what the plan deliberately does not do.

End with "`/implement` to approve, or send it back." Then stop.

Never spawn `daisy` from this command. No code edits. No commits.
