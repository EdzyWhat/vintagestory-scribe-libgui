## Why

Only a plain Task can carry a date through the UI. A Tracker ("gather 20 flax") and a Link (a reference to an item's Handbook page) are exactly the rows players want on a calendar ("have 40 flax by the 12th"), but their menu has no date entries, they show no chip, they never appear on the Calendar's month view, and a pin of one never reminds. The data model already allows a date on any block and the status rules already classify Trackers and Links, so the gap is a single "plain Task only" gate repeated across the UI.

## What Changes

- **Datable rows are Tasks, Trackers and Links.** The row menu offers Add date, Change date and Clear date on a Tracker or Link that was not placed by an assignment, in every surface that dates a Task today (Notebook, Clockmaker's Notebook, Lectern, Chalkboard, Calendar, Scriptorium, the Assignment Desk's Editor tab, the Pin Tab). The server accepts the same set.
- **Chips.** A dated Tracker or Link shows the same date chip a dated Task shows (read and editor rows, Pin Tab, HUD), and a dated Tracker's counter is unchanged.
- **Pins and reminders.** A pin snapshots the date of a Tracker or Link, so the Pin Tab and HUD show its chip and a pinned, dated, unchecked Tracker or Link reminds like a Task. The chat reminder line names a pin by the text its row shows: a Tracker's have/need counter and item name, a Link's label, a Task's text.
- **The Calendar.** Because the Calendar's list, filters and month view are built on the same "shows a date" rule, a dated Tracker or Link appears on its day, in the list order and under the status filters. The Calendar draws each row by the text its Notebook row shows (a Tracker's counter and item name, a Link's label), because a Tracker has no text of its own. The in-flight `add-calendar-block` and `add-calendar-day-click` specs are edited to say so, and to offer the date entries on every datable row.
- **Dated only, no repeat.** Repeat (yearly now, the cadence submenu planned) stays on plain Tasks. A dated Tracker or Link is never offered it and the server refuses it.
- **A Tracker or Link never repeats**, even when an imported document stores a repeat flag on one: checking it does not roll its date over.
- **Assignments carry the date too.** The Assignment Desk's Editor tab offers the date entries on a Tracker or Link as on a Task. A dated Tracker or Link staged from a Notebook or from the Desk's own document is sent with its due date, shows the staged chip, and the date appears on the Inbox and Sent History rows, the Task Notice, the accepted copy, and its pin. The recipient still cannot change it, and a repeat flag is never sent.
- **Out of scope:** dating a Craft row (`add-craft-task-dates` adds it; generated ingredient Trackers are ordinary Trackers and are datable), quest objectives and notes (never dated), repeat for Trackers and Links, and TSV export (it drops the date of any kind that uses the reference cell; JSON, Scriptorium copy and the save format already carry it).

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `notebook-task-dating`: who is datable (the Desk Editor tab included), who shows a chip, what the server accepts and refuses (including repeat), the Repeat yearly entry on plain Tasks only, and a new requirement that a Tracker or Link never repeats.
- `pinned-task-tab`: chip and row-menu dating for Tracker and Link pins.
- `pinned-task-hud`: chip for Tracker and Link pins.
- `assignment-multi-item-creation`: a sent Tracker or Link row carries its due date, and a staged one shows its chip.
- `task-notice-item`: a sealed notice carries the due date of a dated Tracker or Link row and shows its chip.
- `date-reminders`: a pinned Tracker or Link reminds, and the chat line names a pin by its display text.

## Impact

- Core: `ScribeDateRules` (`IsDatable`, `ShowsDate`, `PinShowsDate`, `PinCanDate`, the completable input of `ScribeReminderInput`, `ShouldReportDateRefusal`, `NextOccurrence`), one shared "kind can carry a date" predicate, and a plain-Task predicate for repeat; `ScribeDocument.TrySetTaskRepeat` becomes Task-only; `DueDateToSend` sends the date of any datable kind.
- Mod: `ScribePinStore.DatedSnapshot` and the server's unresolvable-document pin fallback (both Task-only today), the row menu's date and repeat gates (including the Desk Editor tab), the batch row's `DueDate()`, the staged-row chip and the Task Notice chip, the reminder chat line, the Calendar's row text, and an in-game check of where the chip sits on Tracker and Link rows.
- No save-format change and no new message. New lang keys only if the reminder line needs a counter format.
- Existing data: dated Trackers and Links that already exist (JSON import, Scriptorium copy) become visible at once, with chips, Calendar entries and possible "already due" reminders on load.
- The in-flight calendar changes' specs are edited in place (wording on row text and "every datable row").
- Tests: Core rule tests flip from "Tracker is not datable" to the new answers (listed in the tasks); an Atlas scenario dates, pins and reminds a Tracker and a Link and refuses repeat.
- Archive order: `add-repeat-cadences` archives first, then this change rebases its four modified requirements onto the cadences wording (design D8).
