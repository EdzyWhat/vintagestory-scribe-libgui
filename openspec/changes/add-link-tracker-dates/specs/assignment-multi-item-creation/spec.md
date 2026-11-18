## MODIFIED Requirements

### Requirement: A sent Task row carries its due date

Sending a batch SHALL carry the due date of each selected datable row in the staged document (a Task, a
Tracker or a Link that is not itself an assigned task, a *plain row*), so the created assignment has that
due date. A row that is not a plain row (a note, a craft, a quest objective or an assigned row), has no date,
or whose date the server cannot read as a valid date (one that
`ScribeDate.TryCreate` rejects: a month outside 1 to 12, a day outside 1 to 255, or a year outside 1 to
9999) SHALL be sent undated, without affecting
the other rows. A day past the length of its month is valid and is clamped when shown. The repeat flag SHALL
NOT be sent. The due date sent SHALL be the one on the row when the batch was sent, even if the source
document's task is re-dated or deleted after staging. The due date SHALL be the same whether the batch is
delivered by Local Inboxes or by a sealed Task Notice, and SHALL NOT change after sending (see
`notebook-task-dating`).

#### Scenario: A dated row is sent with its due date
- **WHEN** the assigner selects a Task row dated for the 5th of March of Year 2 and sends it to a recipient
- **THEN** the created assignment carries that due date, in both the sender's and the recipient's views

#### Scenario: A dated tracker or link is sent with its due date
- **WHEN** the assigner selects a dated Tracker row and a dated Link row, staged from a Notebook or taken from the Desk's own document, and sends them
- **THEN** both assignments carry their due dates, in both the sender's and the recipient's views

#### Scenario: An undated or non-task row is sent undated
- **WHEN** the assigner sends an undated Task row and a dated note row
- **THEN** both assignments have no due date

#### Scenario: An invalid date is dropped
- **WHEN** a batch row arrives with month 13
- **THEN** its assignment is created undated and the rest of the batch is unaffected

#### Scenario: A day past the month's length is kept
- **WHEN** a batch row arrives dated day 25 of a month that has 9 days
- **THEN** its assignment carries that due date and it is clamped to the month's end when shown

#### Scenario: A repeating task is sent without its repeat
- **WHEN** the assigner sends a Task row that repeats yearly
- **THEN** the assignment carries the due date and no repeat flag

#### Scenario: An assigned task sent on is undated
- **WHEN** an assignee stages a Notebook whose dated task, tracker or link is an accepted assigned row and sends it to another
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

### Requirement: Staged rows show their due date

A staged row on the Create Assignments tab that is a plain row (a Task, Tracker or Link not itself an
assigned task) with a date SHALL show the date chip under
its content, in the viewer's Date order, as a display only: the staged rows offer no date entries, and the
assigner dates a row in the source item, or in the Desk's own document on its Editor tab, before staging
it. The chip SHALL appear for the Desk's own document and for a staged item's document alike, SHALL show the
status of an unchecked row whatever the source's checkbox is (it previews the copy that is sent), and SHALL
NOT appear on a staged row that is itself an assigned task. A task staged from a Tablet that has a date shows
the chip like any other staged task, and sends that due date. The chip is computed when the row builds, so
a Desk left open across an in-game day change updates on its next rebuild.

#### Scenario: A dated staged row shows its chip
- **WHEN** a player stages a Notebook whose task is dated for three days from today
- **THEN** the staged row shows "in 3 days" and the date

#### Scenario: A dated staged tracker or link shows its chip
- **WHEN** a player stages a Notebook whose tracker is dated for three days from today and whose link is dated today
- **THEN** the tracker's row shows "in 3 days" and the date and the link's row shows "Due today", each under its content

#### Scenario: A checked source task still previews unchecked
- **WHEN** the staged task is dated and checked in its source
- **THEN** the staged row's chip shows the status and the date, as for an unchecked task

#### Scenario: A staged assigned task shows no chip
- **WHEN** a player stages a Notebook whose dated task is an accepted assigned task
- **THEN** the staged row shows no chip

#### Scenario: A staged Tablet task shows its chip
- **WHEN** a player stages a Tablet whose task has a date
- **THEN** the staged row shows the chip and, when sent, the assignment carries that due date

#### Scenario: Staged rows offer no date entries
- **WHEN** a player right-clicks a staged row
- **THEN** the menu has no date entries
