## MODIFIED Requirements

### Requirement: Inbox rows collapse to a compact summary by default
Each assignment in the Inbox tab SHALL render, by default, a compact collapsed row showing the task's
checkbox/tracker control, its text, its depth indent and a compact state chip (reflecting the assignment's
state), and, when the assignment has a due date, the due-date chip on a second line under the text (see
"Inbox and Sent Assignment History rows show the assignment's due date"). A collapsed row without a due date
is one line. Assigner name, in-game assignment date, and any state-change action SHALL NOT be shown in the
collapsed row.

#### Scenario: A collapsed row shows only the essentials
- **WHEN** the Inbox tab renders an assignment that has not been expanded and has no due date
- **THEN** the row is one line showing the task text, depth indent, tracker/checkbox control (if
  applicable) and a state chip, and nothing else

#### Scenario: A collapsed dated row shows its due date
- **WHEN** an unexpanded Inbox row's assignment has a due date
- **THEN** the collapsed row shows the due-date chip on a second line under the text, and nothing else is
  added

## ADDED Requirements

### Requirement: Inbox and Sent Assignment History rows show the assignment's due date

A row for an assignment that carries a due date SHALL show the date chip, in the viewer's Date order with
years counted from 1, on a second line under the row text, in the collapsed and the expanded row alike. This is the task's due date, distinct from the sent, received and accepted dates an expanded row
also shows. The chip SHALL be a function of the assignment's state and due date alone. While the assignment is live
(Sent, Unaccepted or Accepted: Sent is the state of a Task Notice not yet picked up, per `task-notice-item`,
the others per `assignment-state-machine`) the
chip shows the status and the due date as an unchecked task does, whatever the assignee's checkbox is; once
the assignee checks the task the assignment becomes Completed and, like any terminal state (Declined,
Cancelled, Discarded or Completed), shows the due date alone, dimmed. The chip SHALL appear for the
assignee's Inbox and for the assigner's Sent Assignment History alike, on every surface that shows the Inbox
tab, and SHALL be the same due date in both. An undated assignment SHALL show no chip.

#### Scenario: The assignee's Inbox row shows the due date
- **WHEN** an Unaccepted assignment dated for three days from today is in the assignee's Inbox
- **THEN** its row shows the state chip and a due-date chip reading "in 3 days" and the date

#### Scenario: The assigner's Sent History row shows the due date
- **WHEN** the assigner opens Sent Assignment History for that assignment
- **THEN** its row shows the same due date, with the status for a live assignment

#### Scenario: A Sent notice row shows status and date
- **WHEN** a dated assignment sent by Task Notice has not yet been picked up
- **THEN** the assigner's Sent History row shows the due date with its status

#### Scenario: A completed assignment shows the date alone
- **WHEN** the assignee has checked off a dated accepted task and its assignment is Completed
- **THEN** its row shows the due date, dimmed, and no status

#### Scenario: A terminal row shows the date alone
- **WHEN** a dated assignment has been declined
- **THEN** its row shows the due date, dimmed, and no status

#### Scenario: An undated assignment shows no chip
- **WHEN** an Inbox row's assignment has no due date
- **THEN** the row has no date chip

#### Scenario: The chip sits under the text
- **WHEN** a row's assignment has a due date, however short the text
- **THEN** the chip is on a second line under the row's text, within the row, and the state chip stays on the
  text's line

#### Scenario: Expanding and collapsing a dated row
- **WHEN** a player expands and collapses a dated row, or uses expand-all or the state filters
- **THEN** the rows animate and measure as before, and the chip stays on the second line

#### Scenario: A chip does not follow a day change until rebuild
- **WHEN** the in-game day changes while the Inbox tab is open
- **THEN** the chip's status updates on the tab's next rebuild
