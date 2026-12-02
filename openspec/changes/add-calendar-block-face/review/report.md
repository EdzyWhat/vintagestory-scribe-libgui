# Review: add-calendar-block-face   (2026-12-01, round 1)

## Paraphrase (from the comprehension reviewer, verbatim)
Each placed Calendar block would draw the world's current month and year on its front, over the existing model's paper. The overlay is a grid with one numbered cell per day of the month, a marker on today, and one mark on each day that has a dated task in that block's document. It redraws when the world date changes or the document syncs, and nothing animates. A new client-side renderer, copied from vanilla's Sign, draws one small transparent texture onto a quad in front of the model. Identical faces share one reference-counted texture, with a per-frame cap on new textures and range and frustum culling. The quad's position, size, depth and facing rotation come from attributes in `calendar.json`. A new Core model works out the grid shape, the task-day bitmask and the cache key, reusing `ScribeCalendarMonth`. A spike on macOS (and Linux if available) decides between Cairo and Skia text and sets the pixel sizes.

No mismatch with the intent.

## Findings
| # | Severity | Where | Finding | Raised by |
|---|---|---|---|---|
| 1 | Major | design D6, tasks 2.1 | The task-day bitmask has no width. Days per month is world-configurable (the shape only enforces >= 1; `ScribeDate.MaxDay` is 255), so a 32/64-bit mask aliases and two documents could share a texture. | all four |
| 2 | Major | spec "Days with tasks", D4 | "Dated task" is not defined against `ScribeDateRules.ShowsDate` (Task, Tracker and Link, assigned or not). The month view clamps a day past the month's end onto the last day and counts completed rows. No scenarios for clamped, Tracker/Link, subtask, or completed rows. | spec critic, comprehension, design, readiness |
| 3 | Major | design D3, spec "placed by block data" | The face-area attribute has no schema (keys, units, origin, axes). The proposal says per-facing rotation is data; D3 says north-only data plus the block's own rotation. The renderer must use the same angle as the mesh (0 degrees is the +Z front, per `WallMountAngleRad`), and `OnTransformed` can give non-cardinal angles. | spec critic, design, readiness |
| 4 | Major | design D9 | The font is unsettled, and D9 misstates the Linux risk. The confirmed root cause is bundled-vs-system libharfbuzz symbol interposition, not the `sans-serif` alias alone. The mod's bundled fonts live in LibGUI's Skia registry, so Cairo cannot use them. No Cairo family is named, and the Linux run is "if available". | design, readiness, spec critic |
| 5 | Major | spec, design Open Questions | Light dimming is undecided. An unlit face at full brightness in a dark room is visible next to a dimmed model. Light must be a per-draw value, never baked into the shared texture. | spec critic, comprehension, design, readiness |
| 6 | Major | spec "The face is cheap", D8, D10 | Untestable as written: no cap number, no definition of range or view, four behaviors in one requirement. Range-exit release disagrees across D10, the spec and task 3.3. First-draw state under the cap is unspecified. | all four |
| 7 | Major | spec "Today is marked", D6 | "When the date is shown" and "today or none" are no-ops: the face always shows the current month, so today is always present. | spec critic, comprehension, design, readiness |
| 8 | Major | spec, D5 | "Fit", "never overflow" and legibility have no measure. No bound on days per month and no floor on cell size; D5's aspect formula duplicates `ScribeCalendarMonth.ColumnsFor`. | spec critic, design, readiness |
| 9 | Major | spec, design Risks | Fail-safe behavior (missing or bad face data, a draw failure, an unsynced or empty document) is in the design but not the spec or a task check. | spec critic, comprehension, readiness |
| 10 | Major | spec, D8 | "At once" has no latency bound, and the per-block one-second tick repeats the same date conversion for every calendar. | spec critic, design |
| 11 | Major | tasks 3.1-3.3 | No test seam: the refcount, key and cap logic is pure but placed in Mod, and the repo has no Mod unit-test project. The lifecycle is under-specified: `FromTreeAttributes` runs before `Initialize` and on every MarkDirty; the base overrides `OnBlockRemoved` but no `OnBlockUnloaded`; nothing disposes the static cache on world exit; render stage, order and blend are unnamed; Atlas builds the BE server-side and needs a client-only guard. | readiness, design |
| 12 | Major | proposal | Says "Modified: None", but `calendar-block` is not in the main specs (only the unarchived `add-calendar-block`), so the four facings and the archive order depend on it. | readiness, comprehension |
| 13 | Major | spec, year display | `ScribeCalendarMonth.Build` clamps the year to 1..255, so a world past year 255 would show a wrong face. | spec critic |
| 14 | Nit | spec | Sidedness (single-sided quad, mirror from behind), clicking the face still opens the dialog, no OS/generic font, language change, key fields owned by Core vs Mod, month-name keys, the long-name scenario's "header area", release after a month turnover, a 4.1/3.2 ordering note. | various |

