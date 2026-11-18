## Why

An assigner can give a task a due date in their own Notebook, but the due date is lost the moment the task is
sent: the Assignment Desk's send does not read it, and accepting an assignment places a block without one.
The recipient never learns when the assigner wants the task done, and the assigner's Sent Assignment History
cannot show it. The due date on an assigned task is the assigner telling the assignee "by this day", so it
should travel with the assignment and show on both sides, next to the assignment's own sent, received and
accepted dates (which stay as they are).

## What Changes

- **The due date travels with the assignment.** Sending a batch from the Assignment Desk carries each staged
  plain Task row's due date. The assignment store record keeps it, a sealed Task Notice's embedded block keeps
  it, and both accept paths (in-range Accept and Task Notice Accept) place the block in the assignee's
  document with its due date. The repeat flag is not carried: an assigned task never repeats. A staged block
  that is itself an assigned task sends no due date (only a plain Task's due date is sent).
- **Where the assigner dates a task.** The due date is set before staging, with Add date in the source Scribe
  item (the Notebook, Lectern or other item put in the Desk's slot) or in the Desk's own document on its
  Editor tab. The Create Assignments tab shows the staged row's due date read-only; it has no date menu.
  The Desk's own-document Editor tab starts offering dates and chips like any Notebook-family dialog (today
  the Desk turns them off for all its tabs); the Create Assignments tab stays without date entries.
- **The due date is fixed at send time.** After sending, the date operations refuse it: the assignee cannot
  add, change, clear or repeat it from any menu, and the assigner has no edit path either (their Sent
  Assignment History row is a record, not a task). Assigned tasks therefore stay not datable through the row
  menu and the server's date operations; only the date's visibility changes. A modified client's whole-document
  editor save is not policed (the same trust the mod gives assigned task text).
- **Both copies show the due date as the separate date chip:**
  - the recipient's copy: the accepted block in a Notebook, Clockmaker's Notebook, Lectern, Chalkboard or
    Scriptorium document (read and editor views), its Pin Tab row and its HUD row, with the chip under the
    task text and the assigned-info marker keeping its leading slot;
  - the sender's copy: the Sent Assignment History row, and the staged row on the Create Assignments tab
    before it is sent;
  - the recipient's Inbox row (also on a collapsed row, where the chip sits on a second line under the text)
    and the Task Notice dialog before accepting.
  A Tablet shows no chip anywhere, including for an assigned task accepted into it.
- **Assignment store format.** The store's blob version goes from 9 to 10, appending an optional due date to
  each record. Older blobs load undated. The pin snapshot and document codec need no change: they already
  carry a date for any block.
- **Pin Tab dating on assigned pins.** The Pin Tab offers no date entries on a pin of an accepted assigned
  task. A pin of an assigned task that has since completed may still offer them (the pin no longer records
  that it was assigned); the server refuses, and the pinning player now sees an in-game error instead of
  nothing happening. A discarded assigned task leaves no entries: its pin is orphaned. One new lang key,
  `scribe-gui-date-refused`, is translated into every locale; the refusal's error code is
  `scribe-date-refused`.
- **Left unchanged.** The in-game handbook text about assignments is not updated by this change.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `notebook-task-dating`: assigned tasks show the assigner's due date chip; the assignee cannot change it;
  "Date chip content and status" lists exactly where chips show; the Desk's own document offers dates.
  Restates requirements from `add-notebook-task-dating` and `add-pinned-task-dates`.
- `pinned-task-tab`, `pinned-task-hud`, `player-pins`: pins of assigned tasks show the date chip and carry
  the date (existing behaviour, now specified); the Pin Tab offers no date entries on a pin of an accepted
  assigned task and reports a refusal. Restates requirements from `add-pinned-task-dates` and
  `add-pin-tab-dating`.
- `assignment-multi-item-creation`: a sent plain Task row carries its due date; staged rows show it.
- `inbox-tab`: Inbox and Sent Assignment History rows show the assignment's due date, including collapsed
  rows (modifies the collapsed-row requirement; a collapsed row with a due date is two lines).
- `task-notice-item`: a sealed notice carries the due date of each dated plain Task row it holds (a notice
  holds one or more rows), the notice dialog shows each, and Accept places each row's store record due date.
- `codec-migration`: the assignment store blob's v10 adds the due date; a newer blob is rejected without
  crashing.

## Impact

- Core: `ScribeDateRules` gains `ShowsDate(ScribeBlock)` (a Task with a date) and `PinCanDate` excludes pins
  of accepted assigned tasks; `ScribeAssignmentStore` takes a `dueDate` in `TryCreate`/`TryCreateSent` and its
  codec goes to v10. `IsDatable` is unchanged.
- Mod: `ScribeAssignmentBatchRow` gains due-date fields (new ProtoMembers); the Desk's send, the notice
  sealing, and the two accept placements carry the due date; the Desk's `SupportsRowDates` override is
  removed; an ungated chip helper serves Inbox/Sent History rows, staged rows and the Task Notice dialog;
  `SetTaskDateForPlayer` reports a refusal on a not-datable block or a read-only document; one new lang key
  in all 13 locales. Inbox rows gain a due-date field and a chip slot; the staged-row widget renders a chip.
  Client row building and the state-to-chip mapping move into testable statics.
- Save compatibility: the assignment store blob v10 appends one field. A world saved with v10 and loaded by
  an older build fails to read the store, and that build's next save overwrites it (see design, risks).
- Depends on `add-notebook-task-dating`, `add-pinned-task-dates` and `add-pin-tab-dating`, which archive
  first (blocking: `notebook-task-dating` has no main spec until then, and the restated requirements exist
  only in those changes). The restated requirements are derived from the sibling changes' wording, so a
  pre-archive task re-diffs them against the archived main specs.
- Release notes warn that returning to an older build after this one loses assignment records (task 4.7).
