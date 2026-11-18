## Context

Two kinds of date exist on an assignment, and this change touches only one:

- **The assignment's own dates**: sent, received and accepted (`AssignedDate`/`AssignedTimestamp`,
  `AcceptedDate`, received date). They record history, live in the store and Inbox/Sent History rows, and
  part of them appears in the assigned-info badge. Unchanged.
- **The due date** (this change): the task's `ScribeBlock.Date`, the same date "Add date" sets on any task.
  On an assignment it means "the assigner wants this done by then". Throughout these artifacts "due date"
  means this one; bare "date" is avoided.

Terms used below:

- **Assignment states** (`assignment-state-machine`, plus Sent from `task-notice-item`): Sent (a Task Notice
  sealed but not yet picked up, shown to the assigner), Unaccepted, Accepted, and the terminal Declined,
  Cancelled, Discarded and Completed. "Live" means Sent, Unaccepted or Accepted; "terminal" the rest. The
  Sent History row of a record is "the Sent record"; the recipient's row is the Inbox row.
- **In-range Accept** is accepting an Unaccepted assignment in the Inbox from within reach of the delivering
  block (`TryPlaceAcceptedAssignment`); **notice Accept** is accepting a sealed Task Notice's rows (the
  placement in Delivery.cs). `TryMarkReceived` marks a Sent record received when its notice reaches its holder;
  a redirect is a holder other than the addressee confirming and accepting the notice.
- **Done chip kind**: `ScribeRowChips.For(..., done: true, ...)` yields the dated chip with the date alone, in
  the dimmed colour; `done: false` yields the status and date. `completable` says a row can be checked.
- **Keep policy / Delete policy**: the player's completion policy for pinned tasks. Keep leaves a completed
  task and its pin in place; Delete removes the task (and a repeating one too) on completion.

Today an assignment moves through these places, and none of them keeps a due date:

1. **Staging.** The Assignment Desk's Create Assignments tab stages an item's (or the Desk's own) document.
   `OnSendAssignmentBatch` builds one `ScribeAssignmentBatchRow` per selected block from
   `stagedBlocksCache`, copying kind, text, item fields and depth, but not `Date`.
2. **Send.** The server creates a `ScribeBlock` record in `ScribeAssignmentStore` (`TryCreate`, or
   `TryCreateSent` for a Task Notice) and, for a notice, a sealed block in a notice document
   (`SendBatchViaNotice`). Neither is given a due date.
3. **Store.** `ScribeAssignmentStore` has its own binary codec (blob version 9, `SerializeStore` for the
   save game and `SerializeList` for the per-player push). It has no due-date field.
4. **Accept.** Two placement sites rebuild a `ScribeBlock` from the store record without a due date:
   `TryPlaceAcceptedAssignment` (Assignment.cs, in-range Accept) and the notice Accept path
   (Delivery.cs). The sealed notice document itself goes through `ScribeDocumentCodec`, which already
   carries a date on any block (document v14).
5. **Display.** Chips are built per surface: `BuildRowChip` (read/editor rows, gated by
   `ScribeDateRules.IsDatable` and `SupportsRowDates`), `BuildPinChip` (Pin Tab, gated by `PinShowsDate`),
   the HUD (`PinShowsDate`), and nothing for Inbox/Sent History rows, staged rows or the Task Notice dialog.
   The Task Notice dialog (`GuiDialogTaskNotice`, a `GuiBase`, not a `ScribeDialogBase`) builds its own
   `ScribeReadRowData` for each of the notice's rows with `Done: false` and no chip; it has no `DateOrder`
   property, so it takes the holder's Date order from the same setting the dialog already reads for the
   "Assigned by" date. The pin snapshot (`ScribePinStore.DatedSnapshot`)
   already copies the date of any Task block, assigned or not, and `PinShowsDate` already has no assignment
   clause. The snapshot's assignment fields (`IsAcceptedAssignment`, `AssignerUid`) are set only while the
   assignment is Accepted and cleared after completion or discard.

`ScribeDateRules.IsDatable` (Task and no assignment) is used for two different questions: "may the UI or
server change this block's date" (`ScribeDocument.TrySetTaskDate/ClearTaskDate/SetTaskRepeat`, the row menu)
and "does this block show a chip" (`BuildRowChip`). That is why assigned tasks neither take nor show a due
date today.

The Assignment Desk has five tabs (Create Assignments, Sent History, Inbox, Editor, Settings) and no Read or
Pinned tab. Its Editor tab edits the Desk's own document. It currently reports `SupportsRowDates == false`,
which turns the date menu and chips off for that Editor tab.

## Goals / Non-Goals

**Goals:**
- A due date set on a task in the assigner's document before sending reaches the recipient's copy, the
  sender's Sent History row, the Inbox row and the notice, and shows as the same date chip everywhere a task
  row shows one.
- The assignee, and everyone else, cannot change it after sending through any menu or date operation.
- The assigner can date a task wherever tasks can be dated: in the source item, or in the Desk's own
  document on its Editor tab.

**Non-Goals:**
- Changing the due date after sending (decision: it is fixed at send time). No assigner edit path, no push
  to the recipient's accepted copy.
- A date menu on the Desk's staged rows. The staged row shows the due date read-only; the Desk's own
  document is dated through its Editor tab.
- Repeating assigned tasks. The repeat flag is not carried.
- Server-side policing of whole-document editor saves (see risks).
- Reminders, HUD badges and rollover (roadmap change 4b) for assigned tasks beyond what any dated task gets;
  4b treats a dated assigned pin like any other dated pin.
- The sender tracking the recipient's progress against the due date.

## Decisions

- **What this reverses in the sibling changes.** `add-notebook-task-dating` says an assigned task shows no
  chip and the Desk offers no dates; `add-pinned-task-dates` says pins of assigned tasks show no chip;
  `add-pin-tab-dating` has `PinCanDate` without an assignment clause. This change reverses each (assigned
  tasks show the due date chip, `PinCanDate` excludes accepted assigned pins, the Desk's Editor tab offers
  dates) and restates those requirements as MODIFIED, so it cannot validate against main specs until the
  siblings archive. That is intended: archive order is a blocking checklist (task 4.6).

- **The due date is copied, not referenced, and fixed.** The batch row carries `Year`, `Month` and `Day`
  (new `ScribeAssignmentBatchRow` ProtoMembers 12 to 14, `int`, zeros meaning undated, as in
  `ScribeSetPinMessage`). The server validates with `ScribeDate.TryCreate` and keeps it only for a Task row;
  any other value is treated as undated. A day past the month's length is a valid stored value (days
  1 to 255 are accepted, as in `ScribeDate.TryCreate`) and is clamped at display like everywhere else. The server does not read the staged source document: the row's
  other content comes from the client message too, and the staging item may be gone or changed by then
  (observable consequence: the due date sent is the due date received even if the source task is re-dated or
  deleted between staging and send).

