## Context

The header row both views share is built by `ScribeCalendarContent.BuildHeaderRow`, which draws every entry as a solid `Button` with a 14 px glyph. Day boxes (`BuildDayBox`), their task lines (`ScribeCalendarDayTask`, already stateful for the row menu) and the year view's cells (`ScribeCalendarYearContent`) are plain `GestureDetector`s with fixed colors. LibGUI offers `MouseRegion` (`onEnter`/`onExit`), and `ScribeHudGearButton` already holds hover in a stateful widget so it survives rebuilds.

## Goals / Non-Goals

**Goals:** quiet arrows that take half the width; hover feedback on numbers, tasks and day boxes in both views.
**Non-Goals:** cursors, tooltips, hover on pills or list rows, any behavior change.

## Decisions

**D1. One small shared hover widget.** A stateful `ScribeHoverBuilder` takes a `Func<bool, Widget>` and wraps its result in a `MouseRegion` that sets a `hovered` flag. Day numbers, task lines, day boxes, year cells and arrows all use it, so hover state lives in a state object that survives `ForceRebuild`, as the gear button's does. Rejected: a hover flag in the dialog (every move would rebuild the whole body).

**D2. Nested hover.** A day box contains a number and tasks, each with its own region. The box stays hovered while the pointer is over its children (a region tracks its own bounds), so the box tint sits under the number or task color change. Checked in the playtest; if LibGUI only reports the innermost region, the box tint ends over a number and that is accepted.

**D3. The arrow control.** `ScribeCalendarArrow` draws the glyph (`<` or `>`, the same text glyphs as today, in `OnSurface`) in a fixed square sized from the font (about 1.5 em), inside a circular `BoxStyle` (corner radius half the side) whose fill is transparent at rest and `OnSurface` at about 12% alpha on hover. The two sit in a `Row` with spacing 0, so each is about one glyph plus a little padding wide. `BuildHeaderRow` takes the arrows as a separate pair parameter after the regular buttons, so both views get them from one place. A circular box needs a non-zero alpha to read as "unset", so the rest fill uses alpha 0 through the box's no-fill path, not a near-zero color.

**D4. Hover colors.** Calendars are light boards, so the design is tuned for them only. Text hovers (day numbers and month-view tasks) switch to the full `colors.Primary`; box and cell fills blend 8% toward `OnSurface`. The year view's highlight fill is blended first and the hover tint after, so a highlighted cell stays highlighted.

**D5. Clicks untouched.** Handlers are not edited. The dispatcher delivers a click only to the innermost widget that handles pointer events, so a hover region placed inside a `GestureDetector` would take the click. `ScribeHoverBuilder` therefore takes the tap handler and puts its `GestureDetector` inside the `MouseRegion`.

## Risks / Trade-offs

- **Hover tint is a guess until seen in game.** The playtest tunes the blend amounts.
- **Many regions in the year view** (12 months by N cells, one region each). Rebuilds happen only on clicks and navigation; the 30-day world is part of the playtest.
- **A small arrow is a small target.** The square is about 1.5 em, and there is no gap between the pair, so the two together are still easy to hit.

## Open Questions

None.
