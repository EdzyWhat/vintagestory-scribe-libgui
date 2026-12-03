## ADDED Requirements

### Requirement: The menu offers Toggle indent

The menu SHALL offer **Toggle indent** for a row of any block kind, in the Read view, the Editor view and the
Pin Tab. The entry SHALL sit after Pin or Unpin and before the date group, and SHALL NOT be offered where the
row cannot be edited (a permanently read-only surface, or a Pin Tab row whose pin cannot be changed). The label
is the same for every row. Choosing it SHALL flip the row's current depth between 0 and 1, identified by its
`TaskId`, and SHALL change no other row's depth or position. A row with subtasks SHALL be offered it like any
other row, and so SHALL the first row of a document.

#### Scenario: A top-level row is indented
- **WHEN** a player right-clicks a depth-0 task row in a Notebook's Read view and chooses Toggle indent
- **THEN** the row becomes depth 1 and renders indented, and the entry was listed after Pin or Unpin and
  before the date entries

#### Scenario: A subtask is unindented
- **WHEN** a player chooses Toggle indent on a depth-1 row in the Editor view
- **THEN** the row becomes depth 0 and renders un-indented

#### Scenario: Editor view change is saved with the edit
- **WHEN** a player chooses Toggle indent on an Editor view row and then saves
- **THEN** the row is saved at its new depth

#### Scenario: Read view change is applied at once
- **WHEN** a player chooses Toggle indent on a Read view row of an editable document
- **THEN** the row's indentation changes and the document is saved with it, without opening the Editor

#### Scenario: A parent can be indented
- **WHEN** a player chooses Toggle indent on a depth-0 row that has two depth-1 rows beneath it
- **THEN** that row becomes depth 1 and the two rows beneath it stay at depth 1, so all three are subtasks of
  the row above

#### Scenario: The first row can be indented
- **WHEN** a player chooses Toggle indent on the first row of a document
- **THEN** the row becomes depth 1 as the grip tap would make it

#### Scenario: A note can change depth
- **WHEN** a player right-clicks a freeform note row
- **THEN** the menu offers Toggle indent like any other row

#### Scenario: Not offered on a read-only surface
- **WHEN** a player right-clicks a row on a hard or fired Tablet
- **THEN** the menu does not list Toggle indent

#### Scenario: Refused while another player edits
- **WHEN** another player holds the document's editor lock and a player chooses Toggle indent in the Read view
- **THEN** the standard locked message appears and the row's depth is unchanged

#### Scenario: Depth changed while the menu is open
- **WHEN** a menu is open and the row's depth is changed from another surface before the player chooses
- **THEN** choosing Toggle indent flips the row's depth as it is at that moment

## MODIFIED Requirements

### Requirement: The menu offers Pin or Unpin and Delete when allowed

The menu SHALL offer **Pin** for an unpinned row or **Unpin** for a pinned one, wherever the view's pin
control is live, and **Delete** wherever the player may delete the row. Each entry SHALL act on the row's
current state when chosen, identified by its `TaskId`. Editor and Pin Tab entries SHALL use the same path
and server messages as the row's existing hover control. The menu MAY also offer further entries where
`add-notebook-task-dating` offers them, and Toggle indent where the menu offers it. When no
entry is allowed, the menu SHALL NOT open.

#### Scenario: Editor view entries
- **WHEN** a player right-clicks a task row in the editor view
- **THEN** the menu shows Pin or Unpin, Toggle indent, and Delete, plus the date entries where
  `add-notebook-task-dating` offers them, and no Edit entry

#### Scenario: Pin Tab entry acts by identity
- **WHEN** a player chooses Unpin from the menu on a Pin Tab row
- **THEN** the pin is removed through the same identity-addressed unpin the row's unpin control uses

#### Scenario: Read-only Tablet hides editing entries
- **WHEN** a player right-clicks a task on a hard or fired Tablet
- **THEN** the menu shows only Pin or Unpin

#### Scenario: Pin state changed while the menu is open
- **WHEN** a menu labelled Pin is open and the row is pinned from another surface before the player chooses
- **THEN** choosing the entry leaves the row pinned rather than unpinning it
