# calendar-year-view Specification

## Purpose
TBD - created by archiving change add-calendar-year-view. Update Purpose after archive.

## Requirements

### Requirement: The month view offers a Year button, and the year view a Month button

The month view's header row SHALL show a Year button, in the order Today, Year, previous, next, then the title. Clicking it SHALL replace the month view with the year view on the dialog's right-hand side; the list, its active filter and any selected day SHALL stay as they were. The year view SHALL open on the year of the viewed month. In the year view the same button SHALL read Month and SHALL return to the month view on the month that was being viewed. Opening the year view SHALL dismiss an open create popup without creating anything and SHALL forget a day armed for a Handbook add. A Calendar SHALL open on today's month view.

#### Scenario: Opening the year view
- **WHEN** a player viewing the fifth month of Year 3 clicks Year
- **THEN** the right-hand side shows the year view for Year 3 and the list and any selected day are unchanged

#### Scenario: Returning
- **WHEN** the player clicks Month in the year view
- **THEN** the month view shows the month that was being viewed before Year was clicked

#### Scenario: A popup is open
- **WHEN** the create popup is open (or a day is armed for a Handbook add) and the player clicks Year
- **THEN** the popup closes, nothing is created, and a later Handbook add goes through the normal flow

#### Scenario: Opening a Calendar
- **WHEN** a player opens a Calendar
- **THEN** it shows today's month view, not the year view

### Requirement: The year view draws twelve months of day numbers

The year view SHALL draw one small grid per month of the viewed year, in month order, each headed by the month's name, with one cell per day of that month carrying only its day number (the world's days per month, wrapped like the month view). It SHALL show no task text or counts. A day with at least one dated task SHALL be drawn with a corner tab (a small filled triangle in the cell's top-right corner) regardless of how many tasks it holds; a done task counts, a repeating task counts only on its stored date, and undated rows and notes never count. A stored day past the end of its month SHALL mark the month's last day. Today (clamped like the month view) SHALL have the accent border, and the selected day SHALL have the heavier border the month view gives it; a day can show the tab and both borders at once. The title SHALL show the displayed year (years count from 1). The whole cell is the click target. When a cell is too small for its number to be legible, the number SHALL be omitted and the cell SHALL stay clickable. Only a left-click SHALL act.

#### Scenario: Days with tasks
- **WHEN** one day holds one task and another holds five
- **THEN** both days have the same corner tab and every other day does not

#### Scenario: A day with only done tasks
- **WHEN** a day holds only a completed task
- **THEN** it has the corner tab

#### Scenario: Undated and note rows
- **WHEN** a document holds undated tasks and notes
- **THEN** no day is highlighted for them

#### Scenario: A repeating task
- **WHEN** a task repeats yearly from Year 2
- **THEN** only Year 2 shows its day highlighted; later years do not

#### Scenario: Today and the selected day
- **WHEN** the viewed year contains today and a selected day
- **THEN** today has the accent border and the selected day the heavier border, each in its month

#### Scenario: A clamped day
- **WHEN** a task is stored on day 30 of a month that has 8 days
- **THEN** the month's day 8 is highlighted

#### Scenario: A world with many days per month
- **WHEN** the world has 30 days per month and the cells are too small for numbers
- **THEN** the numbers are omitted, the highlight, borders and clicks still work

#### Scenario: Agreement with the month view
- **WHEN** a day is highlighted in the year view
- **THEN** the month view of that month lists at least one task on that day, and no other day of the month does

### Requirement: Clicking a day or a month name opens the month view

Left-clicking a day in the year view SHALL open the month view on that day's month and select that day, so the list filters to it. The click SHALL always select, including when that day is already selected. Left-clicking a month's name SHALL open the month view on that month and clear the selected day. Neither click SHALL open the create popup.

#### Scenario: Picking a day
- **WHEN** a player clicks day 9 of the fourth month in the year view
- **THEN** the month view shows the fourth month with day 9 highlighted and the list shows only the tasks dated that day

#### Scenario: Picking the day that is already selected
- **WHEN** day 9 of the fourth month is selected and the player clicks it in the year view
- **THEN** the month view shows the fourth month and day 9 is still selected

#### Scenario: Picking a month
- **WHEN** a player clicks a month's name
- **THEN** the month view shows that month and no day is selected

### Requirement: The year view navigates by year from Year 1 to Year 255

The year view SHALL show Today, the Month button, previous year, next year and the title, in that order on one row. The viewed year SHALL range from Year 1 to Year 255 (the date cap of the dated-task capability); previous SHALL stop at Year 1 and next SHALL stop at Year 255. Today SHALL always be shown and SHALL return to today's year. The month view SHALL use the same cap. The view mode and the viewed year SHALL survive switching to another tab and back, and SHALL reset when the dialog opens.

#### Scenario: Next year
- **WHEN** the player clicks next year
- **THEN** the grids show the following year

#### Scenario: The start of the range
- **WHEN** the viewed year is Year 1
- **THEN** previous year does nothing

#### Scenario: The end of the range
- **WHEN** the viewed year is Year 255
- **THEN** next year does nothing

#### Scenario: Returning to today
- **WHEN** the player clicks Today
- **THEN** the year view shows today's year

#### Scenario: A tab switch
- **WHEN** a player in the year view switches to another tab and back
- **THEN** the year view shows the same year

### Requirement: The year view follows the world's date

A dialog left open across an in-game day change SHALL update the year view's today border and highlighted days without being reopened.

#### Scenario: A new day
- **WHEN** the world's date changes while the year view is showing
- **THEN** the today border moves to the new day

### Requirement: Year view strings are localized

The Year button, the Month button and the year title SHALL exist in every shipped locale as the keys `calendar-year`, `calendar-month` and `calendar-year-title`. The Today button SHALL reuse `calendar-today`.

#### Scenario: Locale coverage
- **WHEN** the locale check runs
- **THEN** every new key exists in all 13 locale files
