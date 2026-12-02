## REMOVED Requirements

### Requirement: The Repeat yearly entry
**Reason**: The single Repeat yearly checkbox is replaced by the Repeat submenu and its cadences (`task-repeat`).
**Migration**: A task that repeated yearly loads as every 1 year, never ending; choosing Yearly in the submenu is the same rule.

## MODIFIED Requirements

### Requirement: Date entries in the row menu

The row menu SHALL offer **Add date** on an undated datable task and **Change date** and **Clear date** on a
dated datable task, in the read view and the editor view of a Notebook, Clockmaker's Notebook, Lectern,
Chalkboard or Scriptorium document, and in the editor view of the Assignment Desk's own document (the Desk's
Editor tab; the Desk has no read view). A task is datable when it is a plain Task (not a note, tracker,
link, craft or quest objective) that was not placed by an assignment. Date entries SHALL form their own
group between the pin entries and Delete. They SHALL NOT be offered when the task is not datable, in a read
view whose document is read-only (a hard or fired Tablet), on a wet Tablet, or on a staged row of the
Assignment Desk's Create Assignments tab. A depth-1 subtask is datable, but Repeat is offered only on a dated task that is not itself a subtask (see `task-repeat`); a task with subtasks is offered it. The Pin Tab offers the date entries
on a pin that is not known to be an accepted assigned task, without Repeat, as the pinned-task-tab
capability states.

#### Scenario: Undated task
- **WHEN** a player right-clicks an undated task in a Notebook's read view
- **THEN** the menu lists Add date, and no Change date, Clear date or Repeat

#### Scenario: Dated task
- **WHEN** a player right-clicks a dated task in an editor view
- **THEN** the menu lists Change date, Clear date and Repeat, with Repeat opening the repeat submenu, whose current rule is marked

#### Scenario: Other kinds and surfaces
- **WHEN** a player right-clicks a note, a tracker, any row on a Tablet or a staged row on the Assignment
  Desk's Create Assignments tab
- **THEN** the menu has no date entries

#### Scenario: The Assignment Desk's own document
- **WHEN** a player right-clicks a plain task on the Assignment Desk's Editor tab
- **THEN** the menu lists the date entries like a Notebook's editor does

#### Scenario: Scriptorium and Chalkboard documents
- **WHEN** a player right-clicks a task in the read view of a Scriptorium's document or a Chalkboard
- **THEN** the menu lists the date entries like a Notebook's

#### Scenario: A task placed by an assignment
- **WHEN** a player right-clicks an accepted assigned task in a Notebook
- **THEN** the menu has no date entries

#### Scenario: A subtask
- **WHEN** a player right-clicks a depth-1 subtask in the read view
- **THEN** the menu lists Add date or Change date and Clear date, and no Repeat

### Requirement: Changing a date follows the editor lock

In the editor view a date change SHALL be part of the player's edits and saved with them, and a date set in
the editor and then discarded or closed without saving SHALL be lost like any other editor edit. In the read
view a date change SHALL apply to the document for every viewer, and SHALL be refused with the standard locked
message, leaving the date unchanged, while another player holds the document's editor lock. The client SHALL
check the lock when Add date, Change date or a Repeat choice is chosen, and neither the picker nor the Custom
repeat window SHALL open when the document is locked. The server SHALL enforce the refusal.

#### Scenario: Editor view
- **WHEN** a player sets a date in the editor view and saves
- **THEN** the date is stored on the task for everyone

#### Scenario: Editor view closed without saving
- **WHEN** a player sets a date in the editor view and closes the editor discarding their edits
- **THEN** the task's date is unchanged

#### Scenario: Read view while nobody is editing
- **WHEN** a player sets a date from the read view of a Lectern nobody is editing
- **THEN** the date appears on the task for every viewer

#### Scenario: Read view while another player edits
- **WHEN** a player chooses Add date from the read view while another player holds the editor lock
- **THEN** the standard locked message appears and the picker does not open

#### Scenario: The lock is taken after the picker opened
- **WHEN** a player's read-view picker is open and another player takes the lock before the player presses Set
- **THEN** the picker closes without changing the task

#### Scenario: Repeat refused by the lock
- **WHEN** a player chooses a Repeat preset from the read view while another player holds the editor lock
- **THEN** the standard locked message appears, the menus close or stay as for any refusal, and the task's repeat rule is unchanged

### Requirement: The server applies one date operation at a time

