# calendar-typed-create Specification

## Purpose
TBD - created by archiving change add-calendar-typed-create. Update Purpose after archive.

## Requirements

### Requirement: The Calendar create popup offers Tracker, Link and Craft through a caret

The Calendar's day-click create popup SHALL show, beside Create, a caret that lists Tracker, Link and Craft. Create with the text field SHALL behave as the day-click requirements describe. No chosen type SHALL be remembered. The popup SHALL always show a Cancel.

#### Scenario: The caret
- **WHEN** a player clicks empty space in a day and opens the caret
- **THEN** it lists Tracker, Link and Craft, and the popup shows Create and Cancel

#### Scenario: Create still makes a Task
- **WHEN** a player types text and clicks Create
- **THEN** a plain Task dated that day is created, as before

### Requirement: Choosing a caret entry keeps the popup open and opens the Handbook for that day

Choosing Tracker, Link or Craft SHALL remember the clicked day and open the Handbook with its search focused (or, if the Handbook is already open, show the usual "use Add to Scribe" hint), and SHALL leave the popup open with its Cancel and a line telling the player to pick an item in the Handbook. The remembered day SHALL clear after one Handbook add that reaches the Calendar (which closes the popup), on Cancel, on Escape or a click outside the popup, and when the dialog closes. Cancel SHALL forget the day and create nothing.

#### Scenario: Arming a day
- **WHEN** a player chooses Link in the caret for day 9
- **THEN** the popup stays open, the Handbook opens, and day 9 is remembered

#### Scenario: Cancelling
- **WHEN** a day is remembered and the player clicks Cancel
- **THEN** the popup closes, the day is forgotten, and a later Handbook add goes through the normal flow

#### Scenario: One add only
- **WHEN** a day is remembered and the player completes one Handbook add and then another
- **THEN** the first is dated that day and closes the popup, and the second goes through the normal flow

### Requirement: A Handbook add made on a remembered day is created dated, without the editor

While a day is remembered, a Handbook add (Add to Scribe, Add Link, Add Crafting Task) SHALL be added to the Calendar's own document dated that day. The kind SHALL be whatever the Handbook click created; the caret entry chosen SHALL NOT override it. The add SHALL NOT take the editor lock, enter the editor or switch the dialog to the Edit tab, and the list filter and selected day SHALL stay as they were. A Tracker's or Craft's quantity SHALL be the Handbook add's default; the player changes it in the Edit tab. The new row SHALL be unpinned and have no repeat.

#### Scenario: A Tracker on a day
- **WHEN** a day is remembered and the player clicks Add to Scribe on an item page
- **THEN** a Tracker for that item, dated that day, appears in the Calendar's document and the list shows it under that day

#### Scenario: A Link on a day
- **WHEN** a day is remembered and the player clicks Add Link on a guide page
- **THEN** a Link to that page, dated that day, appears in the Calendar's document

#### Scenario: The caret entry does not decide the kind
- **WHEN** the player chose Tracker in the caret but clicks Add Link on a guide page
- **THEN** a Link is created, dated that day

### Requirement: A Craft added on a day is dated on the Craft row

A Craft added on a remembered day SHALL be dated that day on the Craft row itself and SHALL leave its generated ingredient Trackers undated.

#### Scenario: Craft ingredients
- **WHEN** a day is remembered and the player clicks Add Crafting Task for an item with three ingredients
- **THEN** the Craft row is dated that day and its three ingredient Trackers are undated

### Requirement: A Calendar add on a day follows the existing refusals

The add SHALL be refused, with the same message as the other Calendar edits, creating nothing, while another player holds the editor lock or the document is read-only. A refused add SHALL leave the Calendar showing the authoritative document. A Calendar has no block cap, so the add is never refused for size.

#### Scenario: Another player is editing
- **WHEN** another player holds the editor lock and a Handbook add arrives on a remembered day
- **THEN** nothing is created and the player is told the editor is in use

### Requirement: The create popup is reusable by other day views

The popup SHALL take the date and its callbacks (create a Task from text, arm the day for a Handbook add, cancel), so any view that draws days offers the same popup with the same results.

#### Scenario: Another view
- **WHEN** a view other than the month view opens the popup for a date
- **THEN** it offers the same caret, Create and Cancel with the same results

### Requirement: Caret strings are localized

Every new visible string (the caret entries, the "pick an item in the Handbook" line) SHALL exist in every shipped locale.

#### Scenario: Locale coverage
- **WHEN** the locale check runs
- **THEN** every new key exists in all 13 locale files
