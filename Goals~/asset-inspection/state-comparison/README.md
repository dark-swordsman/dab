# State comparison

Reads the current data of an asset (a GameObject and its components, an animator controller, an expression menu or parameter list, a material) and compares it with what the avatar's configuration expects. The result says whether the asset matches and, if not, exactly what differs, so only the needed changes are made.

Built on read-only [core-library](../../core-library/README.md) functions. Used by [checks](../../build-pipeline/checks/README.md).
