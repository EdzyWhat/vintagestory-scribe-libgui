## Why

The Calendar block is a wall-mounted board that opens a dialog, but from across the room it is just a blank board: nothing on it says what month it is, what today is, or that anything is due. Drawing the month on the block itself makes it a real wall calendar, and it is the last piece of the in-world Calendar (roadmap change 7).

## What Changes

- **A drawn face.** Each placed Calendar shows, on a flat area of its model, the world's current month name and year as text, and below it a grid of empty rectangles, one per day of the month. Today's rectangle is highlighted in its own colour, and every day that has at least one task carries a small dot in a contrasting colour. Cells show their day number when the month has fewer than 12 days, and none from 12 up.
- **The face follows the world.** Month, year and the number of cells come from the world's calendar and its days per month (the grid is never fixed art). When the world's date changes, or the document changes, the face redraws within about a second. Nothing animates.
- **Lit like the model.** The face is shaded by the block's light, so it is dark where the model is dark.
- **Transparent overlay.** The model keeps the paper, binding and pegs. The drawn layer is the header text, the cell outlines, the today highlight and the dots only, so a new model changes art without changing code.
- **Placement is data.** Where the face sits on the model (position, size, depth) comes from the block type's attributes, and its orientation follows the block's own mounting angle, so swapping to the artist's new model changes numbers, not code. The current chalkboard-derived shape is the first target.
- **Minimal cost.** One small texture per distinct face, shared by every calendar that shows the same thing; bounded new textures per frame; nothing drawn out of range or out of view.
- **Out of scope:** animation or page flips, numbers in the cells, weekdays, seasons, moon phase, clicking the face (the block keeps opening its dialog), drag to reschedule (roadmap change 8), and the new model itself.

## Capabilities

### New Capabilities

- `calendar-block-face`: what the drawn face shows, when it updates, how it is placed and lit, and its cost and failure limits.

### Modified Capabilities

None. The face only reads the Calendar's document and the world calendar. It depends on the wall mounting and four facings that `add-calendar-block` introduces; that change is not archived yet, so this change must archive after it.

## Impact

- Mod: a client renderer and texture cache, a hook in `BlockEntityScribeCalendar` (client side only), face-area attributes in `calendar.json`.
- Core: a small pure face model (grid geometry, marks, cache key), a reference-counted cache and a per-frame budget helper, with tests. It reuses `ScribeCalendarMonth`. No save format, no network, no new dependency.
- Docs: `docs/calendar-roadmap.md` (change 7), a model brief for the artist, `VSAPI-NOTES.md` for what the spike finds, `CHANGELOG.md`, `TESTING.md`.
- No new art is needed to start; the face area is the one thing the new model must provide.
