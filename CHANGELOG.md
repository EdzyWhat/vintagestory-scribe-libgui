# Changelog

All notable changes to Scribe are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project
adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.5.1] - 2026-12-03

### Added
- **Toggle indent in the right-click menu.** Right-click any row in the Read view, the Task Editor or the Pinned tab and choose Toggle indent to turn a top-level row into a subtask of the row above, or a subtask back into a top-level row. It works on every row kind, including a task that has subtasks, which keep their indent beneath it. The drag-grip tap in the editor still does the same.

### Changed
- **A pin's indent is now its own.** A pin copies its row's indent when you pin it, and from then on only changes when you use Toggle indent on the Pinned tab. Indenting or unindenting a row in its document no longer moves the pin, and changing a pin's indent never touches the document. Existing pins keep the indent they have now.

### Fixed
- **Row menu entries no longer wrap onto a second line.** The menu was sizing itself to its longest single word, so a two-word entry such as Toggle indent split in two. The menu now widens to fit its longest entry.
- **La Belle Aurore no longer hides the quantity on Craft and Tracker rows.** The font draws larger than the space the counter reserved, so the item icon sat on top of the "need" number ("0 / 1" read as "0 /"). The counter now reserves the width it draws.

## [1.5.0] - 2026-12-01

### Added
- **The Calendar block.** A wall-mounted shared calendar that hangs like the Chalkboard, craftable from a plank frame, three parchment, a feather, resin, nails and a fired bowl holding black dye. Its face shows the current month's name and a day grid, with today marked and a mark on each day that has tasks, so you can read it from across the room. Right-click it to open the Calendar view: a task list on the left (filter by All, Today, Upcoming, Past, Still open, Completed, Incomplete or Undated, ordered by date, with an Undated section) beside a month view on the right (a box for each day, today's day outlined, previous and next month, and a Today button). Click a day's number or one of its tasks to list just that day, or click an empty part of a day to create a task dated for it. Right-click a task for the usual menu to add or change its date; other task kinds are written in the Edit tab. Checking a task off follows your Completion Policy like on any other block. There is no task or pin limit.
- **Date reminders.** A pinned, dated, unchecked task now starts reminding at a time you choose: its chip on the HUD and Pin Tab takes the due-today colour (the text still says how far off it is). Three new Settings under Mod Behavior: Chat reminders (off by default; writes one chat line when a task comes due, one line for several at once, and one "Due while you were away" line when you log in), Reminder time (Dawn, Noon, Dusk or Midnight, fixed fractions of the in-game day) and Remind days ahead (0 to 7). A reminder fires once per date and survives relogging. Assigned tasks with a date remind too.
- **A due date now travels with an assigned task.** Date a task before sending it from the Assignment Desk (in the source item, or on the Desk's Editor tab) and the recipient sees the same date chip on the task in their Notebook, Pin Tab and HUD, and everyone sees it on the Inbox and Sent History rows, the staged row and the Task Notice. The date is fixed when you send; nobody can change it afterward, and the assignee cannot clear it. Repeating dates are sent as plain dates.
- **Trackers and Links can be dated too.** Right-click a Tracker or Link row to add a date; it shows the same chip, appears on the Calendar, and can be pinned and remind you. A Tracker or Link has no repeat option. The reminder chat line and the Calendar show what the Notebook row shows (a Tracker's count and item name, a Link's label). Dated Trackers and Links can also be sent as assignments, including from the Desk's own Edit tab.
- **A Crafting Task can be dated.** Right-click a Crafting Task for Add date, Change date and Clear date. A dated Craft shows its date chip and appears on the Calendar, the HUD and reminders like any dated task. A Craft never repeats.
- **Add a Tracker, Link or Craft to a Calendar day from the Handbook.** The popup you get by clicking empty space in a day now has a caret beside Create listing Tracker, Link and Craft. Choose one and the Handbook opens while the popup stays up, remembering the day. Click Add to Scribe, Add Link or Add Crafting Task and the row is added to that day without opening the editor (a Craft is dated on the Craft row; its ingredient Trackers stay undated). Cancel forgets the day.
- **A year view on the Calendar.** A Year button in the month view's header shows the whole year as twelve small months of day numbers; days that have tasks are highlighted. Click a day to open its month with that day selected and the list filtered to it, or a month's name to open that month. The Year button reads Month in the year view and returns to the month you came from; previous and next year and Today work as in the month view. Calendar dates now run from Year 1 to Year 255 (a stored date past that reads as no date).
- **A pill for the selected day.** Clicking a day's number or a task in the Calendar now adds a pill after the filter pills, labelled with that date (for example "1 April, Year 2"); click the pill to clear the day. Creating a task on a day no longer filters the list to that day.
- **Calendar hover feedback.** The Calendar's previous and next buttons are now compact arrows that show a faint circle only when hovered. Day numbers, tasks in a day box and the day boxes themselves (in the month and year views) change color under the pointer to show they can be clicked.
- **Repeat cadences.** A dated task's right-click menu now has a **Repeat** submenu: Does not repeat, Daily, Monthly, Yearly or Custom. Custom opens a small window to repeat every N days, months or years (1 to 999) and to end never, on a date or after N occurrences. Completing a repeating task now creates the next one: a new task with the same text, no subtasks, dated the first occurrence after the old date and not before today. The completed task then follows your Completion Policy as usual, and your pin moves to the new task. Nothing changes on its own while a task sits unchecked, and a document that is full still lets you check the task off (you are told the next one could not be made). Tasks with subtasks may repeat; subtasks, assigned tasks, notes, Trackers, Links and Crafts never do. A repeating task wears a small pill beside its date (a loop arrow and "Daily", "Monthly", "Yearly" or "Every 14 days") in the notebook, the Pin Tab and the HUD, where it is a smaller outline.
- **Right-click a task on the Assignment Desk's Create Assignments tab.** Rows from the Desk's own document now open the same row menu as elsewhere (Edit, the date items, Delete), so you can fix or date a task without switching tabs. Rows from an item placed in the staging slot are still read-only there.
- **Two new Handbook articles, "Dates and Repeating Tasks" and "Right-Click Menus",** plus Calendar pages on the Calendar block's Handbook entry, and updated Getting Started, Pinned HUD, Editor Reference and Tabs & Views articles.
- **All twelve translations cover the new Calendar, date, repeat and Handbook text.** The wording is machine-assisted; corrections from native speakers are welcome.

### Changed
- **Dates read as plans, not deadlines.** A date chip now says "Set for today", "In 3 days" or "Still open (2 days)" instead of "Due today", "Due in 3 days" or "2 days overdue", and the Calendar's Overdue filter is now "Still open". The HUD shows just the status ("Set for today"); every Scribe window also shows the date after it. The chat line for several reminders now reads "Tasks set for today: N".
- **From this build on, an older Scribe will no longer wipe newer pins or assignments.** If the saved pin or assignment data was written by a newer Scribe, it is left untouched (Scribe logs a warning and shows no pins or assignments until updated). This protects future downgrades only; going back to a build from before this one still loses data, as below.
- **Going back to an older Scribe build after this one loses every player's pins**, because the pin save format changed (back up the world first). Pins now remember the date they last reminded for and the repeat rule of the task.
- **Going back to an older Scribe build after this one loses every player's assignment records**, because the assignment save format changed (back up the world first). A client without this version connecting to a server with it, or the reverse, drops the due date without a warning, and an older client's Inbox may show empty until it is updated.
- **Going back to an older Scribe build after this one loses every notebook, lectern and tablet document the build has opened**, because the document save format changed (back up the world first). Opening a document with this build re-saves it in the new format.
- **A task you already set to repeat yearly now makes a next task when you complete it.** Until now the flag did nothing on completion.

## [1.4.5] - 2026-10-26

### Changed
- **Scribe now requires LibGUI (`gui`) 4.0.0.** Update the LibGUI mod alongside Scribe; with LibGUI 3.1.0 the game will not load Scribe. Nothing in Scribe looks or behaves differently. LibGUI 4.0.0 itself brings faster repainting, fixes hover states lingering on windows behind a dialog, and carries its own fix for the Linux startup crash.

## [1.4.4] - 2026-10-25

### Fixed
- **After a timer fired, reopening the Clockmaker's Notebook left its Timer page stale.** The Stop button and the blinking 00:00 stayed in place, and pressing Stop did not reset the page. The page now matches the live timer when the Notebook opens.

### Added
- **The Notebook's new-timer form now prefills from the last timer you started** (name, hours, minutes, seconds and mode), so repeating a timer takes one press. The values are kept for the session only. A small circle-X beside the name field, shown only while the form has content, wipes the form. It is Notebook only; the HUD is unchanged.

### Changed
- Internal: the Scriptorium, Assignment Desk and Inbox now share one slot-inventory implementation, and the tablet styling resolves through one place. Saved worlds load unchanged and nothing looks different.
- Internal: removed 11 unused lang keys, dead code and superfluous comments. No effect on players.

## [1.4.3] - 2026-10-07

### Fixed
- **With Immersive Mouse Mode on, the Notebook, Clockmaker Notebook, and Clay Tablet no longer drift across the screen as you look around.** They were being positioned from a point in the world rather than a point on the screen, so turning the camera slid them toward the screen edge. They now stay where you put them, can be dragged, and reopen at the spot you last dragged them to. Block windows (Lectern, Chalkboard, Scriptorium, Assignment Desk, Inbox) still float above their block, and nothing changes with Immersive Mouse Mode off.

## [1.4.2] - 2026-09-13

### Changed
- **Notebook History now records Death, PvP kill, boss kill, and temporal-storm facts instead of a finished English sentence**, and the History tab formats those rows in the viewing player's language. Dedicated servers stay English; that no longer stamps the chronicle. Existing notebooks keep their already-written lines as-is — only new events after this change are live-localized. Flavor pools may be shorter in another language than in English; the viewer never sees a mixed-language joke or an English PvP verb leaking into a translated template.
- **Crafted, PickedUp, and Manual History dates, and Lectern Guestbook visit dates, now follow the viewing player's calendar format** (`scribe:date-format` and vanilla month names). Pre-v3 History rows keep their baked date (their timestamps are sort-order only). Existing v1 guestbook visits keep their baked date until a new visit is recorded on that lectern.
- **Assignment, pin, and Task Notice dates now follow the viewing player's calendar format** the same way. New sends, accepts, and the other transition stamps persist a numeric in-game timestamp next to the existing identity string; Inbox, Sent history, Pin Tab tooltips, editor/read “Assigned by”, and sealed Task Notice hover format from that timestamp. Records written before this change keep their baked date. Pin HUD sync still compares the stored identity strings, not the displayed locale form.
- **Handbook and crafting-info text now uses one consistent convention for referencing UI elements.** A named, clickable button, tab, or settings label mentioned in prose (e.g. "Settings", "Create Assignments") is always plain-quoted rather than bolded; a standalone section heading inside an essay stays bold; incidental emphasis with no UI referent is now plain prose. Previously the same label could be bolded in one essay and quoted in another, which gave translators no consistent signal to follow. No wording changed, only markup.

### Added
- **Scribe now ships translations for ten more languages, and a mechanical checker to keep them accurate.** Russian, Ukrainian, Polish, German, Simplified Chinese, Japanese, Czech, Swedish, French, and Italian join the existing Brazilian Portuguese and a newly-added Spanish. Everything read through `Lang.Get` is covered — handbook pages, buttons, item/block names, settings, empty states, and the Clockmaker's worldconfig trait line; a key a locale doesn't yet have falls back to English rather than showing raw text. Spanish is seeded from C4B Traducciones-ES's existing pack (with permission) and Portuguese from Arquimago's existing file, both meaning-audited against current English rather than copied through with stale wording — including keys the seed already had, since some had drifted from a since-rewritten English source. A new `build/check-locales.py` catches placeholder/VTML mismatches, stale or missing keys, and drift between a translated UI label and the quoted/bolded prose that references it, so a shipped file can't rot silently the way the old `pt-br.json` had.
- **A public API for other mods to create tasks.** `ScribeModSystem.TryCreateExternalTask(player, title, bodyText, extraInfo)` lets another installed mod (taking Scribe as an optional soft dependency) create a task on a player's behalf with one direct, server-side call — no networking, no knowledge of Scribe's document model required. `title` becomes a checkbox task; `bodyText`, if also given, becomes a note nested beneath it (or stands alone if there's no title). An optional `extraInfo` string — shown to the player as hover detail on the created row, never interpreted by Scribe — lets the calling mod attach its own context (source, author, a pointer back to its own UI). The target is resolved the same way the Handbook's "Add to Scribe" does: the player's last-opened writeable Scribe item, else their first writeable one; if none is available, the player is notified directly why. Notice Board is the first mod using this.

### Fixed
- **The HUD's default position now defaults to top-left instead of top-right**, so a fresh install never needs to clear the vanilla minimap (which itself defaults to top-right) in the first place. Existing players are unaffected by this default change — anyone who already has a saved HUD position preference (including a `TopRight` value saved only because it *was* the old default) keeps rendering at that position.
- **The top-right HUD anchor's minimap-clearance offset was wrong at any GUI Scale other than the game's reference value (10).** At other settings (e.g. 8), the HUD sat a visually inconsistent distance from the vanilla minimap — the offset was a single hardcoded pixel constant derived from the minimap's own reference-scale footprint. The HUD now reads the open vanilla minimap dialog's actual on-screen width at runtime and computes the clearance from that, so the gap stays small and consistent at any GUI Scale (falling back to the old constant only if the minimap dialog isn't resolvable yet).
- **The HUD could get stuck rendered too far from its anchored corner/edge until an unrelated interaction "corrected" it** (e.g. changing an offset, the anchor, or resizing the window) — most visibly with pins already pinned at world load. The position math used the HUD's laid-out size, but that size wasn't one of the inputs gating whether the position gets recomputed; on the first frame that size is only a shrink-wrap estimate, and once the real size settled the HUD kept the stale position because nothing else had changed. The laid-out size is now part of that gate, so a settle is itself recognized as a reason to re-anchor.
- **Installing Scribe silently changed other `gui`-dependent mods' default font.** Scribe registered its own bundled typeface as LibGUI's shared `"sans-serif"` family — the framework-wide default every `gui`-dependent mod's unstyled text resolves through, not something scoped to Scribe. Scribe now names its own bundled family directly instead of aliasing the shared keyword, so other mods' default text is unaffected by Scribe being installed. (A report of HudUI's temporal-stability stat wrapping onto two lines prompted this fix; that specific symptom is still reproducing after this change and is under separate investigation — see the next release for the resolution.)
- **Scribe's own HUD chrome, Settings chrome, dev-tuning dialogs, and Task Notice/quest-prompt popup, now always render in Scribe's own bundled default face**, matching the rest of Scribe's UI, instead of floating to whatever LibGUI's raw, platform-dependent `"sans-serif"` default happened to resolve to on a given OS — which, once the alias above was removed, made those surfaces visibly inconsistent with Scribe's own Notebook/Lectern text.

## [1.4.1] - 2026-09-11

### Fixed
- **Notebooks and Tablets could silently lose an in-progress edit.** Type a task, close the
  dialog, reopen it, and the task was gone (a pinned copy of it survived, which made it look at
  first like a pin-vs-document bug). Root cause: opening a fresh, documentless Notebook or Tablet
  minted a random `DocId` and wrote it straight to the item, and the server's own ambient history
  sweep (firing every ~10s for every carried Scribe item) could do the same thing independently —
  whichever side stamped the item first "won," and the loser's client kept proposing edits under a
  `DocId` the server never adopted, so every save silently failed with no error shown to the
  player. This showed up reliably on long-running servers with natural read-then-type pacing, but
  rarely in quick manual testing. Both stamp paths are now closed: the server's save handler is the
  only place a fresh `DocId` is ever written to a previously-documentless item.
- **The Assignment Desk target picker forgot players who weren't currently online.** A player who
  joined and left, even within the same session, vanished from the picker since it only listed
  currently-connected players. The server now also persists a known-players registry (synced to
  clients) that the picker unions with the live online list, sorted alphabetically and defaulting
  to the last player you successfully sent an assignment to.
- **Sending an assignment to a previously-known but currently-offline player silently failed.**
  Target validation only recognized players who had connected since the current server process
  started; it now also accepts anyone found in the persisted known-players registry. Also fixed a
  stray "unseen assignment" particle that kept glowing on the source block even after the
  assignment had already been delivered as a physical Task Notice item.
- **Offline players' names showed as raw account UIDs** instead of their player name in the
  redirect-confirm dialog, notice tooltips, and Inbox "Assigned by" lines. These now resolve
  through the same known-players registry before falling back to a bare UID.
- **Title-header Row 3 controls** (Read/Inbox filter pills, the Assignment Desk's target
  label/picker, the Pin tab's completion-policy caption/picker) rendered in the player's chosen
  task font instead of Caudex, inconsistent with the rest of the header chrome.
- **The Task Types handbook page showed its raw lang key as its title** instead of the intended
  heading text.

## [1.4.0] - 2026-09-09

The Assignment tier: send a task directly to another player via a new Assignment Desk and Inbox,
reach an offline or out-of-range player with a physical Task Notice item, and link tasks to VS
Quest or Progression Framework quests. Also ships full Linux support (the LibGUI HarfBuzz crash
class is fixed), a new consistent header on every dialog tab, and Read View filtering/collapsing.
Fully save-compatible with 1.0–1.3.x worlds — existing documents open unchanged. New writes use
document codec v11 (an assignment's target-player id, a quest Link's captured description), pin
codec v7, and a History codec bump (`SHST v2` → `v3`, for timestamp-sorted entries, migrated
automatically); a pre-1.4.0 client cannot read a save from this build.

### Added
- **Assignment Desk and Inbox.** A new Assignment Desk block lets you write a task and send it
  directly to another player; a new standalone Inbox block (plus an Inbox tab reachable from the
  Lectern, Scriptorium, and Chalkboard) is where you receive one. Accept, Decline, or Cancel before
  it's accepted; once accepted it's yours to check off (which completes the assignment
  automatically) or Discard. An unseen assignment glows softly on the nearby block until you open
  its Inbox, and the Inbox's own Inventory tab/slot shimmer the same way for an undiscovered
  addressed notice sitting inside; the Lectern/Scriptorium/Chalkboard's Inbox nav button itself only
  appears once you've ever received an assignment. Both blocks are now craftable at the grid
  (Assignment Desk from the Scriptorium's own recipe; Inbox from the vanilla chest recipe). The
  Assignment Desk's **Create Assignments** tab works by staging a Scribe document in a slot
  (mirroring the Scriptorium's Transcribe copy-slot) and multi-selecting any of its rows — Task,
  Tracker, Craft, Link, Text, or a parent with subtasks — to send to one recipient as independent
  assignments, with a stamp-flourish animation on send and an optional "Delete from source on send"
  checkbox (move vs. copy, unchecked by default); its empty-task-list state gets an always-available
  **Create Tasks to Assign** button that opens the Desk's own Editor directly instead of sending you
  elsewhere to write tasks first, and the existing "Pull existing tasks from this Desk" button stages
  that same document once there's something to pull. **Sent Assignment History** is its own tab now
  (previously combined with Create Assignments). Declined/Cancelled/Discarded/Completed records can
  now be deleted per-side (deleting your view of a closed assignment doesn't affect the other
  party's), and an Accept now records which Scribe item it actually landed on, shown as an "Accepted
  into ..." line. The six assignment states each get their own distinct chip color (most previously
  rendered as the same flat gray), and an accepted assignment's leading marker icon now shows a
  hover tooltip naming who assigned it and when, plus when it was accepted. The Inbox/Sent History
  filter chips show each category's row count (e.g. "New (1)") and the rejected-group filter reads
  "Cancelled".
- **Task Notice.** A craftable item that physically carries an assignment as a locked, read-only
  document until Accept or Decline — for reaching an out-of-range or offline player instead of
  syncing instantly. A server admin `DeliveryMode` setting (`AlwaysInstant`/`AlwaysPhysical`/
  `Hybrid`, default `Hybrid`, with a configurable radius) controls when this applies; in `Hybrid`
  mode, sending an assignment shows a "Local Inboxes" / "Send a Notice" toggle pre-selected by a
  one-time range check but always freely switchable. A held notice's hover text now names its
  assigner and addressee (or flags an unaddressed one explicitly) and its stack size is 64 (was
  16). An ambient discovery-particle effect plays near whoever is holding an unopened notice. A
  non-recipient holding a sealed notice can now Accept it too, after confirming a warning naming
  the original recipient — the assignment redirects to them, leaving a trace in the Assigner's
  Sent History; Decline remains recipient-only. Resolving an assignment through any Inbox tab (not
  just the notice's own dialog) now also finds and consumes a matching sealed notice lying nearby,
  instead of leaving a stale physical copy behind.
- **VS Quest and Progression Framework support.** Quest Links (from the footer's New Task menu)
  keep one of a supported quest mod's quests listed next to your other goals; Scribe notices when
  you accept or complete a quest near its giver and says so in chat, with a Quest Accept Policy and
  Quest Completion Policy in Settings (Always/Never/Prompt) choosing what happens automatically.
  This now covers **two backends**: VS Quest, and Progression Framework (the framework behind
  Seafarer and similar mods), sharing one Accept-candidate picker between them. A Quest Link row
  now renders with its own dedicated marker icon and accent color instead of looking like a plain
  guide-page Link. A VS Quest Quest Link now generates static criteria subtasks at creation —
  showing required counts for kill/gather/place/break objectives pulled from the quest's own
  catalog entry — closing most of the "what do I actually need to do" gap VS Quest itself never
  exposes live (following one to open a dialog isn't possible for VS Quest; Progression Framework
  Quest Links already mirror live per-objective progress). Accepting a quest with 2+ eligible
  Scribe documents carried at once now asks which one should receive the auto-linked Quest Link,
  instead of silently attaching to whichever was last opened. Quest accept/dismiss decisions now
  persist server-side and no longer re-raise their prompt on relog, and a new AutoPinOnQuestAccept
  setting pins a linked task's HUD entry immediately on accept. The "Add Quest Link" picker only
  offers quests you've actually started.
- **A new, consistent header on every dialog tab.** The nine non-Tablet tabs (Read, Edit, Pinned,
  Notebook History, Guest Book, Inbox, Sent Assignment History, Create Assignments, Scriptorium
  Transcribe) — which had each grown their own ad hoc header/divider spacing over several releases
  — now share one anatomy: the title bar, a persistent small-caps subtitle naming the tab (e.g.
  "GUEST BOOK: who has visited"), each tab's own controls where it has any, and one divider in a
  consistent position separating that header from the tab's content. The title bar's drag-grip has
  moved to sit beside the title rather than off in the trailing corner. A `ShowSubtitleRow` toggle
  in a ConfigKit-managed config file (default on) can turn the new subtitle line back off. The
  Tablet is unchanged — it keeps its own chrome, with no subtitle row.
- **Read View filtering and collapsing.** A five-category filter-pill row (All/Active/Completed/
  Pinned/Other) and a collapse/expand toggle for subtask-group parents (a Quest Link and its
  objectives, a Crafting Task and its Trackers) on every Read View surface except the Tablet; both
  choices persist per Scribe item/block.
- **Full Linux support: the LibGUI HarfBuzz crash class is fixed.** Some Linux desktops crashed on
  opening a Scribe dialog because Scribe's bundled HarfBuzzSharp collided with a system
  `libharfbuzz` already resident in the process. The fix isolates Scribe's bundled copy via a
  Harmony patch on `gui`'s own native-library registration (not a load-order-dependent `dlopen`
  race), matching an independently-shipped community fix (Seralth's `harfbuzzfix`) validated
  against the same root cause, and a follow-up correction fixed a RID-lookup bug in that isolation
  (.NET's distro-qualified `RuntimeIdentifier` didn't match the flat native-asset folder name on
  some systems, silently falling back to the crash-prone path). Alongside this, the HUD's collapse
  chevron and LibGUI's stock Dropdown chevron — both tofu on Linux, since no bundled or system font
  reliably carries their triangle glyphs there — now render correctly (the HUD's via a bundled SVG
  icon, the Dropdown's via triangle glyphs spliced into Scribe's own bundled fonts).

### Changed
- Tablet and Chalkboard's block cap raised from 10 to 15 tasks, per playtest feedback that 10 was
  too tight for a working scratchpad.
- Scribe skips LibGUI's first-run theme-picker dialog on first launch — a confusing first
  impression unrelated to anything Scribe itself does, since Scribe hard-depends on LibGUI. Scribe
  Settings also gains a button that opens that same theme picker on demand, previously reachable
  only via the hidden `.ui settings` client command.
- The Scriptorium/Inbox Inventory tab's icon switched from a borrowed open-book glyph to a
  dedicated grid icon.
- The Scriptorium now defaults to its Transcribe tab and the Lectern to its Guest Book tab, both as
  the first nav tab and the right-click-to-open target (previously Read for both); Read is still
  reachable via its own nav button on each. The Assignment Desk's redundant Read tab is removed —
  its own document has no separate read view worth a nav slot.
- The quest-accept HUD banner's title is now a gold label line over an off-white quest-name line,
  with retuned title/button colors and fill alpha.

### Fixed
- **A creature-triggered death could silently lose its Notebook History entry.** A third-party mod
  that also reacts to player death (e.g. one that empties the inventory into a corpse) can run its
  own handler before Scribe's own live carried-notebook scan, evicting the Notebook first — the
  Death entry was previously dropped with no trace. A queued fallback now catches this: if a
  notebook that was carried moments earlier isn't found in the live scan, its Death entry queues
  and flushes into that same document the next time it's seen in any carried slot, persisted across
  restarts. `HistoryStore` also now inserts entries in real chronological order instead of pure
  append order, so multiple events on the same in-game day keep their true relative order.
- The unseen-assignment particle effect didn't clear on Decline (only via the Assignment Desk
  specifically) and had a very short trigger range; it now clears from any Inbox-capable surface
  and its detection radius grew from 6 to 12 blocks (with a slower, shorter rise).
- The Accept-candidate picker (shown when 2+ eligible Scribe items are carried) could silently
  auto-narrow to a single guess with no picker at all; it now always shows every eligible
  choice — scoped to hotbar/backpack only, matching the Handbook's own "Add to Scribe" scope, with
  the last-opened item pre-selected as a convenience default — and each candidate now reads
  `<Type> "<Title>"` instead of a bare item name.
- Delete/Pin/Unpin row-hover action buttons sat vertically out of line with row text on some
  surfaces, most visibly cuneiform Tablet rows; they now center on the row's real first text line.
- Fixed the Chalkboard shape logging six "texture not found" warnings for unused leftover aliases,
  and a copy-paste miss where the chalk tray's bottom face used the wrong material.
- **Quest catalogs were scoped to the wrong mod domain.** Both the VS Quest and Progression
  Framework catalog readers only searched their own framework mod's assets for quest content —
  but real quests always ship under a separate dependent mod's domain (e.g. Seafarer, VS Village).
  This meant the Quest Link picker and accept/completion auto-detect silently found nothing against
  any real installation; both readers now search every installed mod's domain, matching each
  framework's own loader. A related Progression Framework deserialization bug that silently
  dropped every "delivery"-type quest (so only one quest ever appeared to exist) is fixed alongside
  it.
- Completing an assigned task now marks the assignment complete even when its backing document
  (e.g. a Notebook not currently in your inventory) can't be resolved at that moment.
- Fixed Assignment/Task Notice Accept silently doing nothing when the target document sat in slot
  0 of its inventory (a wire-format quirk misread a real slot 0 as "unset" and fell back to an
  invalid target).
- Fixed the Task Notice's filled/sealed shape rendering as the engine's blank placeholder texture
  (a missing `textures` declaration kept it out of the item texture atlas), and disabled a stray
  unused face on that shape.
- Fixed the Assignment Desk, Inbox (ground), and Inbox (wall) rendering as the engine's "?"
  unknown-asset placeholder in-game, the Handbook, and Creative Inventory, caused by an exporter gap
  in their custom model files.
- **A creature killing a Notebook-carrying player logged a scary but harmless warning on every
  death.** Discovering how many flavored "was slain by ..." lines exist was probing the count by
  formatting each templated line with zero arguments, which the engine can't do and reports as an
  `[Error]` + `[Warning]` pair to the log every time — server-wide, on every creature kill. The
  probe now checks each line's existence without formatting it, so the flavor pool's size is
  discovered silently; the flavored death lines themselves are unchanged. Death/PvP-kill message
  construction is now also skipped entirely when neither the victim nor (for a PvP kill) the killer
  carries a Notebook, instead of doing that work with nowhere to record the result.
- Fixed the Chalkboard's Guest Book tab always rendering in the parchment palette instead of its
  own dark-slate/chalk theme, making the header and row text hard to read.
- **The Assignment Desk's target-player picker forgot anyone who wasn't currently online.** A
  player who had joined and left (even in the same session, e.g. a LAN host testing with a second
  client) vanished from the picker the next time the world was opened, since it only ever listed
  `AllOnlinePlayers`. A new server-side known-players registry now remembers every uid/name it's
  ever seen join, persists it in the savegame, and syncs it to clients so the picker lists anyone
  ever seen even while offline (online names always win on conflict). The picker also now sorts
  alphabetically by name (previously online-list order) and defaults its selection to whoever you
  last successfully sent an assignment to, remembered per-player.

## [1.3.3] - 2026-08-30

### Added
- **Pin Insert.** A Settings dropdown (Bottom by default, or Top) chooses where a newly pinned
  task lands in your pin list — separate from New Task Insert. A subtask pinned under an
  already-pinned parent still attaches directly beneath it either way.
- Existing rows now slide smoothly to their new position instead of jumping instantly whenever the
  list around them changes — a row inserted above them (e.g. New Task Insert / Pin Insert set to
  Top), a row removed elsewhere, or a completion policy reordering a pin all animate the same way.
  Applies everywhere Scribe animates rows today (editor, Read view, Pin Tab, HUD) and to any future
  surface built the same way, with no extra work required.
- Notebooks/Tablets stored inside a container the player is currently carrying via the CarryOn mod
  (e.g. a chest carried on the back) now also record Death, PvP Kill, and Temporal Storm history,
  when CarryOn is installed. No effect if CarryOn isn't installed.
- A Notebook's History tab now has an "Add Entry" button for writing your own custom entries
  (up to 1,000 characters) alongside the automatically recorded events. Only the player who wrote
  an entry can edit or delete it; an empty entry left untyped is discarded rather than saved. A
  Notebook keeps up to 30 custom entries (oldest dropped first).
- The Temporal Storm history cap is raised from 5 to 10 entries per notebook.

### Fixed
- Pinning or unpinning a task while the game is paused (e.g. singleplayer auto-pause while the
  Handbook is open) now updates the HUD and Pin Tab immediately, instead of only after unpausing.
- Drag-reordering a task or pinned task now only allows dropping onto a target at the same
  indentation depth — dropping a subtask among top-level tasks (or vice versa) is rejected, and the
  drop-target arrow only appears over a valid same-depth row. Dragging a parent task (or pinned
  parent) with subtasks/pinned children now always moves the whole group together, including when
  dragged forward past another parent's group.
- Notebook/Tablet Death, PvP Kill, and Temporal Storm history now records correctly when the
  notebook is carried in an inventory added by another mod (e.g. a bonus storage slot granted by a
  skill/ability mod) — previously such inventories were invisible to history recording because they
  weren't on a hardcoded allow-list. A Notebook sitting in the crafting grid now also counts as
  carried, so it participates in this recording too (previously excluded).

### Changed
- Reordered and regrouped the Scribe Settings menu for better scanability: New Task Insert/Pin
  Insert and Counter Completion Behavior/Subtask Behavior now sit in side-by-side column pairs;
  Font moved to the top of Window Appearance; Pixel-Art Display and Cuneiform Tablets now share a
  row at the bottom of Window Appearance, with Cuneiform Press-In alone below them. Also renamed
  "Item Tracker Completion Behavior" to "Counter Completion Behavior", "Task text font" to "Font",
  and "HUD task width" to "HUD width".

## [1.3.2] - 2026-08-28

Crafting Tasks keep their ingredient lists together, new rows land at the top by default,
and switching task fonts no longer jumps the list. Fully save-compatible with 1.3.0 —
no codec change.

### Added
- **Subtask Behavior.** A Settings dropdown (Bound by default, Independent, Discard children)
  decides what happens to rows nested under a parent when you complete, sink, delete, or trash
  it. Bound keeps the group together; Independent changes only the parent; Discard removes the
  children first.
- **Pin notes.** Text rows can be pinned. The HUD shows them as text only (no checkbox); unpin
  from the Pin Tab.
- **HUD settings gear toggle.** Hide the HUD gear from Settings; the Lectern Settings tab stays.
- **New Task Insert.** A Settings dropdown (Top by default, or Bottom) chooses where Add,
  Shift+right-click, and Handbook Add to Scribe put a new row. Enter in the editor still inserts
  under the row you are typing in.

### Changed
- **Crafting Tasks no longer recreate deleted ingredients.** Opening the editor does not heal
  missing children. Bumping the parent target rescales remaining matches only. Handbook create
  still expands the recipe once.
- **Tool and tag-only ingredients are skipped** (axes, `!Consume`, default `*:*`). A debarked
  oak log's Crafting Task is the parent plus the oak log — no catch-all child.
- **Pinning a child inserts it under its pinned parent** instead of appending; pinning the
  parent gathers already-pinned children.
- **HUD Crafting Tasks show have/need.** Title is **Scribe Pins**, sized with the row font. Max
  HUD rows goes to 30.
- **Handbook "Add to Scribe"** reads Link to this page → Count this item → Add ingredients.
  The editor Add ▾ labels are unchanged.
- **Grip tap vs drag.** Nesting is tap-only; a drag starts after the pointer moves, and
  releasing a drag (even on the same row) does not nest.
- **Task fonts share Caudex's line height.** Switching Task Text Font no longer grows or
  shrinks single-line rows on Read or Edit. Titles, buttons, the HUD, Settings chrome, and
  cuneiform tablets are unchanged.
- **Settings layout.** Timer prefs sit in Mod Behavior (not a Clockmaker-only section).
  Cuneiform tablets and press-in sit in Window Appearance. HUD collapse and storm
  corruption sit in HUD Appearance. The HUD-gear settings window is 480×620.

### Fixed
- **Tracker counts while paused.** Inventory clicks with a Scribe dialog open no longer call
  `RegisterCallback` in a way that throws in developer mode. Counts recompute immediately while
  paused; delayed coalescing uses `permittedWhilePaused: true`.

The Windows/Optimum `c00000fd` silent crash reproduced with Scribe disabled; this cut has no
remaining diagnostic probes.

## [1.3.1] - 2026-08-23

A bugfix for clay tablets that were already wet.

### Fixed
- **Dunking a wet clay tablet in water now resets its drying timer.** In 1.3.0, water only
  restarted the clock when a *hard* tablet softened back to wet. Dropping a still-wet tablet
  into water, swimming with one in hand, or quenching it against a water container left the
  existing harden timer running — so a half-dry tablet could still lock on the original
  schedule. Those three water paths now restart the ~2-day drying clock. Fired tablets are
  unchanged.

Fully save-compatible with 1.3.0 — no codec change.

## [1.3.0] - 2026-08-21

Crafting Tasks and the wall-mounted Chalkboard. Open an item's Handbook page and add a
recipe-bound goal that builds its own ingredient shopping list; hang a short shared list
on a wall like a painting. Tablets are easier to read in every drying state. Fully
save-compatible with 1.0–1.2 worlds — existing documents open unchanged. New writes use
document codec v8 (`RecipeSignature` per block) and pin codec v5 (`Depth`); a 1.2 client
cannot read a 1.3 save. Vintage Story requires matching mod versions, so mixed-version
multiplayer is not a supported case.

### Added
- **Crafting Tasks.** From an item's Handbook page, **Add Crafting Task** binds a grid
  recipe: the row tracks the output like an Item Tracker and auto-builds one ingredient
  Item Tracker subtask per recipe input (liquids as litre trackers). Items with several
  recipe variants get a labeled link for each. Tap a row's drag grip (without holding to
  reorder) to indent it as a subtask.
- **Chalkboard.** A wall-mounted form-factor of the Lectern — the same shared document,
  Guest Book, and one-at-a-time editor lock, hung on a wall like a painting. Capped at
  10 tasks. Not a drawable board.
- **Meal-page Add to Scribe.** Cooked-meal Handbook pages (stews, pies) now carry an
  **Add Link** that creates a guide-page Link to that meal's recipe.
- **Transcribe stamp sound.** The Scriptorium's stamp flourish now thumps when it lands
  on copy, import, or export. Volume follows the existing Timer alarm slider.
- **Tablet readability.** Cuneiform ink, glow, and stroke weight now follow each clay
  colour and drying state (wet / hard / fired), so fired and hardened tablets stay
  legible. Long titles wrap on every surface, including the tablet title band.
- **Tablet row links.** Link rows on a tablet render as tappable cuneiform names, not
  just on Lecterns and Notebooks.

### Changed
- **Handbook uniqueness-first.** Per-object entries (Lectern, Scriptorium, Chalkboard,
  Notebook, Tablet) describe what makes that surface unique and link out to shared
  guides (Getting Started, Tabs & Views, Editor Reference) instead of repeating the
  same tab tour. Getting Started, the task-types explainer, and the editor reference
  now name Crafting Tasks and the Chalkboard.

### Fixed
- **Recipe variant identity.** Crafting Tasks for attribute-encoded outputs (Hunter's
  Backpack, metal lanterns, whole-code wildcards) now bind the variant whose Handbook
  page you opened, not whichever recipe came first in the registry.
- **Craft-subtask live rescale.** Changing a Crafting Task's target count updates its
  ingredient subtask quantities immediately.

## [1.2.1] - 2026-08-18

### Added
- **Clockmaker Notebook alarm sound.** When the timer fires, a gentle mechanical alarm bell
  (CC BY 4.0, credited in CREDITS.txt) now plays. The sound ramps up over half a second
  (easeInCubic), breathes softly at ±10% volume on a 3-second cycle, then fades out with a
  smooth easeInOutSine when you dismiss. Pauses automatically if you pause the game. A new
  **Alarm Volume** setting (0–100, default 65) in the **Timer** section of Scribe Settings lets
  you tune it live — changes take effect immediately while the alarm is playing.

### Changed
- **Item Tracker** — the task type previously called "Tracker" is now labelled "Item Tracker"
  everywhere it appears in the UI and Handbook, to make its purpose clearer at a glance.
- **Illumination curve tuned.** The lighting response curve used to shade the Scribe GUI has
  been adjusted: the floor (darkness minimum) is 5% instead of 3%, the mid point shifts
  slightly brighter (45% input → 53% output), and full brightness is reached at 90% of the
  light range rather than the very top, giving a more comfortable read in most interiors.
- **Timer** section in Scribe Settings now groups **Alarm Volume** and **Timer Disappears**
  together; both were previously scattered or absent.

### Fixed
- Alarm sound now pauses correctly when the game is paused in single-player (ESC or Handbook).

## [1.2.0] - 2026-08-17

The organization release. Scribe grows from a personal notebook into a shared planning station:
a new craftable **Scriptorium** block, two new task types — **Trackers** that count items you are
carrying and **Links** that jump to a Handbook page — and a **Transcribe** desk that copies
documents between items and round-trips them in and out of the game as JSON or a
spreadsheet-friendly table. Fully save-compatible with 1.0.x and 1.1.x — existing Lecterns,
Notebooks, and Tablets open unchanged.

### Added
- **Two new task types: Trackers and Links.** Alongside standard tasks and plain notes, the add
  menu can now create a **Tracker** — a task tied to an item that counts how many of that item you
  are carrying toward a target you set (e.g. "gather 32 flax"), showing the item's icon and a live
  `have/need` counter that updates as you pick things up or drop them. Only what you are *carrying*
  counts (hotbar + backpacks); items sitting in a chest do not. Set the target with the inline
  up/down stepper on the row. A **Link** is a task that points at a Handbook page: clicking it —
  in a Scribe surface or as a pinned task on the HUD — jumps straight to that item's Handbook entry,
  without ever changing the task's completion.
- **"Add to Scribe" from the Handbook.** Every item's Handbook page now carries an **Add to Scribe**
  link at the bottom that creates a Tracker or a Link for that item in one click — into whichever
  Scribe surface you have open, or the Scribe item you are carrying if none is open. There is also a
  new Handbook entry explaining the Tracker and Link task types.
- **Tracker completion setting.** A new per-player setting controls what happens when a Tracker
  reaches its target — **complete** it (the default), **delete** it, or **do nothing** — so a met
  gathering goal can tick itself off, tidy itself away, or simply sit satisfied, to taste.
- **Scriptorium block.** A new craftable, placeable **Scriptorium** — a dedicated shared writing
  station alongside the Lectern, with its own desk model (a long desk with an open reading board, a
  book stack, and an ink & quill). It hosts a full Scribe document with the same Read / Task Editor /
  Pinned / Guest Book / Settings views, plus a **Transcribe** desk (below), a one-editor-at-a-time
  lock, server-authoritative persistence and sync, floor placement that faces the player, and document
  carry-over when broken and re-placed. Crafted like a more-expensive Lectern — the same feather,
  parchment, leather, and ink-filled bowl, with double the planks.
  - *Note:* the open dialog's page backdrop still borrows the Lectern's for now; a dedicated one is a
    tracked follow-up that will swap in without a save-format change.
- **Transcribe desk — copy, import, and export documents.** The Scriptorium's **Transcribe** tab
  moves whole documents around. Drop a Scribe item in and copy its tasks onto another item —
  **overwrite** the target or **append** onto it — with the result stamped like sealed paper. The same
  tab round-trips a document in and out of the game as text over the clipboard: **Copy as JSON** for a
  complete, human-readable snapshot, or **Copy as TSV** for a spreadsheet-friendly table
  (`Type · Done · Text · Special · Count · Depth`) you can bulk-edit in Excel or Google Sheets and
  paste back. **Import** auto-detects JSON or TSV from the clipboard and writes it onto the slotted
  item. Unknown item or link references land as plain tasks rather than failing the whole import, and
  imported tasks are never pinned — an import brings the words, not anyone's HUD state. On a shared
  Scriptorium, the "stamped" flourish now also plays for anyone else watching the same block, not just
  the player who pressed the button.

## [1.1.1] - 2026-08-14

### Added
- Brazilian Portuguese (pt-br) translation, contributed by **Arquimago**.

## [1.1.0] - 2026-08-14

An interim polish release. The headline is that an open Scribe page now responds to the real
light around you instead of glowing in the dark; alongside it are plain notes (not just tasks),
shelf placement for Notebooks and Tablets, typed arrows, smooth list animations, and a batch of
editor and HUD fixes. Fully save-compatible with 1.0.x — existing Lecterns, Notebooks, and
Tablets open unchanged.

### Added
- **Scribe pages now dim and warm to the light around you.** Instead of glowing at full brightness
  in a pitch-black cave, an open Lectern, Notebook, or Tablet is now shaded by the actual light
  reaching you — bright and neutral in daylight, warm and dim under a torch, and nearly unreadable
  in true darkness — so carrying a light source finally matters when you want to read your notes. A
  held torch, lantern, or oil lamp lights the page in its own colour, and the shading eases smoothly
  as you move between light and shadow rather than snapping. A **minimum-brightness** floor in
  Scribe's client config sets how dark the page can get in total darkness; raise it all the way to
  `1.0` to keep the old always-bright look. Because Scribe reads the game's real light every frame,
  lighting mods such as WarmerLighting and Immersive Light are respected automatically.
- **Add plain notes, not just tasks.** The editor's **Add task** button is now an add menu — click
  the caret beside it to choose between a **Standard Task** (a checkbox item, as before) and a
  **Note**: freeform text with no checkbox and no completion state, for jotting things that aren't
  to-dos. An abandoned empty note tidies itself away just like an empty task. Notes hold up to
  10,000 characters (tasks stay at 1,000), and if you reach either limit the editor now tells you so
  instead of silently dropping the extra text.
- **Store Notebooks and Tablets on shelves, bookshelves, and cabinets.** Notebooks, Clockmaker's
  Notebooks, and every clay and wax Tablet can now be placed on the same furniture that holds
  vanilla books — general shelves, bookshelves, and display cabinets — instead of only dropping into
  ground-storage piles. A shelved document keeps everything written in it, so putting it away and
  taking it back down reopens your notes intact.
- **Typed arrows.** In any Scribe editor (Lectern, Notebook, Clockmaker's Notebook, and a wet Tablet),
  typing `->` now becomes `→` and `<-` becomes `←` as you type — in both task and note text. The real
  Unicode arrow is stored, so it copies, searches, and reopens as an arrow. Substitution fires only as
  you complete the digraph on the keyboard; pasting `->` leaves it literal. If your chosen task font
  has no arrow glyph, the editor now falls back to a bundled font that does, so the arrow always shows
  instead of a missing-glyph box.
- **Cuneiform now writes arrows and comparison signs.** Tablet (cuneiform) text can now render `←`, `→`,
  `<`, and `>` as authored glyphs, so the typed arrows above — and comparisons like `2 < 3` — render on
  a tablet instead of falling back to a blank gap.
- **A clockwork gear-train now turns on the Clockmaker's Notebook Timer tab.** The Timer page shows
  an ambient mechanism — a central teal temporal gear driving two steel cogs and a large escape
  wheel — that ticks one tooth per real second with a spring-wound snap. It runs whenever the tab is
  open, regardless of whether a timer is set. Starting a timer slides the escape wheel into place;
  when the timer fires the mechanism shudders and locks, and the wheel retracts. A faint tick-tock
  plays on the Effect volume channel while the tab is open (silenced by the "Mute Scribe UI sounds"
  setting). Purely decorative — it never changes timer behavior or intercepts the controls.
- **Task and pin lists now animate smoothly as rows come and go.** Adding a task or note, or pinning
  one, animates the new row sliding into place and nudging its neighbours aside to make room — across
  the Lectern, Notebook, and Tablet editors, the Pinned tab, and the pinned-task HUD alike. Removing
  a row collapses it and slides the rest up (the Pinned tab, which used to snap, now does this too). A
  row you create and immediately start typing into fades in at full size so your caret never jumps.
- **Held-light flicker now carries onto the page (with Immersive Lanterns).** If you run the
  Immersive Lanterns mod, the flicker it gives a held torch, lantern, or candle now shows on the
  Scribe page as well, so the page flickers in time with the light in your hand instead of holding a
  dead-steady glow. Without Immersive Lanterns installed, nothing changes. Builds on the light-aware
  shading above.
- **Jump to the first or last row of a note.** In any Scribe editor, **Cmd+Up/Down** on macOS or
  **Ctrl+Up/Down** on Windows now moves straight to the first row (caret at its start) or the last row
  (caret at its end), instead of nudging the caret one line. **Ctrl+Home / Ctrl+End** do the same, for
  the standard Windows document-navigation muscle memory. Plain Up/Down still moves one visual line,
  and Home/End still jump to the start/end of the current line.

### Fixed
- **Completing a task on the HUD now updates an open Pinned tab or editor immediately.** When a
  Notebook or Lectern's **Pinned tab** or **editor** was open and you completed one of those tasks
  from the HUD under a policy that keeps it in the list (**Keep** or **Sink to bottom**), the open
  view's checkbox didn't reflect the completion until you reopened it — and in the editor's case the
  next auto-save could even *undo* the completion, because the editor was still holding the
  pre-completion copy. Both views now update live (the sunk task moves to the bottom in the editor
  too, matching the read view), the completion is no longer reverted by a later save, and your caret
  and in-progress text in another row are left undisturbed. This matches the reverse direction, which
  already worked. The **Unpin** and **Delete** policies were unaffected, since there the row leaves
  the list entirely.
- **HUD pinned tasks no longer lose their text when you cancel a completion at the last moment.**
  Checking a pinned task on the HUD fades its text out over a short undo window; if you *un*-checked
  it right as the text finished fading, the row could come back as a bare checkbox with no text until
  the HUD next rebuilt. The task itself was never lost — only its on-screen label — but it looked
  alarming. The fade now clears cleanly on undo, so the text always reappears. (This was a rare,
  long-standing glitch that became easy to trigger after recent HUD-rendering work; both are fixed.)
- **The pinned-task HUD and the Pinned tab now show your pins in the same order.** The two views
  could drift apart — pin across several documents, or play across sessions, and a pin might sit in a
  different spot on the HUD than in the Pinned tab. They now render one shared, per-player order, so
  they always agree. As part of this, un-completing a task you'd sunk to the bottom now returns it to
  its previous position instead of leaving it stranded at the end of the list.
- **Editing a long task or note no longer makes the view jump around.** When a row grew taller than
  the editor's visible area, every keystroke used to bounce the scroll between the top and bottom of
  that row, making it almost impossible to edit. The editor now follows your caret — scrolling only
  when the caret would leave the view, and then only far enough to bring it back — so long rows edit
  smoothly. Arrow keys and Tab navigation follow the caret the same way.
- **Deleting several rows in a row no longer needs a mouse wiggle between each.** Removing a task,
  note, or pin slides the row below up to fill the gap — but that row's delete and pin buttons (which
  only appear on hover) used to stay hidden until you physically nudged the mouse, so clearing a list
  meant delete, wiggle, delete, wiggle. The row that slides under your cursor now shows its buttons
  immediately, so you can delete straight down a list.

## [1.0.1] - 2026-08-07

A small display fix for shelved Scribe items.

### Fixed
- **Scribe items no longer clip through the cabinet's bottom shelf.** The clay & wax Tablets, the
  Notebook, and the Clockmaker's Notebook had their in-cabinet display transform hand-tuned (scale
  and vertical offset) so they sit cleanly on a shelf instead of poking through the shelf above.
  Display-only — no change to items already stored, and shelf/bookshelf placement is unchanged.

## [1.0.0] - 2026-08-06

Scribe's first "complete" cut: the new **Tablets** tier fills in the earliest end of the
progression, giving a full handheld → carried → placed writing system. This release also changes
the right-click modifier gestures — **see the BREAKING note under Changed.**

### Added
- **Clay & Wax Tablets — a new early-game writing tier.** A cheap handheld tablet you can craft
  long before a Notebook or Lectern, holding a short list (up to **10 tasks and 1 pinned task**) as
  a quick scratchpad. Grid-crafted from a knife, a stick, and clay (or a saw, planks, a stick, and
  beeswax for the wax variant) — no writing set or fired ink bowl required. Each has an in-game
  handbook entry.
- **Clay life-cycle: dry, re-wet, and fire.** A freshly crafted clay Tablet is **wet** and freely
  editable. Left alone it dries **hard** over about two in-game days, locking its writing. From
  there you can **dunk it in water** (drop it into a water block, or Shift+right-click aimed at
  water) to soften it back to a wet, editable tablet — resetting its drying timer — or **fire it in
  a fire pit**, like pottery, to make its writing **permanent** (water no longer softens it). Firing
  a blank tablet sets its empty surface in stone.
- **Clay-type tablets** — the Clay Tablet comes in three colours: **Red**, **Blue**, and **Fire
  Clay**. The colour is cosmetic (all three behave identically), each with its own crafting recipe
  and a distinct full-page dialog backdrop, and — once fired — a distinct fired-ceramic appearance.
- **Wax Tablet** — a reusable step up from clay: a wooden frame filled with beeswax that **never
  dries or fires**, so it can always be rewritten. Same 10-task / 1-pin limits as the clay Tablet.
- **Cuneiform script** — Tablet text is written in a bespoke carved-wedge **cuneiform** font by
  default, in keeping with the tier's ancient-writing theme. Prefer plain text? Turn off **Cuneiform
  tablets** in Scribe Settings to render Tablet text in your selected task font instead.
- **Quick-add task (Shift+right-click)** — Shift+right-clicking any Scribe surface (Lectern,
  Notebook, Clockmaker's Notebook, or a wet Tablet) now opens its editor with a fresh empty task
  already added at the **top** of the list and the caret focused, so you can capture a task in one
  gesture without scrolling to an "Add task" button. A quick-add at a full tablet (10-task cap) opens
  the editor and shows the "tablet is full" notice without adding a row. On a hard or fired (read-only)
  tablet it simply opens the tablet — nothing can be added there.
- **In-game error notices** — a refused edit now tells you *why* through the vanilla client error
  channel instead of failing silently: e.g. a tablet at its 10-task cap shows "A tablet holds at most
  10 tasks", a locked (hardened/fired) tablet explains it can't be changed, and a held Lectern edit
  lock surfaces the reason.
- **Clockmaker's Notebook Schematic** — a reusable blueprint item sold occasionally by wandering
  **Commodities** and **Treasure Hunter** traders. Added to the crafting grid alongside the usual
  Notebook + temporal gear + metal parts, it lets **any** player craft a Clockmaker's Notebook
  without the Clockmaker class or Tinkerer trait. The schematic is not consumed, so one purchase
  lasts forever. The existing trait-gated recipe and the `scribeClockmakerRequiresTrait` world
  setting are unchanged — this is an additional path, not a replacement.

### Changed
- **BREAKING — right-click modifier gestures changed.** With quick-add taking Shift+right-click, two
  older gestures move:
  - **Lectern:** Shift+right-click no longer opens the plain editor view — it now quick-adds. To open
    the editor without adding a task, right-click to Read, then use the **Editor** nav tab.
  - **Notebook, Clockmaker's Notebook, and Tablet:** placing the held item on the ground now requires
    **Ctrl+Shift+right-click** (following the vanilla spear convention), since plain Shift+right-click
    now quick-adds. The Tablet's water-soften gesture is unchanged — Shift+right-click **aimed at
    water** still softens a hard tablet; only Shift+right-click *not* aimed at water changed (it now
    quick-adds instead of placing on the ground).
- The editor footer's Information (ⓘ) button now **toggles** the "Scribe Editor Features" handbook
  page: clicking it opens the reference when the handbook is closed and closes the handbook when it
  is already open (if the handbook is open on another page, the first click navigates there and the
  next closes it). Its tooltip now reads "Show / hide Editor Features". Shared across the Lectern,
  both Notebooks, and the tablet editors.

### Fixed
- The **first** right-click on a not-yet-crafted Scribe item (Notebook, Clockmaker's Notebook, or
  Tablet) no longer flickers its dialog closed, requiring a second click to open. The one-time server
  "picked up" history sync was being misread as a switch to a different item and closing the
  just-opened dialog.
- Stepping a Scribe Settings numeric field with the Up/Down arrow keys now works on **every**
  consecutive press instead of only the first. With a document editor (Lectern, Notebook, or Tablet)
  also open, the arrow keys previously leaked to the editor's last-touched row after the first step —
  driving that row's text caret instead of the numeric field — because the open editor kept capturing
  keyboard input even when the settings window was the active dialog. The editor now only captures
  input while it is the focused dialog.

## [0.2.0] - 2026-08-01

### Added
- **Notebook** — a carried, personal document with the same task checklist and freeform
  notes as the Lectern, but in your inventory instead of on a block. No editor lock (a held
  stack has one holder). Now craftable in survival from a paper + leather writing set (feather,
  parchment, leather, nails, and a fired bowl of 1 L black dye) on a 3×2 grid.
- **Clockmaker's Notebook** — the Notebook's advanced sibling, adding a **Timer** tab for
  real-time and in-game-time countdowns with an optional label. A running timer shows on the
  Pinned Task HUD and blinks when it fires. Crafted from a Notebook + a temporal gear + metal
  parts.
- **Notebook History** — an append-only chronicle recorded automatically while you carry a
  Notebook: crafted, picked up, deaths, PvP kills, boss kills, and temporal storms, each stamped
  with the in-game date. High-frequency kinds roll off past a per-kind cap.
- **Guestbook** — a Lectern tab that logs visitors automatically: each player who opens the
  Lectern gets a dated entry, with room for a short personal note they can edit per day. Ideal
  for a shared base or trader stall.
- **Temporal-storm HUD effect** — during temporal instability the Pinned Task HUD text briefly
  corrupts and the document title flickers, as a flavor tie-in to the storm. Toggleable in
  settings.
- **Document title on tooltips** — a Lectern block, and a Notebook or Clockmaker's Notebook
  item, now shows its document title in the hover tooltip, so you can tell your notes apart
  without opening them.
- **Up/Down caret navigation** — the arrow keys now move the text caret between visual lines in
  the multi-line editor and pinned rows (to the line's start/end at the first/last line), with
  Shift extending the selection.
- **In-game handbook entries** for the Notebook and Clockmaker's Notebook, plus refreshed
  Lectern sections and guide pages so the mod's handbook reads coherently as a whole.
- **Clockmaker's Notebook craft gate** — the recipe requires the vanilla `tinkerer` trait
  (granted by the Clockmaker class). Server operators can lift it world-wide with the
  `scribeClockmakerRequiresTrait` world setting (Customize screen or `/worldconfig`).
- **`/scribe seed` dev command** (creative + `controlserver` only) — seeds believable demo
  content (tasks, notes, History on a Notebook, Guestbook on a Lectern) for screenshot/video
  capture, through the normal server-authoritative flow.

### Changed
- Refreshed the Notebook, Clockmaker's Notebook, and Lectern art, and gave each dialog its own
  distinct GUI backdrop.
- **Tab / Shift+Tab** traversal in editable views now visits only the rows' text fields,
  skipping the completion checkboxes (still clickable by mouse).

### Fixed
- A held **Clockmaker's Notebook** now behaves like the plain Notebook everywhere it previously
  didn't: live History events record into it, closing its dialog persists task/note edits (was
  silently dropped), pin/edit routing resolves it, and switching hotbar slots no longer
  force-closes its open dialog. The inventory detection matched only `ItemScribeNotebook` and
  silently excluded its sibling class.
- Corrected the Clockmaker's Notebook recipe, whose non-existent `game:metalparts-*` item
  wildcard crashed the handbook's "Created by" page on open.
- A newly placed Lectern would refuse to open because its host registry was keyed under a stale
  document id; the key now tracks the placed block.
- Various Guestbook fixes: editing a note no longer blocks player movement, long notes wrap
  correctly, and the tooltip is no longer double-prefixed with the mod domain.

## [0.1.2] - 2026-07-28

### Changed
- Updated LibGUI dependency from v2.0.0 to v3.1.0.

## [0.1.1] - 2026-07-28

### Added
- Mod icon (`modicon.png`) — shown in the in-game mod manager.

### Fixed
- In-game handbook: Lectern extra sections and guide pages now resolve lang keys correctly (added `scribe:` domain prefix; switched `\n` to `<br>`).

## [0.1.0] - 2026-07-28

First public release.

### Added
- **Lectern block** — a craftable, placeable notebook you write on: a task
  checklist plus a freeform note section. Server-authoritative and
  multiplayer-safe (edits sync live; the editor is one-person-at-a-time while
  others read). Its document survives break and re-placement.
- **Survival grid recipe** — craft the Lectern from 4 planks, nails, parchment,
  a feather, plain leather, and a bowl holding 1 L of black dye.
- **Pinned-task HUD** — an always-on, in-world overlay of your pinned tasks,
  with a rebindable toggle hotkey (default **P**) and per-player completion
  policies (keep, sink, unpin, or delete on completing a task).
- **Pin Tab** — a Lectern view listing all your pins across every document, with
  editable rows, reordering, and the completion-policy picker.
- **Scribe Settings** — a settings window (from the Lectern gear or the HUD
  gear) for all display/behavior preferences: theme, window size and text
  scale, HUD anchor/rows/width/offsets and text size, completion policy, and a
  UI-sound mute toggle.
- **Font selector for task text** — choose the Lectern's task/note font from
  Scapholène, Caudex, La Belle Aurore, Noto Sans, Noto Serif, Playfair Display,
  or Cormorant Unicase (or the default). Buttons keep a fixed Caudex face.

### Dependencies
- `game` 1.22.0
- `gui` 2.0.0 (LibGUI)

[1.3.2]: https://github.com/EdzyWhat/vintagestory-scribe-libgui/compare/v1.3.1...v1.3.2
[1.3.1]: https://github.com/EdzyWhat/vintagestory-scribe-libgui/compare/v1.3.0...v1.3.1
[1.3.0]: https://github.com/EdzyWhat/vintagestory-scribe-libgui/compare/v1.2.1...v1.3.0
[1.2.1]: https://github.com/EdzyWhat/vintagestory-scribe-libgui/compare/v1.2.0...v1.2.1
[1.2.0]: https://github.com/EdzyWhat/vintagestory-scribe-libgui/compare/v1.1.1...v1.2.0
[1.1.1]: https://github.com/EdzyWhat/vintagestory-scribe-libgui/compare/v1.1.0...v1.1.1
[1.1.0]: https://github.com/EdzyWhat/vintagestory-scribe-libgui/compare/v1.0.1...v1.1.0
[1.0.1]: https://github.com/EdzyWhat/vintagestory-scribe-libgui/compare/v1.0.0...v1.0.1
[1.0.0]: https://github.com/EdzyWhat/vintagestory-scribe-libgui/compare/v0.2.0...v1.0.0
[0.2.0]: https://github.com/EdzyWhat/vintagestory-scribe-libgui/compare/v0.1.2...v0.2.0
[0.1.2]: https://github.com/EdzyWhat/vintagestory-scribe-libgui/compare/v0.1.1...v0.1.2
[0.1.1]: https://github.com/EdzyWhat/vintagestory-scribe-libgui/compare/v0.1.0...v0.1.1
[0.1.0]: https://github.com/EdzyWhat/vintagestory-scribe-libgui/releases/tag/v0.1.0
