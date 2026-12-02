## MODIFIED Requirements

### Requirement: Date entries in the row menu

The row menu SHALL offer **Add date** on an undated datable task and **Change date** and **Clear date** on a
dated datable task, in the read view and the editor view of a Notebook, Clockmaker's Notebook, Lectern,
Chalkboard or Scriptorium document, and in the editor view of the Assignment Desk's own document (the Desk's
Editor tab; the Desk has no read view). A row is datable when it is a Task, a Tracker, a Link or a Craft (not a note
or quest objective) that was not placed by an assignment, on the Assignment Desk's Editor tab as
elsewhere, because an assignment carries the due date of a Task, Tracker, Link or Craft. A Craft's
generated ingredient Trackers are Trackers and are datable like any other. A Craft never repeats. A Link that opens a quest is a
Link and is datable like any other. Date entries SHALL form their own
group between the pin entries and Delete. They SHALL NOT be offered when the task is not datable, in a read
view whose document is read-only (a hard or fired Tablet), on a wet Tablet, or on a staged row of the
Assignment Desk's Create Assignments tab. A depth-1 subtask is datable, but Repeat is offered only on a dated plain Task (a Task not placed by an assignment) that is not itself a subtask (see `task-repeat`); a task with subtasks is offered it. The Pin Tab offers the date entries
on a pin that is not known to be an accepted assigned task, without Repeat, as the pinned-task-tab
capability states.

#### Scenario: Undated task
- **WHEN** a player right-clicks an undated task in a Notebook's read view
- **THEN** the menu lists Add date, and no Change date, Clear date or Repeat

#### Scenario: Dated task
- **WHEN** a player right-clicks a dated task in an editor view
- **THEN** the menu lists Change date, Clear date and Repeat, with Repeat opening the repeat submenu, whose current rule is marked

#### Scenario: A tracker or a link
- **WHEN** a player right-clicks an undated tracker or link in a Notebook's read view
- **THEN** the menu lists Add date, and no Change date, Clear date or Repeat

#### Scenario: Other kinds and surfaces
- **WHEN** a player right-clicks a note, a quest objective, any row on a Tablet or a staged row on
  the Assignment Desk's Create Assignments tab
- **THEN** the menu has no date entries

#### Scenario: The Assignment Desk's own document
- **WHEN** a player right-clicks a task on the Assignment Desk's Editor tab
- **THEN** the menu lists the date entries like a Notebook's editor does

#### Scenario: A tracker or link on the Assignment Desk's Editor tab
- **WHEN** a player right-clicks a tracker or a link on the Assignment Desk's Editor tab
- **THEN** the menu lists the date entries, and no Repeat

#### Scenario: A craft's ingredient tracker
- **WHEN** a player right-clicks an ingredient tracker under a Craft in a Notebook
- **THEN** the menu lists the date entries like any tracker's, and the date survives the Craft's ingredients being reconciled or its batch size changing

#### Scenario: A quest link
- **WHEN** a player right-clicks a Link that opens a quest in a Notebook
- **THEN** the menu lists the date entries like any link's, and a dated quest link shows the same chip

#### Scenario: Scriptorium and Chalkboard documents
- **WHEN** a player right-clicks a task in the read view of a Scriptorium's document or a Chalkboard
- **THEN** the menu lists the date entries like a Notebook's

#### Scenario: A task placed by an assignment
- **WHEN** a player right-clicks an accepted assigned task, or an assigned tracker or link, in a Notebook
- **THEN** the menu has no date entries

#### Scenario: A dated tracker or link
- **WHEN** a player right-clicks a dated tracker or a dated link
- **THEN** the menu lists Change date and Clear date and no Repeat

#### Scenario: A subtask
- **WHEN** a player right-clicks a depth-1 subtask in the read view
- **THEN** the menu lists Add date or Change date and Clear date, and no Repeat

### Requirement: Date chip content and status

