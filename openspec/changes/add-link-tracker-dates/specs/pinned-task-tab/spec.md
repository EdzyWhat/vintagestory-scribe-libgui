## MODIFIED Requirements

### Requirement: Pin Tab rows show the pinned task's date
In a dialog that offers dates (every Scribe dialog with a Pin Tab except a Tablet), a Pin Tab row
for a Task, Tracker or Link that has a date SHALL show the same date chip a Notebook row shows, built from the pin's
snapshot (so it appears with the source document unloaded): for an unchecked task the status and the date,
and for a checked task the date alone, dimmed. The date SHALL be formatted in the viewing player's Date
order with years counted from 1. The chip sits beneath the row's content (a Task's text, a Tracker's counter and item name, a Link's name), wraps with it, and does not change the
row's other controls; a row without a chip is exactly as tall as it was before dates. A pin of an accepted
assigned task shows the chip for the due date its assigner gave it, like any dated task, beneath the text
with the assigned-info marker keeping its leading slot. Rows of other kinds (notes, crafts, quest objectives), undated rows and orphaned pins
show no chip, and a Tablet shows none on any row. The chip is display-only. A deleted or unpinned row's departing animation keeps the chip so
the row collapses at its real height. The chip is computed when the Pin Tab builds, so a Pin Tab left open
across a day change updates on its next rebuild.

#### Scenario: A pinned dated task shows its date
- **WHEN** a player opens the Pin Tab with a pinned task dated for three days from today
- **THEN** its row shows the status (for example "in 3 days") and the date beneath the text

#### Scenario: A checked task shows only the date
- **WHEN** a pinned dated task is checked off and rests on the Pin Tab
- **THEN** its chip shows the date alone, dimmed

#### Scenario: The date changes while the Pin Tab is open
- **WHEN** a pinned task's date is changed from a notebook while the Pin Tab is open
- **THEN** the row's chip shows the new date without reopening the Pin Tab

#### Scenario: A pin whose source is unloaded still shows its date
- **WHEN** a pinned dated task's source document cannot be resolved
- **THEN** the row still shows the chip from the pin's snapshot

#### Scenario: Undated and other-kind pins show no chip
- **WHEN** the Pin Tab lists an undated task, an undated tracker and a note
- **THEN** none of those rows shows a date chip, and the undated rows are the height they were before dates

#### Scenario: A pinned assigned task shows its assigner's due date
- **WHEN** the Pin Tab lists a pinned accepted assigned task dated by its assigner
- **THEN** its row shows the date chip beneath the text, and the assigned-info marker is still at the row's
  leading edge

#### Scenario: An orphaned pin shows no chip
- **WHEN** a pinned dated task's task has been permanently deleted and its pin is orphaned
- **THEN** its row shows no chip

#### Scenario: A Tablet shows no chip
- **WHEN** the Pin Tab is shown in a Tablet and lists a pinned dated task
- **THEN** its row shows no chip

#### Scenario: A pinned dated tracker shows its date
- **WHEN** the Pin Tab lists a pinned tracker dated for three days from today
- **THEN** its row shows the status and the date beneath its counter and item name, and its have/need counter is unchanged

#### Scenario: A pinned dated link shows its date
- **WHEN** the Pin Tab lists a pinned link dated for three days from today
- **THEN** its row shows the status and the date beneath the link's name

#### Scenario: Dating or clearing a pinned tracker or link
- **WHEN** a pinned tracker or link is dated, changed or cleared from its Notebook while the Pin Tab is open
- **THEN** the row's chip appears, changes or disappears without reopening the Pin Tab

### Requirement: Pin Tab rows can be dated from the row menu

The Pin Tab row menu SHALL offer **Add date** on a pin of an undated Task, Tracker or Link and **Change date** and
**Clear date** on a pin of a dated one, when the dialog offers dates and the pin is not orphaned.
The date entries SHALL sit between Unpin and the separator before Delete, with no extra divider. **Repeat
yearly** SHALL NOT be offered. The picker SHALL open at the pin's date, or today when the pin has none,
and Set, Clear date, Today and Cancel SHALL behave as in a Notebook. Choosing Set or Clear date SHALL send
the date operation to the server by the pin's owner document and task, whether or not the document is
loaded on the client. The row's chip SHALL change when the server's refreshed pin set arrives, not before.
The date entries SHALL NOT be offered on a Pin Tab in a Tablet, on a pin of a note, craft or
quest objective, on a pin of an accepted assigned task, or on an orphaned pin. A pin of an assigned task, tracker or link that
has since been completed no longer records that it was assigned, so what the menu offers for it is
unspecified; whenever such a change is sent, the server SHALL refuse it, leave the pin's date as it was, and
the pinning player SHALL see an in-game error saying the task's date can't be changed. A discarded assigned
task's pin is orphaned and offers no entries.

#### Scenario: Dating an undated pin
- **WHEN** a player right-clicks the Pin Tab row of an undated pinned task and chooses Add date, then Set
- **THEN** the picker opens at today, and after the server applies the date the row, the HUD row and the
  task in its Notebook all show the date

#### Scenario: Changing and clearing
- **WHEN** a player right-clicks a dated pin's row
- **THEN** the menu lists Unpin, Change date, Clear date, a separator and Delete, and Change date opens the
  picker at the pin's date

#### Scenario: Another player holds the editor lock
- **WHEN** another player is editing the pinned task's Lectern document and the player sets a date from the
  Pin Tab
- **THEN** the server refuses, the standard locked message shows, and the pin's date does not change

#### Scenario: The source document is gone or unresolvable
- **WHEN** the server cannot find the pinned task's document
- **THEN** it ignores the operation and the pin's date does not change

#### Scenario: Dating a pinned link from the Pin Tab
- **WHEN** a player right-clicks the Pin Tab row of an undated pinned link and chooses Add date, then Set
- **THEN** the date is applied to the link in its document, and the row, the HUD row and the Notebook row show it

#### Scenario: Repeat yearly on the Pin Tab
- **WHEN** a player right-clicks a dated pin
- **THEN** the menu has no Repeat yearly entry

#### Scenario: Surfaces and pins without date entries
- **WHEN** a player right-clicks an orphaned pin, a pinned note, a pinned accepted assigned task, or any row
  of a Pin Tab in a Tablet
- **THEN** the menu has no date entries

#### Scenario: A date change sent for a finished assigned task's pin is refused with a message
- **WHEN** a date change is sent from the Pin Tab for the pin of an assigned task that was completed
- **THEN** the server refuses, the pin's date does not change, and the player sees an in-game error that the
  date can't be changed
