## Context

The Create Assignments tab builds `ScribeAssignmentStageRow` widgets from one of two sources: the item in the staging slot (an item stack's document, read fresh each build) or, when "pull from Desk" is active, the Desk block entity's own document. The row menu (`ScribeRowMenuHost`, `ScribeDialogBase.RowMenu`) is dialog-wide, but only the Read, Editor and Pin Tab views resolve a menu view, so the tab has none. The Desk's own document is `host.Document`, the same live document the Read view acts on, with the same editor lock, so the Read view's date, delete and edit paths already work on it.

## Goals / Non-Goals

**Goals:**
- Right-click on a Desk-sourced row opens the menu with Edit, the date group and Delete.
- Reuse the existing menu host, entries rules and server messages. No new network message.

**Non-Goals:**
- Menus on rows of an item in the staging slot. The edit would target an item stack inside a block's inventory, which no server path updates today, and Tablet documents take no dates. A later change can add it.
- Pin or Unpin, because the Desk has no Pinned tab and no HUD source.

## Decisions

- **Resolve the tab to the Read menu view with pin off.** `RowMenuView` returns Read when the Desk is on the Create Assignments tab and the source is its own document; the menu's pin entries are gated by `pinLive: false`. This reuses `ScribeRowMenuEntries.For(Read, ...)` (Edit, date group, Delete) and the Read-view action paths unchanged. Alternative: a new `ScribeRowMenuView.Assignment` with its own entries; rejected because it duplicates Read's entry rules and action dispatch for the same document.
- **Edit reuses `EditRowFromReadView`.** It enters the Editor through the Desk's existing editor access request and focuses the row, as for Read-view rows. If the lock is refused the dialog stays on the tab.
- **Menu follows the source.** `RowMenuItems` returns no entries when a staged item is the source, so no menu opens (the spec's "when no entry is allowed, no menu opens" rule). The open menu closes when the source switches, through the existing view-change close.
- **Stage rows mount a `ScribeRowMenuAnchor`.** `ScribeAssignmentStageRow` is stateless, so the stage content passes the dialog's `RowMenu` host and the row's `TaskId` the way read rows do, and the anchor swallows the right-press so the checkbox does not toggle.
- **Date chip refresh.** After a date change the Desk's document updates and the tab rebuilds from `host.Document`, so the chip (`DueDateToSend`) refreshes with no extra code.

## Risks / Trade-offs

- [The Desk Editor path for `EditRowFromReadView` may assume a Read tab exists] → verify in game; if it does, route Edit through the Desk's Editor nav entry directly.
- [Delete from a selection surface is easy to misclick] → it follows the Read view's Subtask Behavior and the lock refusal; the user chose to offer it.
- [Selection state when a row is deleted] → the tab already prunes selections to the rows still shown on each build.