- **Only a plain Task's due date is sent, decided by the client.** The batch row carries only `Kind`, so
  the server cannot tell a plain Task from an accepted assigned one. The Desk client therefore fills the
  due-date fields, and shows the staged chip, only for a staged block with `Kind == Task` and
  `Assignment is null`. An assignee who re-sends an accepted assigned task sends it undated: the original
  assigner's due date does not travel to a new recipient. A modified client that fills the fields for any
  Task row would get that due date through; accepted (the server cannot tell, and the effect is a due date
  on a task the sender is giving away).

- **`IsDatable` is not loosened; chip visibility gets its own predicate.** The roadmap sentence "IsDatable
  stops excluding assignments, but only the assigner can change the date" assumed the assigner could edit
  after sending. With the due date fixed at send time nobody edits an assigned task's date, so the exclusion
  is exactly right for the edit question and the server's three date operations keep refusing assigned blocks
  for free. Add `ScribeDateRules.ShowsDate(ScribeBlock)` (Task kind with a date, assigned or not) and have
  `BuildRowChip` use it. This lets an assigned task show a due date inherited from the assigner without
  making it editable. The roadmap item is updated to say so.

- **`PinCanDate` excludes pins of accepted assigned tasks, and a refusal is reported.** The Pin Tab date
  entries come from the snapshot. `PinCanDate` becomes false when `IsAcceptedAssignment` is true; the
  snapshot clears `AssignerUid` outside the Accepted state, so no second clause is needed. The snapshot has
  no "was ever an assignment" flag, so a pin of an assigned task that was then completed (the pin stays
  under the Keep policy) still offers the entries: a known dead menu entry, not a feature. A discarded
  assigned task leaves no such entry (its document block is gone and the pin is orphaned). The spec
  requires only that the server refuse and report; what the menu offers for such a pin is left unspecified.
  The refusal rule is explicit, not derived from `changed`: `SetTaskDateForPlayer` sends
  `SendIngameError("scribe-date-refused", Lang.Get("scribe:scribe-gui-date-refused"))` (English "This task's
  date can't be changed.") only when the document resolves, no other player holds the editor lock, the task
  exists, and the block is not datable (`!IsDatable`) or the document is read-only. It stays silent for:
  an invalid date, an unknown or just-deleted task, an unresolvable document, a set of the date the task
  already has, a clear on an undated task and a repeat change on an undated task or to the value it already
  has. The lock-held message is unchanged. The new key is added, translated, to every locale file (the
  verify gate's locale check requires every `en.json` key in each locale; the string is under the copy-
  detection length). Alternative: a persistent "was assignment" flag on the pin snapshot, which needs a pin
  codec bump. Rejected: the leftover case is narrow (a completed assigned task's pin) and is now reported.
  Cheaper alternative also rejected: checking the live block on the client when the source document is
  loaded; it would fix only some cases and add a second code path.

- **Store record carries the due date; Core API takes it.** `ScribeAssignmentStore.TryCreate` and
  `TryCreateSent` already take a positional string `date` (the assigned-date text), so the new parameter is
  `ScribeDate? dueDate`, placed after `assignedTimestamp`, and sets `ScribeBlock.Date` on the record. The
  record never carries `RepeatYearly`. Store blob version 9 to 10: each record appends
  `bool hasDueDate; if hasDueDate: int year, byte month, byte day` after the v9 timestamps inside the
  assignment part (the writer's last field today). Reads accept 1 to 10; a due date outside
  `ScribeDate.TryCreate` ranges loads undated and the rest of the blob reads correctly; a blob newer than 10
  is rejected like every other versioned codec (the store loads empty; see risks). Both the save-game blob
  and the pushed list use the same writer, so the client's Inbox/Sent History rows get the due date from the
  push.

- **Both accept placements copy `record.Date`; the store record is authoritative.** `TryPlaceAcceptedAssignment`
  and the Delivery.cs notice placement pass `record.Date` and leave `repeatYearly` false. The sealed
  notice's block is given the due date at sealing (`SendBatchViaNotice`) so the Task Notice dialog sees it,
  but the dialog reads that block for display only. A notice sealed before this change has no due date on its
  block and shows no chip, yet Accept still places the record's due date. A placed block's `AssignedDate`
  is unrelated to its `Date`: one is when it was sent, the other is when it is due.

- **Where the chip shows, and how it is gated.**
  - Read and editor rows: `BuildRowChip` (now `ShowsDate`), still gated by `SupportsRowDates`. The Assignment
    Desk's override of `SupportsRowDates` is removed (the base default true), so its Editor tab offers the
    date menu and chips like a Notebook; the Tablet keeps its `false` override. The Desk has no Read or
    Pinned tab, so no other Desk row type changes.
  - The Pin Tab and the HUD: unchanged predicates (`PinShowsDate`); the Pin Tab chip stays gated by
    `SupportsRowDates` (only a Tablet is excluded; the Desk builds no Pin Tab).
  - Inbox and Sent History rows (`ScribeDialogBase.ViewSwitching.cs`), Desk staged rows, and the Task Notice
    dialog use one shared static helper in `src/Mod` that is not gated by `SupportsRowDates` (they show a
    record or a read-only preview, never an editable date): it wraps `ScribeRowChips.For(world, date, done,
    completable: true, dateOrder)` and takes the Date order as a parameter, so a `GuiBase` dialog can call it.
    `ScribeDialogBase` passes its `DateOrder`; `GuiDialogTaskNotice` passes the holder's setting. No Tablet
    dialog shows an Inbox, staged rows or a notice, so no row in a Tablet shows a chip. A task accepted into
    a Tablet stores the due date but shows no chip there. A task staged from a Tablet that already has a date
    (the Tablet offers no date entries, but a transcribed or imported date can exist) shows the staged chip
    and sends its due date like any plain Task.
  - The Task Notice dialog builds each row's chip with that helper from the sealed block's `Date` (Task kind
    only, `done: false`).
  - Placement: in read, editor, Pin Tab and HUD rows the chip sits under the task text (as for any dated
    task) and the assigned-info marker (a leading icon) keeps its leading slot, with the chip under the text
    beside it. In Inbox and Sent History rows the chip sits on a second line under the row text, in both
    collapsed and expanded rows, whenever the assignment has a due date; a row without one stays one line.
    The staged row's chip sits under the text. Inbox row data (`ScribeInboxRowData`) gains the due date or
    its chip and the row widgets gain the second line; the collapse and expand animation and row measuring
    are re-checked with it (task 3.3).
  - Staleness: chips on these surfaces are computed when the row builds, so a dialog left open across an
    in-game day change or a Date order change updates on its next rebuild, as the Pin Tab's chip does.
    Extending the day-change rebuild to these views is not part of this change.

- **Chip status on records.** The chip on an Inbox or Sent History row is a pure function of the
  assignment's state and due date, through one static (task 3.3): `done` is false in a live state (Sent,
  Unaccepted, Accepted), so it shows the status and due date as an unchecked task does, and true in a
  terminal state (Declined, Cancelled, Discarded, Completed), so it shows the due date alone through the
  existing Done chip kind (task 3.3 verifies that kind is the dimmed one). The record block's `Done` is never
  used: it does not follow the assignee's checkbox, and a Completed assignment whose task is later unchecked
  still shows the date alone until its state changes. The assignee checking the task off moves the record to
  Completed through the existing state derivation, and the row then shows the date alone. A staged row's chip
  always uses `done: false`: it previews the unchecked copy that is sent, whatever the source's checkbox is.

- **Row menus.** No change to `ScribeRowMenuEntries`: assigned rows keep Pin/Unpin and Delete (Discard) and
  get no date entries, because `IsDatable` and `PinCanDate` exclude them. Repeat yearly is therefore never
  offered on an assigned task. Staged rows keep having no menu entries for dates.

- **Copies of an assigned task keep what they keep today.** `ScribeDocument.CloneBlockWithNewTaskId`
  already copies `Date` along with the assignment clone, so a transcribe or paste of an assigned block
  preserves the due date exactly as it preserves the assignment. This change adds no new rule for copies.

## Risks / Trade-offs

- [Assignment store downgrade] A save written with blob v10 read by an older build fails the version check:
  `LoadFrom` returns without loading and the next save overwrites the store with the older build's (empty)
  one, losing every player's assignments. The roadmap's "Pin store downgrade safety" item names the same
  hazard for pins; this change extends that item to the assignment store (one shared guard that refuses to
  overwrite a newer-versioned blob) and defers it for the same reason. Release notes warn that going back to
  an older build after this one loses assignment records (task 4.7). This change documents the bump in
  `docs/CODEC-MIGRATION.md` and adds golden-byte and older-blob tests.
- [Client/server version skew] Game servers do not push mod versions to clients. A v10 list pushed to a
  client of the same version number built without this change fails `TryDeserializeList` (version newer than
  that build knows) and blanks that client's Inbox until it is updated. Same class as the downgrade hazard.
- [A new client with an old server] The server ignores the new batch-row members, so the assigner's staged
  chip shows but the due date never arrives and no error is shown. Same release-notes class as the
  downgrade hazard.
- [Assignee cannot dismiss a due date] An unchecked assigned task shows "Overdue (N days)" on its row, the
  Pin Tab and the HUD indefinitely, and the assignee cannot clear it. Roadmap 4b reminders will treat the
  pin like any dated pin and fire on it. Accepted with the fixed-at-send rule; TESTING.md notes it.
- [The due date is not re-validated against the document] The server trusts the batch row, like the rest of
  the row. A modified client can send any valid due date, or a due date for a block that is itself assigned;
  the effect is a due date on a task the sender is giving away anyway.
- [A due date cannot be corrected after sending] The assigner must cancel and resend to change it. Accepted:
  the first version's boundary, and consistent with "the assignee cannot edit the assigned task".
- [Editor honesty] The assignee's editor save carries the whole document, and the server does not compare
  assigned blocks, so a modified client or an editor bug can change an assigned task's text or due date. The
  UI offers no way to, and the three date operations refuse; the server does not police a whole-document
  save. Accepted as the same trusted-player stance the mod already takes for assigned task text.
- [Leftover entries on a finished assigned pin] See the `PinCanDate` decision: the entries may show and the
  refusal is reported.
- [Staged rows have no date menu] A player may expect to set the due date there. The tab text stays as it
  is; the TESTING items state that dating happens in the source Notebook or the Desk's Editor tab. Revisit
  only if players use the Desk enough to ask.

## Migration Plan

Ship the codec bump with older-blob, newer-blob and golden-byte tests. No data migration: existing records
and accepted blocks stay undated. Rollback means not shipping the build; a downgrade after v10 loses the
store, as above. Before archive, re-diff each restated MODIFIED requirement against the archived main specs
of the sibling changes, because their wording is the base this delta restates.

## Open Questions

None blocking. If the player later wants the assigner to change the due date after sending, that is a
separate change: it needs an assigner-only edit on the Sent History row and a push into the recipient's
accepted copy, including for offline recipients.