A read-view date change SHALL be sent as one operation: set a date (keeping the task's repeat state), clear
the date, or set the repeat state. The server SHALL refuse a change when the document cannot be resolved,
the task id is unknown, the task is not datable, the document is read-only, the date is invalid (month
outside 1 to 12, day outside 1 to 255, year outside 1 to 9999), another player holds the editor lock, or, for a repeat rule, the rule is invalid (an interval outside 1 to 999, an unknown unit or end kind, a remaining count below 1, an invalid end date or an end date before the task's date) or the task cannot repeat (not a plain Task, assigned, undated, checked or itself a subtask). On
every refusal the server SHALL send the authoritative document to the player who sent the change, so the
player's view shows the true state. A refusal for the editor lock SHALL also show the standard locked
message. A refusal because the task exists but is not datable (a note, tracker or assigned task) or because
the document is read-only SHALL also send the sender an in-game error that the task's date can't be
changed. The other refusals (unresolvable document, unknown task, invalid date, invalid repeat rule, a task that cannot repeat) show no message. A change
that leaves the task as it already is (setting the date it has, clearing an undated task, a repeat change to the rule it already has) SHALL show no message. A change that is not refused SHALL be
persisted for every viewer.

#### Scenario: Setting a date keeps the repeat state
- **WHEN** a player changes the date of a task that repeats from the read view
- **THEN** the task has the new date and still repeats

#### Scenario: Concurrent clear then toggle
- **WHEN** another player clears a task's date and, before the first player's view updates, the first
  player chooses a Repeat preset
- **THEN** the task stays undated with no repeat rule, and no message is shown

#### Scenario: Invalid date
- **WHEN** the server receives a set-date for month 13, day 0 or Year 0
- **THEN** the task is unchanged, no message is shown, and the sender's view shows the unchanged task

#### Scenario: Not a datable task
- **WHEN** the server receives a set-date for a note, a tracker or an assigned task
- **THEN** the task is unchanged, the sender's view shows the unchanged task, and the sender sees an in-game
  error that the date can't be changed

#### Scenario: Read-only document
- **WHEN** the server receives a set-date for a task on a hard or fired Tablet
- **THEN** the task is unchanged, the sender's view shows the unchanged task, and the sender sees the same
  in-game error

#### Scenario: A change that changes nothing is silent
- **WHEN** the server receives a set-date for the date the task already has, or a clear on an undated task
- **THEN** nothing changes and no message is shown

#### Scenario: Unknown task
- **WHEN** the server receives a set-date for a task another player just deleted
- **THEN** nothing changes and no message is shown

#### Scenario: A refused change reverts the chip
- **WHEN** a player's read-view date change shows a chip optimistically and the server refuses it
- **THEN** the chip returns to the task's real date and status

#### Scenario: Persisted for everyone
- **WHEN** a player sets a date and the server accepts it
- **THEN** the date, the repeat state and any pins on the task survive saving and reloading the document

#### Scenario: Invalid or impossible repeat rule
- **WHEN** the server receives a set-repeat with an interval of 0 or 1000, an unknown unit, a remaining count of 0, or an end date before the task's date
- **THEN** the task is unchanged, the sender's view shows the unchanged task, and no message is shown

#### Scenario: Repeat on a task that cannot repeat
- **WHEN** the server receives a set-repeat for a note, a tracker, an assigned task, an undated task, a checked task or a subtask
- **THEN** the task is unchanged and the sender's view shows the unchanged task

#### Scenario: A refused repeat change shows the true state
- **WHEN** a player's read-view repeat change is refused while another player holds the editor lock
- **THEN** the menu, still open, shows the rule the task had before

#### Scenario: A message from an older client
- **WHEN** the server receives a set-repeat that carries only the older Repeat flag
- **THEN** true sets the task to Yearly (every 1 year, never ending) and false clears the rule

#### Scenario: Choosing the same preset twice
- **WHEN** a player chooses a Repeat preset and, before the server replies, chooses the same preset again
- **THEN** the task ends with that rule, applied once, and no message is shown for the second

### Requirement: Repeating does not change completion

Completing a task SHALL NOT depend on whether it repeats: a repeating task SHALL complete under the player's
Completion Policy and Subtask Behavior exactly as a task that does not repeat. Completing it additionally
creates its next instance, as the `task-repeat` capability specifies. Deleting a repeating task by hand
removes only that task: any other instance of it, earlier or later, is a different task that the deletion
does not touch, and no next instance is created.

#### Scenario: Delete policy deletes a repeating task
- **WHEN** a player whose Completion Policy is Delete checks off a task that repeats
- **THEN** the checked task is deleted and, unless its series has ended, its next instance remains

#### Scenario: Other policies act as chosen
- **WHEN** a player whose Completion Policy is Keep, Sink, Unpin or UnpinSink checks off a task that repeats
- **THEN** the checked task is kept in place, moved to the bottom, kept in place and unpinned, or moved to the bottom and unpinned, exactly as for a task that does not repeat, and its next instance is created

#### Scenario: Subtask behavior ignores the repeat flag
- **WHEN** a player completes a parent task or a subtask in a document where a task repeats
- **THEN** the Subtask Behavior (Bound, Independent or Discard children) applies as for a group with no repeating task, and the next instance has no subtasks

#### Scenario: A manual delete makes no next instance
- **WHEN** a player deletes a repeating task from the row menu
- **THEN** the task is deleted and no next instance is created

### Requirement: An assigned task's due date is fixed once it is sent

Once an assignment is sent, no menu or view SHALL offer to add, change, clear or repeat its due date, on the
assignee's accepted copy or anywhere else, and the server's set-date, clear-date and set-repeat operations
SHALL refuse a placed assigned task, leaving it unchanged. A whole-document editor save is not checked
against the assigned task's stored content (the same trust the mod gives assigned task text). An assigned
task SHALL NOT repeat: the repeat rule does not travel with an assignment, and an assigned task is never
offered Repeat.

#### Scenario: A repeating task does not repeat once assigned
- **WHEN** an assigner sends a task that repeats and the assignee accepts it
- **THEN** the placed task has the due date and no repeat rule, and its row menu has no Repeat entry

#### Scenario: The assignee cannot change the due date
- **WHEN** the assignee right-clicks an accepted dated assigned task in a Notebook's read or editor view
- **THEN** the menu has no Add date, Change date, Clear date or Repeat entry

#### Scenario: The server refuses the date operations
- **WHEN** the server receives a set-date, clear-date or set-repeat request for a placed assigned task
- **THEN** the task is unchanged and the sender sees the in-game error from "The server applies one date
  operation at a time"

#### Scenario: The due date survives the assignee's own edits
- **WHEN** the assignee saves their editor with a dated assigned task in the document
- **THEN** the task keeps its due date
