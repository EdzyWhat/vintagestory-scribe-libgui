# Review: add-assigned-task-dates   (2026-11-17, round 1)

## Paraphrase (from the comprehension reviewer, verbatim)

**What this change proposes.** A task that has a due date in the assigner's own document will keep that date when it is sent through the Assignment Desk. The sender's Sent Assignment History and the recipient's Inbox, Task Notice dialog, accepted copy, Pin Tab row and HUD row will all show it as the same date chip. The date is copied from the batch row at send time and is then frozen. Nobody can add, change, clear or repeat it afterward, and an assigned task never repeats. The Desk itself offers no way to set a date, and staged rows show the chip read-only. Under the hood, the assignment store's blob goes from v9 to v10 with an optional date per record, and a new `ShowsDate` predicate separates "shows a chip" from "may be edited" (`IsDatable`). `PinCanDate` also stops offering date entries on pins of assigned tasks.

**How the existing system works, per these files.** Staged blocks go from the Desk through `ScribeAssignmentBatchRow` to the server. The server creates store records (`TryCreate`/`TryCreateSent`) and, for a notice, a sealed block. Accept rebuilds a block from the store record at two sites. The document codec and the pin snapshot already carry a date for any block. `IsDatable` (Task with no assignment) currently controls both who may edit a date and who sees a chip. The sibling changes say assigned tasks, Task Notice rows, the Tablet and the Desk show no chip.

