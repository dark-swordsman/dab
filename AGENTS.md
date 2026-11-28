# AGENTS.md

Instructions for AI coding agents working in this repository.

## What this is

A Unity package (VPM format, installable through VCC or ALCOM) that adds an in-viewport interface for building VRChat avatars. The aim is that building an avatar needs only the Hierarchy, the Project files and the Scene view: options are picked from an overlay in the viewport, like a character customizer in a game, instead of by hand-adding and wiring components.

## Design principles

1. **Stay close to Unity.** Do not build a parallel system on top of Unity. Everything the tool does must map to plain Unity and VRChat SDK operations (GameObjects, components, animator controllers, expression menus and parameters) that a user could inspect or reproduce by hand.
2. **Thin core library.** Core functionality is a small library of simple, single-purpose functions that each perform one ordinary Unity operation. Higher-level features are composed from these, never from hidden state.
3. **Reproducible and reversible builds.** The source of truth is the base avatar (its original model/prefab) plus its configuration. The working avatar in the scene can always be regenerated from those and the changes removed again without leaving traces. Original model and prefab assets are never modified.
4. **Editable build steps.** The build is a visible, ordered list of steps. Users can inspect, reorder, disable or add steps.
5. **Abstract only with a clear line down.** A higher-level abstraction is allowed only when it is obvious which plain Unity operations it performs.

## Build model

Current direction; expected to be refined as development runs into real cases.

- **Incremental by default.** Edits made through the viewport UI apply immediately to the working avatar, touching only what changed, so editing feels like a game's character customizer rather than a build process.
- **Configuration is recorded as it changes.** Every edit updates the avatar's configuration, so the full avatar can be rebuilt from scratch at any time.
- **Steps are checkable.** Each build step can report whether the avatar already matches what it would produce, so the avatar can be verified against its configuration without a full rebuild.
- **Full rebuilds are explicit.** A full build from scratch runs from a manual "Build" button and on upload (on the SDK's upload copy, through its preprocess callback).

## Layout

- `package.json`: VPM package manifest
- `Runtime/`: components that live on avatars (`Dab.Runtime` assembly). Must not reference `UnityEditor`.
- `Editor/`: editor tooling, viewport UI and build steps (`Dab.Editor` assembly)
- `Documentation~/`: package documentation (folders ending in `~` are ignored by Unity's importer)

## Unity specifics

- Target: Unity 2022.3 with the VRChat Avatars SDK `>=3.7.0` (see `package.json`). VRChat is expected to move to Unity 6; avoid APIs that are deprecated or removed in Unity 6 so the package can migrate without rewrites.
- Viewport UI is built with Scene view Overlays (`UnityEditor.Overlays`, UI Toolkit).
- The package itself is static: it contains only code and the fixed assets needed to run. Per-avatar data (configuration and generated assets) lives in the user's project under a root-level folder `Assets/DAB/`, with one subfolder per avatar named `<AvatarName>_<shortId>` (readable, but still unique and stable when the avatar is renamed).
- Commit the `.meta` file of every asset and folder. Packages installed by VCC/ALCOM are read-only, and Unity ignores assets without a `.meta` there. When adding a file without Unity running, create its `.meta` with a new random GUID; never copy or reuse a GUID.
- Local development: clone or symlink this repository into a test project's `Packages/` folder so it loads as an embedded package.
- An MCP server for the Unity Editor (`mcp-unity`) may be available for inspecting scenes, reading console logs, recompiling scripts and running tests. It only works while the Editor is open with the test project loaded.

## Work tracking

Problems and planned work are tracked in GitHub issues. Reference the issue number in commits and pull requests (`Refs #12`, `Fixes #12`).

## Commits

- One logical change per commit.
- Subject line in the imperative mood, at most 72 characters, no trailing period (`Add blendshape toggle build step`).
- Optional body after a blank line explaining why the change was made.
- Do not commit generated Unity folders (`Library/`, `Temp/`, `Logs/`), local agent files, or secrets.
