# calendar-day-filter-pill Specification

## Purpose
TBD - created by archiving change add-calendar-day-filter-pill. Update Purpose after archive.

## Requirements

### Requirement: A selected day shows as a filter pill

While a day is selected, the filter pills SHALL include one more pill after the others, active, labelled with the selected date written as dates are elsewhere in Scribe, following the player's Date order setting (for example "1 April, Year 2" by default in English). It SHALL NOT appear when no day is selected, and no other pill SHALL be active while it shows. Clicking it SHALL clear the day filter. It SHALL show in the month view and the year view alike, whichever month or year is viewed. A day past its month's end SHALL be labelled by the clamped day.

#### Scenario: Selecting a day
- **WHEN** a player clicks the number of April 1, Year 2
- **THEN** a pill labelled "1 April, Year 2" appears after the other pills, active, and the other pills are inactive

#### Scenario: Clearing by the pill
- **WHEN** the day pill shows and the player clicks it
- **THEN** the day filter clears, the pill disappears and the list returns to the filter that was chosen before the day

#### Scenario: No day selected
- **WHEN** no day is selected
- **THEN** no day pill shows

#### Scenario: Another month viewed
- **WHEN** a day is selected and the player views a different month
- **THEN** the day pill still shows the selected date

### Requirement: Creating a task does not filter to its day

Create in the day create popup, and a Handbook add armed from the popup's caret, SHALL leave the list filter and the selected day exactly as they were. Only a left-click that opens no create popup and no editor (a day number or a task) SHALL filter to a day.

#### Scenario: Create with no day selected
- **WHEN** no day is selected and a player creates a task on day 9
- **THEN** the task exists on day 9, no day pill appears and the list filter is unchanged

#### Scenario: Create with another day selected
- **WHEN** day 3 is selected and a player creates a task on day 9
- **THEN** day 3 stays selected and its pill stays

#### Scenario: Handbook add
- **WHEN** a player arms a day, picks an item in the Handbook and it is added
- **THEN** the list filter and selected day are unchanged
