## MODIFIED Requirements

### Requirement: Date entries in the row menu

The row menu SHALL offer **Add date** on an undated datable task and **Change date** and **Clear date** on a
dated datable task, in the read view and the editor view of a Notebook, Clockmaker's Notebook, Lectern,
Chalkboard or Scriptorium document, and in the editor view of the Assignment Desk's own document (the Desk's
Editor tab; the Desk has no read view). A row is datable when it is a Task, a Tracker or a Link (not a note,
craft or quest objective) that was not placed by an assignment. Date entries SHALL form their own
group between the pin entries and Delete. They SHALL NOT be offered when the task is not datable, in a read
view whose document is read-only (a hard or fired Tablet), on a wet Tablet, or on a staged row of the
Assignment Desk's Create Assignments tab. A depth-1 subtask is datable. The Pin Tab offers the date entries
on a pin that is not known to be an accepted assigned task, without Repeat yearly, as the pinned-task-tab
capability states.

#### Scenario: Undated task
- **WHEN** a player right-clicks an undated task in a Notebook's read view
- **THEN** the menu lists Add date, and no Change date, Clear date or Repeat yearly

#### Scenario: Dated task
- **WHEN** a player right-clicks a dated task in an editor view
- **THEN** the menu lists Change date, Clear date and Repeat yearly, with Repeat yearly showing its state

#### Scenario: A tracker or a link
- **WHEN** a player right-clicks an undated tracker or link in a Notebook's read view
- **THEN** the menu lists Add date, and no Change date, Clear date or repeat entry

#### Scenario: Other kinds and surfaces
- **WHEN** a player right-clicks a note, a craft, a quest objective, any row on a Tablet or a staged row on
  the Assignment Desk's Create Assignments tab
- **THEN** the menu has no date entries

#### Scenario: The Assignment Desk's own document
- **WHEN** a player right-clicks a task, tracker or link on the Assignment Desk's Editor tab
- **THEN** the menu lists the date entries like a Notebook's editor does

#### Scenario: Scriptorium and Chalkboard documents
- **WHEN** a player right-clicks a task in the read view of a Scriptorium's document or a Chalkboard
- **THEN** the menu lists the date entries like a Notebook's

#### Scenario: A task placed by an assignment
- **WHEN** a player right-clicks an accepted assigned task in a Notebook
- **THEN** the menu has no date entries

#### Scenario: A subtask
- **WHEN** a player right-clicks a depth-1 subtask in the read view
- **THEN** the menu lists the date entries

### Requirement: Date chip content and status

A Task, Tracker or Link block that has a date SHALL show a chip, whether it is a plain row or an assigned task (an assigned
task shows the due date its assigner gave it, in whatever state the assignment is in). The chip is shown
under its text containing the date, in the player's Date order with
years counted from 1, and its status: "Due today" on the day, "in 1 day" or "in N days" before it, "Overdue
(1 day)" or "Overdue (N days)" after it while unchecked, counted from the task's date clamped to its month's
end. A checked task SHALL show only the date. The chip sits under the task text as for any dated task; on an
assigned task the assigned-info marker (the scroll icon at the row's leading edge) keeps its slot. Chips
SHALL show on: the read and editor rows of a Notebook, Clockmaker's Notebook, Lectern, Chalkboard,
Scriptorium and the Assignment Desk's own document; the Pin Tab (in a dialog that offers dates) and the HUD,
built from the pin's snapshot (see `pinned-task-tab` and `pinned-task-hud`); the Inbox and Sent Assignment
History rows (see `inbox-tab`); the staged rows of the Assignment Desk's Create Assignments tab (see
`assignment-multi-item-creation`); and the rows of the Task Notice dialog (see `task-notice-item`). Undated
rows and other block kinds (notes, crafts, quest objectives) SHALL show no chip, and no row in a Tablet shows a chip. A depth-1 subtask's chip
SHALL sit under its own text.

#### Scenario: Upcoming task
- **WHEN** a task is dated 3 days from today and unchecked
- **THEN** its chip shows "in 3 days" and the date

