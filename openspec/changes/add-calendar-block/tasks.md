## 1. Core

- [x] 1.1 Add the pure calendar filter: which of All, Today, Upcoming, Past, Overdue, Completed, Incomplete, Undated a row belongs to, built on `ScribeDateRules.Classify` (notes and quest objectives only under All and Undated), plus the list ordering (date ascending, ties in document order, undated last); unit tests for each filter, the chip/filter agreement, ties, subtasks, a clamped date, completed and uncompletable rows.
- [x] 1.2 Add the pure month grid model: for a viewed year and month, the shape and today, the day cells (number, is-today, tasks bucketed by clamped date in document order), previous and next month crossing years, and whether the view is on today's month; unit tests for a uniform shape of several days-per-month values, a non-uniform shape, month and year rollover at both ends (year 1 and the maximum year), a day past the month's end, and today at the edges.
- [x] 1.3 Add `DeleteBecomesSink` to `ScribeDocumentPolicy` (false in `Unlimited`, `Tablet`, `UneditableTablet`) and the mapping that returns the effective completion policy; unit tests for all five policies with the flag on and off.

## 2. Block and host

- [x] 2.1 Add `BlockScribeCalendar` and `BlockEntityScribeCalendar` mirroring the Chalkboard (wall mount, hints, default title key, mesh cache key, policy `Unlimited with { DeleteBecomesSink = true }`, page art and aspect), register `BlockCalendar` and `Calendar` in `ScribeModSystem`, and add the block type JSON, placeholder texture and shape (a copy of the chalkboard shape with its own texture), the GUI background, and a creative inventory entry. No recipe, no handbook entry.
- [ ] 2.2 Confirm the wall-mount behaviour matches the Chalkboard in all four directions and that breaking the wall breaks the block (in-game check; the existing `side` variant and rotation table are reused).

## 3. Delete behaves like Sink

- [x] 3.1 Apply the effective-policy mapping with the source document's policy at every place a Completion Policy enters `ScribeCompletion`: the dialog's read-view and editor completion, the server's `CompleteTaskForPlayer` and `CompleteUnpinnedTaskAtSource`, and any other caller found by searching for `ApplyLocal`, `ApplyGivenDone`, `Decide` and `ApplyDelete`; list the call sites in the commit.
- [x] 3.2 Atlas scenarios: a Delete-policy player completes a calendar task from the read path, from a pin (HUD and Pin Tab path) and unpinned at source, and the task stays checked and sunk; the same player deletes it by hand and it goes; a Notebook, Lectern and Chalkboard still delete on completion.

## 4. Dialog

- [x] 4.1 Add `ScribeLecternView.Calendar`, `GuiDialogScribeCalendar` (thin subclass with the Chalkboard-style theme seams as needed), the landing-view override, the nav button, and view switching that keeps the viewed month and filter for the life of the dialog.
- [x] 4.2 Build the left list: filter pills (reusing the pill widget and style of the read view), rows under the date-sorted order with date chips, the "Undated" section, the empty state, right-click for the row menu, struck-through and dimmed completed rows.
- [x] 4.3 Build the month view: title with month name and displayed year, previous and next, Today, previous and next buttons and the left-aligned title on one row, day boxes wrapped to the world's days per month, today's accent border, task text and "+N" overflow, completed tasks struck through and dimmed, vertical scroll when the grid cannot fit; the view rebuilds when the in-game date changes (reuse `ShouldRebuildForDayChange`).
- [x] 4.4 Right-click a task in the list or on a day opens the standard row menu with date entries on every plain Task; left-clicking a task does nothing.
- [x] 4.5 Left-clicking a day filters the list to that day: highlighted box, no active pill, click again or a pill to clear, selection kept across month changes.

## 5. Lang and docs

- [x] 5.1 Lang keys in `en.json` and the 12 other locales, listed by exact name in the commit: block name, interaction hints, default title, the eight filter pills, Undated, the empty-state message, Today, the month title and the overflow count (the previous and next buttons are the glyphs < and >, with no text); `build/check-locales.py` must pass.
- [x] 5.2 `docs/calendar-roadmap.md`: mark change 5 as in progress or done, record the Calendar-view-replaces-Read decision and that click-a-day creation and the calendar-aware editor are a follow-up change; add a CHANGELOG Unreleased "Added" line (the Calendar block, creative only).
- [x] 5.3 `VSAPI-NOTES.md`: add anything non-obvious learned about wall mounting or the pending-append seam while applying.

## 6. Verification

- [x] 6.1 Core and Mod build and test suites pass; the Atlas suite passes locally.
- [x] 6.2 Playtest items in `TESTING.md` for: placing and opening on each wall side; list order and each filter; month navigation, year rollover, Today button; a crowded day; dating an undated task from the list and moving it to its day; completing under each policy including Delete; HUD and Pin Tab completion of a calendar task; Undated section; viewed-month restore across tabs; day change while open; a different days-per-month world setting.