A Task, Tracker or Link block that has a date SHALL show a chip, whether it is a plain row or an assigned task (an assigned
task shows the due date its assigner gave it, in whatever state the assignment is in). The chip is shown
under the row's content (a Task's text, a Tracker's counter and item name, a Link's label or item name)
containing the date, in the player's Date order with
years counted from 1, and its status: "Set for today" on the day, "In 1 day" or "In N days" before it, "Still open
(1 day)" or "Still open (N days)" after it while unchecked, counted from the task's date clamped to its month's
end. A checked task SHALL show only the date. The chip sits under the row's content as for any dated task; on an
assigned task the assigned-info marker (the scroll icon at the row's leading edge) keeps its slot. Chips
SHALL show on: the read and editor rows of a Notebook, Clockmaker's Notebook, Lectern, Chalkboard,
Scriptorium and the Assignment Desk's own document; the Pin Tab (in a dialog that offers dates) and the HUD,
built from the pin's snapshot (see `pinned-task-tab` and `pinned-task-hud`); the Inbox and Sent Assignment
History rows (see `inbox-tab`); the staged rows of the Assignment Desk's Create Assignments tab (see
`assignment-multi-item-creation`); and the rows of the Task Notice dialog (see `task-notice-item`). The
assignment surfaces (Inbox, Sent Assignment History, staged rows and Task Notice) show a chip for a Task,
Tracker, Link or Craft that has a due date, as those capabilities state. Undated
rows and other block kinds (notes, quest objectives) SHALL show no chip, and no row in a Tablet shows a chip. A depth-1 subtask's chip
SHALL sit under its own content.

#### Scenario: Upcoming task
- **WHEN** a task is dated 3 days from today and unchecked
- **THEN** its chip shows "in 3 days" and the date

#### Scenario: One day away
- **WHEN** an unchecked task is dated tomorrow
- **THEN** its chip shows "in 1 day"

#### Scenario: Due today
- **WHEN** an unchecked task is dated today
- **THEN** its chip shows "Set for today" and the date

#### Scenario: Overdue
- **WHEN** an unchecked task was dated 2 days ago
- **THEN** its chip shows "Still open (2 days)" and the date

#### Scenario: One day overdue
- **WHEN** an unchecked task was dated yesterday
- **THEN** its chip shows "Still open (1 day)"

#### Scenario: A stored day past the month end
- **WHEN** a task is stored as day 25 of a month with 9 days and today is that month's day 9
- **THEN** its chip shows "Set for today"

#### Scenario: Completed task
- **WHEN** a dated task is checked off
- **THEN** its chip shows only the date

#### Scenario: No chip where dates are not offered
- **WHEN** a dated task appears on a Tablet, including a task accepted into a Tablet from an assignment
- **THEN** it shows no chip

#### Scenario: An assigned task shows its due date
- **WHEN** a player has accepted an assignment whose assigner gave it a due date three days from today
- **THEN** the task's read and editor rows show the chip "in 3 days" and the date under the text, and the
  assigned-info marker is still at the row's leading edge

#### Scenario: A checked assigned task shows only the date
- **WHEN** the assignee checks off a dated assigned task
- **THEN** its chip shows only the date

#### Scenario: A pinned dated task shows its chip on the pin surfaces
- **WHEN** a dated task, tracker or link is pinned
- **THEN** its Pin Tab row (outside a Tablet) and its HUD row show the same status and date the Notebook row
  shows

#### Scenario: The Assignment Desk's own document shows chips
- **WHEN** a player dates a task on the Assignment Desk's Editor tab
- **THEN** the task's row there shows the chip

#### Scenario: A dated tracker shows its chip
- **WHEN** a tracker is dated 3 days from today and unchecked
- **THEN** its row shows the chip "in 3 days" and the date under its counter and item name

#### Scenario: A dated link shows its chip
- **WHEN** a link is dated today and unchecked
- **THEN** its row shows the chip "Set for today" and the date, and opening the link does not change the date

#### Scenario: A dated tracker staged for assignment shows its due date
- **WHEN** an assigner stages a dated Tracker from a Notebook on the Assignment Desk's Create Assignments tab
- **THEN** its staged row shows the chip, and it is sent with that due date

