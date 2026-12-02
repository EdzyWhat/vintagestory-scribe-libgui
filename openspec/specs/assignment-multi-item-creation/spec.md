# assignment-multi-item-creation Specification

## Purpose
TBD - created by archiving change refine-assignment-desk-inbox-ux. Update Purpose after archive.

## Requirements

### Requirement: Staging an existing Scribe item on the Create Assignments tab
The Create Assignments tab SHALL provide a single item slot that accepts any item whose
`Collectible` is an `IScribeDocumentItem` (Notebook, Clockmaker's Notebook, Tablet) or a
`BlockScribeWritingStation` (a picked-up Lectern, Scriptorium, or Assignment Desk item),
matching the accept-filter `BlockEntityScriptorium`'s copy slots already use. Placing a stageable
item into the slot SHALL read its document fresh on every rebuild and render its rows for
selection (see the next requirement). An empty slot, or a slot holding an item with no readable
Scribe document, SHALL render the tab's empty state instead of a row list.

#### Scenario: Staging a Notebook
- **WHEN** the player places their own Notebook into the Create Assignments tab's staging slot
- **THEN** the tab reads the Notebook's document and renders its rows for selection

#### Scenario: Staging a picked-up Lectern
- **WHEN** the player places a picked-up Lectern item (carrying its document via
  `BlockScribeWritingStation.GetDrops`) into the staging slot
- **THEN** the tab reads that document and renders its rows for selection, identically to staging
  a Notebook

#### Scenario: Empty slot shows the empty state
- **WHEN** the staging slot is empty, or holds an item with no readable Scribe document
- **THEN** the Create Assignments tab shows its empty state rather than a row list or a batch-send
  control

### Requirement: Staged rows render Read-view-style with an independent selection checkbox
Each row of the staged document SHALL render using the same per-kind content as the Read view
(task text, item icon and name for a Tracker/Craft row, link label for a Link row, subtask
indent/depth), but with a Selected checkbox in place of the Read view's completion checkbox. The
Selected checkbox SHALL be independent of that row's own Done/completion state — selecting a row
for the batch SHALL NOT mark it complete, and a row's completion state SHALL NOT affect whether it
can be selected. Staged rows SHALL NOT offer the Read view's pin affordance or its "switch to
editor" control; this is a selection surface only, not a completable one. Rows of an item in the
staging slot are not editable here. Rows of the Desk's own document are editable only through the
row menu defined by the task-row-context-menu capability.

#### Scenario: Selecting a row does not complete it
- **WHEN** the player checks a staged Task row's Selected checkbox
- **THEN** the row is included in the batch to send, and its own Done/completion state is
  unchanged

#### Scenario: Every row kind is selectable
- **WHEN** the staged document contains a Task, a Tracker, a Craft row, a Link row, a Text
  section, and a parent row with subtasks
- **THEN** every one of those rows renders with its own Selected checkbox, and each can be
  independently selected

#### Scenario: Rows still show no hover pin or editor control
- **WHEN** the player hovers a Desk-sourced row
- **THEN** no pin affordance or "switch to editor" control appears; only the right-click menu edits it

### Requirement: Selecting a parent row cascades to its subtasks once, then every row is independent
Checking a parent row's Selected checkbox SHALL also set every one of its immediate subtasks'
Selected state to true, as a convenience default. After that cascade, every affected row — the
parent and each subtask — SHALL be an independently overridable toggle: unchecking one subtask
afterward SHALL leave the parent and its sibling subtasks selected, dropping only that one subtask
from the batch. There SHALL be no re-locking, re-graying, or forced re-cascade once the initial
cascade has run.

#### Scenario: Checking a parent selects its subtasks
- **WHEN** the player checks a parent row's Selected checkbox
- **THEN** every immediate subtask of that parent becomes Selected as well

#### Scenario: A subtask can be deselected independently afterward
- **WHEN** the player, after the cascade above, unchecks one subtask's Selected checkbox
- **THEN** that subtask is dropped from the batch while the parent and its other subtasks remain
  Selected

### Requirement: Sending a batch creates one independent assignment per selected row
Sending the batch SHALL create one independent assignment record per selected row, all addressed
to the single recipient chosen via the existing target-player picker. Each created assignment
SHALL carry that row's full shape (kind, text, target item/quantity, link fields, depth) and SHALL
behave exactly like any other assignment from that point on — its own Accept/Decline/Cancel/
Discard lifecycle, its own row in the recipient's Inbox. No bundling identifier or "batch" concept
SHALL be introduced; declining or completing one row's assignment SHALL have no effect on any other
row sent in the same batch.

The recipient MAY be any player the target-player picker validly presents, including a currently
offline player who has previously connected to the world. The server SHALL accept such a recipient
and create the assignment(s) exactly as it would for a currently-online recipient — the recipient's
current online/offline state SHALL NOT by itself cause the batch to be rejected. A batch SHALL only
be rejected for a recipient the server cannot recognize as a real player at all (an unknown UID
that is neither online nor previously known to the world).

#### Scenario: A mixed-kind batch arrives as independent assignments
- **WHEN** the player selects a Task row, a Tracker row, and a Link row from the staged document
  and sends them to one recipient
- **THEN** the recipient's Inbox shows three separate assignments, each with its own state and its
  own Accept/Decline/Cancel/Discard controls

#### Scenario: One row's outcome does not affect its batch-mates
- **WHEN** a recipient declines one assignment that was sent as part of a multi-row batch
- **THEN** the other assignments sent in that same batch are unaffected and keep their own
  independent state

#### Scenario: Sending to a currently-offline, previously-known recipient succeeds
- **WHEN** the Assigner selects a target-player who has connected to the world before but is not
  currently online, and sends a batch of selected rows to them
- **THEN** the assignment(s) are created exactly as they would be for an online recipient — the
  recipient sees them in their Inbox (Local Inboxes mode) or receives a Sealed Task Notice (Send a
  Notice mode) once delivered, rather than the send silently doing nothing

#### Scenario: Sending to an unrecognized target is still rejected
- **WHEN** a send request names a target UID that is neither currently online nor previously known
  to the world
- **THEN** the server rejects the batch and creates no assignment records, exactly as before this
  change

### Requirement: "Delete from source on send" is an optional, non-persisted, per-send choice
The Create Assignments tab SHALL offer a "Delete from source on send" checkbox, defaulting to
unchecked every time the tab is opened or rebuilt. This checkbox SHALL NOT be written to
`ScribePlayerSettings` or any other persisted store — it is plain UI session state, reset on every
open, not a saved preference. When checked at the moment of a successful send, every selected row
SHALL be removed from the staged document (a move, not a copy) and the staging slot's contents
re-synced to reflect the change. When left unchecked (the default), the staged document SHALL be
left completely unmodified by the send.

#### Scenario: Checked - selected rows are removed from the source
- **WHEN** the player checks "Delete from source on send" and successfully sends a batch of
  selected rows
- **THEN** those rows are removed from the staged document and the staging slot's displayed
  content reflects their removal

#### Scenario: Unchecked (default) - the source document is untouched
- **WHEN** the player sends a batch without checking "Delete from source on send"
- **THEN** the staged document still contains every row exactly as it did before the send

#### Scenario: The checkbox resets on reopen
- **WHEN** the player checks "Delete from source on send", sends a batch, and then closes and
  reopens the Create Assignments tab (or the dialog)
- **THEN** the checkbox shows unchecked again, regardless of its state on the previous send

### Requirement: A sent Task row carries its due date

Sending a batch SHALL carry the due date of each selected datable row in the staged document (a Task, a
Tracker, a Link or a Craft that is not itself an assigned task, a *plain row*), so the created assignment has that
due date. A row that is not a plain row (a note, a quest objective or an assigned row), has no date,
or whose date the server cannot read as a valid date (one that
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
- **WHEN** the assigner sends a Task row that repeats
- **THEN** the assignment carries the due date and no repeat rule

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
- **THEN** the staged row shows "In 3 days" and the date

#### Scenario: A dated staged tracker or link shows its chip
- **WHEN** a player stages a Notebook whose tracker is dated for three days from today and whose link is dated today
- **THEN** the tracker's row shows "In 3 days" and the date and the link's row shows "Due today", each under its content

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
