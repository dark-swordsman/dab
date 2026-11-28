# Avatar data

The package itself is static: it contains only code and the fixed assets needed to run.

Per-avatar data (configuration and generated assets) lives in the project under a root-level folder `Assets/DAB/`, with one subfolder per avatar named `<AvatarName>_<shortId>`. The name keeps it readable; the short ID keeps it unique and stable when the avatar is renamed. Each avatar gets a folder rather than a single file, since one avatar may need several files.

## Avatar marker

A small marker component (in `Runtime/`) on the avatar's root holds the avatar's short ID and links it to its data folder. It also marks which avatars are managed by the tool, so the [viewport-ui](../viewport-ui/README.md) can find them.

Used by the [build pipeline](../build-pipeline/README.md).
