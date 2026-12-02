# calendar-block Specification

## Purpose
A shared, wall-mounted calendar that shows one Scribe document's dated tasks as a filterable list beside a
month view, and lets players create and edit tasks by day.

## Requirements

### Requirement: The Calendar is a wall-mounted shared document block

The Calendar SHALL be a placeable block that hosts one shared Scribe document, behaving like the Chalkboard:
placement, interaction, the server-authoritative editor lock, autosave, the guestbook, the title, every task
kind, subtasks and per-player pins work as on the Chalkboard, with no new persistence format or
synchronisation mechanism. It SHALL mount on a wall like a vanilla painting and need no floor beneath it. It
SHALL have its own name, model, texture, interaction hints and default document title, and its dialog SHALL use the same theme and page art as the Notebook and Lectern. It SHALL be available
in the creative inventory. The document SHALL have no block cap and no pin cap.

#### Scenario: Placing and opening
- **WHEN** a player places a Calendar against a wall and interacts with it
- **THEN** it attaches to the wall facing outward and opens its dialog on the Calendar view

#### Scenario: Shared editing
- **WHEN** a second player opens the Calendar while the first holds the editor
- **THEN** the second player sees the first player's saved tasks and is refused the editor with the usual locked message

#### Scenario: Breaking the support
- **WHEN** the wall a Calendar hangs on is removed
- **THEN** the Calendar breaks

### Requirement: The Calendar view shows a filterable task list beside a month view

