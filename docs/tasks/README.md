# Task pipeline

Each mission gets one directory here: `docs/tasks/<yyyy-mm-dd-short-name>/`.

The pipeline runs in two automatic bursts with one human gate each. May chains
the agents; Coulson approves between the bursts and commits at the end.

## Run 1 — `/task`

| Step | Agent | Artifact | Status after |
| --- | --- | --- | --- |
| 1 | May | `task.md` | `planning` |
| 2 | Fitz | `plan.md` | `planned` |
| 3 | Mack | `critique.md` | `critique-approved` / `critique-revised` |
| 4 | **Coulson — Gate 1** | approve or send back | — |

`/implement` is the approval signal. If Mack says `REVISE`, May runs exactly one
revision round (Fitz rewrites the plan, Mack re-critiques) and then stops.

## Run 2 — `/implement`

| Step | Agent | Artifact | Status after |
| --- | --- | --- | --- |
| 1 | Daisy | code changes | `implemented` |
| 2 | Simmons | convention fixes | `polished` |
| 3 | Enoch | `audit.md` | `audited` |
| 4 | **Coulson — Gate 2** | review diff, commit | — |

## Manual stages

`/plan`, `/critique`, `/polish`, and `/audit` run a single stage for retries and
recovery. Each refuses to run unless the current status matches.

## Statuses

`planning` → `planned` → `critiquing` → `critique-approved` → `implementing` →
`implemented` → `polishing` → `polished` → `auditing` → `audited`

`critique-revised` is terminal: the plan needs Coulson's attention before any
implementation.

## Rules

- The task card status is the pipeline state machine. Every stage sets the
  status before spawning the next agent.
- Subagents start cold. Every prompt names the task directory and the exact
  deliverable; no stage relies on conversation memory.
- Only one editing agent works in the worktree at a time.
- If an agent hits its step cap before writing its artifact, May resumes the
  same session once with a completion instruction. It does not restart the
  stage.
- Commit the approved plan and reports with the code. They are decision records.
- Coulson commits; agents leave the tree dirty.
