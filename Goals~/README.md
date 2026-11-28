# Goals

How the system is intended to work. Each file describes one system or feature; folders group related features as they grow. For how the system works as currently implemented, see [Documentation~](../Documentation~/README.md).

## Vision

Building a VRChat avatar should need only the Hierarchy, the Project files and the Scene view. Options are picked from an overlay in the viewport, like a character customizer in a game, instead of by hand-adding and wiring components. Changes apply immediately and feel seamless, like a game editor.

## Systems

- [Principles](principles.md): rules every feature follows
- [Core library](core-library.md): small functions that each perform one plain Unity operation
- [Build pipeline](build-pipeline.md): how configuration turns into a working avatar, incrementally or from scratch
- [Avatar data](avatar-data.md): where per-avatar configuration and generated assets are stored
- [Viewport UI](viewport-ui.md): the in-viewport customizer
