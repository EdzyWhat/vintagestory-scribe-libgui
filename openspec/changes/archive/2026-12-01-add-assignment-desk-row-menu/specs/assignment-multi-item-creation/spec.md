## MODIFIED Requirements

### Requirement: Staged rows render Read-view-style with an independent selection checkbox
Each row of the staged document SHALL render using the same per-kind content as the Read view
(task text, item icon and name for a Tracker/Craft row, link label for a Link row, subtask
indent/depth), but with a Selected checkbox in place of the Read view's completion checkbox. The
Selected checkbox SHALL be independent of that row's own Done/completion state — selecting a row
for the batch SHALL NOT mark it complete, and a row's completion state SHALL NOT affect whether it
can be selected. Staged rows SHALL NOT offer the Read view's pin affordance or its "switch to
editor" control; this is a selection surface only, not a completable one. Rows of an item in the
staging slot are not editable here. Rows of the Desk's own document are editable only through the
row menu defined by the task-row-context-menu capability.

#### Scenario: Selecting a row does not complete it
- **WHEN** the player checks a staged Task row's Selected checkbox
- **THEN** the row is included in the batch to send, and its own Done/completion state is
  unchanged

#### Scenario: Every row kind is selectable
- **WHEN** the staged document contains a Task, a Tracker, a Craft row, a Link row, a Text
  section, and a parent row with subtasks
- **THEN** every one of those rows renders with its own Selected checkbox, and each can be
  independently selected

#### Scenario: Rows still show no hover pin or editor control
- **WHEN** the player hovers a Desk-sourced row
- **THEN** no pin affordance or "switch to editor" control appears; only the right-click menu edits it
