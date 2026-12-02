# craft-task-dating Specification

## Purpose
TBD - created by archiving change add-craft-task-dates. Update Purpose after archive.

## Requirements

### Requirement: A Craft task can carry a date

A Craft block SHALL be datable wherever a Task, Tracker or Link is: from the row menu (Add or Change date, Clear date) in the read view, the editor and the Pin Tab, with the same refusals (read-only document, editor lock held by another player, an assigned Craft). A dated Craft SHALL show the date chip under its row, in the player's Date order, with the status wording of `date-status-wording`; a checked Craft shows only the date. A Craft SHALL NOT offer Repeat.

#### Scenario: Date a Craft from the menu
- **WHEN** a player opens the row menu on a Craft and chooses Add date and picks a day
- **THEN** the Craft shows a date chip for that day

#### Scenario: Clear a Craft's date
- **WHEN** a player chooses Clear date on a dated Craft
- **THEN** the chip disappears and the Craft is undated

#### Scenario: A Craft does not repeat
- **WHEN** a player opens the row menu on a dated Craft
- **THEN** no Repeat entry is offered

#### Scenario: An assigned Craft is not datable
- **WHEN** an accepted assigned Craft's row menu is opened
- **THEN** no date entries are offered

### Requirement: A dated Craft appears wherever dated tasks do

A dated Craft SHALL appear on the Calendar's list and on its day in the month and year views, SHALL be filterable by the Calendar's filters like any dated task, SHALL mark its day on the Calendar block's face, and SHALL be pinnable with its chip shown on the Pin Tab and the HUD and reminded like any dated pin. Its text in these places SHALL be what its Notebook row shows (the output item and have/need counter).

#### Scenario: A dated Craft on the Calendar
- **WHEN** a Craft is dated 3 April
- **THEN** it is listed on 3 April in the month view and under the filter its chip names

#### Scenario: A dated Craft marks the face
- **WHEN** a Craft is dated on a day of the current month
- **THEN** that day's rectangle on the Calendar block's face carries a dot

#### Scenario: A pinned dated Craft
- **WHEN** a player pins a dated Craft
- **THEN** the HUD row shows its status chip and the Pin Tab row shows the status and the date

### Requirement: A Craft added on a Calendar day is dated on the Craft row

When a Crafting Task is added on a remembered Calendar day, the Craft row SHALL be dated that day and its generated ingredient Trackers SHALL stay undated. Ingredient rows that already carry a date the player set SHALL keep it when ingredients are reconciled.

#### Scenario: Craft added on a day
- **WHEN** a day is remembered and the player clicks Add Crafting Task for an item with three ingredients
- **THEN** the Craft row is dated that day and its three ingredient Trackers are undated

#### Scenario: A hand-dated ingredient survives reconcile
- **WHEN** a player dates one ingredient Tracker by hand and the Craft's ingredients are reconciled
- **THEN** that ingredient keeps its date
