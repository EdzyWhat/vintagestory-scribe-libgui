## MODIFIED Requirements

### Requirement: A sealed Task Notice carries each dated task row's due date

A sealed Task Notice holds one or more task rows, one per assignment sent in the batch. It SHALL carry the
due date of each Task, Tracker or Link row that has one, and no due date for any other row. The notice dialog SHALL
show the date chip on each dated row before the holder accepts, in the holder's Date order, from that row's
sealed block (display only). Accepting the notice SHALL place each row in the accepting player's document
with the due date of that row's assignment store record, which is authoritative, and the due date SHALL be
unchanged by a redirect to another holder or by the notice's delivery state. A notice sealed before due dates
existed shows no chip, and its Accept still places each record's due date.

#### Scenario: The notice dialog shows the due date
- **WHEN** a player opens a sealed notice holding a task dated for the 5th of March of Year 2
- **THEN** the task's row shows the date chip

#### Scenario: A dated tracker or link on the notice
- **WHEN** a player opens a sealed notice holding a dated tracker and a dated link
- **THEN** each row shows its date chip, and Accept places both with their due dates

#### Scenario: A notice with dated and undated rows
- **WHEN** a notice holds one dated row and one undated row
- **THEN** the dialog shows a chip on the dated row only, and Accept places the dated row with its due date
  and the undated row without one

#### Scenario: Accepting places the due date
- **WHEN** the holder accepts that notice
- **THEN** the placed task carries the due date and the Sent record keeps it

#### Scenario: A redirected acceptance keeps the due date
- **WHEN** a holder other than the recipient confirms and accepts the notice
- **THEN** the placed task carries the same due date

#### Scenario: The record wins over the sealed block
- **WHEN** a notice's sealed block has no due date but its store record has one
- **THEN** the notice dialog shows no chip, and Accept places the task with the record's due date
