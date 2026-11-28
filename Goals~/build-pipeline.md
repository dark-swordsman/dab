# Build pipeline

How an avatar's configuration turns into the working avatar. Current direction; expected to be refined as development runs into real cases.

## Steps

The build is an ordered list of steps, each composed from [core library](core-library.md) functions. Steps can be inspected, reordered, disabled and extended.

## Incremental edits

Edits made through the [viewport UI](viewport-ui.md) apply immediately to the working avatar, touching only what changed, so editing feels like a game's character customizer rather than a build process. If an avatar is already built and something is added, only that addition runs.

## Configuration as source of truth

Every edit also updates the avatar's configuration (stored as described in [Avatar data](avatar-data.md)), so the full avatar can be rebuilt from the base avatar at any time.

## Checks

Each step can report whether the avatar already matches what it would produce. This verifies the avatar against its configuration without a full rebuild.

## Full rebuilds

A full build from scratch runs:

- from a manual "Build" button
- on upload, on the VRChat SDK's upload copy, through its preprocess callback

## Reversibility

Changes can be removed cleanly. Original model and prefab assets are never modified.
