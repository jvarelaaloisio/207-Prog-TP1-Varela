# Migrate flock services into Root — implementation plan

## Goal

Copy the only flocking service missing from `Assets/Scenes/Root.unity` —
`Controllers.FlockController` — from the `Flock` GameObject in
`Assets/Scenes/Flock testing.unity` into a new child GameObject under the
existing `=== Services ===` container in `Root`. The copy must preserve the
source component's serialized values, must not bring over the non-service
`Views.FlockView`, and must not otherwise change `Flock testing.unity`, code,
packages, or `ProjectSettings`. The lost `camera` reference is accepted and
must not be repaired in this task.

## Approach

Use the Unity Editor's built-in component copy/paste to create one new child
under the existing `=== Services ===` transform in `Root`. Do not hand-edit
scene YAML, do not duplicate the source `Flock` GameObject, and do not add a
prefab or script.

Verified inputs:

- `Assets/Scripts/Controllers/FlockController.cs:16` declares
  `[Service(typeof(IFlockController))]`; the class is
  `Controllers.FlockController` at line 17.
- `Assets/Scripts/Units/ObjectivesRepository.cs:10` also declares
  `[Service(typeof(IObjectivesRepository))]`, but `Root` already has an
  `Objectives Repository` component using script GUID
  `7cc5c36f3e50429db53cf28653702548`
  (`Root.unity:2084200254`, component `2084200256`). It must not be copied
  again.
- In `Flock testing.unity`, the source service is on the `Flock` GameObject
  `1052902290`:
  - Transform `1052902292` (`Flock testing.unity:501-515`)
  - `Controllers.FlockController` `1052902291` (`Flock testing.unity:457-500`)
  - `Views.FlockView` `1052902293` (`Flock testing.unity:516-539`)
- The `FlockController` script GUID is
  `bcda687d390cb2945a7a1d516370e823`
  (`Assets/Scripts/Controllers/FlockController.cs.meta`). The source component
  uses `m_EditorClassIdentifier:
  VarelaAloisio.Ships.Controllers.Runtime::Controllers.FlockController`.
- `FlockView` is not a service: `Assets/Scripts/Views/FlockView.cs:9` has no
  `[Service(...)]` attribute, and its script GUID is
  `e599475345e8a1148a3cd064af2e8812`.
- `Root.unity` currently has `=== Services ===` GameObject `21737130` with
  Transform `21737131`; its children are:
  - `1125715341` — `Units Repository`
  - `188020205` — `Input Utility`
  - `2084200255` — `Objectives Repository`
- `Root.unity` has no occurrence of the `FlockController` script GUID
  `bcda687d390cb2945a7a1d516370e823` before this change, so the new child will
  not duplicate a service type.
- The source `FlockController.camera` value is `{fileID: 961739752}`
  (`Flock testing.unity:474`). `Root.unity` contains no `961739752`, so the
  reference is expected to be lost when the component is moved. This is
  explicitly accepted and excluded from the missing-script check.
- The source `FlockController` also stores `logger` and `gizmo` references to
  `Assets/Settings/Game/Debugger.asset` (GUID
  `e82d9bccf4547774dbc9fdafba6573a5`). Those asset references must survive the
  copy.

## Steps

1. **Record the baseline before editing.**
   - Run `unity console status` and save its output/cursor.
   - Check `git status --short`; the only expected scene change after this
     task is `Assets/Scenes/Root.unity`, plus this plan document. Save or close
     any dirty scene before starting.
   - Do not clear the console; the baseline is needed for the “no new errors”
     comparison.  
     **Maps to:** AC7.

2. **Read the source service from `Assets/Scenes/Flock testing.unity`.**
   - Open `Assets/Scenes/Flock testing.unity` in the Unity Editor.
   - Select the `Flock` GameObject (`1052902290`) and confirm it has the
     Transform, `Controllers.FlockController` (`1052902291`), and
     `Views.FlockView` (`1052902293`).
   - On the `FlockController` component, use the component context menu and
     choose **Copy Component**.
   - Do not copy the GameObject, do not duplicate it, and do not copy
     `FlockView`. Do not save `Flock testing.unity`.  
     **Maps to:** AC1, AC4, AC5.

