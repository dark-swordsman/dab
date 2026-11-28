# Avatar data

The package itself is static: it contains only code and the fixed assets needed to run.

Per-avatar data (configuration and generated assets) lives in the project under a root-level folder `Assets/DAB/`, with one subfolder per avatar named `<AvatarName>_<shortId>`. The name keeps it readable; the short ID keeps it unique and stable when the avatar is renamed. Each avatar gets a folder rather than a single file, since one avatar may need several files.

Used by the [build pipeline](../build-pipeline/README.md).
