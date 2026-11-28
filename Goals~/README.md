# Goals

How the system is intended to work. Each folder is one system or feature, described by its `README.md`; sub-features are child folders, so paths read like routes (`build-pipeline/checks`). For how the system works as currently implemented, see [Documentation~](../Documentation~/README.md).

## Vision

Building a VRChat avatar should need only the Hierarchy, the Project files and the Scene view. Options are picked from an overlay in the viewport, like a character customizer in a game, instead of by hand-adding and wiring components. Changes apply immediately and feel seamless, like a game editor.

## Systems

- [principles](principles/README.md): rules every feature follows
- [core-library](core-library/README.md): small functions that each perform one plain Unity operation
- [build-pipeline](build-pipeline/README.md): how configuration turns into a working avatar, incrementally or from scratch
- [asset-inspection](asset-inspection/README.md): reading existing avatars and recognizing known setups
- [avatar-data](avatar-data/README.md): where per-avatar configuration and generated assets are stored
- [viewport-ui](viewport-ui/README.md): the in-viewport customizer
- [extensibility](extensibility/README.md): custom steps, macros and manual workflows (later)
