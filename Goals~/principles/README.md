# Principles

Rules every feature follows.

1. **Stay close to Unity.** No parallel system on top of Unity. Everything the tool does maps to plain Unity and VRChat SDK operations (GameObjects, components, animator controllers, expression menus and parameters) that can be inspected or reproduced by hand.
2. **Thin core library.** Core functionality is a small library of simple, single-purpose functions that each perform one ordinary Unity operation. Higher-level features are composed from these, never from hidden state. See [Core library](../core-library/README.md).
3. **Reproducible and reversible.** The source of truth is the base avatar (its original model/prefab) plus its configuration. The working avatar in the scene can always be regenerated from those, and changes removed again without leaving traces. Original model and prefab assets are never modified. See [Build pipeline](../build-pipeline/README.md).
4. **Editable build steps.** The build is a visible, ordered list of steps that can be inspected, reordered, disabled or extended.
5. **Abstract only with a clear line down.** A higher-level abstraction is allowed only when it is obvious which plain Unity operations it performs.
6. **Coexist with manual work.** Avatar creators can still do things their own way. Hand edits, custom scripts and other tools work alongside this one, and the core functions stay generic enough to build custom workflows on. See [manual-edits](../build-pipeline/manual-edits/README.md) and [extensibility](../extensibility/README.md).
7. **What you see is what you get.** The avatar in the scene is always a complete, working, built avatar, and what is shown is what gets uploaded. Removing this package from a project leaves a working avatar behind. The known exception is [upload-only steps](../build-pipeline/upload-only-steps/README.md).
