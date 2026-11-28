# Viewport UI

Goal: [viewport-ui](../Goals~/viewport-ui.md).

## Avatar overlay

A Scene view overlay titled **DAB** (`Editor/AvatarOverlay.cs`, overlay ID `dab-avatar-overlay`).

- Visible only while the active selection is an avatar or a child of one (a GameObject with a VRChat avatar descriptor on it or above it).
- Shows the avatar's name, and "Managed by DAB" or "Not managed by DAB" depending on whether the avatar root has an [avatar marker](avatar-data.md#avatar-marker).
- Updates when the selection changes.

It can be toggled from the Scene view's Overlays menu like any other overlay.
