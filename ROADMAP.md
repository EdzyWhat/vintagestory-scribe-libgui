# Roadmap

The one place for what Scribe has shipped, what is next, and what is only an idea. Design decisions for the
Calendar and dates are recorded in [`docs/history/calendar-roadmap.md`](docs/history/calendar-roadmap.md). Older architect-level
specs live in [`docs/specs/`](docs/specs/) and are the input to an `openspec-propose` when an item is picked
up. Shipped history lives in [`CHANGELOG.md`](CHANGELOG.md), `openspec/changes/archive/` and git. Playtest
items live in `TESTING.md` (gitignored, local), referenced here by code.

The progression axis is **less access friction**: early tools are clunky handheld objects, later tools make
your tasks ambient. Releases are small and frequent on purpose.

## Where Scribe is (v1.5.0, 2026-12-01)

| Tier | Artifact | Shipped |
|---|---|---|
| Scratch | Clay and Wax Tablets (10 tasks, 1 pin; clay dries, re-wets or fires) | 1.0 |
| Collection | Notebook, Clockmaker's Notebook (timers), History chronicle | 0.2 |
| Shared | Lectern, Scriptorium (copy/paste, JSON/TSV), Chalkboard | 0.1, 1.2, 1.3 |
| Task kinds | Tracker, Link, Crafting Task with subtasks | 1.2, 1.3 |
| Ambient | Pinned Task HUD, Pin Tab, light-aware GUI, typed arrows, cuneiform | 0.1 to 1.1 |
| Social | Assignment Desk, Inbox, Task Notices, quest integrations, 12 languages | 1.4 |
| Time | Calendar block, dated tasks, reminders, repeats, row menus | 1.5 |

## Next up

- **Look at the Vintage Story 1.23 pre-releases (needs help).** Scribe targets 1.22.x (`modinfo.json` game
  dependency 1.22.0, LibGUI 4.0.0). Download a pre-release, point `VINTAGE_STORY` at it, run
  `build/verify.sh` (Core, then Atlas), then restage and play it. Check what the new API breaks (compile
  errors, Harmony patch targets, `VintagestoryLib` internals we read), whether LibGUI 4.0.0 still loads, and
  whether the world calendar rules the Calendar relies on changed. Record what is learned in
  `VSAPI-NOTES.md`, then decide the `modinfo.json` game range. The memory note on verifying against a
  downloaded build covers the Gatekeeper and architecture gotchas.
- **La Belle Aurore: the item icon covers the quantity on crafting rows (player report).** With that font, a
  Notebook's Craft and ingredient Tracker rows draw the item image over the quantity; changing the font size
  did not help. Needs a repro with the font, comparing where the quantity text sits against the icon in each
  task font. Probably the font's metrics push the text under a fixed-position icon; the fix is to measure
  the text or reserve a fixed slot. The reporter's version and platform are not known.

## Roadmap candidates

Each becomes an OpenSpec change when picked up. Order is whatever is most worth doing; none is committed.

### 1. Mappable tasks

A task gets a map location, and the location shows on the world map. Two routes:

- **A Scribe map layer (recommended starting point).** The local game source shows the world map is
  extensible: `WorldMapManager.RegisterMapLayer<T>(code, position)` registers a `MapLayer` subclass, which
  can draw its own markers (`Render`), react to the mouse (`OnMouseMoveClient`, `OnMouseUpClient`, hover
  text) and add dialog controls (`ComposeDialogExtras`). Scribe would own the data (a position on the task)
  and draw one marker per located task. There is no second copy to keep in sync.
- **Vanilla waypoints.** `Waypoint` has a position, title, text, icon, colour and owner, and
  `WaypointMapLayer.AddWaypoint` creates one on the server. Simple, and players already know the
  waypoint UI, but the task and the waypoint are two objects: editing or deleting either leaves the other
  stale, and the waypoint belongs to the player, not the shared document.

Open questions:

