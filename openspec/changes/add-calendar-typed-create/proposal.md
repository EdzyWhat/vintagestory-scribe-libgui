## Why

The Calendar's day-click popup creates only plain Tasks. A player planning "40 flax by the 12th" or "read the Clay page before the 20th" has to leave the Calendar, add the Tracker or Link in a Notebook or the Edit tab, then come back and date it. With Trackers and Links now datable (`add-link-tracker-dates`), the Calendar can create them on the day that was clicked.

## What Changes

- The Calendar's create popup gains a caret beside Create that lists **Tracker, Link and Craft**. Create with the text field still makes a plain Task. No chosen type is remembered.
- Picking Tracker, Link or Craft **keeps the popup open**: it remembers the clicked day and opens the Handbook. The popup always has a **Cancel**; Cancel (and Escape or a click outside) closes it and forgets the day.
- The Handbook's **Add to Scribe** click decides what is created (a Tracker, a Link or a Craft, whatever that page offers); the caret entry is only the prompt that opens the Handbook.
- That one Handbook add goes to the Calendar's own document, is dated the remembered day, closes the popup, and does not take the editor or switch the dialog to the Edit tab. The player can change a Tracker's or Craft's quantity afterwards in the Edit tab. The remembered day clears after the add, on Cancel, or when the Calendar closes.
- A **Craft** created this way is not itself dated (a Craft parent cannot carry a date); each of its generated ingredient Trackers is dated the remembered day.
- Refusals are unchanged: another player holding the editor lock, or a read-only document, refuses the add with the usual message and creates nothing.
- **Out of scope:** an embedded item picker (the earlier "search-first picker" idea was never built; this change uses the Handbook), a quantity field in the popup, dating a Craft parent, quest Links, notes, and the year view itself (it will reuse the same popup and callback).

## Capabilities

### New Capabilities

- `calendar-typed-create`: the caret, the one-add remembered day, how a Handbook add is routed to the Calendar's document and dated, and Craft ingredient dating.

### Modified Capabilities

- `handbook-scribe-entry`: an "Add to Scribe" click made while a Calendar day is remembered adds to the Calendar's document, dated that day, without entering the editor.

The in-flight `add-calendar-day-click` spec (the requirement "Left-clicking empty space in a day creates a task for that day", which says the popup offers no other kind) is edited in place to point at this change, because that capability is not in the main specs yet.

## Impact

- Mod: `ScribeCalendarCreatePopup` (the type control), `ScribeCalendarContent` and `GuiDialogScribeCalendar` (the remembered day, the popup staying open while armed), `ScribeModSystem.Handbook` and `ScribeDialogBase.Handbook` (route an add to the armed Calendar before the editor path), a client-to-server message that adds blocks to a document at a date (a sibling of `ScribeAddDatedTaskMessage`), and its server handler with the same lock, read-only and size refusals.
- Core: a `ScribeDocument` insert that places Tracker, Link or Craft blocks with a date and fresh ids, dating ingredient Trackers rather than the Craft parent.
- Lang keys: the caret's entries and the "pick in the Handbook" hint (13 locales; `build/check-locales.py`).
- No save-format change. A new network message (mirrors `ScribeAddDatedTaskMessage`).
- Depends on `add-link-tracker-dates` (Tracker and Link datable) and `add-calendar-day-click` (the popup).