#### Scenario: An assigned tracker or link shows its due date
- **WHEN** a player has accepted an assigned Tracker or Link whose assigner gave it a due date
- **THEN** its row shows the chip under its content, it is not datable by the assignee, and checking it off shows only the date

### Requirement: The server applies one date operation at a time

A read-view date change SHALL be sent as one operation: set a date (keeping the task's repeat state), clear
the date, or set the repeat state. The server SHALL refuse a change when the document cannot be resolved,
the task id is unknown, the row is not datable, the document is read-only, the date is invalid (month
outside 1 to 12, day outside 1 to 255, year outside 1 to 9999), another player holds the editor lock, or, for a repeat rule, the rule is invalid (an interval outside 1 to 999, an unknown unit or end kind, a remaining count below 1, an invalid end date or an end date before the task's date) or the task cannot repeat (not a plain Task, assigned, undated, checked or itself a subtask). A *plain Task* is a Task that was not placed by an assignment. On
every refusal the server SHALL send the authoritative document to the player who sent the change, so the
player's view shows the true state. A refusal for the editor lock SHALL also show the standard locked
message. A refusal because the row exists but is not datable (a note, quest objective or assigned row), a repeat change (a rule set or cleared) for a row that is not a plain Task (a note, Tracker, Link, Craft or assigned row), or because
the document is read-only SHALL also send the sender an in-game error that the task's date can't be
changed. The row-kind check comes before the no-op check: a repeat change on a Tracker or Link is refused with the error even when it would change nothing. The other refusals (unresolvable document, unknown task, invalid date, invalid repeat rule, a plain Task that cannot repeat because it is undated, checked or a subtask) show no message. A change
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
- **WHEN** the server receives a set-date for a note, a quest objective, an assigned task or an assigned tracker
- **THEN** the task is unchanged, the sender's view shows the unchanged task, and the sender sees an in-game
  error that the date can't be changed

#### Scenario: The server dates a tracker or a link
- **WHEN** the server receives a set-date for a tracker or a link that is not assigned, and later a clear
- **THEN** the date is stored and persisted, then cleared, and no message is shown

#### Scenario: The server refuses repeat on a tracker or link
- **WHEN** the server receives a repeat change, setting or clearing the rule, for a tracker or a link
- **THEN** the row is unchanged, the sender's view shows the unchanged row, and the sender sees the in-game error that the date can't be changed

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
- **WHEN** the server receives a set-repeat for a note, a tracker, a link, a craft or an assigned task
- **THEN** the task is unchanged, the sender's view shows the unchanged task, and the sender sees the in-game error that the date can't be changed

#### Scenario: Repeat on a plain task that cannot repeat yet
- **WHEN** the server receives a set-repeat for an undated task, a checked task or a subtask
- **THEN** the task is unchanged, the sender's view shows the unchanged task, and no message is shown

#### Scenario: A refused repeat change shows the true state
- **WHEN** a player's read-view repeat change is refused while another player holds the editor lock
- **THEN** the menu, still open, shows the rule the task had before

#### Scenario: A message from an older client
- **WHEN** the server receives a set-repeat that carries only the older Repeat flag
- **THEN** true sets the task to Yearly (every 1 year, never ending) and false clears the rule

#### Scenario: Choosing the same preset twice
- **WHEN** a player chooses a Repeat preset and, before the server replies, chooses the same preset again
- **THEN** the task ends with that rule, applied once, and no message is shown for the second

## ADDED Requirements

### Requirement: A Tracker or Link never repeats

Repeating SHALL apply to plain Tasks only. A Tracker or Link that carries a stored repeat rule (for example
from an imported JSON document) SHALL ignore it: checking such a row does not roll its date over or uncheck
it, and it is never offered a repeat entry.

#### Scenario: A stored repeat rule on a tracker
- **WHEN** a tracker with a date in the past and a stored repeat rule is checked
- **THEN** it stays checked on its date and no next instance is created

#### Scenario: Imported dates become visible
- **WHEN** a document that already holds a dated tracker (from an import or a Scriptorium copy) is opened
- **THEN** the tracker shows its chip, appears on the Calendar and classifies like any dated task
