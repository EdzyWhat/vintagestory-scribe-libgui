## 1. Core: gating, document operations, picker model, chip text, completion

- [x] 1.1 Add `ScribeDateRules.IsDatable(block)` (`Kind == Task`, `Assignment == null`), extend `ScribeRowMenuEntries.For` with `canDate` and `hasDate`, and add the `AddDate`, `ChangeDate`, `ClearDate` and `RepeatYearly` actions in the order Edit, Pin, date group, Delete; extend the matrix tests in `tests/Core.Tests` (read editable, read-only, editor, Pin Tab, dated and undated, datable and not) and verify they pass
- [x] 1.2 Add `ScribeDocument.TrySetTaskDate(taskId, date)` (keeps the repeat flag), `TryClearTaskDate(taskId)` and `TrySetTaskRepeat(taskId, repeat)` (datable blocks only; repeat ignored on an undated block; each returns whether it changed) and verify tests for identity kept, a pin-store-keyed `TaskId` unchanged, a non-task block, an assigned task, an unknown id, a clear that drops the repeat flag, and a repeat on an undated task
- [x] 1.3 Add `ScribeDatePickerModel` (month, day and year stepping, clamps, start from a date or today, `ToDate`) and verify tests for: the day stepper stopping at 1 and at the month length with no carry, an explicit uneven `IScribeCalendarShape` (a day clamps down on a month change and does not return), the month stepper carrying into the year and blocked at Year 1 month 1 and Year 9999 month 12, the year bounds with no wrap, a starting year above 9999, and a starting day past the month's end
- [x] 1.4 Add `ScribeDateChipText.For(status)` returning `(StatusLangKey, Count, TemplateLangKey)` (null status key and the date-only template for Done) and verify tests for Due today, in 1 day, in N days, Overdue (1 day), Overdue (N days), a clamped stored day and Done
- [x] 1.5 Superseded by 8.1: the repeat-aware completion rules (`ScribeCompletion.EffectivePolicy`, discard suppression) were built here and are removed by the revision group

## 2. Menu host: toggle entries, refresh and the row wiring

- [x] 2.1 Add `Checked` to `ScribeRowMenuItem` and a toggle tile (leading checkbox square, stays open on choose) to `ScribeRowMenuHost`; verify it compiles and that a unit-level host test shows a toggle item does not close the menu and an action item does (the in-game check follows in 4.6)
- [x] 2.2 Add `RefreshItems` to the host (replace only the Edit entry and the date group, leave Pin or Unpin and Delete as opened, recompute the placement from the new count, rebuild the follower) and call it from `ScribeDialogBase.ServiceRowMenu` when the freshly resolved Edit entry or date group differ in `LabelLangKey`, `Checked`, `CloseOnChoose` or `SeparatorBefore`; keep `Tick` as the single closer for a vanished row and close the menu through `Close()` when the task still exists but resolves to no entries; verify the comparison with a Core or Mod unit test
- [x] 2.3 Add the `SupportsRowDates` switch to `ScribeDialogBase` (false for the Tablet and the Assignment Desk) and pass `canDate` and `hasDate` from `RowMenuItems` (datable, view, document not read-only); verify no date entries resolve on a Tablet, the Desk or the Pin Tab, on an assigned task, or on a note

## 3. Date picker

