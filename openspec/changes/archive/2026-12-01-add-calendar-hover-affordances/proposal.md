## Why

The Calendar's previous and next buttons are full-size solid buttons, which take more of the header row than their job deserves, and nothing in the month or year view shows that a day number, a task or a day box can be clicked. Google Calendar's quiet arrows and hover feedback are the model: controls stay out of the way until the pointer is over them.

## What Changes

- The previous and next controls in the month view and the year view become **compact arrows**: no background at rest; on hover a circular, low-opacity background with little padding around the glyph; no gap between the two arrows. The pair takes about half the width the two solid buttons take now. Today, Year and Month stay regular buttons.
- Clickable elements get a **subtle hover color change**, in both views:
  - a day number (month view and year view) changes color;
  - a task line in a month-view day box changes color;
  - a day rectangle (month view) and a day cell (year view) change fill.
- Hover is visual only. It changes no click behavior, selection, border or highlight, and adds no tooltip.
- **Out of scope:** the filter pills, the list rows, the create popup, pointer cursors, tooltips for the arrows, and any change to what a click does.

## Capabilities

### New Capabilities

- `calendar-hover-affordances`: the compact previous and next arrows and the hover feedback on day numbers, tasks and day boxes.

### Modified Capabilities

None. The in-flight `add-calendar-block` header-row requirement is reworded in place to say arrows instead of buttons, because that capability is not in the main specs yet.

## Impact

- Mod only; no Core, no save format, no network. `ScribeCalendarContent` (header row, day box, task line), `ScribeCalendarYearContent` (header row, day cell, number), and a small shared stateful hover widget.
- No new lang keys. TESTING.md gains hover items.
- Order: applies on top of `add-calendar-year-view`, which is applied and not yet archived.
