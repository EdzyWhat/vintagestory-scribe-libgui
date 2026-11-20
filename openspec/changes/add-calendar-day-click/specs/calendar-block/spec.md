## MODIFIED Requirements

### Requirement: The Calendar view offers the row menu and creates dated tasks only from a day

Right-clicking a task, in the list or on a day, SHALL open the standard row menu with its date entries (Add
date or Change date and Clear date, Pin or Unpin, Delete), offered on every datable row (a Task, Tracker or Link not placed by an assignment) of a Calendar
document, with the existing refusals (such as a locked editor). Left-clicking a task in the list SHALL NOT
create or open anything. Text editing of existing tasks SHALL stay in the Edit tab, as on the Chalkboard.
Left-clicks on a day box are specified by the day click requirements.

#### Scenario: Row menu
- **WHEN** a player right-clicks a dated task on a day
- **THEN** the row menu lists Change date, Clear date, Pin or Unpin and Delete

#### Scenario: Dating an undated task
- **WHEN** a player right-clicks an undated task in the list and chooses Add date
- **THEN** the date picker opens, and on confirming the task moves from "Undated" to its day

## ADDED Requirements

### Requirement: Left-clicking a day number or a task filters to that day

Left-clicking a day box's number, or a task shown on that day, SHALL filter the list to the tasks dated that
day, highlight the box and leave no filter pill active, as the day filter requirement describes. Clicking the
number or a task of the already highlighted day SHALL clear the day filter. A left-click on a task SHALL NOT
open the row menu, toggle it or open an editor.

#### Scenario: Clicking the number
- **WHEN** a player left-clicks the number of day 9
- **THEN** the list shows only the tasks dated day 9, the day 9 box is highlighted and no pill is active

#### Scenario: Clicking a task
- **WHEN** a player left-clicks a task on day 9
- **THEN** the list is filtered to day 9 exactly as if its number had been clicked

#### Scenario: Clicking the selected day again
- **WHEN** day 9 is highlighted and the player left-clicks its number or one of its tasks
- **THEN** the day filter clears and the previous filter pill is not restored

### Requirement: Left-clicking empty space in a day creates a task for that day

Left-clicking a day box anywhere that is not its number and not a task SHALL open a popup inside the Calendar
with a text field, a Create button and a Cancel button, titled with the day's date. Create SHALL add one plain
Task with the entered text, dated that day, to the Calendar's document, close the popup, and filter the list to
that day. Create SHALL do nothing for empty or whitespace-only text. Cancel, and clicking outside the popup,
SHALL close it and create nothing. Create with the text field SHALL only ever make a plain Task; Tracker, Link and Craft
are chosen from the popup's caret, which `add-calendar-typed-create` specifies.

The create SHALL be refused, with the same message as the other Calendar edits, while another player holds the
editor lock or the document is read-only. A task created this way SHALL be unpinned and have no repeat. A
Calendar has no block cap, so the create is never refused for size.

#### Scenario: Creating a task
- **WHEN** a player left-clicks empty space in day 9, types "Plant flax" and clicks Create
- **THEN** a Task "Plant flax" dated day 9 exists in the document, the popup is closed, and the list shows it under day 9

#### Scenario: Cancelling
- **WHEN** a player left-clicks empty space in a day and clicks Cancel
- **THEN** no task is created and the previous list filter is unchanged

#### Scenario: Blank text
- **WHEN** a player clicks Create with an empty text field
- **THEN** no task is created

#### Scenario: Another player is editing
- **WHEN** another player holds the editor lock and a player clicks Create
- **THEN** no task is created and the player is told the editor is in use

#### Scenario: Clamped day
- **WHEN** a player creates a task on the last box of a month
- **THEN** the task's stored date is that year, month and day

### Requirement: Day clicks are one behavior for every day view

Filtering to a date and creating on a date SHALL each be a single callback taking a year, month and day, so any
view that draws days (the month view, and the year view when it exists) offers the same clicks with the same
results.

#### Scenario: Another view
- **WHEN** a view other than the month view invokes the filter or create callback with a date
- **THEN** the list is filtered or the popup opens for that date, exactly as from the month view
