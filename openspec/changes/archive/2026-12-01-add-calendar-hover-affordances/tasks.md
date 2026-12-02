## 1. Shared pieces

- [x] 1.1 `ScribeHoverBuilder` (stateful, `MouseRegion`, `Func<bool, Widget>`), a tint helper that blends a color toward another, and `ScribeCalendarArrow` (circular, transparent at rest, low-alpha on hover, glyph in `OnSurface`).
- [x] 1.2 `BuildHeaderRow` takes the previous and next arrows as a pair with no gap; both views pass theirs; Today, Year and Month stay `Button`s.

## 2. Hover feedback

- [x] 2.1 Month view: hover color on the day number and on `ScribeCalendarDayTask` text, and a fill tint on the day rectangle.
- [x] 2.2 Year view: hover color on the day number and a fill tint on the cell, applied after the highlight fill.
- [x] 2.3 Hover survives `ForceRebuild`, and no click handler changes.

## 3. Docs and verification

- [x] 3.1 Edit the in-flight `add-calendar-block` header-row requirement to say arrows for previous and next; CHANGELOG Unreleased line.
- [x] 3.2 Core, Mod and Atlas suites pass.
- [x] 3.3 Playtest items in `TESTING.md`: arrows are bare at rest, circular on hover, no gap, about half the old width, in both views; number, task and box hover on both views; legible on a light board; hover persists across a rebuild; highlighted year cells still read as highlighted; clicks unchanged.
