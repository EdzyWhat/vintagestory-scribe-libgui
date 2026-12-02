## 1. Create leaves the view alone

- [x] 1.1 Remove the `WithSelectedDay` call from `OnCreateSubmit` and from `TryDivertHandbookAdd`; nothing else in either changes.

## 2. The day pill

- [x] 2.1 Format the label with `ScribeWorldCalendar.Format` and the player's Date order setting; no new lang key.
- [x] 2.2 `ScribeCalendarContent` takes the selected date and builds one more pill after the filter pills while it is set: active styling, the formatted label, tap clears via a callback bound to `view.ClearSelectedDay()`.
- [x] 2.3 The dialog passes the selected date and the clear callback; the pill shows in the month and year views.

## 3. Docs and verification

- [x] 3.1 TESTING.md items (create does not filter, pill appears, pill clears, label in another month) with codes from `next-id.py`; `docs/calendar-roadmap.md` and CHANGELOG updated.
- [x] 3.2 `openspec validate add-calendar-day-filter-pill --strict` and `build/verify.sh Debug --no-restage` pass; restage when the game is closed.
