## 1. Core

- [x] 1.1 `ScribeDocument` insert for a list of Tracker, Link or Craft blocks at an index with a date: fresh task ids, the date set only on the batch's depth-0 block (so a Craft parent is dated and its ingredient Trackers stay undated), no pin and no repeat. Reject any other kind. Core tests for each kind, a Craft with ingredients, and an invalid date.

## 2. Server

- [x] 2.1 `ScribeAddDatedBlocksMessage` (document id, date, serialized blocks, insert position) registered beside `ScribeAddDatedTaskMessage`; the handler refuses while another player holds the editor lock, in a read-only document, for an invalid date or for a kind outside Tracker, Link, Craft and a Craft's ingredient Trackers, and every refusal re-sends the authoritative document. Atlas scenarios: each kind inserted dated, the Craft dated and its ingredients not, the lock and read-only refusals.

## 3. Client

- [x] 3.1 `ScribeCalendarCreatePopup`: a caret beside Create listing Tracker, Link and Craft (no remembered selection), and an always-present Cancel; it takes the date and the callbacks (create from text, arm the day, cancel).
- [x] 3.2 `armedDay` on the Calendar dialog: a caret entry sets it, keeps the popup open with a "pick an item in the Handbook" line, and opens the Handbook as `DispatchItemKindGuide` does; the day clears after one add (closing the popup), on Cancel, Escape or a click outside the popup, and when the dialog closes.
- [x] 3.3 Divert a Handbook add to the armed Calendar before the editor path in `ScribeDialogBase.TryHandbookAppend` (the Calendar dialog only): build the Tracker, Link or Craft blocks as the editor path does (including `ReconcileCraftFromSignature`), send the message, apply the optimistic copy and clear the armed day, leaving the list filter and selected day unchanged. A dialog with no armed day behaves exactly as before.
- [x] 3.4 Lang keys for the caret entries and the Handbook line in all 13 locales; `build/check-locales.py` passes.

## 4. Docs and verification

- [x] 4.1 Edit the in-flight `add-calendar-day-click` spec requirement "Left-clicking empty space in a day creates a task for that day" so its closing sentence no longer says the popup offers no other kind and points at this change; `docs/calendar-roadmap.md` notes typed creation; CHANGELOG Unreleased "Added" line.
- [x] 4.2 Core, Mod and Atlas suites pass.
- [x] 4.3 Playtest items in `TESTING.md`: the caret lists Tracker, Link and Craft; choosing one keeps the popup open and opens the Handbook; Add to Scribe, Add Link and Add Crafting Task each land on the clicked day (the Craft dated, its ingredients not); no editor lock or tab switch; Cancel and Escape close the popup and forget the day; a second Handbook add goes through the normal flow; a locked Calendar refuses with the usual message; a Notebook's Handbook add is unchanged.
