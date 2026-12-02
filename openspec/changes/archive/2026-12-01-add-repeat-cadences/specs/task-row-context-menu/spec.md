## MODIFIED Requirements

### Requirement: The menu closes predictably

The menu SHALL close when the player chooses an action entry, clicks or right-clicks outside the menu and
its submenu, presses Escape with no inner layer open, switches the dialog's view, closes the dialog, scrolls
the row out of view, or the row's `TaskId` is no longer shown in the view. An entry that opens a submenu
SHALL open it beside the entry; the submenu, the menu and any window opened from them (with its date picker) count as one menu for clicks outside, so a click inside such a window does not close the menu, and closing
the menu closes the submenu and any window opened from it. Escape while a menu is open SHALL close only the
innermost open layer (a date picker or window, then the submenu, then the menu). A rebuild that keeps the row
on screen SHALL NOT close the menu. Only one row menu SHALL be open per dialog. A menu whose entries all
disappear while its row is still shown SHALL close. Choosing a toggle entry (an entry that shows a checked or
unchecked state) SHALL NOT close the menu; choosing an action entry SHALL.

#### Scenario: A menu with no entries left closes
- **WHEN** a menu is open and every entry it offered stops being allowed while its row is still shown
- **THEN** the menu closes

#### Scenario: A toggle entry keeps the menu open
- **WHEN** a menu is open and the player chooses a toggle entry
- **THEN** the entry shows its new state and the menu stays open

#### Scenario: Clicking outside closes the menu
- **WHEN** the menu is open and the player clicks elsewhere in the dialog
- **THEN** the menu closes and no action runs

#### Scenario: Escape closes only the menu
- **WHEN** the menu is open and the player presses Escape
- **THEN** the menu closes, the dialog stays open, and no action runs

#### Scenario: Escape closes the submenu first
- **WHEN** a submenu is open and the player presses Escape
- **THEN** the submenu closes and the row menu stays open

#### Scenario: Clicking inside the submenu
- **WHEN** a submenu is open and the player clicks one of its entries
- **THEN** the entry's action runs and the menus do not close as for a click outside

#### Scenario: Clicking inside a window opened from the menu
- **WHEN** a window opened from the submenu is open and the player clicks a field in it
- **THEN** the window and the menu stay open

#### Scenario: Pointer leaves the submenu
- **WHEN** a submenu is open and the pointer leaves both the submenu and the menu
- **THEN** the submenu closes and the menu stays open

#### Scenario: Right-clicking another row
- **WHEN** a menu is open and the player right-clicks a different row
- **THEN** the first menu closes and the other row's menu opens at the pointer

#### Scenario: The row disappears
- **WHEN** a menu is open and its row is removed (for example another player deletes the task)
- **THEN** the menu, its submenu and any open window close

#### Scenario: An unrelated update keeps the menu open
- **WHEN** a menu is open and another player checks off a different task in the same document
- **THEN** the menu stays open on its row

#### Scenario: Switching views closes the menu
- **WHEN** a menu is open in the read view and the player clicks the Pin Tab nav button
- **THEN** the menu, its submenu and any open window close
