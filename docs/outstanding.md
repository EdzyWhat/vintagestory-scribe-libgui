# Outstanding work

One place for what is left after the 1.5.0 release (tagged 2026-12-01), to be worked iteratively. Design decisions stay in
[`calendar-roadmap.md`](./calendar-roadmap.md); the product plan stays in [`../ROADMAP.md`](../ROADMAP.md).
Playtest items live in `TESTING.md` (gitignored, local), referenced here by code.

## Next up

- **Look at the Vintage Story 1.23 pre-releases (needs help).** Scribe targets 1.22.x (`modinfo.json` game dependency 1.22.0, LibGUI 4.0.0). Download a 1.23 pre-release, point `VINTAGE_STORY` at it and run `build/verify.sh` (Core, then Atlas), then restage and play it. Check what the new API breaks (compile errors, Harmony patch targets, `VintagestoryLib` internals we read), whether LibGUI 4.0.0 still loads, and whether the world calendar and block-shape rules the Calendar relies on changed. Record what is learned in `VSAPI-NOTES.md`, and decide the `modinfo.json` game range afterwards. See the memory note on verifying against a downloaded build for the Gatekeeper and architecture gotchas.

## Player reports

- **La Belle Aurore: the item icon covers the quantity on crafting rows.** A player reports that with La Belle Aurore as the task font, the item image in a Notebook's crafting (Craft and ingredient Tracker) rows sits over the quantity needed. Changing the font size did not help. Needs a repro with that font: check where the quantity text is placed relative to the icon in the Craft and Tracker rows, since La Belle Aurore's metrics (wider glyphs or a different baseline and advance than the other fonts) probably push the text under a fixed-position icon. Compare against the other task fonts, then decide whether to measure the quantity text or reserve a fixed slot. Reporter's version and platform are not known yet.

## Open OpenSpec changes

All the 1.5 changes are archived. Three older, unrelated changes remain open:

| Change | Tasks | What is left |
|---|---|---|
| `redirect-harfbuzz-to-system-lib` | 7/11 | Linux font crash; parked as backlog. |
| `assess-libgui-decoupling` | 0/10 | Not started. |
| `fix-dialog-open-white-flash` | 5/8 | Parked until a repro exists. |

Spec housekeeping: 84 legacy specs fail `openspec validate --strict`, and about 85 main specs still carry a placeholder Purpose line (the newest, including `calendar-block-face` and `task-repeat`, have real ones).

## Calendar and dates (Later)

- Drag to reschedule in the month view.
- A "Dated" filter with date sections on read views (shares one filter rule with the Calendar).
- Date picker improvements: quick choices (Today, Tomorrow, +3 days, Next month), a mini month grid.
- A non-colour reminder cue (colour-blind players; contrast of the due-today colours is unchecked).
- Per-task lead time and reminder time; exact reminder times (Clockmaker's Notebook idea).
- Sorting the HUD by date.
- Month colours and seasonal art; event colours.
- Uneven month lengths (Solar Years compatibility).
- Assign from the row menu, routed into the Create Assignments tab.
- Changing a due date after sending; dating a staged row on the Desk; editing rows of an item in the staging slot (needs a server path).
- A possibly blank chat reminder line for a dated Craft.

## Backlogged playtests (need a second player or a different world)

- **A second player holding a lock:** `00000198`, `000001a8` (Calendar create and add under the Edit tab lock); `000000f4`, `00000104`, `00000117` (read-view Delete, date change and Pin Tab dating under the editor lock); `000001ff` (completing a repeating task while someone edits); `0000023f` (a remote task add shows its face dot).
- **A different days-per-month world:** `00000189`, `000001c4`, `000001d1`, `00000242`.
- **Assigned dated pin reminds:** `0000012b`.
- **Never run:** `00000203` and `00000204` (export and import of a Custom repeat as JSON and TSV; no second player needed, so these can be done any time).

## Housekeeping

- Older backlog (Inbox and Task Notice particles, LAN player list, white flash) is in `TESTING.md` and its archived history.
