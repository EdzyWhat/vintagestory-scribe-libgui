## ADDED Requirements

### Requirement: The Create Assignments tab opens a row menu for the Desk's own rows

When the Assignment Desk's Create Assignments tab lists the Desk's own document (the pull-from-Desk source),
right-clicking a row SHALL open the row menu. The menu SHALL offer **Edit**, the date entries the Read view
offers for that row (Add date, or Change date, Clear date and Repeat) and **Delete**. It SHALL NOT offer Pin
or Unpin. Each entry SHALL act on the Desk's document by the row's `TaskId`, through the same paths, server
messages and editor-lock refusal as the same entry in a Read view. **Edit** SHALL enter the Desk's Editor tab
with that row focused. Rows of an item in the staging slot SHALL NOT open a menu.

#### Scenario: Right-click on a Desk-sourced row
- **WHEN** a player right-clicks a Task row on the Create Assignments tab while it lists the Desk's own document
- **THEN** a menu opens with Edit, Add date and Delete, and no Pin or Unpin

#### Scenario: Edit opens the Editor on that row
- **WHEN** a player chooses Edit on a Desk-sourced row and nobody else holds the Desk's editor lock
- **THEN** the dialog enters the Editor tab with that row focused

#### Scenario: Dating a row from the tab
- **WHEN** a player chooses Add date on a Desk-sourced Task row and sets a date
- **THEN** the Desk's document stores the date and the row shows its date chip as it will arrive

#### Scenario: Refused while another player edits
- **WHEN** another player holds the Desk's editor lock and a player chooses Delete or Set date
- **THEN** the standard locked message appears and the row is unchanged

#### Scenario: Staged item rows have no menu
- **WHEN** a player right-clicks a row of an item placed in the staging slot
- **THEN** no menu opens and nothing else happens

#### Scenario: Right-click does not select
- **WHEN** a player right-clicks a Desk-sourced row, including its Selected checkbox
- **THEN** the row's selection is unchanged and the menu opens
