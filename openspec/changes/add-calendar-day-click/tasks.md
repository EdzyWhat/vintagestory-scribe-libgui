## 1. Hit areas

- [ ] 1.1 Verify in LibGUI which of two nested `GestureDetector`s receives a tap (innermost, or both); record the result in `VSAPI-NOTES.md`. If both fire or the outer wins, switch the day box to one tap handler that classifies the position against the number and task rectangles.
- [ ] 1.2 Day box: tap on the number and on a task line calls `OnDayFilter`; tap on the rest of the box calls `OnDayCreate`; right-click on a task keeps the row menu. Tapping the number or a task of the selected day clears the selection. Rename `OnDayClicked` to `OnDayFilter` through the content widget and dialog.

## 2. Core and server

- [ ] 2.1 `ScribeDocument.TryAddDatedTask(text, date, insertIndex)`: inserts a plain Task (unpinned, not repeating) with the date, returns false for blank text; unit tests (blank, trimmed, over-long text, position, the date is stored, no block cap on Calendar policy).
- [ ] 2.2 `ScribeAddDatedTaskMessage` and its registration, and the server handler beside `ScribeSetTaskDateMessage`: resolve the document, refuse while another player holds the editor lock or the document is read-only, insert, mark dirty, re-send the document.
- [ ] 2.3 Atlas scenarios: insert lands dated, lock refusal creates nothing, blank text creates nothing.

## 3. Create popup

- [ ] 3.1 Dialog state `createDay`; the popup widget (scrim, card titled with the date, text field with autofocus, Create, Cancel); Enter creates, Escape and a scrim click cancel; blank text does nothing.
- [ ] 3.2 On Create: apply the insert to an optimistic round-trip copy (`ApplyLocalOptimisticEdit`), send the message, set `selectedDay` to the day, close the popup, rebuild. `RefuseWhileLockedByOther` runs first.
- [ ] 3.3 New insert position follows the player's New Task Insert setting.

## 4. Lang and docs

- [ ] 4.1 Lang keys in `en.json` and the other 12 locales (popup title with the date, text field placeholder, Create, Cancel); `build/check-locales.py` passes.
- [ ] 4.2 `docs/calendar-roadmap.md` (record click areas, supersede the "Read-only month view" wording), `CHANGELOG.md` Unreleased line, and update `openspec/changes/add-calendar-block` wording that says left-clicking a day only filters.

## 5. Verification

- [ ] 5.1 Core and Mod build, Core tests and the Atlas suite pass.
- [ ] 5.2 Playtest items in `TESTING.md`: number click, task click, empty-space click opening the popup, creating, cancelling, blank text, Enter and Escape, the lock refusal with a second player, a crowded day, clicking the selected day again.