#### Scenario: One day away
- **WHEN** an unchecked task is dated tomorrow
- **THEN** its chip shows "in 1 day"

#### Scenario: Due today
- **WHEN** an unchecked task is dated today
- **THEN** its chip shows "Due today" and the date

#### Scenario: Overdue
- **WHEN** an unchecked task was dated 2 days ago
- **THEN** its chip shows "Overdue (2 days)" and the date

#### Scenario: One day overdue
- **WHEN** an unchecked task was dated yesterday
- **THEN** its chip shows "Overdue (1 day)"

#### Scenario: A stored day past the month end
- **WHEN** a task is stored as day 25 of a month with 9 days and today is that month's day 9
- **THEN** its chip shows "Due today"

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
- **WHEN** a dated plain task is pinned
- **THEN** its Pin Tab row (outside a Tablet) and its HUD row show the same status and date the Notebook row
  shows

#### Scenario: The Assignment Desk's own document shows chips
- **WHEN** a player dates a task on the Assignment Desk's Editor tab
- **THEN** the task's row there shows the chip

#### Scenario: A dated tracker shows its chip
- **WHEN** a tracker is dated 3 days from today and unchecked
- **THEN** its row shows the chip "in 3 days" and the date under its text and counter

#### Scenario: A dated link shows its chip
- **WHEN** a link is dated today and unchecked
- **THEN** its row shows the chip "Due today" and the date, and opening the link does not change the date

### Requirement: The server applies one date operation at a time

A read-view date change SHALL be sent as one operation: set a date (keeping the task's repeat state), clear
the date, or set the repeat state. The server SHALL refuse a change when the document cannot be resolved,
the task id is unknown, the row is not datable, the document is read-only, the date is invalid (month
outside 1 to 12, day outside 1 to 255, year outside 1 to 9999), or another player holds the editor lock. On
every refusal the server SHALL send the authoritative document to the player who sent the change, so the
player's view shows the true state. A refusal for the editor lock SHALL also show the standard locked
message. A refusal because the row exists but is not datable (a note, craft, quest objective or assigned task) or because
the document is read-only SHALL also send the sender an in-game error that the task's date can't be
changed. The other refusals (unresolvable document, unknown task, invalid date) show no message. A change
that leaves the task as it already is (setting the date it has, clearing an undated task, a repeat change on
an undated task or to the value it already has) SHALL show no message. A change that is not refused SHALL be
persisted for every viewer.

#### Scenario: Setting a date keeps the repeat state
- **WHEN** a player changes the date of a task that repeats yearly from the read view
- **THEN** the task has the new date and still repeats yearly

#### Scenario: Concurrent clear then toggle
- **WHEN** another player clears a task's date and, before the first player's view updates, the first
  player chooses Repeat yearly
- **THEN** the task stays undated and its repeat state stays off, and no message is shown

#### Scenario: Invalid date
- **WHEN** the server receives a set-date for month 13, day 0 or Year 0
- **THEN** the task is unchanged, no message is shown, and the sender's view shows the unchanged task

#### Scenario: Not a datable task
- **WHEN** the server receives a set-date for a note, a craft, a quest objective or an assigned task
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

## ADDED Requirements

### Requirement: Repeat is offered on plain Tasks only

A repeat entry (Repeat yearly, or the Repeat submenu that replaces it) SHALL be offered only on a dated plain
Task. A dated Tracker or Link SHALL NOT be offered it, and the server SHALL refuse a repeat change for a row
that is not a plain Task without changing the row. The refusal SHALL send the sender the authoritative
document and the in-game error that the date can't be changed.

#### Scenario: No repeat on a dated tracker
- **WHEN** a player right-clicks a dated tracker
- **THEN** the menu lists Change date and Clear date and no repeat entry

#### Scenario: The server refuses repeat on a link
- **WHEN** the server receives a repeat change for a dated link
- **THEN** the link is unchanged and the sender sees the in-game error
