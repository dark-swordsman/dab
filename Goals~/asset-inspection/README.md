# Asset inspection

Avatars arrive in many shapes: custom-made bases with their own toggles, menus, animator layers and components from other tools already built in. Asset inspection reads what is actually on an avatar and its assets, so the tool can work with an existing setup instead of assuming a blank one.

It is used by the [build-pipeline](../build-pipeline/README.md): [checks](../build-pipeline/checks/README.md) and [manual-edits](../build-pipeline/manual-edits/README.md) rely on it to tell what differs, and adopting an existing avatar relies on it to understand what is already there.

## Features

- [state-comparison](state-comparison/README.md): reading an asset's data and comparing it with what the configuration expects
- [pattern-recognition](pattern-recognition/README.md): recognizing known setups on an avatar
- [pattern-reporting](pattern-reporting/README.md): reporting unknown setups as new patterns (later)