(No mismatch with the elephant's understanding.)

## Findings

| # | Severity | Where | Finding | Raised by |
|---|---|---|---|---|
| 1 | Blocker | spec: notebook-task-dating MODIFIED "Date chip content and status" | Exclusion sentence is garbled ("the Assignment Desk's Pin Tab"), silently drops the Task Notice exclusion, and still opens "A dated datable task" so assigned tasks contradict it. Conflicts with the Desk staged-row chip requirement. Chip surfaces are not listed anywhere in one place. | Comprehension, Spec critic, Design critic, Readiness |
| 2 | Blocker | spec: inbox-tab (new date-chip requirement) vs main "Inbox rows collapse to a compact summary" | Main spec says the collapsed row shows a state chip "and nothing else" and the sent date is not shown collapsed. The delta adds a chip beside the state chip without MODIFYing that requirement. | Spec critic |
| 3 | Major | design "Where the chip shows"; tasks 3.1, 3.3, 3.4 | `BuildRowChip` returns null when `SupportsRowDates` is false (Desk, Tablet), so Desk staged rows can never show a chip. Flipping the flag would enable the Desk's date menu. Inbox/Sent History builders are not said to ignore the flag. The Task Notice dialog extends `GuiBase`, builds its own rows with `Done:false` and no `Chip`. No task names the chip path for staged rows, the notice dialog, or Inbox/Sent History rows. | Comprehension, Design critic, Readiness |
| 4 | Major | spec: notebook-task-dating "fixed at send time"; design "Editor honesty" | Spec says no one can change the date "through the server"; `OnServerReceivedNotebookSave` accepts a whole document and does not compare assigned blocks. Task 4.3 tests only an honest save. | Comprehension, Design critic, Spec critic |
| 5 | Major | design PinCanDate rule; pinned-task-tab spec; tasks 1.2 | The pin snapshot clears `IsAcceptedAssignment` and `AssignerUid` once the assignment leaves Accepted (`ScribePinStore.cs:178-179`), so the "or AssignerUid non-empty" clause is redundant and the 1.2 test state cannot occur. A completed but still-pinned assigned task (the common case under Keep) shows date entries; the server silently refuses. Spec says absolutely "no entries on a pin of an assigned task". | Comprehension, Design critic, Spec critic |
| 6 | Major | tasks 2.1/3.4; spec assignment-multi-item-creation | "Plain Task" cannot be enforced server-side: the batch row carries only `Kind`. The Desk does not filter assigned blocks, so an assignee re-sending an accepted dated task would forward the original assigner's date. Tasks say "Task block", spec says "plain Task". | Readiness, Spec critic |
| 7 | Major | design "Store record carries the date"; tasks 1.3, 2.2, 2.3 | `TryCreate`/`TryCreateSent` already take a positional string `date` (assigned-date text); a new `ScribeDate? date` parameter collides. | Design critic |
| 8 | Major | design Migration Plan / Risks | Downgrade risk is understated: `LoadFrom` returns silently on a newer version and the next save overwrites the store, wiping other players' assignments. Client/server skew (v10 push to an older client) blanks the Inbox. No codec-migration scenario for a blob newer than v10. | Design critic, Spec critic |
| 9 | Major | task-notice-item spec vs design/tasks 2.3 | Two copies of the date (sealed block, store record). Spec says Accept places "that date" (the notice's); design/task 2.3 copy `record.Date`. A notice sealed by an older build has none. No mismatch scenario. | Design critic, Spec critic |
| 10 | Major | tasks 4.1–4.3, 1.2, 2.4, 3.5 | Delta scenarios without verifying tasks: invalid date dropped without affecting the batch; non-Task row with a date sent undated; repeat flag not carried; assignee completing keeps the date; notice-path validation; `PinShowsDate` true for an assigned dated pin. 2.4/3.5 are "Confirm" tasks. | Readiness |
| 11 | Major | spec: "date" term in inbox-tab, task-notice-item, notebook-task-dating | Bare "date" collides with the sent/received/accepted dates already on rows. | Spec critic, Comprehension |
| 12 | Major | inbox-tab chip rules; design "Chip status on records" | "Status" of a live row is undefined for an Accepted row the assignee has already checked (record block's `Done` never updates); no scenario for an Accepted row after completion or a Sent row in the assigner's history. Staged-row chip `done` value (staged rows use `b.Done`) unspecified. | Comprehension, Spec critic, Design critic, Readiness |
| 13 | Major | task 3.3 / inbox row layout | Chip placement beside the state chip and behavior under narrow width undefined; "dimmed" for terminal states not mapped to the Done chip kind. | Readiness |
| 14 | Major | chip placement wording across proposal, notebook-task-dating, pinned-task-tab, pinned-task-hud, design | "Under its text ... beside the assigned-info marker" is not a layout, and "assigned-info marker" is never defined. In code the marker is a leading control and the chip sits under the text. | Comprehension, Readiness, Spec critic |
| 15 | Major | proposal / player-pins delta | Delta only adds a scenario to an existing requirement; the proposal calls it a modification. No task tests it. | Comprehension |
| 16 | Major | task 1.5 / docs/CODEC-MIGRATION.md | Task names only the assignment store section. The doc also says "assignments carry no dates" (~line 302), has the "Current state" row at v9 (~770), and two v8→v9 worked examples (~305, ~434); code comments in `ScribeDateRules.cs:38-39` and `ScribeAssignmentStore.cs:233-241` become false. | Readiness |
| 17 | Major | spec assignment-multi-item-creation | Uncovered cases: re-assigning an assigned task (see 6), staged Tablet row, day past the month's length, mixed dated/undated batch via notice. Bundled requirements across three specs will drift. | Spec critic |
| 18 | Nit | spec assignment-multi-item-creation | "Imported date" undefined; "SHALL take the date from the batch row" dictates mechanism. | Comprehension, Spec critic |
| 19 | Nit | tasks 1.4, 2.1 | Types (`int`, zeros = none) and record field order unspecified; golden-bytes test has no home (`StoreCodecGoldenBytesTests` has no store cases). | Readiness |
| 20 | Nit | docs/calendar-roadmap.md | Decisions list still has "due-date behavior for assignments" under Not supported; reminder behavior for assigned dated pins not stated. | Design critic |
| 21 | Nit | proposal / sibling dependency | Restated MODIFIED requirements depend on sibling changes archiving first; header-drift hazard; no pre-archive re-diff task. | Comprehension, Spec critic |
| 22 | Nit | design / proposal | Tablet-accepted assigned task stores the date but shows no chip; not in the proposal's surface list or a scenario. | Spec critic |

Dropped after checking the code: none. Verified true: pin snapshot clears assigner fields outside Accepted (`ScribePinStore.cs:178-179`); `BuildRowChip` gated by `SupportsRowDates` (`ScribeDialogBase.Layout.cs:501`); Desk staged rows built without `Chip` (`GuiDialogScribeAssignmentDesk.cs:182-190`); `GuiDialogTaskNotice` extends `GuiBase` with `Done:false` and no `Chip`.

## Triage

| # | Verdict | Reason / proposed fix |
|---|---|---|
| 1 | Fix | Rewrite the MODIFIED requirement: open with "A dated task that shows a date"; list chip surfaces explicitly (Notebook-family read/editor rows, Pin Tab, HUD, accepted assigned tasks, Inbox and Sent History rows, Desk staged rows, Task Notice dialog); list exclusions (Tablet rows; the Desk's own Read/Editor/Pin Tab rows). State which sibling's wording it derives from. Touches notebook-task-dating delta, design. |
| 2 | Fix | Add a MODIFIED "Inbox rows collapse to a compact summary" restating it in full to allow the due-date chip and drop "and nothing else"; scenario for the chip on a collapsed row. Touches inbox-tab delta. |
| 3 | Fix | Split the gate: `SupportsRowDateMenu` (Tablet and Desk false) and `SupportsRowDateChip` (Tablet false); an ungated helper over `ScribeRowChips.For` for Inbox, Sent History and staged rows; the Task Notice dialog builds its chip in `GuiDialogTaskNotice.cs` from the sealed block's `Date` (Task only, never done). Name builders in design and tasks 3.1/3.3/3.4. |
| 4 | Ask | See Q1. |
| 5 | Ask | See Q2. |
| 6 | Ask | See Q3. |
| 7 | Fix | Name the new parameter `dueDate` everywhere (design, tasks 1.3, 2.2, 2.3). |
| 8 | Fix | State the overwrite consequence and release-notes warning; add a codec-migration scenario (blob newer than v10 is rejected without crashing, store loads empty); mention client/server skew. A guard against overwriting a newer store is deferred to the roadmap's "Pin store downgrade safety" item, extended to the assignment store (one shared fix). |
| 9 | Fix | The store record is authoritative: Accept places `record.Date`; the notice dialog reads the sealed block for display only; a notice sealed before this change shows no chip, and Accept still places the record's date. Add a scenario. |
| 10 | Fix | Add the missing Core/Atlas cases to 4.1/4.2 and a `PinShowsDate` assigned-pin test to 1.2; make 2.4 assert SetDate, ClearDate, SetRepeat each leave a placed assigned block unchanged. |
| 11 | Fix | Use "due date" in all new requirements and scenarios; state it is distinct from the sent, received and accepted dates and that expanded rows show both. |
| 12 | Fix | Status for Unaccepted/Sent/Accepted rows is computed as for an unchecked task; Completed is derived by the existing state machine and shows the date alone, dimmed; terminal states map to `done: true`; staged-row chips use `done: false`. Scenarios for an Accepted row after checking and a Sent row in the assigner's history. |
| 13 | Fix | Specify: chip on a second line under the row text when it does not fit beside the state chip; terminal chips use the Done kind (verify it is the dimmed colour in task 3.3). |
| 14 | Fix | Define the marker (the leading assigned-info icon) and use one placement everywhere: the chip sits under the text; the marker keeps its leading slot. |
| 15 | Fix | Proposal says the player-pins delta documents existing behavior (the snapshot already copies any Task block's date) and adds a scenario; give it a test reference in tasks. |
| 16 | Fix | List all CODEC-MIGRATION.md and code-comment edits in 1.5 (and the table row, worked-example choice). |
| 17 | Fix | Add scenarios: staged Tablet row, day past the month's length (kept, clamped at display), mixed batch by notice. Re-assigning: see Q3. Keep notebook-task-dating's assigned-date requirement as the one authority split into "travels", "fixed", "never repeats or offers entries"; other specs reference it. |
| 18 | Fix | "A Tracker row that has a date"; restate the source-change case as a scenario (source re-dated or deleted between staging and send). |
| 19 | Fix | Types `int` with zeros = none; field appended after the v9 timestamps inside the assignment part; golden-bytes test goes in `StoreCodecGoldenBytesTests` (new store section). |
| 20 | Fix | Update the Decisions line; note 4b reminders treat an assigned dated pin like any dated pin. |
| 21 | Fix | Add a pre-archive task: re-diff all restated MODIFIED requirements against the archived main specs. |
| 22 | Fix | Add one scenario: an assigned task accepted into a Tablet keeps the date and shows no chip; add the Tablet to the proposal's list. |

### Questions for the user

- **Q1 (finding 4).** Should the server enforce that an assigned task's date survives an assignee's whole-document editor save, or should the spec only promise what the UI and date operations enforce? Options: (a) narrow the spec to "no UI offers it and the date operations refuse" and trust the player, consistent with your earlier stance on trusting players (recommended); (b) add server-side restore of `Date` on assigned blocks in the save path, with an Atlas scenario.
- **Q2 (finding 5).** A pin of a completed assigned task can still show date entries (the server refuses). Options: (a) narrow the spec to accepted assigned tasks, document the leftover case, and show the locked-style refusal message instead of failing silently (recommended); (b) add a persistent "was assignment" flag to the pin snapshot, which needs a pin codec bump.
- **Q3 (finding 6/17).** When an assignee re-sends an accepted assigned task that has a due date, should the original date travel to the new recipient? Options: (a) no: the Desk drops the date of any block that already has an assignment, so only a plain task's date is sent (recommended, matches "plain Task"); (b) yes, forward it.

## Resolution

Applied after the user's answers (round 1). All Fix verdicts were applied to `proposal.md`, `design.md`,
`tasks.md` and the eight delta specs; `docs/calendar-roadmap.md` (Decisions line, downgrade item, Later item)
and `TESTING.md` (items 00000101, 00000113, 00000116 reworded; 00000118 to 0000011c rewritten; 0000011d to
00000120 added) were updated to match.

- **Q1 (finding 4), answered (a).** The spec now promises only that no UI offers a change and that the
  set-date, clear-date and set-repeat operations refuse. Whole-document editor saves are not policed; the gap
  is recorded in design as an accepted trusted-player trade-off. No server restore was added.
- **Q2 (finding 5), answered (a).** `PinCanDate` keys on `IsAcceptedAssignment` only (the `AssignerUid` clause
  and its impossible test are dropped). The pinned-task-tab spec is narrowed to accepted assigned tasks and
  documents that a pin of a completed or discarded assigned task may still offer entries. New task 2.5:
  `SetTaskDateForPlayer` sends an in-game error (new `en.json` key `scribe-gui-date-refused`, other locales
  fall back to English) when the task exists but is not datable or the document is read-only. A refusal
  message needs a new lang string, so the proposal no longer says none are expected.
- **Q3 (finding 6/17), answered (a).** The Desk client sends a due date, and shows the staged chip, only for
  `Kind == Task` and `Assignment is null` (new Core helper `ScribeDateRules.DueDateToSend`, task 1.1);
  scenarios for re-sending an assigned task added.
- **User decision after the review: no date menu on staged rows, but the Desk's own document is datable.**
  The Desk's `SupportsRowDates => false` override is removed (task 3.1) so its Editor tab offers the date menu
  and chips; the Tablet stays false. The Desk has no Read or Pinned tab. Because of this, finding 3's
  proposed flag split was not needed: one flag (`SupportsRowDates`, false only for the Tablet) governs the
  document rows, and a separate ungated chip helper serves Inbox, Sent History, staged rows and the notice
  dialog (the Tablet has none of those surfaces). New requirement and scenarios in `notebook-task-dating`,
  the Desk language in the MODIFIED requirements revised, and TESTING item 0000011d added.
- **Naming.** "Due date" is used for the new concept in all new requirements and scenarios; the store
  parameter is `dueDate`; the assignment's own sent, received and accepted dates keep their names.

Not resolved or left open: the roadmap's 4b rollover and the guard against overwriting a newer assignment
store stay deferred (extended roadmap item). The wording restated from the sibling changes still needs the
pre-archive re-diff (task 4.6).

---

# Round 2 (2026-11-17)

Four fresh reviewers (comprehension, spec critic, design critic, readiness). Code claims checked by the elephant: `ScribeDate.MaxDay = 255` (true), one notice seals every batch row (true, `ScribeModSystem.Assignment.cs:161,191`), `SetTaskDateForPlayer` uses one `changed` bool for every non-change (true), `ScribeAssignmentStageRow` never reads `Chip` (true), tests `AssignmentBatchRow_CarriesNoDate` / `AssignmentPlacement_DropsTheDate` exist (true), `check-locales.py` reports every en.json key missing from a locale as an error (true).

## Findings

| # | Severity | Where | Finding | Raised by | Verdict |
|---|---|---|---|---|---|
| R1 | Major | spec: task-notice-item "sealed Task Notice carries..." | Says a notice holds exactly one task; code seals every batch row into one notice. Add multi-row mixed scenario. | Spec, Design(none), Readiness, Comprehension | Fix |
| R2 | Major | spec: assignment-multi-item-creation | "day outside 1 to 31" is wrong; `TryCreate` accepts 1..255. Say "a date `ScribeDate.TryCreate` rejects"; add day-above-month-length scenario. | Spec, Readiness | Fix |
| R3 | Major | spec/tasks 2.5 | Refusal error rule is under-specified: `changed` conflates no-ops with refusals. Specify explicit pre-check (task exists and (not datable or read-only)); silent for clear-on-undated, same value, repeat on undated, unknown task. One requirement + scenarios; MODIFY sibling "server applies one date operation at a time" (its "other refusals show no message" now conflicts). | Spec, Design, Readiness | Fix |
| R4 | Major | spec: Date chip content and status | Rule wording ("datable plain task or accepted assigned task") disagrees with `ShowsDate` ("Task with a date"). Use "a Task that has a date". | Spec | Fix |
| R5 | Major | spec: inbox-tab | "single-line collapsed row" contradicts the second-line wrap; no fit criterion; no mechanism; `ScribeInboxRowData` has no chip field; six vs seven states (Sent). Pick one layout (chip always on a second line under the text when present), restate the requirement without "single-line" and without the state count, add row-data/widget tasks, add collapse-animation check. | Comprehension, Spec, Design, Readiness | Fix |
| R6 | Major | tasks 3.4 | Staged rows render via `ScribeAssignmentStageRow`, which ignores `Chip`. Add render task. | Readiness | Fix |
| R7 | Major | tasks 2.5/4.5 | New lang key only in en.json fails `verify.sh` locale check. Add translated key to all 12 other locales; drop "falls back to English". | Readiness | Fix |
| R8 | Major | tasks | Existing tests `AssignmentBatchRow_CarriesNoDate`, `AssignmentPlacement_DropsTheDate` encode removed behavior; no task. | Readiness | Fix |
| R9 | Major | pin tab leftover case | Completed assigned pin shows dead entry that always fails; "or discarded" is wrong (discarded task is gone, pin orphaned). Spec should say SHALL refuse on server and leave menu offering unspecified; drop "or discarded". | Comprehension, Spec, Design | Fix (wording only; keeping the user-approved Q2 decision) |
| R10 | Major | docs/terms | Undefined terms (in-range Accept, TryMarkReceived, Done chip kind, Keep/Delete policy, Sent). Add short glossary to design. | Comprehension | Fix |
| R11 | Major | design/spec | Notice dialog vs shared helper wording; where `DateOrder` comes from in a `GuiBase` dialog. State it in 3.3/3.4. | Comprehension | Fix |
| R12 | Major | design | Chip status on records: state it is a pure function of assignment state. | Comprehension | Fix |
| R13 | Major | MODIFIED deltas | Restate requirements only existing in unarchived siblings; archive-order drift risk. Add "what this reverses in the siblings" list to design; make archive order a blocking checklist item with exact header names. Keep MODIFIED (shrinking is not possible for chip rules). | Comprehension, Design | Fix (partial) |
| R14 | Major | tasks 4.1/3.3 | Client row-building and state-to-done mapping not Atlas-testable. Extract to a testable static with unit tests; reword 4.1 so the client half is explicit. | Readiness | Fix (extract, unit test) |
| R15 | Nit | spec: staleness | Chips on new surfaces are built at row build; open dialog across a day change shows stale. State the limitation as the Pin Tab does; add Date-order refresh one-liner. | Spec, Design | Fix (state limitation) |
| R16 | Nit | risks | New client + old server: due date silently never arrives. Assignee cannot clear an Overdue due date; 4b reminders will fire on these pins. Record both in Risks. | Design | Fix |
| R17 | Nit | tasks | Release-notes warning (downgrade) has no task. Add one. | Comprehension, Spec | Fix |
| R18 | Nit | tasks 3.1 | Add picker open/set/save check on the Desk Editor tab. | Design | Fix |
| R19 | Nit | tasks 1.5 | Split; say plainly to add a v10 entry to the comment and update both duplicate sentences in CODEC-MIGRATION.md. | Comprehension, Readiness | Fix |
| R20 | Nit | tasks | Handbook text `craftinginfo-scribe-assignments-text` is now incomplete. Add task (all locales) or state it is left unchanged. | Readiness | Ask |
| R21 | Nit | misc | Title "each task's" vs one notice (covered by R1); proposal Desk sentence needs "except the Create Assignments tab"; name the error key vs lang key; reword mechanism phrases in notice spec. | Comprehension, Spec | Fix |
| R22 | Nit | spec | Pin Tab "datable" vs MAY overlap; cross-reference. | Spec | Fix (with R9) |

## Questions for the user

- **R20.** Update the in-game handbook text for assignments (all 13 locales) in this change, or leave it for a later docs pass? (a) Leave unchanged and note it in the proposal, recommended: the text is still accurate in outline and 13-locale prose is a separate effort; (b) include it.

## Round 2 Resolution

All Fix verdicts applied to the artifacts; `openspec validate add-assigned-task-dates --strict` passes. Nothing committed, no code touched.

- **R1:** `task-notice-item` rewritten for one or more rows, with a mixed dated/undated multi-row scenario; proposal and tasks 4.2 follow.
- **R2:** day range now "what `ScribeDate.TryCreate` rejects" (1 to 255); new scenario keeps day 25 in a 9-day month.
- **R3:** new MODIFIED "The server applies one date operation at a time" (sibling text amended: reports not-datable and read-only refusals, silent for no-ops, unknown task, invalid date); explicit pre-check in task 2.5 instead of `changed`; extra silent-case scenarios.
- **R4:** chip rule restated as "a Task block that has a date", any assignment state.
- **R5:** Inbox chip always on a second line under the text, collapsed and expanded; collapsed row one line, or two with a chip; no state count; Sent defined; `ScribeInboxRowData` and widget slot in task 3.3 with an animation/filter check and scenario.
- **R6:** task 3.4 renders `Data.Chip` in `ScribeAssignmentStageRow`.
- **R7:** new key translated in all 12 other locales (task 2.6); "falls back to English" removed everywhere.
- **R8:** task 4.0 deletes/repurposes the two stale tests.
- **R9:** wording only; spec says the server SHALL refuse and report, and menu offering for a completed assigned pin is unspecified; "or discarded" dropped.
- **R10, R11, R12:** glossary and notice-dialog helper (shared static taking the Date order as a parameter) and chip-as-pure-function-of-state added to design.
- **R13:** design lists what this reverses in the sibling changes; task 4.6 is a blocking order with exact header names.
- **R14:** row construction extracted to a testable static (2.1) and the state-to-done mapping to a Core static (1.7), both unit-tested; 4.1 says the Desk wiring itself is covered by TESTING.md.
- **R15–R19, R21, R22:** staleness limitation stated; new-client/old-server and assignee-cannot-dismiss risks recorded; release-notes task 4.7; Desk Editor picker check in 3.1; task 1.5 split into 1.5, 1.5a, 1.5b; error code vs lang key named; Pin Tab entries wording cross-referenced.
- **R20 (user decision):** handbook text left unchanged; the proposal says so.
- TESTING.md: `00000118` and `00000119` reworded, `00000121` added.

Remaining (accepted trade-offs): the completed-assigned-pin dead menu entry; downgrade/skew hazards deferred to the roadmap guard and release notes; unvalidated whole-document saves; no day-change rebuild for the new surfaces. The sibling-archive-order dependency is unresolved by design until the siblings archive.
