## Why

The Calendar shows one month at a time. A player planning a season ("flax in spring, harvest in autumn") has to page month by month to see where their dated tasks fall. A year view shows all twelve months at once and lets the player jump to any day.

## What Changes

- The month view's header row gains a **Year** button. It switches the Calendar's right-hand side to a **year view**: twelve small months, each a grid of day numbers (no task text). In the year view the same button reads **Month** and switches back to the month view, unchanged.
- A day that has at least one dated task is drawn in **one highlight color**; there is no intensity scale. Today keeps the accent border, and the selected day keeps the month view's heavier border.
- **Clicking a day** opens the month view on that month and selects that day, so the list filters to it. The click always selects; unlike the month view it never clears an already-selected day. **Clicking a month's name** opens that month and clears the selected day.
- The year view has **previous year, next year and Today** buttons and a title with the displayed year. Years run from **Year 1 to Year 255** in both views: the date cap (`ScribeDate.MaxYear`) drops from 9999 to 255, so both views and the date picker share one range. A stored date past Year 255 reads as no date. The previous and next buttons stop at the ends.
- The year view has no create popup. Opening it dismisses an open create popup and any day armed for a Handbook add.
- The view mode and viewed year are dialog-only state, like the viewed month and the filter: they survive switching tabs and reset when the dialog opens. A new open starts in today's month view.
- **Out of scope:** task text or counts in the year view, count-based shading, projecting repeating tasks into future years, the create popup in the year view, drag to reschedule, and the block face.

## Capabilities

### New Capabilities

- `calendar-year-view`: the Year and Month buttons, the twelve-month grid, the day highlight, the year navigation and range, and how a day or month click opens the month view.

### Modified Capabilities

- `dated-task`: the accepted year range is 1 to 255 instead of 1 to 9999.

The in-flight `add-calendar-block` requirement "The month view lays out one month by day" (the header row's contents) and the in-flight `add-calendar-day-click` requirement "Day clicks are one behavior for every day view" (which names the year view) are edited in place, because those capabilities are not in the main specs yet. This change is applied and archived after `add-calendar-block`, `add-calendar-day-click` and `add-calendar-typed-create`.

## Impact

- Core: `ScribeCalendarYear` and a `ScribeCalendarView` transition record beside `ScribeCalendarMonth`; `ScribeDate.MaxYear` becomes 255 (the binary and JSON codecs already read dates through `TryCreate`, so an out-of-range stored year becomes "no date"; dates are unreleased, so only development worlds can hold one). No VS API.
- Mod: `GuiDialogScribeCalendar` (view state, handlers), `ScribeCalendarContent` (the Year/Month button and the year layout, split into its own file).
- Lang keys: `calendar-year`, `calendar-month`, `calendar-year-title` (13 locales; `build/check-locales.py`).
- No save-format layout change and no network traffic.
- Depends on `add-calendar-block` (the month view, day filter and dialog), `add-calendar-day-click` and `add-calendar-typed-create` (same dialog and popup state).
