## Context

The Calendar block already exists as a chalkboard-derived shape with placeholder textures. A placed block draws its model through the block entity's rotated-mesh path (`BlockEntityScribeWritingStation`), whose angle comes from `WallMountAngleRad` (the block's `side` variant; 0 degrees is the +Z front). The block entity syncs the whole document to every nearby client (`ToTreeAttributes`), so a client already knows each row's date without the dialog. `ScribeCalendarMonth` (Core) turns a document, a month and today into day boxes with an `IsToday` flag and the rows on each day, using `ScribeDateRules.ShowsDate` and clamping a late date to the month's last day. `ScribeWorldCalendar` adapts the world's calendar. See proposal.md for the motivation.

Vanilla draws text on blocks with a per-block renderer: `BlockEntitySignRenderer` makes one `LoadedTexture` from Cairo text, puts it on a single quad in front of the model, culls by frustum, caps new text textures per frame (32), shares one shader across all signs and passes the block's light to the shader. Billposting copies this pattern for entities. The pattern is proven on macOS and Linux.

## Goals / Non-Goals

**Goals:**
- A readable month and year, a grid of day rectangles, a today highlight and task dots, from the world's calendar and the same rule the month view uses.
- A redraw within about a second of a date or document change; no animation.
- Minimal memory and per-frame cost; identical faces share one texture.
- Lit by the block's light. Swapping the model is a data change.

**Non-Goals:**
- Numbers in the cells of months of 12 days or more, page flip, weekdays, seasons, moon, any click on the face, drag to reschedule.
- A new model or art; the paper art stays in the model.
- A general text-on-block API for other Scribe blocks.

## Decisions

**D1. Sign-pattern renderer, not a block texture or baked art.** One renderer per placed Calendar draws a quad over the model's flat paper area. Alternatives: (a) baking the grid into model textures cannot follow days per month or the language; (b) writing into the block atlas at runtime changes shared GPU state and re-meshes chunks on every update; (c) a tessellated overlay mesh needs per-shape geometry for no gain. The quad is single-sided and faces outward, with back-face culling on, so it never shows through or mirrored from behind. It uses the Opaque render stage and the Sign's premultiplied-alpha blend, at a render order of its own; the spike records the order that draws it over the model and under the world's transparent pass.

**D2. Transparent overlay.** The texture is transparent except for ink. Paper, rings, pegs and the page's look are model art. The face area must be a flat, unobstructed rectangle with nothing in front of it. The grid is never baked into art because its cell count is configurable.

**D3. Placement from block-type data, rotation from the block.** `calendar.json` carries `attributes.faceArea`: `{ "x": 3, "y": 3, "width": 10, "height": 10, "depth": 0.1 }`. Units are model voxels (0 to 16 across the block), with x from the block's left edge and y from the bottom, both seen from the front at the authored orientation (front is +Z at 0 degrees, as `WallMountAngleRad`). `depth` is the offset in front of the paper plane. The renderer rotates the quad about the block centre by the entity's mesh angle, the same angle the model uses, so the data holds no per-facing values and follows any angle, including those `OnTransformed` produces. A missing `faceArea`, or a width or height of zero or less, means no face and no error. The attribute is read once per renderer.

**D4. Content comes from `ScribeCalendarMonth`.** The renderer asks the existing Core model for the current month's days, today and rows per day, so the face and the dialog's month view cannot disagree about which day is today or which days hold rows (kinds, clamping, completed rows, subtasks). Core adds a small face model: the grid geometry, the marked-day list and the cache key.

