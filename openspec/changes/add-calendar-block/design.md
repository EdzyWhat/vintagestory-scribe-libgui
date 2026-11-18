## Context

The Chalkboard is the precedent: `BlockScribeChalkboard`, `BlockEntityScribeChalkboard` and `GuiDialogScribeChalkboard` are thin subclasses of `BlockScribeWritingStation`, `BlockEntityScribeWritingStation` and `ScribeDialogBase`. They supply a wall-mount rule, page art, a layout proportion table, a document policy and a theme, and inherit the lock, autosave, guestbook, pins and every task kind. The dialog has a private `ScribeLecternView` enum (Read, Editor, Pinned, Visitors, ...) and a nav-button seam (`GetExtraNavButtons`). Dated tasks, `ScribeDateRules.Classify`, `IScribeCalendarShape` (always 12 months, the shape asked for per month), the date picker and the row menu already exist. `docs/calendar-roadmap.md` holds the settled decisions this change follows.

## Goals / Non-Goals

**Goals:** the block, a Calendar view as its landing view (list, filters, month view, Today, row menu), the Delete-as-Sink rule, creative availability, localisation.

**Non-Goals:** the year view, the drawn block face, drag to reschedule, repeats, a survival recipe, handbook and wiki, new save formats, any change to date semantics.

## Decisions

### D1. Subclass the Chalkboard pattern, do not fork it
Add `BlockScribeCalendar`, `BlockEntityScribeCalendar` and `GuiDialogScribeCalendar` as sibling thin subclasses over the same bases. The wall-mount logic (`WallMountAngleRad`, `RequiresSolidGround`, `OrientTowardPlayerOnPlace`) is copied from the Chalkboard because it is three small overrides keyed to the same `side` variant; extracting a shared wall-mounted base is a worthwhile tidy but not needed now, and touching the Chalkboard widens the playtest surface. The block type JSON, shape and recipe-less creative entry mirror `chalkboard.json`. Placeholder art: the Chalkboard's shape with a new texture. The dialog does not use the Chalkboard's slate theme: it extends `ScribeDialogBase` directly and the block entity reports the Lectern's page art and layout, so the Calendar looks like a Notebook or Lectern until it has art of its own. The box-tuning target list is not extended; the Calendar uses the shape's default selection box.

### D2. Calendar is a new view, landing by override
Add `ScribeLecternView.Calendar`. `EnterGrantedView()` is already virtual and lands on Read by default; the Calendar dialog overrides it (and the initial open path) to land on Calendar. The Read view stays reachable only as far as the base exposes it; for the Calendar dialog the Calendar view replaces Read in the nav (the list is a read view of the same document), while Edit, Pinned and Guest Book remain. Leaving and re-entering the view keeps the viewed month and filter in dialog fields, which die with the dialog.

### D3. Pure model in Core, drawing in Mod
Core gains two pure types, both without VS API references and unit-tested:
- A **month grid model**: given the viewed year and month, the shape and today, it returns the day cells (day number, whether today, the tasks on that day in document order) and the previous and next month. Tasks are bucketed by the clamped stored date (a day past the month's end lands on the last day). Subtasks are bucketed like tasks.
- A **calendar filter**: given a row's date status (`ScribeDateRules.Classify`) and its done flag, which of All, Today, Upcoming, Past, Overdue, Completed, Incomplete, Undated it belongs to. Because Today, Upcoming and Overdue reuse `Classify`, a chip and a filter cannot disagree. The roadmap's later "Dated filter" is meant to share this rule; the type is named so it can.
The list ordering (date ascending, ties in document order, undated last) lives beside it.
The Mod side draws the model with LibGUI widgets: a column of pills, a list, a month grid built from rows of fixed-aspect day boxes. It follows the existing read-view row widgets for the list so chips, strike-through and menus are the ones players already know. The day box shows at most the tasks that fit and a "+N" count, with the fit computed from the box height at layout time.

### D4. The Calendar view is read-only for now
Clicking a day or a task does nothing in this change. Creating a task by clicking a day needs the editor lock (a server round-trip) and a decision about what the editor should look like around a calendar, for example whether it keeps a visible month. That design is left for a follow-up change, which can reuse the Handbook "Add to Scribe" append seam (queue an append, request editor access, apply on the grant). Until then tasks are created in the existing Edit tab, and the Calendar view offers the row menu, which already dates, pins and deletes without the editor.

### D5. Delete behaves like Sink through the document policy
`ScribeDocumentPolicy` gains `DeleteBecomesSink` (default false, so no preset changes). A small pure mapping returns the policy a completion should use: Delete becomes Sink when the flag is set, everything else passes through. Every place that turns the player's Completion Policy into a completion applies the mapping with the source document's policy: the read-view and editor paths in the dialog (the host already reports its policy), and the server paths `CompleteTaskForPlayer` and `CompleteUnpinnedTaskAtSource`, which resolve the source host and so can read its policy. The HUD and Pin Tab complete through the server, so they are covered there. The mapping is applied once, at the point the policy enters `ScribeCompletion`, so the pure policy table stays as is. `add-repeat-cadences` task 1.5 already says calendar documents get no further change from it; it should re-read this change when it is applied.
Rejected: a per-block-type check in `ScribeCompletion` (leaks block knowledge into Core) and changing the player's setting (it is the player's, not the block's).

### D6. Pins, caps and the lock
The policy reports no block cap and no pin cap (`Unlimited` plus the flag). Pinning, the HUD, reminders and assignments see an ordinary document. Only the player who pins is reminded, as the roadmap says.

### D7. No format change
A calendar stores the same document bytes as a Chalkboard. The block entity's stored attributes are the writing station's. Nothing is added to a codec.

## Risks / Trade-offs

- **The Calendar view is the largest piece of new GUI.** The month grid has the most layout risk (wrapping to a world with a different days per month, small windows, crowded days). Mitigation: the layout is driven by the pure model, so the day count and wrapping are unit-tested; the grid is the smallest square-ish block of columns, its boxes grow to fill the pane (showing more task lines), and it scrolls vertically at a minimum box height if it cannot fit. Playtest covers sizes.
- **Day box content.** Task text is truncated in a day box; the list on the left is the full view. This is accepted.
- **Block art is a placeholder.** The block will look like a chalkboard until item 7. Accepted and stated in the proposal.
- **No task creation from the Calendar view (D4).** Players use the Edit tab until the follow-up.
- **Delete-as-Sink hits only paths that pass the mapping.** A path that forgets it deletes a calendar task. Mitigation: Atlas scenarios cover server completion from the HUD, the Pin Tab and the read path; a grep for completion call sites is a task.

## Migration Plan

None. No saved data changes. Rolling back removes the block; its saved world data stays in the save and the block shows as missing in an older build.

## Open Questions

- What the editor looks like around a calendar, and whether click-a-day creates inline or opens it. Deferred to the follow-up.