## Triage
| # | Verdict | Reason / proposed fix |
|---|---|---|
| 1 | Fix | Key the texture on a value-equal day set (sorted day list), not a mask. State a supported maximum days per month (see Ask B) and add a Core test above 32 days. Touches design D6, tasks 2.1, spec. |
| 2 | Fix | Spec: a day is marked when the Calendar's month view shows a row on it (`ShowsDate` kinds, clamped to the month's last day, completed rows included, subtasks as the view lists them). Add clamped, Tracker/Link and completed scenarios; task 2.1 asserts them. Verified in `ScribeDateRules.ShowsDate` and `ScribeCalendarMonth.Build`. |
| 3 | Fix | D3 gets the exact schema and an example: voxel units, origin, the front being +Z at 0 degrees, rotation about the block centre by the entity's mesh angle (one source of truth; no per-facing data), missing or negative values draw no face. Also say that `OnTransformed` angles are followed. Verified against `WallMountAngleRad`. |
| 4 | Fix | Rewrite D9 with the confirmed root cause. Name the Cairo family the game ships, make the Linux run a gate on 1.3 (record "not run" if no Linux client), and state which tasks the Skia outcome changes. Gate 3.x explicitly on 1.3. |
| 5 | Ask | See Ask A. |
| 6 | Fix | Split into requirements: texture sharing and release, draw gating (engine render range and frustum, release on range exit), and a per-frame cap. State the cap (32, as the Sign) and the first-draw state (nothing drawn until ready). Add scenarios for many calendars changing day together and for release after a month turnover. Align D10, spec and 3.3. |
| 7 | Fix | State that the face always shows the world's current month and always marks today; drop "or none" from D6 and "texture size" from the key. |
| 8 | Ask | See Ask B. Either way: reuse `ColumnsFor` (D5's aspect formula is dropped unless the face is non-square), define "fit" as every cell and number inside the face rectangle, and add a Core test at the bound. |
| 9 | Fix | Add a requirement and scenarios: missing or invalid face data draws nothing without error; a draw failure logs once and the block still works; an unsynced or empty document draws the grid with no marks. Add the checks to 3.2 and 3.3. |
| 10 | Fix | Bound it: the face reflects a day change within about one second plus the per-frame cap. Replace the per-block tick with one mod-level date check that bumps a generation counter the renderers compare. Add a scenario for a multi-day jump. |
| 11 | Fix | Put the key, reference-counted cache (generic over a disposable handle) and cap logic in Core with named tests in Core.Tests; keep only GL in Mod. Tasks name the lifecycle: Initialize builds the renderer client-side only, an unchanged key is a no-op, override `OnBlockUnloaded` and `OnBlockRemoved`, dispose the cache on world exit, name the render stage and blend, and add an Atlas run to 4.2. |
| 12 | Fix | State the dependency on `add-calendar-block` and its archive order in the proposal. |
| 13 | Fix | Spec follows the Calendar's range: beyond Year 255 the face shows what the dialog shows, and a scenario says so. |
| 14 | Fix | Fold into the edits above: single-sided quad, click still opens the dialog, no generic font, wording fixes. |

## Ask
- **A. Light.** Should the face dim with the block's light like the model, so it is dark at night or in a cave? Recommended: yes. Light is a per-draw value on the quad, so the shared texture is untouched.
- **B. Dense grids.** Worlds can set a large days per month, and a half-block face cannot show 30+ readable cells. Options: (1) support up to a stated maximum (for example 31) and above it draw marks only, no numbers; (2) always draw numbers and shrink. Recommended: option 1, with the maximum settled by the spike.

## Resolution (round 1)
Asks answered by the user: A = yes, the face is lit by the block's light. B = no numbers in the cells; empty rectangles, a highlighted today and a dot on days with rows (which removes the cell-text legibility question; 64 cells is the legible bound, more still draws). All Fix items were applied to the proposal, spec, design and tasks; `openspec validate --strict` passes. No re-review round run.
