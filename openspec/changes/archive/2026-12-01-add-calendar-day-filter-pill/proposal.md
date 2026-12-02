## Why

Creating a task from a day also filters the list to that day, which the player did not ask for: a click that opens the create popup is not a filtering click. And a selected day shows only as a heavier box border with every pill dimmed, which does not say what the list is filtered to.

## What Changes

- **Create no longer selects the day.** After the create popup's Create, and after a Handbook add armed from its caret, the list filter and the selected day stay as they were. Only a click on a day number or a task, which opens no popup or editor, filters to a day.
- **A day pill.** While a day is selected, one more pill appears at the end of the filter pills, active, labelled with that date (for example "1 April, Year 2"). Clicking it clears the day filter. It is absent when no day is selected, and the other pills are all inactive while it shows.
- **Out of scope:** the year view's own day click, the pill order of the existing pills, and the filter rules.

## Capabilities

### New Capabilities

- `calendar-day-filter-pill`: the day pill, and the rule that a create does not filter.

### Modified Capabilities

None. The in-flight `add-calendar-block`, `add-calendar-day-click` and `add-calendar-typed-create` specs are edited in place, because none is in the main specs yet: where they said a create filters to the day or that no pill is active under a day filter, they now say the opposite or name the day pill.

## Impact

- Mod only; no Core, no save format, no network. `GuiDialogScribeCalendar` (the create and Handbook-add paths stop selecting the day; the day pill's clear), `ScribeCalendarContent` (the pill).
- No new lang keys: the label reuses the shared date format. TESTING.md gains items.
- Order: applies on top of `add-calendar-day-click`, `add-calendar-typed-create`, `add-calendar-year-view` and `add-calendar-hover-affordances`, none archived yet.
