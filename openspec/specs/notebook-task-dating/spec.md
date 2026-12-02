# notebook-task-dating Specification

## Purpose
Lets players date tasks, trackers, links and crafts in notebook-style documents from the row menu, shows each dated task's date
and status on its row, and states that a repeating task completes like any other. The English strings
quoted below are examples; every menu, picker and chip string is localized.

## Requirements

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

### Requirement: Date picker

Choosing Add date or Change date SHALL open a date picker at the row with a month stepper, a day stepper
and a year stepper. It SHALL start at the task's date, or today when the task has none. The day stepper
SHALL stop at day 1 and at the month's length, and SHALL NOT carry into the month. The month stepper SHALL
carry into the neighboring year and SHALL be blocked at Year 1 month 1 and at Year 9999 month 12. The year
stepper SHALL be limited to Year 1 through Year 9999 with no wrap, and a task dated after Year 9999 SHALL
start the picker at Year 9999. A task whose stored day is past its month's end SHALL start the picker on the
clamped day, and Set SHALL store the clamped day. Set SHALL apply the date and close the picker.

#### Scenario: Picker starts at today
- **WHEN** a player chooses Add date
- **THEN** the picker shows today's month, day and year

#### Scenario: Picker starts at the task's date
- **WHEN** a player chooses Change date on a task dated 5 Mist, Year 3
- **THEN** the picker shows that date

#### Scenario: A stored day past the month end
- **WHEN** a player chooses Change date on a task stored as day 25 in a world with 9-day months
- **THEN** the picker shows day 9, and Set stores day 9

#### Scenario: The day stepper stops at the month length
- **WHEN** the picker is on day 9 of a 9-day month and the player steps the day up, or on day 1 and steps it
  down
- **THEN** the day does not change and the month does not change

#### Scenario: Month stepper carries into the year
- **WHEN** the picker is on month 12 of Year 3 and the player steps to the next month
- **THEN** it shows month 1 of Year 4

#### Scenario: Month stepper bounds
- **WHEN** the picker is on month 1 of Year 1 and the player steps to the previous month, or on month 12 of
  Year 9999 and steps to the next
- **THEN** the month and year do not change

#### Scenario: Year bounds
- **WHEN** the picker is on Year 1 and the player steps the year down, or on Year 9999 and steps it up
- **THEN** the year does not change

#### Scenario: Set changes the date
- **WHEN** a player sets the picker to a new date and presses Set
- **THEN** the picker closes and the task has that date, keeping its repeat state

### Requirement: The date picker closes predictably

The picker SHALL close without changing the task when the player presses Cancel or Escape, left-clicks
outside it (the click does nothing else), switches views, closes the dialog, the editor closes, the row goes
away or scrolls out of view, or another player takes the document's editor lock while a read-view picker is
open. A right-click on another row SHALL close the picker and open that row's menu; a right-click on the same
row SHALL close it and open that row's menu again; a right-click on empty space SHALL only close it. The
picker does not handle mouse-wheel scrolling itself. Escape SHALL close the open picker or the open menu,
whichever is open.

#### Scenario: Today returns the picker to today
- **WHEN** a player has stepped the picker to another date and presses Today
- **THEN** the month, day and year show today's date and the task is unchanged until Set

#### Scenario: Cancel changes nothing
- **WHEN** a player changes the picker's fields and presses Cancel
- **THEN** the task's date is unchanged

#### Scenario: Escape closes the picker
- **WHEN** a picker is open and the player presses Escape
- **THEN** the picker closes, the dialog stays open, and the task is unchanged

#### Scenario: Click outside
- **WHEN** the picker is open and the player left-clicks a checkbox outside it
- **THEN** the picker closes and the checkbox is not toggled

#### Scenario: Right-click on another row
- **WHEN** the picker is open and the player right-clicks a different row
- **THEN** the picker closes and that row's menu opens

#### Scenario: Right-click on the same row
- **WHEN** the picker is open and the player right-clicks its own row
- **THEN** the picker closes and that row's menu opens

#### Scenario: Right-click on empty space
- **WHEN** the picker is open and the player right-clicks empty space
- **THEN** the picker closes and no menu opens

#### Scenario: The row is deleted while the picker is open
- **WHEN** another player deletes the task while its picker is open
- **THEN** the picker closes

#### Scenario: The row scrolls out of view
- **WHEN** the player scrolls the list so the picker's row is out of view
- **THEN** the picker closes without changing the task

#### Scenario: Another player takes the lock
- **WHEN** a read-view picker is open and another player starts editing the document
- **THEN** the picker closes without changing the task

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

### Requirement: Date chip follows the Date order and the world's day

The chip SHALL show its date in the player's current Date order, refreshing when the setting changes without
reopening the dialog. The chip SHALL be computed when its row is built, so a dialog left open while the
world's day changes SHALL NOT change a chip until the dialog next rebuilds. The HUD is the exception: it
also rebuilds its chips when the in-game day changes.

#### Scenario: Date order setting
- **WHEN** the player changes the Date order setting
- **THEN** the chips show the dates in the new order without reopening the dialog

#### Scenario: Left open across midnight
- **WHEN** a dialog stays open while the world's day changes and has not rebuilt
- **THEN** the chip does not change until the dialog rebuilds

#### Scenario: A HUD left open across midnight
- **WHEN** the HUD stays open while the world's day changes
- **THEN** its chips update to the new day without any other action

### Requirement: Date chip appearance

The chip SHALL be steady text, not animated. It SHALL use the four row constants `DateChipDue`,
`DateChipOverdue`, `DateChipUpcoming` and `DateChipDone` for due today, overdue, upcoming and completed
tasks, and those four constants SHALL have four different values. A completed task's chip SHALL be dimmed.

#### Scenario: Four distinct colors
- **WHEN** four tasks are due today, overdue, upcoming and completed
- **THEN** their chips use four different colors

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

### Requirement: Clearing a date

Clear date SHALL remove the task's date and its repeat state, and the task SHALL keep its identity, so a
pin on it stays attached.

#### Scenario: Clear keeps the pin
- **WHEN** a player clears the date of a pinned, dated task
- **THEN** the task has no date, no repeat, no chip, and is still pinned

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

### Requirement: An assigned task carries the assigner's due date

When a task is sent as an assignment, the due date it carried in the assigner's document SHALL travel with the
assignment and appear on the assignee's accepted copy, so the date means "the assigner wants this done by
then". This is distinct from the assignment's own sent, received and accepted dates, which are unchanged. A
due date SHALL travel only for a plain Task (see `assignment-multi-item-creation` for what a send carries); an
assigned task that is sent on again travels undated, and any other kind keeps no due date through an
assignment. A task assigned without a due date SHALL stay undated.

#### Scenario: The due date reaches the assignee
- **WHEN** an assigner sends a task dated for the 5th of March of Year 2 and the assignee accepts it
- **THEN** the placed task carries that due date and shows its chip

#### Scenario: An undated task stays undated
- **WHEN** an assigner sends an undated task and the assignee accepts it
- **THEN** the placed task has no due date and shows no chip

#### Scenario: A due date in a completed assignment
- **WHEN** the assignee completes a dated assigned task
- **THEN** the due date stays on the task and its chip shows only the date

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
