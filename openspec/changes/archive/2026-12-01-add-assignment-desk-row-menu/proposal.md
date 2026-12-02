## Why

The Assignment Desk's Create Assignments tab lists tasks only as a selection surface, so the right-click menu that every other Scribe list offers is missing there. A player who pulls the Desk's own tasks into the tab cannot date, edit or delete one without leaving for the Editor tab. The handbook's Right-Click article cannot list the Desk until this works.

## What Changes

- Right-clicking a row on the Create Assignments tab opens the row menu when the rows come from the Desk's own document ("Create Tasks to Assign" / pull-from-Desk source).
- The menu offers Edit, the date group (Add date, or Change date, Clear date and Repeat) and Delete. It never offers Pin or Unpin, because the Desk has no Pinned tab.
- Edit opens the Desk's Editor tab on that row. Date and Delete changes use the same server messages, editor-lock refusal and subtask behavior as the Read view menu.
- Rows of an item staged in the staging slot stay without a menu. Editing an item stack's document inside a block slot has no server path today, so it is left for a later change.
- A right-click on a row still does only one thing: it opens the menu and does not toggle the Selected checkbox.

## Capabilities

### New Capabilities

### Modified Capabilities
- `task-row-context-menu`: adds the Create Assignments tab, for the Desk's own rows, to the surfaces that open a row menu.
- `assignment-multi-item-creation`: staged rows were "a selection surface only, not editable"; Desk-sourced rows may now be edited through the row menu.

## Impact

- `src/Mod/GuiDialogScribeAssignmentDesk.cs`, `src/Mod/ScribeAssignmentStageRow.cs` and `ScribeAssignmentStageContent` (mount the row-menu anchor, pass the dialog's menu host).
- `src/Mod/ScribeDialogBase.RowMenu.cs` and `src/Core/ScribeRowMenuEntries.cs` (resolve the menu view and entries for the Create Assignments tab).
- English handbook Right-Click article (names the Desk's Create Assignments tab once this ships). Translations follow the English text.
- No save-format, network-message or dependency change.
