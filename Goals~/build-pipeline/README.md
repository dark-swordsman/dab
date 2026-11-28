# Build pipeline

How an avatar's configuration turns into the working avatar. Current direction; expected to be refined as development runs into real cases.

Every edit updates the avatar's configuration (stored as described in [avatar-data](../avatar-data.md)), which is the source of truth together with the base avatar. The full avatar can therefore be rebuilt from the base avatar at any time.

## Features

- [steps](steps.md): the ordered, editable list of build steps
- [incremental-edits](incremental-edits.md): applying only what changed, immediately
- [checks](checks.md): verifying the avatar against its configuration without rebuilding
- [full-rebuilds](full-rebuilds.md): building from scratch, on demand and on upload
- [upload-only-steps](upload-only-steps.md): steps that run only on upload, such as optimization
- [manual-edits](manual-edits.md): handling changes made outside the tool
- [reversibility](reversibility.md): removing changes cleanly
