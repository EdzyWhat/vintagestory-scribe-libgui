## Context

Four small fixes found while playtesting the Calendar, all before `add-calendar-block` and `add-link-tracker-dates` archive. The Calendar list renders its rows with `ScribeReadRow`; the month grid renders the same tasks as `ScribeCalendarDayTask` lines. Both register with one `ScribeRowMenuHost`, which keeps a list of mounted rows and resolves a task's anchor as "the newest entry for that `TaskId`".

## Goals / Non-Goals

**Goals:** strike only the text; anchor the menu to the clicked surface; make the Calendar follow the Completion Policy; replace deadline words with planning words in every locale.

**Non-Goals:** renaming internal status names or the Core `Overdue` enum; changing reminder timing or colours; redesigning the filter pills beyond the one label.

## Decisions

**D1. Menu anchor: use the pressed row's own surface.** The list row and the grid line share a `TaskId`, so the host's "newest mounted row for the task wins" lookup (`LinkOf`, `RenderOf`, `LiveRow`) picks whichever mounted last, usually the grid line. Each mounted row now carries a surface name (the grid's task line is "calendar-day"; every other row keeps the empty default), the press that opens a menu carries its row's surface, and the host resolves the open menu's, picker's and Custom window's anchor among rows of that surface. Alternative considered: distinct task keys for the grid line. Rejected: the menu items, refollow and close-on-vanish logic are all keyed by `TaskId`.

**D2. Strike-through shrinks to the text.** The line is drawn in `ScribeCalendarDayTask`, the month grid's task line, as a full-width overlay in a `Stack` inside a tight-width box, so it spans the whole day box. Wrapping the stack in a `Row` with a loose `Flexible` lets the stack size to the text, so the overlay spans only the text (and stops at the ellipsis when the text is truncated). The Calendar list uses `ScribeReadRow`, which does not strike a checked task, and is unchanged.

**D3. Remove `DeleteBecomesSink` entirely.** The flag, `ScribeDocumentPolicy.Effective` mapping, the Calendar's `HostPolicy` override and its tests go. Every `ScribeCompletion` call site that was passed the document's policy keeps passing it; they just no longer remap. No data migration: nothing stored depends on it. A player on Delete who checks a Calendar task now loses it, like on a Chalkboard.

**D4. Wording keys and the two chip forms.** `ScribeDateChipText` already builds the chip from a status key and a template (`scribe-datechip` = "{0} · {1}"). The status key supplies the "when", the template joins it to the formatted day. Values: `scribe-datestatus-today` "Set for today", upcoming "In {0} day" and "In {0} days", overdue "Still open ({0} day)" and "Still open ({0} days)", `calendar-filter-overdue` "Still open". The short form adds one template, `scribe-datechip-short` = "{0}", and a way for the HUD chip to ask for it; every other surface keeps the long template. A checked task already uses the date-only template on both. The day's format is unchanged and still follows the Date order setting, so "May 1, Year 1" appears in whichever order the player chose. Reminders are out of scope except `reminder-count-line`, which becomes "Tasks set for today: {0}" (it replaces "Tasks due: {0}"); the other reminder keys and the help text are not touched. The Pin Tab uses the long template.

**D5. The Still open pill beside Incomplete.** Incomplete is every unchecked task; Still open is unchecked tasks with a past date. They already differ in the same way Overdue and Incomplete did; no change to the pill set.

## Risks / Trade-offs

- Twelve non-English translations are machine-written and need native review. Mitigation: the same review list as the "Edit Title" keys.
- The other reminder strings still say "due". That is deliberate and recorded in the spec.
- Removing the Calendar's Delete exception makes task loss possible there. Mitigation: it is the player's explicit request, and the policy is already their choice per account.
- Specs quote "Due today" and "Overdue (N days)" in `notebook-task-dating`, `pinned-task-hud`, `dated-task` and the two unarchived changes. `date-status-wording` states the new wording and supersedes the quoted strings; the unarchived deltas are edited in place, and the main specs' quoted strings are refreshed when those archive.

## Migration Plan

Ship with the Calendar before its first release. Nothing persisted changes. Restage, relaunch, and the replaced TESTING.md items cover verification.

## Open Questions

None.
