# AGENTS.md — Ships Unity

> **IMPORTANT: Keep this file up-to-date.** When build paths, integration targets, or the ecosystem layout change, update this document. An outdated AGENTS.md is worse than none.

## Project Overview

| Item | Value |
|------|-------|
| Unity editor | **6000.6.0f1** (`ProjectSettings/ProjectVersion.txt`) |
| Language | C# |
| Remote | `origin` → `https://github.com/jvarelaaloisio/207-Prog-TP1-Varela.git` |

## Packages and Dependencies

**Source of truth:** `Packages/manifest.json` and `Packages/packages-lock.json`. `Library/PackageCache/` is generated and read-only. Change packages through `unity command package add/remove --confirm`, not by hand-editing the manifest.

### Owned packages (Varela Aloisio)

| Package | Version | Source | Direct | Notes |
|---------|---------|--------|--------|-------|
| `com.jvarelaaloisio.health` | `1.0.3` | openUPM registry | Yes | Provides `VarelaAloisio.HealthSystem.Runtime.dll`; referenced by `VarelaAloisio.Ships.Core.Runtime` and `VarelaAloisio.Ships.Controllers.Runtime` asmdefs. |
| `com.varelaaloisio.core` | Git URL, resolved `0.1.3-beta` | Git (`https://github.com/jvarelaaloisio/Core-UnityPackage.git`, revision `c88f4a76e86c…`) | Yes | Provides `VarelaAloisio.Core` (`MacacoBehaviour`, `Service`, attributes, extensions) used across `Assets/Scripts`. |
| `com.jvarelaaloisio.prefs` | `0.0.1` | openUPM registry | No (depth 1) | Pulled in by `com.varelaaloisio.core`; not listed directly in `manifest.json`. |

### Custom registry

`openUPM` — `https://package.openupm.com`, configured in `Packages/manifest.json` with scopes:

- `com.jvarelaaloisio`
- `com.annulusgames.lit-motion`
- `com.annulusgames.lit-motion.animation`

### Third-party packages from custom registries

| Package | Version | Notes |
|---------|---------|-------|
| `com.annulusgames.lit-motion` | `2.0.2` | `LMotion` / `MotionHandle` API used by `Assets/Scripts/UI/Navigator.cs` and `Assets/Scripts/UI/LifeBar.cs`. |
| `com.annulusgames.lit-motion.animation` | `2.0.2` | `LitMotionAnimation` component used by `Root`, `Level 1`, and `Level 2` scenes. Serialized component GUIDs match the package, so scenes keep their references. |

### Vendored, not UPM

`Assets/Plugins/Wingman` is vendored code, and `Assets/Plugins` also contains third-party art/asset packs (`DeepSpaceSkyboxPack`, `StarSparrow`, `ThrusterVfx`, `TextMesh Pro`). These are not managed by UPM; do not move, delete, or upgrade them unless the task explicitly requires it.

### Runtime modes

- `Root` is the entry scene; `GameManager` loads `UI` and the current level additively by name.
- Input System only (`activeInputHandler: 1`); the legacy `Input` API is unavailable.
- Enter Play Mode has **domain reload and scene reload disabled** (`EditorSettings.asset`: `m_EnterPlayModeOptionsEnabled: 1`, `m_EnterPlayModeOptions: 3`). Static state and the open scene survive between play sessions, so use unity 6 new attributes to reset static variables and asume variables without them won't be reset.

### Scenes (build order)

| Build index | Scene | Path | Role |
|-------------|-------|------|------|
| 0 | Root | `Assets/Scenes/Root.unity` | Entry scene: `GameManager`, `InputUtilityService`, `UnitsRepository`, `ObjectivesRepository`, camera and lighting. Loads the other scenes additively. |
| 1 | UI | `Assets/Scenes/UI.unity` | Menu, victory and defeat canvases (`CustomButton`, `InjectMainCameraIntoCanvas`, `Navigator`). Loaded additively by `GameManager`. |
| 2 | Level 1 | `Assets/Scenes/Level 1.unity` | First level: `LevelManager` spawn configuration with LitMotion intro animation. Loaded additively by `GameManager`. |
| 3 | Level 2 | `Assets/Scenes/Level 2.unity` | Second level: `LevelManager` spawn configuration with LitMotion intro animation. Loaded additively by `GameManager`. |
| 4 | Flock testing | `Assets/Scenes/Flock testing.unity` | Flocking sandbox: `AsteroidsController`, `FlockController`, `FlockView`, `FlockDebugUI`. Currently the only scene enabled in Build Settings. |

> `GameManager` references the UI and level scenes by name (`uiName`, `level1Name`, `level2Name` in `Root.unity`). Renaming a scene file requires updating those fields as well as `ProjectSettings/EditorBuildSettings.asset`.

## Repository Structure

```
Assets/			# Unity scenes, scripts, plugins, shaders, resources
├── Art			# Anything visual assets (materials, shadergraph, meshes, textures, etc.)
├── Plugins		# External tools and assets. Not owned but usable in the project.
├── Prefabs		# Classic Prefabs folder. Divide subfolders in features and different objects/targets so variants live in the same folder.
├── Scenes		# All scenes for this project. Scenes should not be placed outside of here. Subfolders can be added if multiple scenes live inside the same feature.
├── Scripts		# All C# code lives here.
├── ScriptTemplates	# Folder used by unity to customize context menu.
├── Settings		# Instances of scriptable objects. Input System configuration files, rendering pipeline assets, scene templates. **ScriptableObject C# code cannot be placed here**.
Packages/		# UPM manifest + lockfile (source of truth)
ProjectSettings/
```
---

## Conventions for Agents

### Language & style

- **English** for code, comments, commit messages, and user-visible debug strings unless a feature explicitly requires localization.
- **C# / Unity conventions:** read `Assets/Scripts/AGENTS.md` before changing C# code. It is authoritative for code style, serialization, async, and asmdef rules under `Assets/Scripts/`.
- **Minimize scope** — prefer focused changes; do not refactor unrelated code.

### Unity CLI

Unity CLI **1.3.0** is installed, with `com.unity.pipeline` present for editor automation; optional for agents with Unity Editor access.

### Commit messages

Use one block per feature, named in brackets, with only the subsections that apply:

```
[Feature]
Added:
- ...
Removed:
- ...
Refactored:
- ...
Worked on:
- ...
```

- Prefer broad concepts over file lists; the diff carries the detail.
- Use `Worked on` only for unfinished work that was already added in a previous commit.

---

## Decision Log

| Date | Decision | Rationale |
|------|----------|-----------|
| 2026-12-03 | Moved LitMotion from vendored `Assets/Plugins` to UPM `2.0.2`. | Let the package manager handle updates and dependency resolution; the serialized `LitMotionAnimation` GUID is unchanged, so existing scene references survive. |
| 2026-12-04 | Agent pipeline runs in two automatic bursts: `/task` (May → Fitz → Mack) and `/implement` (Daisy → Simmons → Enoch), with one human gate each. | Removes the per-stage manual handoffs while keeping plan approval and the commit decision with Coulson. The task-card status is the state machine, so a run survives background handoffs and step-capped agents. |

Append new rows when architecture or default paths change.

---

## Key File Index

| Topic | Location |
|-------|----------|
