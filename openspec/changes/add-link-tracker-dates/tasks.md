## 1. Core

- [ ] 1.1 Add `ScribeDateRules.CanCarryDate(kind)` (Task, Tracker, Link) and route `IsDatable`, `ShowsDate`, `PinShowsDate`, `PinCanDate` and `ScribeReminderInput.For` through it. Flip these existing assertions: `ScribeAssignedDatesTests.cs:28` (`ShowsDate` of a Tracker), `ScribePinDatesTests.cs:48` and `:60`, `ScribeReminderTests.cs:119-122` (a Link's `Completable`). Add cases for a Link, a Craft, a note, a quest objective, an assigned Tracker and an orphaned pin; Core tests pass.
- [ ] 1.2 Add `ScribeDateRules.CanRepeat(block)` (a plain Task: a Task with no assignment) and use it in `ScribeDocument.TrySetTaskRepeat` and in `NextOccurrence` (a block that is not a plain Task returns null, so a stored repeat flag on a Tracker or Link is inert). Unit tests: repeat refused on a dated Tracker and Link for both set and clear, still works on a plain Task, `TrySetTaskDate` and `TryClearTaskDate` now work on a Tracker and Link, and a checked, dated Tracker with a stored repeat flag does not roll over.
- [ ] 1.3 `ShouldReportDateRefusal` takes the operation: a repeat change is reported when `!CanRepeat`, a set or clear when `!IsDatable`, and the kind check comes before the no-op check. Update its unit tests (`ScribeAssignedDatesTests.ShouldReportDateRefusal_*`) and the call in `ScribeModSystem.PinOperations.cs`.
- [ ] 1.4 Verify `DueDateToSend` and the batch row's `DueDate()` stay Task-only; the assignment tests, including `AssignedTaskDateScenarios.cs` (a Tracker sent undated), pass unchanged. Verify with a test that `ReconcileCraftIngredients` and a batch-size change leave an ingredient Tracker's date alone (in the file that tests Craft reconcile).
- [ ] 1.5 Calendar rules: with the widened `ShowsDate`, add `ScribeCalendarFilter` and `ScribeCalendarMonth` tests that a dated Tracker and Link bucket onto their day and fall under the status filters, ordered like a Task. Update the `ScribeCalendarFilter` doc comment that says a tracker counts as undated.
- [ ] 1.6 Load test: a document that already holds a dated Tracker and a dated Link (as from JSON import) loads, classifies, pins with its date, and does not roll over when checked.

## 2. Pins and reminders

- [ ] 2.1 `ScribePinStore.DatedSnapshot` returns the date of any datable kind; test that pinning a dated Tracker snapshots its date, that dating an already pinned Tracker updates the pin, and that clearing it clears the pin.
- [ ] 2.2 The server's unresolvable-document fallback in `ScribeModSystem.PinOperations.cs` keeps the client-sent date for any datable kind (`CanCarryDate`), not only a Task; test pinning a dated Tracker from a host the server cannot resolve (a Notebook).
- [ ] 2.3 Confirm `ScribeModSystem.Reminders` and `ScribeReminderState` treat a pinned dated Tracker or Link as completable; tests: reminding, checked stops it, a met-but-unchecked Tracker still reminds, a dated note and a dated craft do not, and clearing or moving the date stops it.
- [ ] 2.4 Display text helper (Mod): one function returning a block or pin's display text (a Task's text; a Tracker's `have / need` and item name; a Link's label or item name, falling back to the stored code, never blank), built on `ScribeItemRef.ResolveDisplay`. The Tracker's count is the carried count (`ScribeTrackerCounter.TryResolveIngredient` and `CountCarried`) when it can be taken, else the pin's `CurrentQuantity`.
- [ ] 2.5 The reminder chat line (`WriteReminderLine`) uses the display text: the name part shortened to 60 characters and chat-escaped, the counter not counted. Add a lang key only if the counter needs its own format; `build/check-locales.py` passes. Tests (Core where the shortening is pure, otherwise Atlas): a Tracker's line shows the counter and item, a Link's the label, an unresolvable item shows its code, a Task's line is unchanged.

## 3. Row menu and server

- [ ] 3.1 Row menu (`ScribeDialogBase.RowMenu.cs`): date entries follow `IsDatable`, except that the Assignment Desk's Editor tab offers them on a Task only; `allowRepeat = view != PinTab && block is not null && CanRepeat(block)`; `RunDateAction`'s RepeatYearly case returns unless `CanRepeat`. Add a Core test on `ScribeRowMenuEntries.For` that a dated Tracker and Link get no repeat entry and a dated plain Task does. Verify on a Tracker and a Link in the read view, editor view and Pin Tab, that a Task's menu is unchanged, and that the Desk's Editor tab shows no date entries on a Tracker or Link.
- [ ] 3.2 Server: an Atlas scenario dates, changes and clears a Tracker and a Link, refuses a repeat set and a repeat clear on both with the in-game error and the authoritative document re-sent, and still refuses a note, a craft and an assigned Tracker.

## 4. Display

- [ ] 4.1 Chip placement: check a dated Tracker (counter) and Link (hyperlink affordance) on the read view, editor, Pin Tab and HUD, including a long chip wrapping at the HUD's row width; adjust only the chip's position if it collides; no new lang keys for the chip.
- [ ] 4.2 Calendar: the day box and the list use the display text helper (2.4), so a dated Tracker and Link show their counter and item name or label (`ScribeCalendarContent.cs` and `ScribeCalendarDayTask`); a crowded day and the "+N" count are unchanged. Check the Task Notice rows (`GuiDialogTaskNotice.cs`) use the same text.
- [ ] 4.3 Rows that already carry dates: confirm an assigned plain Task's chips on the Inbox, Sent History, staged rows and Task Notice are unchanged, and a dated Tracker staged from a Notebook shows no staged chip and is sent undated.

## 5. Docs and verification

- [ ] 5.1 `docs/calendar-roadmap.md`: record that Tracker and Link are datable, that assigned due dates and repeat for them are later, and that the reminder line uses the display text; CHANGELOG Unreleased "Added" line.
- [ ] 5.2 At archive time, after `add-repeat-cadences` has archived: rebase the four modified requirements here onto the cadences wording (design D8) and update the main `notebook-task-dating` Purpose line, which still says "plain tasks". Also the `add-calendar-block` tasks line 22 wording ("every plain Task") is history and stays.
- [ ] 5.3 Core and Mod build and test suites pass; the Atlas suite passes locally.
- [ ] 5.4 Playtest items in `TESTING.md`: date a Tracker and a Link from the menu, chip on each surface, pin and watch the HUD, a reminder line showing the counter and item or link name, both on the Calendar's day and list with the same text, no repeat entry, no date entries on the Desk's Editor tab for a Tracker or Link, and a Craft's ingredient Tracker's date survives a reconcile.
