## Why

Indenting a row into a subtask, or back out, is only possible by tapping the row's drag grip in the
editor. The gesture is easy to miss, absent from the read view and the Pin Tab, and unrelated to the
right-click menu where every other per-row action now lives. Players should be able to indent and unindent a
row from the menu wherever the menu opens.

## What Changes

- The row menu gains one entry, **Toggle indent**, that flips the row between top level and subtask. The label
  never changes; choosing it acts on the row's depth at that moment. It is offered in the Read view, the Editor view and the Pin Tab, for every block
  kind, and sits after Pin or Unpin and before the date group.
- No other rule is added. The depth model stays one level deep. A top-level row with subtasks may be made a
  subtask; its subtasks stay at depth 1, so the parent and its former children become a flat run of siblings
  under the row above. The first row of a document may be made a subtask, exactly as the grip tap allows today.
- Read view: the change is applied to the document and sent like any other read-view row edit, and is refused
  while another player holds the editor lock. Editor view: the change edits the scratch copy and is saved with
  the rest of the edit.
- **Pin Tab depth becomes independent of the source document.** A pin's depth is copied from its row when the
  row is pinned and is then the pin's own. The Pin Tab entry changes only the pin, through a new per-player
  message, and never the source row. A later depth change to the source row no longer changes the pin.
  **BREAKING (internal behavior only):** pins no longer follow their source row's depth after being pinned.
- The grip tap stays as it is.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `task-row-context-menu`: the menu offers Toggle indent in the Read view, the Editor view and the
  Pin Tab.
- `task-subtasks`: a row's depth can also be flipped from the row menu, with the same one-level bound and no
  re-grouping of other rows.
- `pinned-task-tab`: a pin's depth is its own after it is created, changed only from the Pin Tab menu.

## Impact

- `src/Core/ScribeRowMenuEntries.cs`: a new `ScribeRowMenuAction` for the flip and its placement, with unit
  tests in `Core.Tests`.
- `src/Mod/ScribeDialogBase.RowMenu.cs`: label, visibility and dispatch for the three views.
- `src/Mod/ScribePinStore.cs`: stop mirroring depth from the source row on sync (seed at pin creation only).
- A new client-to-server message and handler to set a pin's depth (registered like `ScribeSetPinMessage`),
  and its refresh to the client's pin list and the HUD.
- The lang key for the label in all shipped languages; the English Right-Click handbook article.
- Atlas scenarios for the read-view flip, the lock refusal and the pin-depth message; Core tests for the
  entry list.
- No codec or save-format change: `Depth` already persists in documents and pins.
