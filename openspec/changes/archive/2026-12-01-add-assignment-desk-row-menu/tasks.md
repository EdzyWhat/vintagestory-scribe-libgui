## 1. Menu resolution

- [x] 1.1 Resolve the row-menu view for the Create Assignments tab when it lists the Desk's own document, with pin entries off and no menu for a staged item; add Core tests for the resulting entries (Edit, date group, Delete, no Pin) and verify they pass
- [x] 1.2 Close an open menu when the tab's source switches between the Desk's document and a staged item; verify with a Core rule test or an in-game check

## 2. Stage rows

- [x] 2.1 Mount a row-menu anchor on `ScribeAssignmentStageRow` and thread the dialog's menu host and row identity through `ScribeAssignmentStageContent`; verify a right-click on a Desk-sourced row opens the menu and does not toggle its Selected checkbox
- [x] 2.2 Verify Edit enters the Desk's Editor tab on that row, and that a locked refusal leaves the dialog on the tab (fix `EditRowFromReadView` routing if it assumes a Read tab)

## 3. Dates and delete

- [x] 3.1 Verify Add, Change and Clear date and Repeat on a Desk-sourced row update the Desk's document and the row's date chip, and are refused with the locked message while another player edits
- [x] 3.2 Verify Delete removes the row with the player's Subtask Behavior and prunes its selection

## 4. Handbook and checks

- [x] 4.1 Update the English Right-Click article to name the Assignment Desk's Create Assignments tab (Desk's own rows only) and verify the wording against the in-game menu
- [x] 4.2 Manually test in-game: right-click Desk-sourced rows (Task, Tracker, subtask), confirm no menu on a staged item's rows, confirm no Pin entry, and confirm Send still uses the selection
