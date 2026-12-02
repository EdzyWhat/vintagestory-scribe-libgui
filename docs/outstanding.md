# Outstanding work

One place for what is left after the 1.5.0 release, to be worked iteratively. Design decisions stay in
[`calendar-roadmap.md`](./calendar-roadmap.md); the product plan stays in [`../ROADMAP.md`](../ROADMAP.md).
Playtest items live in `TESTING.md` (gitignored, local), referenced here by code.

## Open OpenSpec changes

| Change | Tasks | What is left |
|---|---|---|
| `add-repeat-cadences` | 21/22 | 3.3: read view applies and reverts a repeat change like other date operations; editor view applies presets and Custom to `scratch`. |
| `add-link-tracker-dates` | 17/20 | 3.2: an Atlas scenario for dating, changing and clearing a Tracker and a Link. 5.2: after cadences archives, rebase its four modified requirements onto the cadences wording and update the `notebook-task-dating` Purpose line. 5.3: full suites pass. |
| `add-calendar-block-face` | 10/10 | Complete once 4.1 is cancelled; ready to archive (its 3.x checks are confirmed in TESTING.md). |
| `redirect-harfbuzz-to-system-lib` | 7/11 | Older, unrelated (Linux font crash). |
| `assess-libgui-decoupling` | 0/10 | Older, unrelated. |
| `fix-dialog-open-white-flash` | 5/8 | Older, unrelated; parked until a repro exists. |

Also: 84 legacy specs fail `openspec validate --strict`, and the seven newest main specs still need real Purpose lines.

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
- **Never run:** `00000203` and `00000204` (export and import of a Custom repeat as JSON and TSV).

## Housekeeping

- `src/Mod/assets/scribe/shapes/block/calendar/calendar.backup.json` is untracked; move it out of `assets` or delete it (the packager already leaves it out of the zip).
- Older backlog (Inbox and Task Notice particles, LAN player list, white flash) is in `TESTING.md` and its archived history.