- [x] 3.1 Add the `ScribeDatePicker` overlay (barrier that consumes a left-click outside and handles right-clicks as the menu's barrier does, follower linked to the row through new `LinkOf` and `RenderOf` on the host, month, day and year steppers, Set and Cancel) on `ScribeDatePickerModel`, owned by the row-menu host, which ticks it so it closes when its row goes away or scrolls out of view; choosing Add date or Change date closes the menu first
- [x] 3.2 Close the picker on view switch, dialog close, the editor closing and another player taking the lock, and make the two Escape call sites in `ScribeDialogBase` call one method that closes the open picker or the open menu; verify the picker closes in each case with a host-level test where the host can be driven without the game

## 4. Setting dates

- [x] 4.1 Wire `AddDate`, `ChangeDate`, `ClearDate` and `RepeatYearly` into `RunRowMenuAction`, `RunReadRowAction` and `RunEditorRowAction` (the Pin Tab action is unchanged) and into the picker's result callback, so choosing an entry opens the picker or applies the operation for the current view; verify with a build and the tests in 4.2 to 4.4
- [x] 4.2 Editor view: Set, Clear and Repeat yearly change the scratch block, set `isDirty`, call `RebuildBody()` and re-home focus through `pendingFocusRow`; verify a date set in the editor survives close and reopen, appears in the read view, leaves the caret on its row, and is lost when the editor closes without saving
  - Confirmed 2026-11-17: TESTING.md `00000106` "(no note)" (submission 2026-11-17T16-37-54)
- [x] 4.3 Add `ScribeSetTaskDateMessage` (`Operation`, date parts, `Repeat`), register it on the channel, and add `OnServerReceivedSetTaskDate` calling the public `SetTaskDateForPlayer` (like `OnServerReceivedDeleteTask` and `DeleteTaskForPlayer`): resolve the document, refuse when another player holds the editor lock (`docHost.IsEditorLockHeldByOther(player.PlayerUID)`, then `player.SendIngameError("scribe-lectern-locked", Lang.Get("scribe:scribe-gui-locked"))`) and silently for an unresolvable document, an unknown task, a non-datable block, a read-only document or an invalid date, ignore a repeat change on an undated task, otherwise call the matching `ScribeDocument` operation and then `PersistFromReader`; on every refusal re-send the authoritative document to the sender (read the host's existing per-player document sync and reuse it, or add one to `IScribeDocumentHost`); add Atlas scenarios for allowed set, clear and repeat, each refusal including the re-send to the sender, set-date keeping the repeat flag, and that the date, repeat flag and pins survive a save and reload
- [x] 4.4 Read view: Add date, Change date and Repeat yearly check the lock when chosen (locked message, picker does not open); Set, Clear and Repeat send the operation and apply it optimistically to a codec round-trip copy through `ApplyLocalOptimisticEdit`; verify the date appears for a second viewer, that two quick Repeat clicks end where they started, that a locked document keeps the old date, and that a refused change reverts the chip
- [x] 4.5 In-game: open the menu on an undated and a dated task in the editor and read views; verify Add date becomes Change date after a date is set (`RefreshItems`), that a second player's change shows in an open menu, that the menu flips above or below as its height changes, that it closes when its row loses all entries, and that Repeat yearly shows and flips its state without closing the menu
  - Confirmed 2026-11-17: TESTING.md `00000101` "(no note)" (submission 2026-11-17T16-37-54)
- [x] 4.6 In-game: verify the picker opens at today and at an existing date, that Cancel and Escape change nothing, that Escape closes the picker or the menu, whichever is open, that a left-click outside is consumed, that a right-click on another row, the same row and empty space behave as specified, and that scrolling the row out of view closes it
  - Confirmed 2026-11-17: TESTING.md `00000102` "(no note)" (submission 2026-11-17T16-37-54)

## 5. Date chip

- [x] 5.1 Add the date, repeat flag and status fields to `ScribeReadRowData` and `ScribeEditRowData` and update every construction site (the read and editor builders; the Pin Tab, the Assignment Desk and the Task Notice construct rows without chip data); add the four `ScribeRowConstants` colors (`DateChipDue`, `DateChipOverdue`, `DateChipUpcoming`, `DateChipDone`) and the chip to read rows under the task text, built from props in `Build` so a reused row refreshes after `OnMyPinsChanged`, with the deleted-row ghost snapshot including the chip's height; verify in-game on a Notebook and a Lectern for upcoming, due today, overdue and checked tasks, including a depth-1 subtask and a task deleted by the Delete policy
  - Confirmed 2026-11-17: TESTING.md `00000107` "(no note)" (submission 2026-11-17T16-37-54)
- [x] 5.2 Add the chip to editor rows with the same appearance and data and verify it lines up with the text in both views and that wrapping text keeps it beneath
  - Confirmed 2026-11-17: TESTING.md `00000107` "(no note)" (submission 2026-11-17T16-37-54)
- [x] 5.3 Verify the chip updates in an open dialog when the Date order setting changes (through `MyPinsChanged`) and does not change across midnight until a rebuild, and shows no chip on notes, trackers, assigned tasks, Tablets, the Pin Tab and the Task Notice
  - Confirmed 2026-11-17: TESTING.md `00000108` "(no note)" (submission 2026-11-17T16-37-54)

## 6. Completion, copies and tests across surfaces

- [x] 6.1 Verify that completion ignores the repeat flag: Atlas scenarios through the server (`CompleteTaskForPlayer`) for a dated repeating task under Delete (deleted, other tasks untouched), Keep, Sink, Unpin and UnpinSink, and Bound and Discard parents; verify in-game that a repeating task checked under Delete is deleted
- [x] 6.2 Add tests that dates and repeat flags survive the clipboard export and import and the Scriptorium transfer, that assignment placement and the Assignment Desk capture still drop the date, that clearing a date keeps a pin attached, and that the Pin Tab menu has no date entries

## 7. Text and release notes

- [x] 7.1 Add the 16 new lang keys named in `design.md` to `en.json` and the 12 other locales, check that the middle dot of `scribe-datechip` exists in the task fonts, and run `build/check-locales.py`
- [x] 7.2 Update the Editor Features handbook text in all 13 locales to mention dates and the row menu's date entries, using the same wording as the menu labels
- [x] 7.3 Add playtest items to `TESTING.md` for each scenario in the spec, including the locked read-view change, a refused change reverting, a repeating task completed under each completion policy and subtask behavior (all act as for a non-repeating task); run `build/verify.sh` with the client closed and verify Core and Atlas are green

## 8. Revision: completion ignores the repeat flag

Decided after the first implementation: Delete deletes a checked dated task, repeating or not. The code built for
tasks 1.5 and 6.1 must be removed.

- [x] 8.1 Remove `ScribeCompletion.EffectivePolicy` and its calls in `ApplyLeaf`, `ApplyBoundParent` and `ApplyDiscardParent`, and the discard-children suppression, so completion decides from the player's policy and Subtask Behavior alone as it did before this change; verify the existing completion tests pass unchanged
- [x] 8.2 Delete the repeat-aware completion tests in `tests/Core.Tests` (the `EffectivePolicy` matrix and the discard-suppression cases) and the `CompletingARepeatingTask_UnderDelete_SinksItAndKeepsThePin` and `CompletingARepeatingTask_UnderUnpin_StillUnpins` scenarios in `tests/Integration.Tests/DatedTaskScenarios.cs`; add one Core test and one Atlas scenario that a repeating dated task checked under Delete is deleted and a different task stays
- [x] 8.3 Remove the server and HUD exemptions: the unresolvable-source branch of `CompleteTaskForPlayer` and the HUD's pending completion follow the player's policy again with no repeat check; verify a repeating pinned task under Delete fades out of the HUD and is removed
- [x] 8.4 Remove the `TESTING.md` items that test the repeating-task exemption and add one that a repeating task checked under Delete is deleted
