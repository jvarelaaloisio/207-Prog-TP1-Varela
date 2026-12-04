# Audit — Migrate flock services into Root

- **Date:** 2026-12-04
- **Auditor:** Enoch (edge-auditor)
- **Scope:** final code, post-Simmons conventions pass
- **Verdict:** **PASS WITH NOTES**
- **Counts:** 0 blocker / 2 major / 2 minor / 4 note

The in-scope scene change is correct. Two out-of-scope file modifications need a
decision before commit, and the deferred null-`camera` failure is silent rather
than loud.

## Findings

| # | Severity | Location | Failing scenario | Repro / evidence | Suggested fix |
|---|---|---|---|---|---|
| 1 | **major** | `ProjectSettings/EditorBuildSettings.asset:8-22` | Out-of-scope build-config change: scenes 0-3 (`Root`, `UI`, `Level 1`, `Level 2`) enabled, `Flock testing` disabled. Contradicts the task's exclusion of `ProjectSettings/` (`task.md:45`, `plan.md:214`) and makes `AGENTS.md:58-60` ("Flock testing — currently the only scene enabled in Build Settings") false. Also changes the console baseline: the pre-existing `Scene 'UI' couldn't be loaded` error is almost certainly *caused* by `UI` being disabled, since `GameManager.cs:54` loads `uiName` by name and `SceneManager.LoadSceneAsync(string, …)` resolves only against Build Settings. Enabling `UI` therefore likely *fixes* the baseline error, which invalidates Simmons' "no new errors vs baseline" comparison. Builds now boot at `Root` instead of `Flock testing`. | Compare `EditorBuildSettings.asset` `m_Scenes` against `AGENTS.md:46-60`; `Root.unity:713-715` shows `uiName: UI`, `level1Name: Level 1`, `level2Name: Level 2`. | Revert the file unless Coulson explicitly accepts the build-config change; if accepted, update the AGENTS scene table and decision log. |
| 2 | **major** | `Assets/UI/Fonts/Scifi Adventure SDF.asset` | Out-of-scope modified asset with no task justification. It is a TMP font asset (`m_Version: 1.1.0`, two atlas entries, `m_SourceFontFileGUID` present), i.e. a serialization resave triggered by opening/saving Root, not an intentional content change. | `git diff --stat` shows it dirty; grep of the asset shows unchanged identity fields (`m_Name: Scifi Adventure SDF`, `m_Version: 1.1.0`, `m_AtlasPopulationMode: 1`). | Discard (`git checkout --`) after confirming no other session's intentional change. Unconfirmed that the discard is lossless. |
| 3 | **minor** | `FlockController.cs:122-124`, `Root.unity:997` | The accepted null-`camera` deferral does not throw visibly. `SpawnFlock` is `async Task`; `camera.ViewportToWorldPoint` is its first statement, so the `NullReferenceException` is captured in the task returned to the discarded `_ = SpawnFlock(...)` (`:86`) and is never observed — no console error. `OnEnable` then resumes at the service-locator loop (`:88-94`) and subscribes to `ObjectivesRepository`. `Update` (`:150-165`) runs every frame with `Flock.Length == 0`: empty grid clear, `GetCompute`/`Steer` scheduled with 0 iterations. Net effect: silent per-frame no-op, no boids, no diagnostic. Does not block Play. | Play `Root`: zero boids, no console entry attributable to `FlockController`. | Guard `camera is null` in `SpawnFlock` using the project's `Debug.LogError` format, or bind a camera. Implementation is a later task, not this one. |
| 4 | **minor** | `AGENTS.md:58-60` | Documentation now stale because of finding 1: the table says `Flock testing` is the only enabled scene, which no longer holds. | Compare against `EditorBuildSettings.asset:8-22`. | Update the table (and decision log) if finding 1 is accepted; otherwise reverting finding 1 makes this moot. |
| 5 | **note** | `FlockController.cs:88-94` | Simmons deferred finding 2 (unbounded `Service.TryGet` wait) confirmed, but benign in `Root`: `Root.unity:1065` has an active `ObjectivesRepository` on a scene root, so the loop resolves on the first frame. It would only spin forever in a scene without the repository. | Static trace of `:88-94` plus `Root.unity:1056-1072`. | None for this task. |
| 6 | **note** | `FlockController.cs:169-175` | Simmons deferred finding 3 (per-frame `NativeList<Boid>(64, Allocator.Temp)` never disposed) confirmed, but unreachable here: `doDrawNeighboursGizmo: 0` in `Root.unity:1011`, and `Flock.Length == 0`. Pre-existing, out of scope. | Static trace plus scene value at `Root.unity:1011`. | None for this task. |
| 7 | **note** | `FlockController.cs:42`, `:1-12`, `:57-58`, `:141-145`, `:221`, `:229-264`, `:23-28`, `:51-55` | Simmons findings 4, 5, 6, 7 confirmed by inspection (tooltip says "spawnPerFrame" while field is `doSpawnPerFrame`; style items; serialized bool names; public mutable `NativeList`). All pre-existing; none introduced by this change. | Direct inspection of the cited lines. | None for this task. |
| 8 | **note** | `FlockController.cs:66-85`, `:109-120` | Memory/static-state check: the new Root instance allocates Persistent native containers in `Awake`/`OnEnable` and frees them only in `OnDestroy`. Root is never unloaded, so this is bounded, not a leak; `flockCount: 1023` keeps it small. No static fields were added, so the domain-reload-disabled caveat does not apply. | Static trace of allocation and disposal sites. | None for this task. |

## Acceptance criteria — evidence

| Criterion | Result | Evidence |
|---|---|---|
| Every source `[Service]` object has a counterpart in Root | pass | Source `Flock` has `FlockController`; Root `Root.unity:980-1023` has exactly one `FlockController` (GUID `bcda687d390cb2945a7a1d516370e823` at `:989`). `ObjectivesRepository` already present at `Root.unity:1065`. |
| Child has zero position, identity rotation, unit scale | pass | `Root.unity:973-975`: rotation `{x: -0, y: -0, z: -0, w: 1}` (identity), position `(0,0,0)`, scale `(1,1,1)`. |
| No duplicated service type; `ObjectivesRepository` not re-added | pass | One `FlockController` GUID, one `ObjectivesRepository` GUID (`:1065`) in Root. |
| Copied child contains only the service component | pass | `Root.unity:955-957` lists only `Transform` (`1938715042`) and `FlockController` (`1938715043`); no `FlockView` GUID (searched, no match). |
| `Flock testing.unity` intact | pass | `Flock testing.unity:451` `Flock` GameObject; `:466` `FlockController`; `:525` `FlockView`. |
| Root opens with no new missing-script errors (camera excluded) | pass (static) | Script GUID resolves; serialized fields line up with `FlockController.cs`. |
| Recompile clean, no new console errors | not verified in this session | Requires the Editor; static inspection found no compile-relevant change. |

Copied values match the source exactly except `camera` (`{fileID: 0}` vs `961739752`): compare `Root.unity:992-1023` against `Flock testing.unity:469-500`.

## Unity checklist

- Null serialized references / inspector wiring — **pass with known issue** (`camera: {fileID: 0}`, accepted; runtime consequence is a silent no-spawn, finding 3).
- Scene registered in build profile / `GameManager` name fields — **fail as a task property**: build profile changed unintentionally (finding 1); `Root.unity:713-715` name fields match the scene files.
- Additive-scene coupling and load order — **pass**: no load-flow change; `Root` still loads `UI` and a level additively. Enabling scenes 0-3 makes those loads resolvable.
- Static state surviving disabled domain reload — **pass**: no statics introduced (finding 8).
- Destroyed-object access; coroutine/event lifetime — **pass**: subscription (`:95-96`) and unsubscription (`:102-106`) are symmetric; the cancellation token is checked in the wait loop.
- Input System only — **not verified**: no input API in the diff.
- Physics layers, collision matrix, triggers — **not verified**: none touched.
- Pooling / repeated-instantiation leaks — **not verified**: no instantiation in the diff; spawning writes to native lists only.

## Not verified

- `git diff` / `git status` directly — no shell access in this session, so "only these files changed" and the exact TMP diff shape rest on file content rather than diff output.
- Whether discarding `Assets/UI/Fonts/Scifi Adventure SDF.asset` is lossless.
- `MacacoBehaviour` base lifecycle and `[Service]` registration timing — `Library/PackageCache` is absent from this workspace; `Service.TryGet(IObjectivesRepository)` resolving in Root is inferred from the active component, not package source.
- Play Mode and console output — read-only session, no Editor run.

## Out of scope (noticed, not this task's problem)

- `FlockController` style and design issues listed in finding 7.
- `FlockController.Update` scheduling two jobs every frame even with an empty flock; harmless but wasteful in Root.
- `AGENTS.md` build-order table is the only documentation of build settings; no automated check catches drift.
