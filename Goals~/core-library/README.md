# Core library

A baseline library of small, single-purpose functions, each performing one plain Unity or VRChat SDK operation, for example:

- add or remove a component
- create an animator layer
- add an expression parameter
- add an expression menu control

Every higher-level feature and every [build step](../build-pipeline/README.md) is composed from these functions, so it is always clear which Unity operations a feature performs ([Principles](../principles/README.md) 2 and 5).
