## 1. Core

- [x] 1.1 `ScribeDate.MaxYear` becomes 255; update the Core tests that use 9999 literally (pin codec) and add one for a stored Year 256 reading as no date (JSON and binary).
- [x] 1.2 `ScribeCalendarYear.Build(year, blocks, today, shape)` returning twelve `ScribeCalendarMonthGrid` records with per-day `HasTask` and `IsToday` (one pass over the blocks; `shape.Clamp` for blocks and today). Core tests: marked and unmarked days, a done-only day, a clamped day, undated and note rows ignored, a repeating task marking only its stored date, today, and agreement with the union of twelve `ScribeCalendarMonth` models.
- [x] 1.3 `ScribeCalendarView` record with pure transitions: enter the year view (year from the viewed month, or today's month when none), return to the month view, pick a day (always selects), pick a month (clears the selected day), previous and next year (stop at 1 and 255). Core tests for each, including picking the already-selected day and the range ends.

## 2. Client

- [x] 2.1 `ScribeCalendarContent`: the Year button in the month header row (Today, Year, previous, next, title), taking its click as a callback.
- [x] 2.2 `ScribeCalendarYearContent` (new file): the year header (Today, Month, previous year, next year, `calendar-year-title`), four by three month grids with clickable month names, whole-cell day targets, the highlight fill, today border and selected-day border, and the omit-the-number rule below the font floor (the floor value recorded in design D5). Left-click only.
- [x] 2.3 `GuiDialogScribeCalendar`: hold a `ScribeCalendarView`, route the Year and Month buttons, year navigation, Today, day and month clicks through it; entering the year view clears `createDay` and `armedDay`; `TryDivertHandbookAdd` does nothing while the year view shows; verify the day-change rebuild redraws the year view.
- [x] 2.4 Lang keys `calendar-year`, `calendar-month`, `calendar-year-title` in all 13 locales; `build/check-locales.py` passes.

## 3. Docs and verification

- [x] 3.1 Edit the in-flight specs in place: `add-calendar-block` "The month view lays out one month by day" (header row: Today, Year, previous, next, title; the shared year cap) and `add-calendar-day-click` "Day clicks are one behavior for every day view" (the year view opens a month on a day instead). Rewrite `docs/calendar-roadmap.md`'s year view description (one colour, day click selects, Month button, Year 1 to 255) and mark item 6; CHANGELOG Unreleased "Added" line.
- [x] 3.2 Core, Mod and Atlas suites pass.
- [x] 3.3 Playtest items in `TESTING.md`: Year opens on the viewed month's year and Month returns to that month; highlighted days match the list and share one fill regardless of count; today and selected borders show with the fill on light and dark backdrops; a day click opens its month with the list filtered (also when already selected); a month name opens it with no selected day; Year closes an open create popup and an armed day; previous and next stop at Year 1 and 255; Today returns to today's year; the year view survives a tab switch; the today border moves at a day change; reopening starts in the month view; a 30-days-per-month world stays clickable.
