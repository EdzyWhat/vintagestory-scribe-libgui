## MODIFIED Requirements

### Requirement: A sent Task row carries its due date

Sending a batch SHALL carry the due date of each selected plain Task row in the staged document, where a
plain Task is a Task block that is not itself an assigned task, so the created assignment has that due date.
A row that is not a plain Task, has no date, or whose date the server cannot read as a valid date (one that
`ScribeDate.TryCreate` rejects: a month outside 1 to 12, a day outside 1 to 255, or a year outside 1 to
9999) SHALL be sent undated, without affecting
the other rows. A day past the length of its month is valid and is clamped when shown. The repeat rule SHALL
NOT be sent. The due date sent SHALL be the one on the row when the batch was sent, even if the source
document's task is re-dated or deleted after staging. The due date SHALL be the same whether the batch is
delivered by Local Inboxes or by a sealed Task Notice, and SHALL NOT change after sending (see
`notebook-task-dating`).

#### Scenario: A dated row is sent with its due date
- **WHEN** the assigner selects a Task row dated for the 5th of March of Year 2 and sends it to a recipient
- **THEN** the created assignment carries that due date, in both the sender's and the recipient's views

#### Scenario: An undated or non-task row is sent undated
- **WHEN** the assigner sends an undated Task row and a Tracker row that has a date
- **THEN** both assignments have no due date

#### Scenario: An invalid date is dropped
- **WHEN** a batch row arrives with month 13
- **THEN** its assignment is created undated and the rest of the batch is unaffected

#### Scenario: A day past the month's length is kept
- **WHEN** a batch row arrives dated day 25 of a month that has 9 days
- **THEN** its assignment carries that due date and it is clamped to the month's end when shown

#### Scenario: A repeating task is sent without its repeat
- **WHEN** the assigner sends a Task row that repeats
- **THEN** the assignment carries the due date and no repeat rule

#### Scenario: An assigned task sent on is undated
- **WHEN** an assignee stages a Notebook whose dated task is an accepted assigned task and sends it to another
  player
- **THEN** the new assignment has no due date

#### Scenario: A batch mixes dated and undated rows
- **WHEN** the assigner sends one dated and one undated Task row in the same batch by Task Notice
- **THEN** the sealed notice and the sender's records carry the due date for the dated row only

#### Scenario: Delivery by notice keeps the due date
- **WHEN** the same dated row is sent by Task Notice
- **THEN** the sealed notice's task and the sender's Sent record carry the due date

#### Scenario: The source changes after staging
- **WHEN** the task's date in the staged item is changed or the task is deleted after the row was staged but
  before Send
- **THEN** the assignment carries the due date the row had when Send was pressed
