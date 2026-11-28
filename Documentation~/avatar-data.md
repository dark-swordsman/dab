# Avatar data

Goal: [avatar-data](../Goals~/avatar-data.md).

## Avatar marker

`DabAvatar` (`Runtime/DabAvatar.cs`, menu **Add Component > DAB > DAB Avatar**) marks an avatar as managed by DAB.

- One per GameObject (`DisallowMultipleComponent`), placed on the avatar root.
- Holds `ShortId`: 8 lowercase hexadecimal characters, assigned when the component is added in the editor and never changed afterwards. `EnsureShortId()` assigns one if it is empty.
- Implements the VRChat SDK's `IEditorOnly`, so the SDK removes it from the avatar on upload.

Per-avatar data folders are not created yet.
