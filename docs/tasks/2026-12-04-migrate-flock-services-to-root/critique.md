# Critique — Migrate flock services into Root

## 1. Verdict

**APPROVE**

## 2. Verified claims

| Claim | Evidence |
|---|---|
| Task status is `planned`, slug/date/assignees match. | `docs/tasks/2026-12-04-migrate-flock-services-to-root/task.md:3-7` |
| `FlockController` is declared `[Service(typeof(IFlockController))]`. | `Assets/Scripts/Controllers/FlockController.cs:16-17` |
| `ObjectivesRepository` is declared `[Service(typeof(IObjectivesRepository))]`. | `Assets/Scripts/Units/ObjectivesRepository.cs:10-11` |
| These are the only `[Service(typeof(...))]` declarations in `Assets/Scripts`. | `grep` for `Service(typeof(` returned only `FlockController.cs:16` and `ObjectivesRepository.cs:10`. |
| `FlockController` script GUID is `bcda687d390cb2945a7a1d516370e823`. | `Assets/Scripts/Controllers/FlockController.cs.meta:2` |
| `FlockView` has no `[Service]` attribute and is not a service. | `Assets/Scripts/Views/FlockView.cs:9` (plain `MacacoBehaviour`), no `Service` attribute in file. |
| `FlockView` script GUID is `e599475345e8a1148a3cd064af2e8812`. | `Assets/Scripts/Views/FlockView.cs.meta:2` |
| `Flock testing.unity` source `Flock` GameObject is `1052902290` with Transform `1052902292`, `FlockController` `1052902291`, `FlockView` `1052902293`. | `Assets/Scenes/Flock testing.unity:439-539` (GO/components at 447-449, Transform at 501-515, FlockController at 457-500, FlockView at 516-539). |
| Source `FlockController` serialized values match the plan's verification list (logger/gizmo GUID `e82d9bccf4547774dbc9fdafba6573a5`, logTag `FlockController`, flockCount 1023, separation 1/7, alignment 1/0.5, cohesion 0.5/1, gizmo flags, destinationWeight 5, steeringSpeed 2, speed 3, expectedUniqueDestinationQuantity 20, maxAmountOfBoidsPerObjective 25, doSpawnPerFrame 0, spawnsBatchSize 30, spawnPeriod 0.048, cellSize 1.5, gridMin -40, gridMax 40). | `Assets/Scenes/Flock testing.unity:469-500`. |
| Source `camera` reference is `{fileID: 961739752}` and belongs to the Flock testing Main Camera. | `Assets/Scenes/Flock testing.unity:474`; camera component defined at `Assets/Scenes/Flock testing.unity:373-389` (`--- !u!20 &961739752`). |
| `Root.unity` contains no `961739752` and no `FlockController` GUID `bcda687d390cb2945a7a1d516370e823`. | `grep` in `Assets/Scenes/Root.unity` returned no matches for both. |
| `Root.unity` contains no `FlockView` GUID `e599475345e8a1148a3cd064af2e8812`. | `grep` in `Assets/Scenes/Root.unity` returned no matches. |
| `Root.unity` `=== Services ===` is GameObject `21737130` / Transform `21737131`, with children `1125715341` (Units Repository), `188020205` (Input Utility), `2084200255` (Objectives Repository) only. | `Assets/Scenes/Root.unity:122-155`. |
| Root `Objectives Repository` is `2084200254` / `2084200255` / `2084200256` using script GUID `7cc5c36f3e50429db53cf28653702548`. | `Assets/Scenes/Root.unity:941-989` (GUID at 982). |
| Source scene also contains `Objectives Repository` (`1071691526`/`1071691527`) — distinct instance, not to be copied. | `Assets/Scenes/Flock testing.unity:540-588`. |
| Debugger asset referenced by logger/gizmo exists at the expected GUID. | `Assets/Settings/Game/Debugger.asset.meta:2` (`guid: e82d9bccf4547774dbc9fdafba6573a5`); asset exists at `Assets/Settings/Game/Debugger.asset`. |
| `FlockController` uses `camera` in `SpawnFlock` (supports deferred re-bind risk note). | `Assets/Scripts/Controllers/FlockController.cs:122-125` (`camera.ViewportToWorldPoint` at 124). |
| `AsteroidsController` and `FlockDebugUI` have no `[Service]` attribute. | `Assets/Scripts/Controllers/AsteroidsController.cs:11`; `Assets/Scripts/UI/FlockDebugUI.cs:9`. |
| Root scene role/entry-scene description in AGENTS matches task assumptions. | `AGENTS.md:46-60` (Root is entry scene; Flock testing is sandbox). |

## 3. Unverifiable claims

None blocking. All file paths, type names, member names, GUIDs, fileIDs, and line references cited by the plan were opened and confirmed.

One runtime-behavior claim is not provable by static inspection alone but is not a plan defect: Unity Editor "Copy Component" / "Paste Component Values" preserving every serialized field (including nested `Flocking.DataBlock` backing fields) depends on editor behavior. The plan mitigates this with an explicit field-by-field verification list in step 4 and GUID/value checks in steps 7-8.

## 4. Scope cuts

None. Every step maps to at least one acceptance criterion:

- Step 1 (baseline) → AC7.
- Step 2 (copy source component only) → AC1, AC4, AC5.
- Step 3 (create child under `=== Services ===`, reset transform) → AC1, AC2, AC3.
- Step 4 (paste values on single FlockController, keep camera unset) → AC1, AC4, AC6.
- Step 5 (no non-service components) → AC3, AC4.
- Step 6 (save only Root) → AC5, AC6.
- Step 7 (hierarchy inspection) → AC1, AC2, AC3, AC4.
- Step 8 (recompile/console baseline compare) → AC6, AC7.
- Step 9 (source scene intact) → AC5.

No step introduces code, prefab, package, ProjectSettings, or game-flow changes.

## 5. Over-engineering

None. The plan uses the smallest viable approach (Editor component copy/paste into an existing services container) and explicitly avoids YAML hand-editing, prefab creation, script changes, and extra scene cleanup. The verification commands are proportional to the risk.

## 6. Missing risks

Non-blocking, already bounded by the plan/task:

- **Lost camera reference at runtime (accepted/deferred):** `FlockController.SpawnFlock` dereferences `camera` (`Assets/Scripts/Controllers/FlockController.cs:124`). The plan correctly excludes Play Mode from pass/fail and records the deferred camera re-bind (`plan.md:202-205`, `task.md:32,42-44,82-83`). Not a defect for this task.
- **Editor-only workflow:** steps require Unity Editor UI actions plus `unity recompile`/`unity console status`. This matches the scene-content nature of the task and repo guidance (`AGENTS.md:86-88`); no shell/script alternative is claimed.
- **Dirty-scene/save prompt risk:** covered by steps 1, 2, and 6 (do not save Flock testing; save only Root).

No blocking missing risk found.

## 7. Required changes

None.

## Evidence notes (blocking-findings rule)

No blocking findings; therefore no `file:line` blocking citations are required beyond the verification table above.
