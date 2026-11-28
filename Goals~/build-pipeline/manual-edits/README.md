# Manual edits

When a [check](../checks/README.md) finds that the avatar differs from its configuration because it was edited outside the tool (a component added by hand, an object moved), the tool:

1. warns that the avatar no longer matches its configuration and shows what differs
2. offers to adopt the change into the configuration
3. states that a change which is not adopted may be overwritten by the next [full rebuild](../full-rebuilds/README.md)
