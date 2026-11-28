# Goals

How the system is intended to work. Each feature is a Markdown file named after it; a feature with sub-features is a folder whose `README.md` describes it, so paths read like routes (`build-pipeline/checks.md`). For how the system works as currently implemented, see [Documentation~](../Documentation~/README.md).

## Vision

Building a VRChat avatar should need only the Hierarchy, the Project files and the Scene view. Options are picked from an overlay in the viewport, like a character customizer in a game, instead of by hand-adding and wiring components. Changes apply immediately and feel seamless, like a game editor.

## Systems

- [principles](principles.md): rules every feature follows
- [core-library](core-library.md): small functions that each perform one plain Unity operation
- [build-pipeline](build-pipeline/README.md): how configuration turns into a working avatar, incrementally or from scratch
- [asset-inspection](asset-inspection/README.md): reading existing avatars and recognizing known setups
- [avatar-data](avatar-data.md): where per-avatar configuration and generated assets are stored
- [viewport-ui](viewport-ui.md): the in-viewport customizer
- [extensibility](extensibility/README.md): custom steps, macros and manual workflows (later)
