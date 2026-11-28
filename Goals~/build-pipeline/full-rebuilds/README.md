# Full rebuilds

A full build from scratch runs every [step](../steps/README.md) against the base avatar. It runs:

- from a manual "Build" button
- on upload, on the VRChat SDK's upload copy, through its preprocess callback

Because [incremental edits](../incremental-edits/README.md) keep the scene avatar built at all times, the upload build should produce the same avatar that is shown in the scene, apart from [upload-only steps](../upload-only-steps/README.md).