3. **Create the target child under `=== Services ===` in `Root`.**
   - Open `Assets/Scenes/Root.unity` in the Editor (single-scene mode; if
     prompted to save `Flock testing.unity`, discard changes).
   - Select `=== Services ===` (`21737130`, Transform `21737131`), create an
     empty child, and name it exactly `Flock`.
   - Set its local transform to:
     - position `(0, 0, 0)`
     - rotation `(0, 0, 0, 1)` / identity
     - scale `(1, 1, 1)`
   - Confirm its parent is Transform `21737131`, not the scene root.  
     **Maps to:** AC1, AC2, AC3.

4. **Add and populate exactly one `FlockController` component.**
   - With the new `Flock` child selected, add the `FlockController` component
     (the type from `Assets/Scripts/Controllers/FlockController.cs`).
   - Use **Paste Component Values** on that component to copy the source
     serialized values.
   - Verify the component has script GUID
     `bcda687d390cb2945a7a1d516370e823` and the expected source values,
     including:
     - `logger` and `gizmo` = `Assets/Settings/Game/Debugger.asset`
     - `logTag` = `FlockController`
     - `flockCount` = 1023
     - `separation` = range 1, weight 7
     - `alignment` = range 1, weight 0.5
     - `cohesion` = range 0.5, weight 1
     - `doDrawGridGizmo` enabled
     - `destinationWeight` = 5, `steeringSpeed` = 2, `speed` = 3
     - `expectedUniqueDestinationQuantity` = 20,
       `maxAmountOfBoidsPerObjective` = 25
     - `doSpawnPerFrame` disabled, `spawnsBatchSize` = 30,
       `spawnPeriod` = 0.048
     - `cellSize` = 1.5, `gridMin` = -40, `gridMax` = 40
   - The `camera` field may show `None` or a missing reference. Do not drag
     `Root`'s Main Camera onto it; the lost reference is accepted.  
     **Maps to:** AC1, AC4, AC6.

5. **Confirm the new child has no non-service components.**
   - The complete new child should contain only:
     - `Transform`
     - `Controllers.FlockController`
   - It must not contain `Views.FlockView`, `Controllers.AsteroidsController`,
     `UI.FlockDebugUI`, or any other script.
   - Do not add any child GameObjects under the new `Flock`.  
     **Maps to:** AC3, AC4.

6. **Save only `Root.unity`.**
   - Save `Assets/Scenes/Root.unity`.
   - Close `Flock testing.unity` without saving if it is still open.
   - `git status --short` should show `Root.unity` as the only changed scene;
     `Assets/Scenes/Flock testing.unity` must not be modified.  
     **Maps to:** AC5, AC6.

7. **Inspect the saved hierarchy in `Root`.**
   - `=== Services ===` should have four children: the three existing
     children plus the new `Flock` child.
   - The new child must be a child of Transform `21737131`, with local
     position zero, identity rotation, and unit scale.
   - Under `=== Services ===`, there must be exactly one
     `FlockController` and no `FlockView`.  
     **Maps to:** AC1, AC2, AC3, AC4.

8. **Rebuild and compare the console.**
   - Run `unity recompile`.
   - Run `unity console status` and compare against the baseline from step 1.
   - There must be no compile errors and no new console errors attributable
     to the new child. A missing `camera` object reference is not a
     missing-script error and is excluded by the task.  
     **Maps to:** AC6, AC7.

9. **Confirm the source scene is intact.**
   - Reopen `Assets/Scenes/Flock testing.unity` and confirm the `Flock`
     GameObject still has both `FlockController` and `FlockView`.
   - Alternatively, run
     `git diff --exit-code -- 'Assets/Scenes/Flock testing.unity'`; it must
     report no differences.
   - The scene must still exist at the same path and must not be renamed or
     deleted.  
     **Maps to:** AC5.