- **A Map tab or a layer?** A layer puts tasks on the map the player already uses. A Map tab in the
  Notebook would only be a list of located tasks with a "show on map" action. Lean: the layer first, and
  an action in the row menu ("Set location here" using the player's position), with no new tab.
- Whether a shared Lectern or Chalkboard task shows its marker to everyone or only to pinners (pins are
  personal; documents are shared).
- Whether the map can be opened centred on a point from Scribe. Not yet checked in the source.
- Concern: map UI is a separate surface from the writing dialogs and splits development.

### 2. Search

Highlight or filter tasks. The Calendar already filters its own list. Open points:

- **Validate demand first.** There is no evidence yet that players hold enough tasks to need it.
- Scope: a filter box on the read view of one document (cheap), or search across every document a player
  can open (a separate, larger change that needs the document store's index).
- A shared filter rule with the Calendar's list, so "dated", "completed" and text search compose.

### 3. A Calendar tab on Notebooks

The Calendar block's dialog is wider than a Notebook (the face art alone is 1.5 times the Lectern's width),
and the month grid needs width to stay readable. The Notebook is kept deliberately narrow (under about 500 px
in game), and chrome has to earn its place. Options:

- **A compact month grid under the list.** Day numbers and a mark on days with tasks, no task text in the
  boxes; clicking a day filters the list below. The Calendar's Year view already draws small days, so the
  cell drawing exists. Lean: try this first and judge legibility at the default size; the accordion below is the next step if it is too tight.
- **Widen the dialog only while the Calendar tab is open.** Keeps the month view as it is, but the window
  changes size on a tab switch, which may feel jumpy and needs checking against the player's size setting.
- **A side-by-side accordion.** The Notebook shows the task list and the Calendar as two panes, and a
  toggle slides the width between mostly tasks and mostly calendar. It keeps the narrow default, gives the
  month grid real width when wanted, and fits the existing slide animations. Things to settle: whether the
  window itself grows (the pixel-art backdrop is sized by the Pixel Art Size setting, so growing it means
  re-scaling art mid-animation) or the window stays wide and the panes slide inside a clip. The second is
  likely simpler. Animation has a known constraint here: the stock animated widgets snap under
  `ForceRebuild`, so the slide needs a host-owned animation controller like the collapse and row-insert
  ones (see `docs/animation-lessons-learned.md`). Also decide the default state, remembering the player's
  last choice, and what the narrow pane shows (probably the list, with a day filter).
- **A fixed wider Notebook.** Costs real estate everywhere; unlikely.
- **Open the Calendar as a second window beside the Notebook.** Uses the existing dialog; the cost is two
  windows and a way to open it.

Also decide whether a Notebook tab shows the Notebook's own dated tasks (like the block) or every pinned
dated task, since the Notebook is personal.

### 4. Spreadsheet Desk

A new block for basic spreadsheet-style tables: a grid of text and number cells, with row and column limits,
and a TSV round trip (the Scriptorium already imports and exports TSV, so a table can come in from and go
out to Google Sheets or Excel). Possibly simple sums.

- It is not a Scribe task document, so it needs its own document type, codec, server store and grid editor.
  That is the largest item here.
- Concerns: the Desk fantasy risks feeling less grounded than the rest of Vintage Story, and "turns the
  game into a job". Keep the first cut minimal (place the block, edit cells, copy and paste, TSV) and let
  anything beyond it earn its place against real requests.
- Open: model and crafting cost (iron nails were floated to mark it as a metal-age block), and wood
  variants if the model is a full desk.
- Related older spec: `docs/specs/v4-writing-desk.md` (written for a different, private desk; reuse the
  ideas, not the scope).

### 5. A custom backpack slot for the Notebook

A dedicated slot that holds the Notebook and gives it a hotkey, so it opens without hunting through the
inventory. The backpack container itself was cut earlier because the HUD already made tasks ambient, so
this is only the slot and the hotkey.

- **A first step that needs no slot:** a hover-aware open hotkey. It would open the hovered Scribe item, else
  the held one, else the last one used. The game allows a client hotkey to open a dialog while the
  inventory or Handbook is open (see `VSAPI-NOTES.md`), and `scribepinhud` on P already works that way.
  This is small and could ship by itself.
- **The slot itself:** unknown how a mod adds an equipment or backpack slot in 1.22. Needs a spike. Modular
  Backpacks has a hook for attached tools but would be a new mod dependency, which needs your decision first.
- Open: which keys are free (taken defaults include E, C, H, M, T, Q, P and the function keys), and an
  active-window cue if Scribe and the Handbook are open together, since the game draws none.

## Smaller ideas, not yet built

- **A draggable Pinned HUD.** A custom LibGUI drag handle that writes the existing `HudOffsetX/Y` settings,
  so existing placements are untouched. Do not use the native movable-window flag, because the native
  button hit-test is broken on macOS.
- **Per-tab subtitles and colour themes** on the Notebook and Lectern, so tabs feel like separate places.
- **A Clay Tablet block** that leans or hangs on a wall and is still usable; relates to how a held item's
  document would map to a placed block.
- **Art:** a more distinctive Lectern model (ink and quill), a stylus on the Tablet.
- **A hover preview** of a placed block's tasks. Concern: it may break immersion.
- **A bulletin board** with signed, world-visible text (`docs/specs/v6-bulletin-board.md`). Needs in-world
  text rendering; the Calendar's block face is now a precedent for that.
- **Chronicle and integrations** (`docs/specs/chronicle-and-integrations.md`): a last entry on death,
  milestone-suggested tasks, one-way Slack push, cross-world export.
- **VTML in task text**: needs a spike; low priority unless asked for.
- **A non-colour reminder cue** (a glyph or text), because the due-today colours are not checked for
  contrast.

## Calendar and dates, later

- Drag to reschedule in the month view.
- A "Dated" filter with date sections on read views, sharing one rule with the Calendar's filters. It would add the first grouped read view: collapsible sections "Upcoming & Overdue", "Today" and "Past", each with a caret and header bar, reusing the existing collapsible and the `ScribeDateRules` status so a task lands in the section its chip names. Open: section order and default open state, counts in the headers, row sort within a section, and how subtasks sit under a dated parent.
- Date picker improvements: quick choices (Today, Tomorrow, +3 days, Next month) and a mini month grid.
- Per-task lead time and reminder time; exact reminder times (a Clockmaker's Notebook idea).
- Sorting the HUD by date.
- Month colours, seasonal art and event colours.
- Uneven month lengths (Solar Years compatibility).
- Assigning from the row menu, routed into the Create Assignments tab.
- Changing a due date after sending, dating a staged row on the Desk, and editing rows of an item in the
  staging slot (needs a server path).
- A possibly blank chat reminder line for a dated Craft.

Not planned: moon phase, a season band, multi-day tasks and durations.

## Open work

### OpenSpec changes still open

All the 1.5 changes are archived. Three older, unrelated changes remain:

| Change | Tasks | What is left |
|---|---|---|
| `redirect-harfbuzz-to-system-lib` | 7/11 | Linux font crash; parked as backlog. |
| `assess-libgui-decoupling` | 0/10 | Not started. |
| `fix-dialog-open-white-flash` | 5/8 | Parked until a repro exists. |

Spec housekeeping: 84 legacy specs fail `openspec validate --strict`, and about 85 main specs still carry a
placeholder Purpose line. The newest, including `calendar-block-face` and `task-repeat`, have real ones.

### Backlogged playtests

Need a second player or a different world.

- **A second player holding a lock:** `00000198`, `000001a8` (Calendar create and add under the Edit tab
  lock); `000000f4`, `00000104`, `00000117` (read-view Delete, date change and Pin Tab dating under the
  editor lock); `000001ff` (completing a repeating task while someone edits); `0000023f` (a remote task add
  shows its face dot).
- **A different days-per-month world:** `00000189`, `000001c4`, `000001d1`, `00000242`.
- **Assigned dated pin reminds:** `0000012b`.
- **Never run:** `00000203` and `00000204` (export and import of a Custom repeat as JSON and TSV). No second
  player is needed, so these can be done any time.

Older backlog (Inbox and Task Notice particles, LAN player list, white flash) is in `TESTING.md` and its
archived history.

## Guardrails that still shape the work

- **Reserved:** freeform text blocks (`ScribeBlockKind.Text`) work in Core and render; the editor offers
  them as notes. Keep them working.
- **Do not re-propose ConfigLib, the ImGui debug overlay or ToastLib.** All three were tried or investigated
  and dropped. The HUD is a native `HudElement`.
- **Resist structured priority and tags as block fields.** Dates were the exception, for reminders and the
  Calendar. Priority and tags stay plain-text conventions.
- **Harmony is acceptable** where a feature needs it (Harmony ships with the game, so it is not a new
  dependency). Keep each patch minimal, defensive and confined to one seam.
