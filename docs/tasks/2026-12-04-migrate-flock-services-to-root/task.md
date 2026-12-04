# Migrate flock services into Root

- **Status:** audited
- **Date:** 2026-12-04
- **Slug:** 2026-12-04-migrate-flock-services-to-root
- **Orchestrator:** May
- **Assignees:** Fitz → Mack → Daisy → Simmons → Enoch

## Goal

Copy the flocking services from the `Flock testing` sandbox into `Root`'s
service container, so the flocking system can be wired into the game later.
`Root` is the only target scene. This task changes scene content only; scene
loading and game flow are out of scope.

## Acceptance criteria

- [ ] Every GameObject in `Flock testing.unity` whose script carries a
      `[Service(...)]` class attribute has a counterpart under the
      `=== Services ===` GameObject in `Root.unity`.
- [ ] Each copied service is its own child GameObject of `=== Services ===`,
      with local position `(0,0,0)`, identity rotation, and scale `(1,1,1)`.
- [ ] No service type is duplicated under `=== Services ===`.
      `ObjectivesRepository` already exists in `Root` and must not be added
      again.
- [ ] The copied `FlockController` child contains only the flock service
      component (no `FlockView`, no non-service sibling components).
- [ ] `Flock testing.unity` still contains all of its service GameObjects and
      the scene is not deleted or renamed.
- [ ] `Root.unity` opens with no missing-script errors attributable to the new
      child. The known lost `camera` reference is explicitly excluded from this
      check.
- [ ] `unity recompile` reports no errors, and `unity console status` shows no
      new errors versus the pre-change baseline.

## Non-goals

- Adding flocking to the `GameManager` load flow or any additive-scene loading.
- Adding flocking content to `Level 1` or `Level 2`.
- Migrating non-service flocking components (`FlockView`,
  `AsteroidsController`, `FlockDebugUI`).
- Re-binding `FlockController.camera` in Root; the missing reference is accepted
  and will be fixed in a later task.
- Removing, renaming, or deleting `Flock testing.unity`.
- Changing scripts, packages, `ProjectSettings`, or build settings.

## Files in scope

- `Assets/Scenes/Root.unity` — edit: add the missing service children.
- `Assets/Scenes/Flock testing.unity` — read-only source; must not change.
- `Assets/Scripts/Controllers/FlockController.cs` — read-only reference for
  serialized fields.

## Out of scope

- `Assets/Scripts/**` edits (no code change is expected for this task).
- `Packages/`, `ProjectSettings/`, `*.meta` hand-edits.
- `Assets/Scenes/Level 1.unity`, `Assets/Scenes/Level 2.unity`.

## Verification

- `unity recompile`
- `unity console status`
- Open `Root.unity` in the Editor and inspect `=== Services ===`.
- Open `Flock testing.unity` and confirm its services are intact.

## Notes

Evidence gathered during task creation:

- `[Service]` classes in `Assets/Scripts`:
  `Controllers.FlockController` (`FlockController.cs:16`,
  `[Service(typeof(IFlockController))]`) and `Units.ObjectivesRepository`
  (`ObjectivesRepository.cs:10`, `[Service(typeof(IObjectivesRepository))]`).
- In `Flock testing.unity`, `FlockController` is on the `Flock` GameObject,
  which also hosts `Views.FlockView`. `FlockView` is not a service.
- `Root.unity` already has `Input Utility`, `Units Repository`, and
  `Objectives Repository` under `=== Services ===`. Only `FlockController`
  is missing.
- `FlockController` has a serialized `camera` reference to the `Flock testing`
  Main Camera (`fileID: 961739752`). That fileID does not exist in `Root`.
  Coulson confirmed the lost reference is acceptable and will be repaired in a
  later task; do not re-bind it here.
- `Flock testing.unity` also contains `AsteroidsController` and
  `FlockDebugUI`, neither of which has a `[Service]` attribute.

Scope confirmation from Coulson (2026-12-04): `Root` is the only target scene.
`FlockView` must not be transferred. The lost camera reference is deferred to a
later task.

## Implementation notes (Daisy, 2026-12-04)

- `Assets/Scenes/Root.unity` saved with `/=== Services ===/Flock` containing
  only `Transform` + `Controllers.FlockController`; transform is identity with
  zero position and unit scale. `camera` is null. No `FlockView` GUID in Root.
- Procedural deviation: used Unity CLI commands (`gameobject create`,
  `component add`, `component set_field`) instead of Editor copy/paste. All
  serialized values were read back and matched the source component.
- Saving Root also migrated three `LitMotionAnimation` components to the
  current serialization (`autoPlayMode` + `version` fields). `playOnAwake`
  values were preserved (`0`, `1`, `1`).
- Verification: `unity recompile` reported no errors; console has the known
  pre-existing `Scene 'UI' couldn't be loaded` error plus one CLI misuse error
  (`No command named 'scene status'`). No new errors attributable to the scene
  change. `compilationFailed: false`.
- `Assets/Scenes/Flock testing.unity` is not in `git diff`; both
  `FlockController` and `FlockView` GUIDs are still present in it.
- Unexpected out-of-scope modifications found after the session, not made
  intentionally: `Assets/UI/Fonts/Scifi Adventure SDF.asset` (TMP asset
  reserialization) and `ProjectSettings/EditorBuildSettings.asset` (scenes
  0-3 enabled, `Flock testing` disabled). Left untouched for Coulson to
  review.

## Conventions pass (Simmons, 2026-12-04)

No files touched. This task has no script changes, so there was nothing to
apply. `unity recompile` produced no errors.

Deferred findings — pre-existing issues in the script that owns the copied
service, none introduced by this task:

1. `Assets/Scripts/Controllers/FlockController.cs:124` — `SpawnFlock` calls
   `camera.ViewportToWorldPoint(...)`. In `Root` the field is null by design
   for this task, so enabling the service will throw. Camera re-bind is
   deferred to a later task; this is the known consequence.
2. `FlockController.cs:88-94` — `OnEnable` polls `Service.TryGet` in an
   unbounded `while` loop (no timeout). Resolves in `Root` because
   `ObjectivesRepository` exists, but it can wait forever if missing.
3. `FlockController.cs:169-175` — a `NativeList<Boid>(64, Allocator.Temp)` is
   created per boid per frame under `doDrawNeighboursGizmo` and never
   disposed.
4. `FlockController.cs:42` — tooltip says "spawnPerFrame"; field is
   `doSpawnPerFrame`.
5. Style, deliberately not applied (unrelated file): using order
   (`FlockController.cs:1-12`), malformed XML doc
   (`:57-58`), initializer indentation (`:141-145`), `new float3()`
   (`:221`), `#region` inside a method and spacing (`:229-264`).
6. `FlockController.cs:23-28` — serialized booleans do not follow predicate
   naming; renaming would break serialized values, so out of scope.
7. `FlockController.cs:51-55` — `Flock` exposes a mutable `NativeList<Boid>`
   publicly (design smell, not a convention rule).