## Reuse

- Reuse `Controllers.FlockController` from
  `Assets/Scripts/Controllers/FlockController.cs`; do not create a new
  component, wrapper, prefab, or scene.
- Reuse the existing Unity Editor component copy/paste workflow to preserve
  serialized fields, including the `logger`/`gizmo` references to
  `Assets/Settings/Game/Debugger.asset`.
- Reuse the existing `=== Services ===` GameObject and Transform
  (`21737130` / `21737131`) rather than creating a second services container.
- Reuse the existing `Objectives Repository` in `Root` (`2084200254` /
  `2084200256`); do not copy the source scene's `Objectives Repository`
  (`1071691526` / `1071691527`).
- Reuse the source `FlockController` values from
  `Assets/Scenes/Flock testing.unity:457-500`; do not retype or invent
  defaults.

## Verification

| Acceptance criterion | Evidence |
|---|---|
| AC1 — every source service has a counterpart in Root | Source `Flock` has `FlockController` (`1052902291`); `Root` gains exactly one `Flock` child with script GUID `bcda687d390cb2945a7a1d516370e823`. `ObjectivesRepository` already exists in `Root`. |
| AC2 — child transform is zero/identity/unit | Inspector check of the new child, and read-back of its Transform: position `(0,0,0)`, rotation `(0,0,0,1)`, scale `(1,1,1)`. |
| AC3 — no duplicate service, no re-added ObjectivesRepository | `=== Services ===` has exactly four children; `grep -c 'bcda687d390cb2945a7a1d516370e823' Assets/Scenes/Root.unity` returns `1`; `Objectives Repository` remains at `2084200254` / `2084200256` only. |
| AC4 — copied FlockController child has no FlockView or other non-service | New child has only `Transform` + `FlockController`; `grep 'e599475345e8a1148a3cd064af2e8812' Assets/Scenes/Root.unity` returns no match. |
| AC5 — source scene remains intact | Reopen `Flock testing.unity` and verify `Flock` still has `FlockController` and `FlockView`; `git diff --exit-code -- 'Assets/Scenes/Flock testing.unity'` passes; file still exists at the same path. |
| AC6 — Root opens without new missing-script errors | Open `Assets/Scenes/Root.unity` in the Editor and inspect `=== Services ===`; `unity recompile` then `unity console status`. The known missing `camera` reference is excluded. |
| AC7 — no recompile or new console errors | `unity recompile`; `unity console status` compared with the baseline saved in step 1. |

Additional regression checks:

```bash
git status --short
git diff --exit-code -- 'Assets/Scenes/Flock testing.unity'
grep -c 'bcda687d390cb2945a7a1d516370e823' Assets/Scenes/Root.unity   # expect 1
grep 'e599475345e8a1148a3cd064af2e8812' Assets/Scenes/Root.unity      # expect no match
```

Do not use Play Mode as a pass/fail check for this task: `FlockController`
will use its `camera` in `SpawnFlock`
(`Assets/Scripts/Controllers/FlockController.cs:122-124`) and the camera
re-binding is intentionally deferred.

## Non-goals

- Wiring flocking into `GameManager`, additive scene loading, or game flow.
- Adding flocking content to `Level 1` or `Level 2`.
- Migrating `FlockView`, `AsteroidsController`, or `FlockDebugUI`.
- Re-binding `FlockController.camera` in `Root`.
- Removing, renaming, or deleting `Assets/Scenes/Flock testing.unity`.
- Adding or editing scripts, prefabs, packages, build settings, `.meta` files,
  or `ProjectSettings`.
- Hand-editing scene YAML.

## Open questions

None. The source service set, missing service, target container, source
component values, and accepted lost camera reference are all verified from the
files above.
