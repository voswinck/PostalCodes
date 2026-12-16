## Detected Hints

### hint: multi-project-dependency-ordering
- **Status**: resolved
- **Priority**: MUST
- **Evidence**: Four SDK-style projects form a Core → SqlServer → CLI/Tests dependency chain and all are retargeted from net8.0 to net10.0. The confirmed All-At-Once strategy and scenario-instructions explicitly require one simultaneous atomic operation and prohibit dependency-tier ordering, so this hint is overridden for this task.
- **Detected**: 2026-12-11, during task 01-upgrade-entire-solution

### hint: test-project-lifecycle
- **Status**: resolved
- **Priority**: MUST
- **Evidence**: One test project references modified Core and SqlServer projects, but its references remain unchanged, no code moves between projects, and no significant test rework is required. The test project must stay with the atomic update rather than be left in a partial state.
- **Detected**: 2026-12-11, during task 01-upgrade-entire-solution

### hint: test-framework-upgrade
- **Status**: resolved
- **Priority**: SHOULD
- **Evidence**: The existing xUnit 2.5.3 test framework remains compatible; no test framework or adapter upgrade is required for net10.0. Only removal of two framework-provided package references is required within the atomic project update.
- **Detected**: 2026-12-11, during task 01-upgrade-entire-solution

## Breakdown Decisions

### task: 01-upgrade-entire-solution
- Kept atomic (0 subtasks). The selected All-At-Once strategy explicitly requires all four projects to be upgraded simultaneously as one operation and forbids dependency-tier ordering; it is a must-not-separate rule that outranks the dependency-ordering and scope triggers.
