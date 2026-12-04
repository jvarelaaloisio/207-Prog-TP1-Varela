# Task pipeline

Each mission gets one directory here: `docs/tasks/<yyyy-mm-dd-short-name>/`.

## Stages

| Command | Agent | Artifact | Status after |
| --- | --- | --- | --- |
| `/task` | May | `task.md` | `awaiting-plan` |
| `/plan` | Fitz | `plan.md` | `planned` |
| `/critique` | Mack | `critique.md` | `critique-approved` / `critique-revised` |
| — | **Coulson** | human gate | — |
| `/implement` | Daisy | code changes | `implemented` |
| `/polish` | Simmons | convention fixes | `polished` |
| `/audit` | Enoch | `audit.md` | `audited` |

Statuses live in `task.md`. A stage refuses to run if the previous status does
not match. `/implement` additionally requires `APPROVE` in `critique.md`.

## Rules

- Subagents start cold. Every stage prompt names the task directory and the
  exact deliverable; no stage relies on conversation memory.
- Only one editing agent works in the worktree at a time.
- Commit the approved plan and reports with the code. They are decision records.
- Coulson commits; agents leave the tree dirty.
