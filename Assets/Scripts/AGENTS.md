# Unity C# Conventions — Ships

Scope: `Assets/Scripts/`. The root [`AGENTS.md`](../../AGENTS.md) still applies. When a rule here conflicts with the root file, this file wins for C# under `Assets/Scripts/`.

This is a project-specific template derived from the existing code. Keep it short and update it when the codebase establishes a new pattern.

## Stack assumptions

- Unity **6000.6.0f1**, URP, uGUI, Input System only (`activeInputHandler: 1`).
- Async flows use `UnityEngine.Awaitable`, not UniTask or new coroutines.
- LitMotion **2.0.2** is the tween library (UPM, not vendored).
- Hot paths use `Unity.Collections`, `Unity.Jobs`, `Unity.Mathematics`, and Burst where already established.
- Owned packages: `com.varelaaloisio.core`, `com.jvarelaaloisio.health`, `com.jvarelaaloisio.prefs`.

## Files, namespaces, and assemblies

- There is one runtime assembly per top-level folder: `Core`, `Controllers`, `Management`, `Steering`, `UI`, `Units`, `Utilities`, `Views`. `Core/Editor` is the only editor assembly.
- The namespace normally matches the folder:
  - `Assets/Scripts/Units` → `namespace Units`
  - `Assets/Scripts/Core/Services` → `namespace Core.Services`
- Known exceptions already in the codebase — do not copy them; new code uses the folder-matching namespace:
  - `Core/Attributes` and `Core/Extensions` use `VarelaAloisio.Core.*` (package-owned code).
  - `Core/Steering/ISteering.cs` uses `namespace Controllers`.
  - `UI/InjectMainCameraIntoCanvas.cs` uses the legacy `namespace UIp`.
- Keep new runtime code in the existing assembly for that folder. If a new assembly is unavoidable, give it an explicit `.asmdef` and reference it from the consumer rather than creating a circular dependency.
- Put editor-only code in an `Editor/` folder with an Editor-only asmdef (see `Assets/Scripts/Core/Editor`). Use `#if UNITY_EDITOR` only for small helpers inside runtime files.
- One top-level type per file; the file name matches the type.
- Respect assembly boundaries: `Core` owns contracts, services, steering primitives, collections, and utilities. Feature assemblies (`Controllers`, `Units`, `Views`, `UI`, `Management`, `Utilities`, `Steering`) implement against those contracts. Do not reach into another assembly's internals.
- Do not add the legacy `UIp` namespace to new code; new UI code uses `UI`.

## Naming

| Element | Convention | Example |
|---------|------------|---------|
| Types, methods, properties, events, constants | `PascalCase` | `LevelManager`, `HandleShipSpawned`, `OnPlayerLost` |
| Interfaces | `I` prefix + `PascalCase` | `ILevelManager`, `IShip`, `IUnitsRepository` |
| Serialized inspector fields | `camelCase`, no underscore | `[SerializeField] private float moveForce` |
| Private runtime fields | `_camelCase` | `private bool _isMovementBlocked` |
| Public fields (legacy style) | `camelCase` | `public UnityEvent<ILevelManager> onEnterLevel` |
| Properties | `PascalCase` | `public int LivesLeft { get; private set; }` |
| Locals and parameters | `camelCase` | `float healthLerp`, `Team team` |
| Booleans | predicate/readable names | `isMoving`, `doSpawnPerFrame`, `enableDebug` |

- Prefer `[field: SerializeField] public T Value { get; private set; }` for new inspector-visible properties instead of adding public fields.
- Do not add an `Async` suffix merely for consistency; follow the existing local names (`EnterLevel`, `SpawnFlock`) and keep the return type honest.

## Formatting

- 4 spaces, no tabs. Braces on their own lines.
- Single-statement `if`/`for`/`foreach` bodies may omit braces, matching the existing code. Add braces when the body is multi-line or hard to scan.
- Keep `using` directives at the top: `System.*` first, then Unity, then project namespaces. Remove unused directives.
- Use expression-bodied members for simple one-liners (`=>`); use block bodies when there is more than one statement.
- Prefer `var` when the type is obvious from the right-hand side and explicit types for public APIs, fields, and ambiguous expressions.
- Use `is null` / `is not null` for reference checks, matching the codebase.
- Do not use `?.` or `??` on `UnityEngine.Object` references; Unity's overloaded null check makes those unreliable. They are fine on plain C# objects and cancellation-token sources.
- Preserve the file's existing encoding and line endings. Some files use a UTF-8 BOM; do not re-encode an entire file just to remove it.

