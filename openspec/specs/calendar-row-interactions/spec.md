# calendar-row-interactions Specification

## Purpose
TBD - created by archiving change refine-calendar-polish. Update Purpose after archive.

## Requirements

### Requirement: A checked task line in a month day box is struck through only across its text

In the Calendar's month view, a checked task's line inside a day box SHALL be struck through only across the line's text, from its start to its end, and not across the full width of the day box. A line truncated with an ellipsis SHALL be struck through to the ellipsis.

#### Scenario: A short checked task
- **WHEN** a checked task whose text is "2" is shown in a day box
- **THEN** the line runs through "2" only, and the rest of the box's width is clear

#### Scenario: A long checked task
- **WHEN** a checked task's text is wider than the day box
- **THEN** the line runs the width of the shown text, up to the ellipsis

### Requirement: A Calendar list task's menu opens at the click

Right-clicking a task in the Calendar's list SHALL open the row menu at the pointer, anchored to that list row. When the same task is also shown in the month grid, the menu SHALL still anchor to the surface that was clicked, and a right-click in the month grid SHALL anchor to the grid line. The open menu SHALL stay anchored to the row it was opened from while that row scrolls or the dialog rebuilds, and SHALL close if that row goes away.

#### Scenario: List click
- **WHEN** a player right-clicks a task in the list while the same task appears on a day in the month grid
- **THEN** the menu opens beside the click in the list

#### Scenario: Grid click
- **WHEN** a player right-clicks the task's line on its day in the month grid
- **THEN** the menu opens beside that line

#### Scenario: List scrolls
- **WHEN** the menu is open from a list row and the list scrolls
- **THEN** the menu follows that list row, not the grid line
