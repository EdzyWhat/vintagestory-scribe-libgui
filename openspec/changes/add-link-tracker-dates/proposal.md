## Why

Only a plain Task can carry a date through the UI. A Tracker ("gather 20 flax") and a Link (a reference to an item's Handbook page) are exactly the rows players want on a calendar ("have 40 flax by the 12th"), but their menu has no date entries, they show no chip, they never appear on the Calendar's month view, and a pin of one never reminds. The data model already allows a date on any block and the status rules already classify Trackers and Links, so the gap is a single "plain Task only" gate repeated across the UI.

## What Changes

- **Datable rows are Tasks, Trackers and Links.** The row menu offers Add date, Change date and Clear date on a Tracker or Link that was not placed by an assignment, in every surface that dates a Task today (Notebook, Clockmaker's Notebook, Lectern, Chalkboard, Calendar, Scriptorium, the Assignment Desk's Editor tab, the Pin Tab). The server accepts the same set.
- **Chips.** A dated Tracker or Link shows the same date chip a dated Task shows (read and editor rows, Pin Tab, HUD), and a dated Tracker's counter is unchanged.
- **Pins and reminders.** A pin snapshots the date of a Tracker or Link, so the Pin Tab and HUD show its chip and a pinned, dated, unchecked Tracker or Link reminds like a Task.
- **The Calendar.** Because the Calendar's list, filters and month view are built on the same "shows a date" rule, a dated Tracker or Link appears on its day, in the list order and under the status filters with no Calendar-specific change.
- **Dated only, no repeat.** Repeat (yearly now, the cadence submenu planned) stays on plain Tasks. A dated Tracker or Link is never offered it and the server refuses it.
- **Out of scope:** Craft rows and their generated ingredient trackers' own handling beyond "datable like any Tracker", quest objectives and notes (never dated), repeat for Trackers and Links, assignments (an assignment still carries a due date only for a plain Task, so a dated Tracker or Link staged on the Assignment Desk is sent undated), and TSV export (it drops the date of any kind that uses the reference cell; JSON, Scriptorium copy and the save format already carry it).

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `notebook-task-dating`: who is datable, who shows a chip, what the server accepts, and a new requirement that repeat is offered on plain Tasks only.
- `pinned-task-tab`: chip and row-menu dating for Tracker and Link pins.
- `pinned-task-hud`: chip for Tracker and Link pins.
- `date-reminders`: a pinned Tracker or Link reminds.

## Impact

- Core: `ScribeDateRules` (`IsDatable`, `ShowsDate`, `PinShowsDate`, `PinCanDate`, and the completable input of `ScribeReminderInput`), one shared "kind can carry a date" predicate, and a plain-Task predicate for repeat; `ScribeDocument.TrySetTaskRepeat` becomes Task-only.
- Mod: `ScribePinStore.DatedSnapshot` (Task-only today), the row menu's repeat entry gate, and an in-game check of where the chip sits on Tracker and Link rows.
- No save-format change, no new lang keys, no new message. The calendar-block specs are untouched except that the in-flight day-click delta's "every plain Task" wording is reworded when applied.
- Tests: Core rule tests flip from "Tracker is not datable" to the new answers; an Atlas scenario dates, pins and reminds a Tracker and a Link and refuses repeat.
- Archive order: this change modifies requirements that `add-repeat-cadences` also modifies, so whichever archives second must reconcile the headers.
