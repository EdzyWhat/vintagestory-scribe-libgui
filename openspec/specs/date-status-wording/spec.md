# date-status-wording Specification

## Purpose
TBD - created by archiving change refine-calendar-polish. Update Purpose after archive.

## Requirements

### Requirement: Date status wording is gentle and intention-based

Wherever Scribe shows the status of a task's date, it SHALL use planning language and not deadline language. A dated, unchecked task SHALL read "Set for today" on its day, "In 1 day" or "In N days" before it, and "Still open (1 day)" or "Still open (N days)" after it. The words "Due" and "Overdue" SHALL NOT appear in any date chip or filter pill in any shipped locale. A checked task SHALL keep showing only its date. This wording supersedes the strings quoted in other specs ("Due today", "Overdue (N days)") wherever they conflict.

#### Scenario: A task dated today
- **WHEN** an unchecked task's date is today
- **THEN** its chip shows "Set for today" and the date

#### Scenario: A task dated later
- **WHEN** an unchecked task's date is 3 days away
- **THEN** its chip shows "In 3 days" and the date

#### Scenario: A task dated in the past
- **WHEN** an unchecked task's date was 2 days ago
- **THEN** its chip shows "Still open (2 days)" and the date

#### Scenario: A checked past task
- **WHEN** a checked task's date has passed
- **THEN** its chip shows only the date

### Requirement: A chip has a status part and a day part

A date chip SHALL be built from two parts: the status ("Set for today", "In N days", "Still open (N days)") and the day (the date in the player's Date order, years counted from 1). In every Scribe interface (the read and editor rows, the Pin Tab, which shows the full form, the Inbox, the Desk, the Task Notice and the Calendar) the chip SHALL show both, joined by a middle dot: "Set for today · 1 May, Year 1". On the HUD the chip SHALL show the status part alone: "Set for today". A checked task SHALL show only the day part on every surface. The chip stays on the date line beneath the task and SHALL NOT be added to the task's text.

#### Scenario: A Scribe interface shows both parts
- **WHEN** an unchecked task dated today is shown in a Notebook's read view
- **THEN** its chip reads "Set for today · 1 May, Year 1"

#### Scenario: The HUD shows the status alone
- **WHEN** the same task is pinned
- **THEN** its HUD row's chip reads "Set for today"

#### Scenario: A checked task on the HUD
- **WHEN** a pinned task is checked
- **THEN** its HUD chip shows only the date

#### Scenario: The task text is untouched
- **WHEN** a dated task is shown anywhere
- **THEN** its text reads as typed and the status appears only in the chip beneath it

### Requirement: The Calendar's past-date filter uses the same wording

The Calendar's filter pill for unchecked tasks with a past date SHALL read "Still open", and a task SHALL land under it exactly when its chip reads "Still open (N days)".

#### Scenario: Chip and filter agree
- **WHEN** a task's chip reads "Still open (1 day)"
- **THEN** the task appears under the Still open filter and under Past

### Requirement: Reminder wording is unchanged except the count line

The reminder chat line for one task, the login summary line and the Chat reminders help text SHALL keep their existing wording. The chat line that counts several tasks reminding at once SHALL read "Tasks set for today: N" in place of "Tasks due: N". Reminder timing, colours and the Chat reminders setting are unchanged, and the setting SHALL default to off.

#### Scenario: Several tasks remind together
- **WHEN** three pinned tasks reach their reminder time together
- **THEN** one chat line reads "Tasks set for today: 3"

#### Scenario: One task reminds
- **WHEN** one pinned task reaches its reminder time
- **THEN** its chat line keeps its existing wording

#### Scenario: Default setting
- **WHEN** a player who has never opened Settings plays
- **THEN** Chat reminders is off