**D5. Grid geometry reuses `ColumnsFor`.** Columns are `ScribeCalendarMonth.ColumnsFor(dayCount)` (the dialog's rule), rows follow, and cells fill in reading order below a header band. The geometry is normalized (fractions of the face area) and tested in Core: every cell inside the area, cells separated by a gap, at 9, 12, 30 and 64 cells and above. Cells carry their day number only when the month has fewer than 12 days (`ScribeCalendarFace.NumberedBelowDays`); from 12 up a cell only has to be a visible rectangle; a world with more than 64 days per month still draws every cell without error, and its cells simply get small (not supported as legible). The task dot is a fraction of the cell's size.

**D6. A shared, reference-counted texture cache, owned by Core logic.** The key is (year, month, today's day, the sorted list of marked days, days per month, language). A sorted day list has value equality and no size limit, so two documents with different marks can never share a texture. The generic cache (acquire, release, free at zero) and its key live in Core and are tested there, generic over a disposable handle; only GL calls stay in Mod. A calendar acquires its texture when it first draws, releases it when its key changes, when it leaves range, and when it is removed or unloaded. Most bases have every calendar on the same month and few distinct mark patterns, so the typical cost is one to three textures. Alternative: one texture per block is simpler but multiplies memory by the number of calendars.

**D7. Fixed texture size.** The texture has a fixed number of pixels per model voxel (a constant set after the spike, expected around 16, so a face of 10 voxels is about 160 by 160 and 100 KB), so drawing does not depend on the GUI scale and sharing across calendars is valid. Light is not baked in (D8), so the texture stays shareable.

**D8. Light per draw.** As the Sign does, the renderer passes the block's light to the shader for each quad (`GetLightRGBs` at the block). A shared texture drawn by two quads in different light is therefore shaded differently.

**D9. Invalidation and one date check.** One mod-level client check (a once-a-second tick, running only while at least one face is registered) reads the world's current date and bumps a date generation counter when the date changes; each renderer compares the counter in its render callback and recomputes its key on a change. A document change arrives through `FromTreeAttributes`; because that runs on every MarkDirty and on load before `Initialize`, the entity only marks its face stale there, and recomputes the key lazily in the next render callback, where an unchanged key is a no-op. New textures are created in the render callback under a per-frame cap of 32 (the Sign's), counted by a pure budget helper in Core. A texture waiting its turn draws nothing until it exists.

**D10. Text backend and font.** Only the header is text, so the face needs one font at one or two sizes. The Sign's path is Cairo text through `api.Gui.TextTexture`. The Linux crash precedent was a symbol clash between a bundled and the system libharfbuzz, not just the generic `sans-serif` alias, and the mod's bundled fonts live in LibGUI's Skia registry, which Cairo cannot use. The default path is Cairo with a font the game itself ships, named explicitly and never the OS default. The spike renders the header on macOS and, as a gate, on Linux (or records that no Linux client was available), and decides Cairo or Skia. If the spike chooses Skia, only the header draw function and the texture upload (tasks 3.2) change; the Core model, cache, key, placement, lighting and lifecycle do not. The month name is measured and reduced until it fits the header area, a band across the top of the face area.

**D11. Lifecycle.** `BlockEntityScribeCalendar` builds the renderer in `Initialize` only when the API side is the client (the Atlas suite builds the entity server-side), overrides `OnBlockRemoved` and `OnBlockUnloaded` to release its texture and unregister the renderer, then calls the base. The mod disposes the cache and its GL textures when the client leaves the world. Range is the engine's render range (the renderer's `RenderRange`), with the frustum check as the Sign's; a face outside either does nothing, and one that leaves range releases its texture.

## Risks / Trade-offs

- [The month name is small and hard to read at half a block] → The spike tests it at several distances and GUI scales; the area's size is data, so a bigger area is a model change.
- [Long month names in other locales] → Shrink to fit; the spike checks the longest names across the shipped locales.
- [Many calendars changing day at once] → The per-frame cap and the shared cache bound the burst.
- [The artist's model puts geometry in front of the face area] → The model brief states the rule; `depth` is data.
- [Cairo versus Skia text differences across platforms, and the Linux library clash] → The spike gates on a Linux run or records that none was possible; the choice is isolated behind the header draw function.
- [A face that fails to draw] → No face; one log line per failure kind; never thrown from a render callback.
- [Dots too small to see in worlds with very long months] → Not supported as legible beyond 64 days; the face still draws.

## Migration Plan

No save format change. A world with existing Calendars gains the face on first render with the new build. Removing the feature only removes the drawn layer. This change depends on `add-calendar-block` (the wall mounting and facings) and archives after it.

## Open Questions

- The exact pixels per voxel, header font size and dot size, the render order, and the Cairo or Skia choice, settled by the spike and recorded in `VSAPI-NOTES.md`.
