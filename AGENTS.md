# AGENTS.md

Instructions for AI coding agents working in this repository.

## What this is

A Unity package (VPM format, installable through VCC or ALCOM) that adds an in-viewport interface for building VRChat avatars. What the system is meant to do and how it is meant to work is in [Goals~](Goals~/README.md); read the relevant files there before working on a feature.

## Layout

- `package.json`: VPM package manifest
- `Runtime/`: components that live on avatars (`Dab.Runtime` assembly). Must not reference `UnityEditor`.
- `Editor/`: editor tooling, viewport UI and build steps (`Dab.Editor` assembly)
- `Tests/Editor/`: edit-mode tests (`Dab.Tests.Editor` assembly). To run them in a test project, list `com.dab.avatar-builder` under `testables` in its `Packages/manifest.json`.
- `Documentation~/`: how the system works as implemented
- `Goals~/`: how the system is intended to work
- `Tools~/`: development scripts (not part of the installed package)

Folders ending in `~` are ignored by Unity's importer and need no `.meta` files.

## Documentation

Every system and feature is described in its own Markdown file, in two places:

- `Goals~/`: intended behavior and design direction. Write or update the goal file before or while designing a feature.
- `Documentation~/`: the system as implemented, describing exactly how it behaves. Update it in the same commit as the code change it describes.

Rules for both:

- One file per feature, named after the feature (`checks.md`). Related features at the same level are siblings. Paths read like routes (`Goals~/build-pipeline/checks.md`).
- When a feature gains sub-features, it becomes a folder: move `<feature>.md` to `<feature>/README.md` and put the sub-features beside it. When a folder is left with only its `README.md`, move it back to `<feature>.md`. Fix links to moved files in the same commit.
- Folder names are lowercase kebab-case.
- A goal planned for a later stage starts with a `Status: later.` line.
- Each `README.md` describes its feature and links to every sub-feature in its folder.
- Link related features to each other with relative links.
- `Documentation~/` mirrors the folder structure of `Goals~/` where the same feature exists in both.
- Keep goals and documentation separate: `Documentation~/` never describes unbuilt behavior, and `Goals~/` is not where implementation details are recorded.

## Unity specifics

- Target: Unity 2022.3 with the VRChat Avatars SDK `>=3.7.0` (see `package.json`). VRChat is expected to move to Unity 6; avoid APIs that are deprecated or removed in Unity 6 so the package can migrate without rewrites.
- Commit the `.meta` file of every asset and folder. Packages installed by VCC/ALCOM are read-only, and Unity ignores assets without a `.meta` there. When adding a file without Unity running, create its `.meta` with a new random GUID; never copy or reuse a GUID.
- Local development: this repository is the source of truth. Test in a separate Unity project by copying the package into its `Packages/` folder with `Tools~/sync-to-project.sh <project>` (or set `DAB_TEST_PROJECT`), after every change that needs testing. Never symlink or develop inside the test project's copy; Unity writes into it and those changes are overwritten on the next sync.
- If Unity generated `.meta` files in the copy for files that lack one in the repository, the sync lists them; run it with `--pull-metas` to bring them back, then commit them.
- An MCP server for the Unity Editor (`mcp-unity`) may be available for inspecting scenes, reading console logs, recompiling scripts and running tests. It only works while the Editor is open with the test project loaded.

## Versioning

- The version in `package.json` follows semantic versioning.
- It stays at `0.0.1` until the bare minimum works in Unity; `0.1.0` is the first functional release.

## Work tracking

Problems and planned work are tracked in GitHub issues. Reference the issue number in commits and pull requests (`Refs #12`, `Fixes #12`).

## Commits

- One logical change per commit.
- Subject line in the imperative mood, at most 72 characters, no trailing period (`Add blendshape toggle build step`).
- Optional body after a blank line explaining why the change was made.
- Do not commit generated Unity folders (`Library/`, `Temp/`, `Logs/`), local agent files, or secrets.
