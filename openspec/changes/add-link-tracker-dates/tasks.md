## 1. Core

- [ ] 1.1 Add `ScribeDateRules.CanCarryDate(kind)` (Task, Tracker, Link) and route `IsDatable`, `ShowsDate`, `PinShowsDate`, `PinCanDate` and `ScribeReminderInput.For` through it; flip the existing "Tracker is not datable / shows no date" tests and add cases for a Link, a Craft, a note, a quest objective, an assigned Tracker and an orphaned pin; Core tests pass.
- [ ] 1.2 Add `ScribeDateRules.CanRepeat(block)` (a plain Task, not assigned) and make `ScribeDocument.TrySetTaskRepeat` use it; unit tests: repeat refused on a dated Tracker and Link, still works on a plain Task, and `TrySetTaskDate` and `TryClearTaskDate` now work on a Tracker and Link.
- [ ] 1.3 Verify `DueDateToSend` and the batch row's `DueDate()` stay Task-only (a dated Tracker is sent undated) with the existing assignment tests unchanged; verify `ReconcileCraftIngredients` leaves an ingredient Tracker's date alone, with a test.
- [ ] 1.4 Calendar rules: with the widened `ShowsDate`, add `ScribeCalendarFilter` and `ScribeCalendarMonth` tests that a dated Tracker and Link bucket onto their day and fall under the status filters, ordered like a Task.

## 2. Pins and reminders

- [ ] 2.1 `ScribePinStore.DatedSnapshot` returns the date of any datable kind; Core or Atlas test that pinning a dated Tracker snapshots its date, that dating an already pinned Tracker updates the pin, and that clearing it clears the pin.
- [ ] 2.2 Confirm `ScribeModSystem.Reminders` and `ScribeReminderState` treat a pinned dated Tracker or Link as completable (test: reminding, checked stops it, a dated note and craft do not).

## 3. Row menu and server

- [ ] 3.1 Row menu: date entries follow `IsDatable` (now Tracker and Link) and the repeat entry follows `CanRepeat`; verify on a Tracker and a Link in the read view, editor view and Pin Tab, and that a Task's menu is unchanged.
- [ ] 3.2 Server set-date: an Atlas scenario dates, changes and clears a Tracker and a Link, refuses repeat on both with the in-game error and the authoritative document re-sent, and still refuses a note, a craft and an assigned Tracker.

## 4. Display

- [ ] 4.1 Chip placement: check a dated Tracker (counter) and Link (hyperlink affordance) on the read view, editor, Pin Tab and HUD; adjust only the chip's position if it collides; no new lang keys.
- [ ] 4.2 Calendar: a dated Tracker and Link appear on their day and in the list; if the text is blank, show the item or link label through the existing resolver; update the add-calendar-day-click delta wording "every plain Task" to "every datable row".

## 5. Docs and verification

- [ ] 5.1 `docs/calendar-roadmap.md`: record that Tracker and Link are datable and that assigned due dates and repeat for them are later; CHANGELOG Unreleased "Added" line.
- [ ] 5.2 Core and Mod build and test suites pass; the Atlas suite passes locally.
- [ ] 5.3 Playtest items in `TESTING.md`: date a Tracker and a Link from the menu, chip on each surface, pin and watch the HUD and a reminder, see them on the Calendar's day and list, no repeat entry, and a Craft's ingredient tracker's date survives a reconcile.
