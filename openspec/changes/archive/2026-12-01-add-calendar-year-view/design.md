## Context

The Calendar dialog draws a month view (`ScribeCalendarContent`, model `ScribeCalendarMonth`) beside a filterable list. Dialog state holds `viewedMonth`, `selectedDay`, `createDay` and `armedDay`. A month view day click toggles `selectedDay` (`OnDayFilter`). The header row is Today, previous, next, then the title. The calendar shape (`IScribeCalendarShape`) gives each month's day count and clamps dates. `ScribeDate.MaxYear` is 9999 today and is used by the month model, the date picker model and the shape's clamp.

## Goals / Non-Goals

**Goals:** see a whole year at a glance, mark days that have tasks, jump to a day or month, and move back to the month view.

**Non-Goals:** task text or counts, intensity shading, creating from the year view, projecting repeats, drag to reschedule.

## Decisions

**D1. A Core year model.** `ScribeCalendarYear.Build(int year, IReadOnlyList<ScribeBlock> blocks, ScribeDate today, IScribeCalendarShape shape)` returns twelve `ScribeCalendarMonthGrid` records (month, then per day a record of day number, `HasTask` and `IsToday`). It makes one pass over the blocks and applies `shape.Clamp` once per block and to today, as `ScribeCalendarMonth.Build` does. A day `HasTask` when `ScribeDateRules.ShowsDate` holds for a block whose clamped date falls on it, the same rule the month view buckets by, so done tasks count and repeats are not projected. A test checks that a year's marked days equal the union of the twelve `ScribeCalendarMonth` models' non-empty days. Rejected: building twelve month models, which carry index lists the year view never uses.

**D2. One highlight fill, no scale.** A day is marked or not; the cells are too small for a legible gradient and the list already gives counts. The fill is a low-alpha `colors.Primary` behind the number in `OnSurface`; the today border (`Primary`) and selected border (`OnSurface`) draw over it, so all three can show at once. It is checked on light and dark backdrops in the playtest, since `Primary` can vanish on dark boards; if it does, the fill uses `OnSurfaceVariant` instead.

**D3. Dialog-only view state, with the transitions in Core.** A `ScribeCalendarView` record (mode, viewed month, viewed year, selected day) has pure methods: enter the year view (year from the viewed month, so `viewedMonth ?? today's month`), return to the month view, pick a day (month view on that month, day selected, never toggled), pick a month (month view on that month, selected day cleared), previous and next year, and the year clamp. The dialog holds one and calls them, so the transitions are unit-tested and the dialog only draws. The state is not saved, survives tab switches (the dialog instance lives for the open) and resets on open. Entering the year view also clears `createDay` and `armedDay`; `TryDivertHandbookAdd` returns false without consuming a day while the year view shows, and the year layout is never given the create popup.

**D4. One cap of 255 for both views.** `ScribeDate.MaxYear` becomes 255, so the month view, the date picker and the year view share one range (Year 1 to 255, about 3,000 in-game months) and the year range needs no relation to today's year. Why 255: it is more than a world will reach, and it matches the one-byte storage the day already uses. A stored year above 255 reads as no date through the existing `TryCreate` path (the dated-task "Invalid stored dates" requirement gains this case). Dates are unreleased, so only development worlds can hold one. Rejected: today + 10 (it hid tasks and clamped the viewed year silently) and keeping 9999 (a 9,999-year grid is not reachable in play).

**D5. Layout.** The header row mirrors the month view's: Today, Month, previous year, next year, then the left-aligned title, which uses `calendar-year-title`. The twelve months sit in four columns by three rows. Each month has a name header (the click target for opening that month) over a grid of cells with `ScribeCalendarMonth.ColumnsFor(dayCount)` columns. The whole cell is the hit target. The number's font is a fixed fraction of the cell height; below a floor of 7 px (`ScribeCalendarYearContent.MinNumberFont`, an initial value the playtest tunes) the number is omitted and the cell stays clickable. Cell sizes are estimated from the dialog's inner size, as the month view's are, so the pane never scrolls. The year pane does not scroll. It lives in its own file (`ScribeCalendarYearContent`) so the month layout file does not grow. A large days-per-month world makes many widgets per rebuild (12 months times N cells); rebuilds happen only on a click or navigation, and the playtest includes a 30-day world.

**D6. Redraw on a new world day.** The existing day-change check in `OnRenderGUI` rebuilds the body, which redraws whichever view is showing; a task verifies this for the year view.

**D7. The year view is an explicit exception to the shared day-click requirement.** The in-flight `add-calendar-day-click` requirement says every day view invokes the filter or create callbacks the same way. The year view instead has an "open this month on this day" callback, and the requirement is reworded in place to say so.

## Risks / Trade-offs

- **Small hit targets** when a world has many days per month. The whole cell is clickable, and the list holds the text.
- **Lowering `MaxYear`** discards any stored year above 255 as no date. Dates are unreleased; the Core tests that used 9999 move to the constant.
- **The header row is crowded.** Two buttons now sit beside Today; the title may wrap as it already can.
- **The fill is a guess until seen in game.** D2 names the fallback.

## Open Questions

None.