## Serialization and the inspector

- Use `[SerializeField] private` for inspector data. Do not add new public fields for serialization.
- Group fields with `[Header]`, `[Space]`, `[Tooltip]`, `[Min]`, and `[Range]` as the existing components do.
- Never rename or remove a serialized field without a migration plan; scenes and prefabs store the field name and will lose the value.
- Cache component references in `Awake` or `Reset`; avoid `GetComponent`, `Find*`, and LINQ in `Update`/`FixedUpdate`.
- Validate serialized references and fail loudly:
  ```csharp
  Debug.LogError($"{name} <color=grey>({nameof(MyType)})</color>: dependency missing.", this);
  gameObject.SetActive(false);
  ```
- Use `Reset()` to auto-wire required local components, following `Ship` and `ShipView`.

## Unity lifecycle and services

- `Awake`: self-setup and service registration. `OnEnable`/`OnDisable`: subscriptions and cancellation. `Start`: cross-object lookups. `OnDestroy`: unregister and dispose.
- Derive from `MacacoBehaviour` when the component needs the service locator; derive from `MonoBehaviourAsync` when it needs a disable cancellation token.
- Always call the base lifecycle method when overriding (`base.Awake()`, `base.OnEnable()`, etc.).
- Use the service locator consistently:
  ```csharp
  Service.Add<IGameManager>(this);
  Service.Remove<IGameManager>();
  if (!Service.TryGet(out IUnitsRepository unitsRepository)) { /* log + fail */ }
  ```
- Subscribe and unsubscribe symmetrically. Unsubscribe before re-subscribing to avoid duplicate handlers.
- Do not use `FindObjectOfType` or scene-wide searches in hot paths; inject or serialize the reference.

## Async

- Prefer `UnityEngine.Awaitable`:
  ```csharp
  await Awaitable.NextFrameAsync();
  await Awaitable.WaitForSecondsAsync(delay);
  ```
- `async void` is common for fire-and-forget flows (`FollowPath`, `Spawn`, `EnterLevel`). Keep it for Unity messages, event handlers, and fire-and-forget work only; return `Task` from new flows that a caller may need to await.
- Pass and honour a `CancellationToken`: `MacacoBehaviour` exposes `DisableCancellationToken`, `MonoBehaviourAsync` exposes `disableCancellationToken`. Check `IsCancellationRequested` after an await before touching Unity objects.
- Never use `.Result` or `.Wait()`.
- Do not introduce UniTask or coroutines for new flows unless an existing library integration requires it.

## Performance and data

- Keep flocking/steering/allocation-sensitive code in the established pattern: native containers, jobs, `float2`/`float3`, and Burst-compatible code.
- Dispose native containers in `OnDisable`/`OnDestroy` and guard with `IsCreated` where the existing code does.
- Avoid per-frame allocations: LINQ, closures, string concatenation, and new collections in `Update`/`FixedUpdate` or job scheduling.
- Reuse existing factories, repositories, and pooling (`Factory<T>`, `UnitsRepository`) instead of ad-hoc `Instantiate`/`Destroy`.
- Put tuning data in serializable nested types or ScriptableObjects under `Assets/Settings`, not in hard-coded constants.

## Logging and failure handling

- Use the established error format so console output stays scannable:
  ```csharp
  Debug.LogError($"{name} <color=grey>({nameof(Type)})</color>: message", this);
  ```
- Fail fast on broken invariants: log once, deactivate the object, or unsubscribe rather than continuing with a null dependency.
- Do not swallow exceptions. Do not add debug spam outside an `enableDebug` flag or `#if UNITY_EDITOR` block.

## Verification before finishing

- Compile: `unity command script recompile`, then `unity command script recompile_status`.
- Console: `unity command console get --level error`; clear it before a verification run with `unity command console clear`.
- Tests (when the test assemblies exist): `unity command test run --mode editmode`, `unity command test run --mode playmode --async-tests true`, then `unity command test status`.
- Report only what was actually run. If the Editor is unavailable, say so instead of claiming success.

## Do not

- Edit `Library/`, `Temp/`, `Logs/`, `Build/`, generated `*.csproj`, or `*.sln`.
- Hand-edit `.meta` files, GUIDs, or scene/prefab YAML. Use Unity CLI asset/scene commands.
- Move, rename, or delete assets with shell commands; use `unity command asset move/rename/delete`.
- Upgrade Unity or packages, switch render pipelines, or change `ProjectSettings/` without an explicit request.
- Add a new dependency without approval.
- Reformat unrelated files or mix a cleanup refactor into a feature change.