The dialog's landing view SHALL be the Calendar view, split into a left list and a right month view. The list
SHALL show the block's top-level and sub tasks ordered by date, earliest first, with each row's date chip
under its row text (the text its Notebook row shows: a Task's text, a Tracker's have/need counter and item name, a Link's label or item name); undated tasks SHALL appear in an "Undated" section after the dated ones. It SHALL offer filter
pills: All, Today, Upcoming, Past, Still open, Completed, Incomplete and Undated. Today, Upcoming, Past and
Still open SHALL use the same date status rules as the date chip, so a task lands in the filter its chip names.
Completed and Incomplete SHALL follow the task's done flag. A filter that matches nothing SHALL show an empty
state. Notes and quest objectives, which cannot be completed, SHALL appear only under All and Undated.

#### Scenario: Ordering
- **WHEN** a Calendar holds tasks dated 3 Grainmonth, 1 Grainmonth and an undated task
- **THEN** the list shows 1 Grainmonth, then 3 Grainmonth, then the undated task under "Undated"

#### Scenario: Still open filter
- **WHEN** a player picks Still open and a task was due two days ago and is not done
- **THEN** that task is listed and a task due tomorrow is not

#### Scenario: Chip and filter agree
- **WHEN** a task's chip reads "Set for today"
- **THEN** the task appears under Today and not under Upcoming, Past or Still open

#### Scenario: Empty filter
- **WHEN** a filter matches no tasks
- **THEN** the list shows an empty message instead of blank space

### Requirement: The month view lays out one month by day

The month view SHALL draw one rectangle per day of the viewed month, with the day number at the top left,
wrapped into rows to fit the world's days per month (no weekdays). The viewed month SHALL open on today's
month. Today's rectangle SHALL have an accent border. Each day SHALL list its rows by their row text (as in the list), completed
rows struck through and dimmed, and show a count when its tasks do not all fit. The title SHALL show the
month name and the displayed year (years count from 1). Previous and next buttons SHALL move one month,
crossing years. A Today button SHALL always be shown and SHALL return to today's month. A Year button SHALL open the year view. Previous and next SHALL be compact arrows, bare until hovered and with no gap between them. The Today and Year buttons, the arrows and the title SHALL share one row above the grid, in that order, with the title left-aligned. The viewed year SHALL range from Year 1 to the date cap (Year 255), shared with the date picker and the year view. A stored day past the end of its month SHALL show on the month's last day.

#### Scenario: Opening
- **WHEN** a player opens a Calendar
- **THEN** the month view shows today's month with today's day bordered

#### Scenario: Navigating
- **WHEN** a player clicks next on the last month of a year
- **THEN** the view shows the first month of the next year

#### Scenario: Returning to today
- **WHEN** a player clicks Today
- **THEN** the view shows today's month

#### Scenario: Crowded day
- **WHEN** a day holds more tasks than fit its rectangle
- **THEN** the rectangle shows the tasks that fit and a count of the rest

#### Scenario: A tracker or link on its day
- **WHEN** a dated Tracker for 40 flax (12 carried) and a dated Link to a Handbook page fall on the same day
- **THEN** the day lists "12 / 40" with the item's name and the link's label, and the list shows the same text under each row's chip

#### Scenario: A new in-game day
- **WHEN** the world's date changes while the dialog is open
- **THEN** the today border and the list statuses update without reopening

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

### Requirement: Clicking a day filters the list to that day

Left-clicking a day box SHALL filter the list to the tasks dated that day (by clamped date, done or not),
highlight that day's box with a heavier border, and show the day filter pill as the only active pill. Clicking the highlighted day
again, or any filter pill, SHALL clear the day filter. The selection SHALL survive changing the viewed month
(the highlight shows only while that month is viewed) and tab switches.

#### Scenario: Selecting a day
- **WHEN** a player clicks day 9 of the viewed month
- **THEN** the list shows only the tasks dated day 9, the day 9 box is highlighted and the day pill is the only active pill

#### Scenario: Clearing the day
- **WHEN** a day is selected and the player clicks a filter pill
- **THEN** the pill's filter applies and no day is highlighted

### Requirement: Other tabs stay available

The Calendar dialog SHALL keep the Edit, Pinned and Guest Book tabs, and the Inbox button once the player has
received an assignment, as the Chalkboard does. The Edit tab SHALL offer the full editor, where tasks are
created. Leaving the Calendar view for another tab and returning SHALL restore the viewed month and
the filter, for the life of the open dialog.

#### Scenario: Create undated task
- **WHEN** a player adds a task in the Edit tab without a date and returns to the Calendar view
- **THEN** the task is listed under Undated and does not appear in the month view

#### Scenario: Returning to the view
- **WHEN** a player browses to another month, opens the Pinned tab and returns
- **THEN** the month view shows the same month and the same filter

### Requirement: Calendar strings are localized

Every new visible string (block name, hints, default title, filter pills, Undated, month view labels, Today,
empty messages, previous and next) SHALL exist in every shipped locale, with month names using the existing
month-name keys.

#### Scenario: Locale coverage
- **WHEN** the locale check runs
- **THEN** every new key exists in all 13 locale files

### Requirement: Left-clicking a day number or a task filters to that day

Left-clicking a day box's number, or a task shown on that day, SHALL filter the list to the tasks dated that
day, highlight the box and show the day filter pill (the only active pill), as the day filter requirement describes. Clicking the
number or a task of the already highlighted day SHALL clear the day filter. A left-click on a task SHALL NOT
open the row menu, toggle it or open an editor.

#### Scenario: Clicking the number
- **WHEN** a player left-clicks the number of day 9
- **THEN** the list shows only the tasks dated day 9, the day 9 box is highlighted and the day pill is the only active pill

#### Scenario: Clicking a task
- **WHEN** a player left-clicks a task on day 9
- **THEN** the list is filtered to day 9 exactly as if its number had been clicked

#### Scenario: Clicking the selected day again
- **WHEN** day 9 is highlighted and the player left-clicks its number or one of its tasks
- **THEN** the day filter clears and the pill filter chosen before the day applies again

### Requirement: Left-clicking empty space in a day creates a task for that day

Left-clicking a day box anywhere that is not its number and not a task SHALL open a popup inside the Calendar
with a text field, a Create button and a Cancel button, titled with the day's date. Create SHALL add one plain
Task with the entered text, dated that day, to the Calendar's document, close the popup, and leave the list
filter and any selected day as they were. Create SHALL do nothing for empty or whitespace-only text. Cancel, and clicking outside the popup,
SHALL close it and create nothing. Create with the text field SHALL only ever make a plain Task; Tracker, Link and Craft
are chosen from the popup's caret, which `add-calendar-typed-create` specifies.

The create SHALL be refused, with the same message as the other Calendar edits, while another player holds the
editor lock or the document is read-only. A task created this way SHALL be unpinned and have no repeat. A
Calendar has no block cap, so the create is never refused for size.

#### Scenario: Creating a task
- **WHEN** a player left-clicks empty space in day 9, types "Plant flax" and clicks Create
- **THEN** a Task "Plant flax" dated day 9 exists in the document, and the popup is closed; the list filter and selected day are unchanged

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
view that offers them (the month view) offers the same clicks with the same results. The year view is the one
exception: it has no create popup, and its day click opens the month view on that day instead.

#### Scenario: Another view
- **WHEN** a day view that offers filtering and creating invokes the filter or create callback with a date
- **THEN** the list is filtered or the popup opens for that date, exactly as from the month view
