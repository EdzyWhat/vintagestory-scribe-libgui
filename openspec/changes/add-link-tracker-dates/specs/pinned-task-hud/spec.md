## MODIFIED Requirements

### Requirement: HUD rows show the pinned task's date
A HUD row for a Task, Tracker or Link that has a date SHALL show a date chip beneath the row's content (a Task's text, a Tracker's counter and item name, a Link's name), built from the
pin's snapshot so it appears with the source document unloaded: for an unchecked task the status and the
date, and for a checked task the date alone, dimmed with the rest of a resting checked row. The date SHALL be
formatted in the player's Date order with years counted from 1. The chip SHALL use the HUD's own palette of
four colors (due today, overdue, upcoming and done) that are four different values and different from the
HUD's text color; the exact values are tuned in playtest. The chip is the Notebook chip's size scaled by the
HUD's existing font scale, wraps within the HUD's configured row width, and is part of the row, so a row with
a chip is taller than one without and a row without one is exactly as tall as before dates; the HUD's
row-count limit, anchoring and sizing apply unchanged. While a completion is pending in its undo window, a
dated row that was just checked shows the checked form (the date alone, dimmed) and returns to its status
form if the completion is undone. The chip fades with the row's text while a removal is pending, and the
row's collapsing snapshot keeps the chip so the collapse starts at the row's real height. A pinned accepted assigned task shows the
chip for the due date its assigner gave it. Rows of other kinds (notes, crafts, quest objectives), undated rows and orphaned pins show no chip. The temporal-instability corruption
applies to the task text only, not to the chip.

#### Scenario: A pinned dated task shows its date on the HUD
- **WHEN** a player pins a task dated for tomorrow
- **THEN** its HUD row shows the status ("in 1 day") and the date beneath the text

#### Scenario: A checked task shows only the date
- **WHEN** a pinned dated task is checked off and rests at the bottom of the HUD
- **THEN** its chip shows the date alone and the row is dimmed

#### Scenario: A pending completion shows the checked form
- **WHEN** a player checks a pinned dated task and the undo window has not elapsed
- **THEN** its chip shows the date alone, dimmed, and returns to the status and date if the player unchecks it

#### Scenario: The chip wraps within the row width
- **WHEN** a pinned task's chip is longer than the configured row width allows on one line
- **THEN** the chip wraps beneath the text within the row width and the row grows to fit

#### Scenario: A row with a chip collapses from its true height
- **WHEN** a dated pinned task's row leaves the HUD after a removing completion
- **THEN** the row collapses from its full height including the chip

#### Scenario: Undated, other-kind and orphaned pins show no chip
- **WHEN** the HUD lists an undated task, an undated tracker, a note and an orphaned pin of a dated task
- **THEN** none of those rows shows a date chip, and the undated rows are the height they were before dates

#### Scenario: A pinned assigned task shows its assigner's due date
- **WHEN** the HUD lists a pinned accepted assigned task dated by its assigner
- **THEN** its row shows the date chip

#### Scenario: A pinned dated tracker shows its date on the HUD
- **WHEN** a player pins a tracker dated for tomorrow
- **THEN** its HUD row shows the status ("in 1 day") and the date beneath its counter and item name, and its have/need counter is unchanged

#### Scenario: A pinned dated link shows its date on the HUD
- **WHEN** a player pins a link dated for tomorrow
- **THEN** its HUD row shows the status and the date beneath the link's name, and the name still opens its Handbook page

#### Scenario: A tracker's chip wraps within the row width
- **WHEN** a pinned dated tracker's row has a counter and a long chip
- **THEN** the chip wraps beneath the content within the configured row width and the row grows to fit

#### Scenario: Dating or clearing a pinned tracker or link
- **WHEN** a player dates, changes or clears the date of an already pinned tracker or link from its Notebook
- **THEN** its HUD chip appears, changes or disappears when the server's refreshed pin set arrives
