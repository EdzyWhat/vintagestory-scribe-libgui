## Why

The Calendar's month view lets a player filter to a day, but creating a task for a date still means leaving for the Edit tab, adding a task and then dating it from the row menu. Clicking the day you mean is the natural way to schedule something. The click areas of a day box also need to be told apart: the number and an existing task both mean "show me this day", while empty space means "put something here".

## What Changes

- Left-clicking an existing task on a day box filters the list to that day, exactly like clicking the day number. Right-click on the task still opens the row menu.
- Left-clicking an empty spot in a day box (not the number, not a task) opens a small popup inside the Calendar: a text field with Create and Cancel. Create adds one plain Task dated for that day.
- Creating works from the Calendar's read view without entering the Edit tab. It is refused while another player holds the editor lock, and in a read-only document, like every other edit.
- After creating, the list stays filtered to that day so the new task is visible.
- The day-click behavior is written as two callbacks (filter to a date, create on a date) that the later year view reuses unchanged.
- Supersedes the add-calendar-block statements that a left-click on a day only filters and that task creation is a follow-up.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `calendar-block`: the day-click requirements (what a left-click on a day, its number, a task and empty space does), plus creating a dated task from the Calendar view. This capability is introduced by the unarchived `add-calendar-block`, so this change must be archived after it.

## Impact

- `src/Mod/ScribeCalendarContent.cs`: day box hit areas, the create popup.
- `src/Mod/GuiDialogScribeCalendar.cs`: popup state, the filter and create callbacks.
- A new client-to-server message and handler to add a dated Task to a block's document (the read view has no create path today; dating uses `ScribeSetTaskDateMessage`).
- `src/Core/ScribeDocument.cs`: a dated-task insert that the server handler and tests use.
- Lang keys for the popup in all 13 locales. `TESTING.md`, `docs/calendar-roadmap.md`, `CHANGELOG.md`.
