## 1. Spike: header text and shapes on a quad

- [x] 1.1 In a throwaway client-only prototype on the current Calendar model, draw a month-name header and a 3 by 3 grid of rectangles with one highlighted cell and one dot onto a quad in front of the board, using the game's Cairo text. Verify it appears upright and unmirrored on all four wall facings, not visible from behind, and record the render order, blend, offsets and depth that work in `VSAPI-NOTES.md`.
  - Confirmed 2026-12-01: TESTING.md `00000224` "(no note)" (submission 2026-12-01T19-57-19)
- [x] 1.2 Check legibility at about half a block: the header at several distances and GUI scales, and the dot and highlight against the board; check that passing the block's light to the shader dims the face as the model dims. Record the pixels per voxel, header size, dot size and colours chosen.
  - Confirmed 2026-12-01: TESTING.md `0000022f` "(no note)" (submission 2026-12-01T19-57-19)
- [x] 1.3 Check the longest month names across the shipped locales fit with shrink-to-fit, and render the same header on Linux (or record in `VSAPI-NOTES.md` that no Linux client was available). Decide Cairo or Skia and write the decision and font name into design D10; tasks 3.x follow that decision.
  - Confirmed 2026-12-01: TESTING.md `00000241` "(no note)" (submission 2026-12-01T19-57-19)

## 2. Core model

- [x] 2.1 Add a pure face model reusing `ScribeCalendarMonth`: normalized grid geometry (columns from `ColumnsFor`, header band, gap), the sorted marked-day list, and the cache key (year, month, today, marked days, days per month, language). Verify named Core tests: every cell inside the area at 9, 12, 30, 64 and 200 days; one dot for several rows on a day; undated, other-month and other-kind rows not marking; Tracker, Link and completed rows marking; a day past the month's end marking the last day; a beyond-last-year date matching the month view; distinct keys for different marks (including more than 32 days) and equal keys for equal faces.
- [x] 2.2 Add the generic reference-counted cache (acquire, release, free at zero, over a disposable handle) and the per-frame budget helper (32). Verify named Core tests: identical keys share one handle, different keys do not, the last release disposes it, a release after a key change frees the old handle, and the budget refuses the 33rd creation in a frame and resets next frame.

## 3. Mod rendering

- [x] 3.1 Add the face-area attributes to `calendar.json` per design D3 and a reader that returns no face for a missing attribute or a width or height of zero or less. Verify with a test or a placed block that a missing attribute draws nothing without an error.
- [x] 3.2 Add the face renderer: header and shapes drawn per the 1.3 decision, a single-sided quad over the placement, the block's light per draw, the frustum and range check, creation under the per-frame budget with nothing drawn while waiting, and errors logged once per kind and never thrown from the render callback. Verify the face shows on a placed Calendar on all four facings, is dark in a dark place, and shows nothing from behind.
  - Confirmed 2026-12-01: TESTING.md `0000022a` "(no note)" (submission 2026-12-01T19-57-19)
- [x] 3.3 Hook `BlockEntityScribeCalendar` (client side only) to build the renderer in `Initialize`, mark the face stale in `FromTreeAttributes` and recompute the key lazily in the render callback, release and unregister in `OnBlockRemoved` and `OnBlockUnloaded` (calling the base), and add the mod-level once-a-second date check with its generation counter and the cache disposal on leaving the world. Verify a day change, a multi-day time jump and a remote document change redraw within about a second without opening the dialog, that an unchanged key does not redraw, and that the Atlas suite still builds the entity server-side.
  - Confirmed 2026-12-01: TESTING.md `0000023d` "(no note)" (submission 2026-12-01T19-57-19)

## 4. Docs and verification

- [ ] 4.1 Write `docs/calendar-model-brief.md` for the artist (the flat unobstructed face rectangle with the `faceArea` numbers, units, front direction and depth, the margin, what may sit beside it, the four facings) and tick change 7 in `docs/calendar-roadmap.md`. Verify the brief's numbers match `calendar.json` after 3.1.
- [x] 4.2 Add `CHANGELOG.md` and `TESTING.md` entries (four facings, dark place, month turnover, day change while in view, a remote task add, many calendars in a base, a long-named locale, a long-month world) and verify the Core suite, the Atlas suite and the Mod build pass; run restage.
  - Confirmed 2026-12-01: TESTING.md `00000240` "(no note)" (submission 2026-12-01T19-57-19)
