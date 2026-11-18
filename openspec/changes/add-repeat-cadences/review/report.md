# Review: add-repeat-cadences   (2026-11-17, round 1)

Four fresh reviewers (comprehension, spec critic, design critic, readiness). Code claims were checked before triage.

## Paraphrase (from the comprehension reviewer, verbatim)
Dated tasks today can only have a "Repeat yearly" flag, and nothing acts on it. This change replaces the flag with a repeat rule: every N days, months or years (N 1 to 999), plus an end rule of Never, On a date, or After N occurrences. The row menu gets a Repeat entry that opens a second menu with Does not repeat, Daily, Monthly, Yearly and Custom, and Custom opens a window to edit the rule. The server then makes repeats work. When a checked repeating task's date has passed, the date moves to the first occurrence on or after today and the check clears. Skipped occurrences are dropped but still count toward an After N end. Under the Delete completion policy, completing a repeating task inserts a new unchecked instance with a new id, then deletes the checked one. Underneath, `ScribeRepeat` replaces the bool on `ScribeBlock`, the document codec goes from v14 to v15, and the JSON and TSV codecs carry the rule. Assigned tasks never repeat.

Mismatch with the intent: none; the gaps below are missing rules, not misunderstandings.

## Findings
| # | Severity | Where | Finding | Raised by |
|---|---|---|---|---|
| 1 | Blocker | notebook-task-dating, dated-task, pinned-task-tab, assignment-multi-item-creation deltas | Many unmodified main requirements still say "Repeat yearly" or "repeat flag" (menu contents, editor lock, one date operation at a time with its toggle scenarios, assigned due date, date picker, persistence, TSV, invalid dates, assignment "repeat flag SHALL NOT be sent"). After archive the specs contradict `task-repeat`. | all four |
| 2 | Blocker | design: Delete creates the next instance; task-repeat Delete requirement | "The date NextOccurrence gives for the old block treated as past" is undefined: a daily task completed on its date gets the same date back, an early completion keeps a future date; the `Remaining` reduction is unspecified and conflicts with rollover's step counting. | all four |
| 3 | Blocker | tasks 1.6, 2.3 | `ScribeCompletion.Decide`/`ApplyLocal`/`ApplyGivenDone` take no `today`, shape or id source (verified). The client's optimistic copy would mint a different `TaskId` from the server's, desyncing the pin move. | Readiness, Comprehension, Design |
| 4 | Blocker | codec-migration delta; design: Document codec v15 | The v15 record is keyed on `hasDate` but alignment with an invalid date is unstated; the retained v14 bool conflicts with "record wins / invalid record loads as no repeat"; the bool's written value is unspecified; invalid-record rules omit remaining < 1 and a bad end date. | Spec, Design |
| 5 | Major | design: Rollover hook; task 2.2 | `TryResolveDocHost` runs only for pin operations and edits (verified: only called in `ScribeModSystem.PinOperations.cs`). A player who only carries or opens a notebook may never trigger rollover, and pins of unloaded documents stay stale. The spec scenarios assume it runs. | Readiness, Design, Spec |
| 6 | Major | design: Rollover; task-repeat | Rollover is a write on a read path with no rule for a document under an editor lock (a stale editor save can revert it) or a read-only hard or fired Tablet. | all four |
| 7 | Major | task-repeat; design: Delete, Rollover | Subtasks: a repeating parent rolled over unchecked while Bound children stay checked; Delete loses subtasks each cycle under Bound and Discard, and Independent children silently re-parent to the inserted instance. | Comprehension, Spec, Design |
| 8 | Major | design: stepping; `ScribeRepeat` bounds | Stepping can pass year 9999 (`ScribeDate.Create` throws) with no stated behavior; a stepping loop with the default O(years) `ToOrdinal` is slow after a long absence; day steps lose the stored day. | Readiness, Comprehension, Design |
| 9 | Major | design: `ScribeRepeat` | `Remaining` and `EndDate` have no normal form for Never/OnDate, which breaks preset equality and codec round trips. Re-opening Custom on an After-N series, changing the date of an After-N task, an inclusive end date, and a date later moved past the end date are unspecified. | all four |
| 10 | Major | task-repeat; REMOVED entry | The removed requirement's behavior has no replacement: live menu state, double activation, refused-toggle revert, the editor-lock refusal and locked message, in-game errors vs silent refusals, set-repeat in the editor view. | Spec, Comprehension, Design, Readiness |
| 11 | Major | design: submenu; main task-row-context-menu | The submenu and Custom window change the close rules (click-outside, Escape order, one open menu, row deleted or lock taken while open) but `task-row-context-menu` is not modified. | all four |
| 12 | Major | task-repeat; dated-task | Which kinds can repeat is unstated: `NextOccurrence` applies to any completable block and JSON import can date a tracker, link or craft. Delete's "same kind and text" is undefined for them. | Comprehension, Spec |
| 13 | Major | design: assigned excluded; tasks 1.2, 1.7, 2.1 | Whole-document paths (editor save, import, Scriptorium paste) are not validated: `ScribeImportValidator.cs:71` and the clone at `ScribeDocument.cs:134` still copy `RepeatYearly` and are in no task. The message is `ScribeSetTaskDateMessage` (not `ScribeTaskDateMessage`), has `Repeat` at member 7, and its new fields and validation list (end date before task date) are unspecified. | Readiness, Design |
| 14 | Major | task-repeat: Pins follow; player-pins | Pin snapshot refresh on rollover and Delete is not in a player-pins delta; the completing player's pin on an unpinned or unresolvable source; "removed" vs "orphaned" wording. | Comprehension, Spec, Readiness |
| 15 | Major | tasks 2.x | The Atlas scenarios need a way to set today; no task names the seam. Rollover is forward-only from the world's current day but the clock source is not named. | Readiness, Design |
| 16 | Minor | design: Migration | Any v14 document merely opened is re-saved as v15, so older builds lose it even if no repeat was set; the risk text says only "unreadable by older builds". The v14 defaulting should go through the named defaulting method. | Design |
| 17 | Nit | tasks 3.4 | The obsolete `scribe-gui-rowmenu-repeatyearly` key is not removed from 13 locales; keys not enumerated. | Readiness, Comprehension |
| 18 | Nit | task-repeat | "Every 2 weeks as 14 days" mentions a unit the world lacks; scenarios lack concrete numbers; "stays checked on its date" should say the stored date; codec requirement title mismatches its text. | Comprehension, Spec, Design |

## Triage
| # | Verdict | Reason / proposed fix |
|---|---|---|
| 1 | Fix | Add MODIFIED deltas with full text for each stale main requirement (notebook-task-dating: Date entries in the row menu, Changing a date follows the editor lock, The server applies one date operation at a time, assigned due date requirements, Date picker; dated-task: the optional date, persistence, TSV, invalid dates requirements; pinned-task-tab; assignment-multi-item-creation), reworded around "repeat rule". Tasks add a spec-text sweep. |
| 2 | Fix | Define: the next date is the first occurrence strictly after the old stored date and on or after today; `Remaining` drops by the steps taken (at least 1). Scenarios for completing early, on the date, and late. |
| 3 | Fix | `ScribeCompletion` gains `today`, shape and an id factory; the client's optimistic apply does not insert the next instance (it removes the task as Delete does today) and the server's refreshed document supplies it; the server mints the id. Task 1.6 states the signatures. |
| 4 | Fix | The v15 record is keyed on the stream's `hasDate`; in a v15 blob the v14 bool is ignored and written false, in a v14 or older blob a true bool becomes Yearly through the named defaulting method; invalid record (unit, end, interval, remaining < 1, bad end date) loads as no repeat. Scenarios for each, plus golden bytes. |
| 5 | Fix | Task 2.2 becomes an audit that lists each entry point (notebook open, Lectern open, Tablet open, pin operations, pin refresh at login) and the spec states the limit: rollover runs when the server next resolves the document, and a pin on an unloaded document stays stale until then. |
| 6 | Fix | Rollover is skipped while another player holds the editor lock and on read-only hosts, and applies on the next resolve; scenario for each. |
| 7 | Ask | See Ask C. |
| 8 | Fix | Step counts computed arithmetically (division for days; month and year arithmetic); a date past year 9999 ends the series without throwing; day steps use ordinals and keep the stored day where possible. Tasks and scenarios. |
| 9 | Fix | Normal form: `Remaining` is 0 unless the end is AfterCount, `EndDate` unset unless OnDate, enforced by `TryCreate`. Custom reopens showing the current remaining count; applying sets it. Changing the date keeps the rule; the end date is inclusive and compared on clamped ordinals; a date moved past the end date simply ends the series on computation. Ended state is recomputed. |
| 10 | Fix | Carry the lost scenarios into task-repeat and state that set-repeat follows the existing date-operation lock, refusal and re-sync rules (MODIFIED "one date operation at a time"). |
| 11 | Fix | Add a MODIFIED task-repeat-aware delta for `task-row-context-menu`: submenu and Custom window lifecycle, Escape order (picker, window, submenu, menu), close on row removal or lock taken. |
| 12 | Fix | Repeat applies only to plain Tasks (`Task` kind): the rule is dropped on read, import, editor save and clone for any other kind, assigned or undated block. |
| 13 | Fix | Add tasks for the import validator and clone sites; name `ScribeSetTaskDateMessage`; keep the existing `Repeat` bool, add rule members, encode "does not repeat" as interval 0; complete the validation list. |
| 14 | Fix | Add a player-pins MODIFIED delta for the snapshot refresh; an unpinned or unresolvable source creates or inserts nothing for the pin; "removed" as Delete does today. |
| 15 | Fix | Task 2.x: use the existing calendar seam in Atlas (to be located in the first Atlas task) and name `ScribeWorldCalendar.Today(world)` as the server clock. |
| 16 | Fix | Risk text and release note: opening a v14 document re-saves it as v15. |
| 17 | Fix | Add the key-removal step and list the keys. |
| 18 | Fix | Reword and add numbers; retitle the codec requirement. |

## Ask items
- **C.** Repeating tasks and subtasks. Options: (a) only a task with no subtasks that is not itself a subtask can repeat (recommended; no cases to define); (b) allow it, rollover unchecks the owned run, and Delete copies the unchecked subtasks into the new instance.

## Resolution (round 1)
- Ask C: only a childless top-level plain Task can repeat; subtask handling (findings 7) is therefore moot, and a repeating task that gains a subtask keeps its rule but is inert.
- Delete next date: strictly after the old stored date and on or after today; Remaining drops by the steps taken (at least 1).
- Finding 14 (partly contested): date and done-state refresh of pins already goes through the existing pin refresh paths; `task-repeat` states that pins follow rollover and Delete rather than modifying `player-pins`.
- Whole-document editor saves keep the existing trust given to assigned tasks; invalid or ineligible rules are dropped on read, import and clone.
- All Fix items applied; `openspec validate --strict` passes for both changes.

## Revision after round 1 (2026-11-17)

Decided with the user after the review: a repeat is a new task at a new time, so rollover is removed. Completing a repeating task creates the next instance under every completion policy; the instance has no subtasks and is inserted below the completed task's run so it never adopts one. A task with subtasks may repeat, a subtask may not. The change moves to roadmap 5b, after the calendar block. Findings 5 and 6 (rollover hook, editor lock and read-only deferral) and 7 (subtasks) no longer apply as written; the editor-lock question now applies to the completion path and is task 2.1. Round 1 has not been repeated for the rewrite.


---

# Review: add-repeat-cadences   (2026-11-17, round 2)

Four fresh reviewers (comprehension, spec critic, design critic, readiness) read the rewritten change (new-task model).
Counts: 2 Blocker, 21 Major, 11 Nit (34 distinct findings after deduplication, from 54 raw). Code claims checked before triage:
`ToggleEditorTask` completes on the client's private scratch copy and the whole document is saved later (true);
`ScribeDocumentCodec.MaxBlocks = 1000` and `TryDeserialize` returns false above it (true); Tablet/Chalkboard policy caps
blocks at 15 via `CanAdd` (true); `ApplyEdit` replaces `Document = doc` without diffing (true); `ScribePinCodec.MaxPinsPerPlayer = 500` (true).

## Paraphrase (from the comprehension reviewer, verbatim)

Today a dated task has a "Repeat yearly" checkbox that does nothing, because no code moves the date. This change replaces it with a Google-Calendar-style rule: every N days, months or years (N is 1 to 999), plus an end rule of Never, On a date, or After N occurrences. The row menu gets a Repeat submenu (Does not repeat, Daily, Monthly, Yearly, Custom). Custom opens a small window for N, the unit and the end rule.

Nothing rolls over by itself. When someone checks off a repeating task and its series has not ended, the server inserts a new top-level task below the completed task's run of subtasks. The new task has a new id, the same text, no check, no subtasks, the same rule, and a date that is the first occurrence after the old date and on or after today. The completed task then follows the player's Completion Policy and Subtask Behavior and loses the rule. The completing player's pin follows to the new task.

Under the hood:
- A new `ScribeRepeat` value type replaces the `RepeatYearly` bool.
- `NextOccurrence` is rewritten as arithmetic.
- `ScribeCompletion` gains `today`, the calendar shape and an id factory.
- The document codec goes to v15.
- JSON and TSV carry the rule.
- A new set-repeat message is added.
- The row menu host gets a submenu.

Paraphrase mismatches: none. The reviewer restated the model correctly, including the server-side insert and the pin following.

## Findings

| # | Severity | Where | Finding | Raised by |
|---|---|---|---|---|
| 1 | Blocker | design "The next instance is inserted by ScribeCompletion", tasks 1.5/2.1/3.3, spec task-repeat "Completing a repeating task creates the next one" | Completing in the editor view cannot make an instance as written: the editor completes on a private scratch copy and saves the whole document, so the server never sees a completion (under Delete the task is just absent, like a manual delete). The spec says "any path"; the design names a nonexistent "editor-sync completion path" and defers to an audit with a "stop and raise" escape. | Comprehension, Design critic, Readiness |
| 2 | Blocker | spec task-repeat completion; design | No rule for a document that cannot take another block: codec cap 1000 (an over-cap blob fails to load, losing the document), Tablet/Chalkboard cap 15 via `CanAdd`. Under Keep/Sink/Unpin the repeat adds a block; under Delete the insert-then-delete order exceeds the cap transiently. | Spec critic, Design critic |
| 3 | Major | design Risks "Completion while another player is editing"; task 2.1 | Editor-lock case left to an audit with no spec scenario. The server completion paths never check the lock; the editor's whole-document save and external-completion merge (done-state only) would drop the inserted block, and the stale scratch still carries the rule the server cleared. | Spec critic, Design critic, Readiness |
| 4 | Major | design "Trigger", `CompleteTaskForPlayer` | The pinned path derives `nowDone` from the pin's done flag, which can disagree with the block (checked elsewhere, stale pin). No rule says the block's own pre-call `Done` decides. Risk of a duplicate instance or none. | Comprehension, Design critic, Readiness |
| 5 | Major | design "Next occurrence is arithmetic", task 1.4 | Only the day-unit step count is given. No formula for months and years (estimate from month/year difference, then at most one correction), no return type for "date + new Remaining", unstated whether the `Done` precondition of the old method is dropped, `ToOrdinal` default loops every year (about 120k iterations at year 9999), int/long mismatch between `ToOrdinal` and `FromOrdinal`. | Comprehension, Design critic, Readiness |
| 6 | Major | spec "Skipped occurrences count toward the end"; design | "After N" counts elapsed steps, not completions: an After 3 daily task completed 5 days late ends after one completion, with no warning. The Custom window would show an unexplained remaining number. | Comprehension, Design critic |
| 7 | Major | design "Pins", spec "next instance is pinned", task 2.2 | "At the completed task's pin position" and "when the limit allows" have no mechanism or outcome: `ScribePinStore` has `SetPin` (append) and `ReorderPins`, no insert-at-index; which limit applies is unclear (`MaxPinsPerPlayer` 500 server side versus `ScribeDocumentPolicy.MaxPins`); Keep/Sink ordering relative to the old pin undefined; snapshot (text, date, kind, done) not described; interaction with the Pin Insert setting. | Spec critic, Comprehension, Design critic, Readiness |
| 8 | Major | spec completion and menu requirements | Read-only and hardened documents: no scenario says no instance is made there; the Repeat offering rules omit the surface rules the date entries have (read-only read view, wet Tablet, staged Desk row). | Spec critic, Comprehension |
| 9 | Major | design "set-repeat message", task 2.3 | The legacy `Repeat` bool at member 7 and "Does not repeat is interval 0" are not reconcilable: an old sender's `Repeat=true` arrives with interval 0 and looks like "none". Mixed versions are reachable (no mod sync). | Comprehension, Readiness |
| 10 | Major | tasks 3.1-3.3, specs | The row menu also runs in the editor view (acts on scratch, `Refreshable` flags). Nothing says what Repeat presets and Custom do there (apply to scratch, mark dirty, no message) or how the open submenu refreshes. | Readiness |
| 11 | Major | task 1.9, RowMenu.cs lines 55-75, 117, 199-200 | `ScribeRowMenuEntries.For` cannot know a row is a subtask; no task names who computes it (`Depth == 1`) or lists the `RepeatYearly` call sites in RowMenu.cs. | Readiness |
| 12 | Major | task 1.5, design "ApplyLocal does not insert" | Signature change unsettled: nullable optional parameters (null = no insert), new `LocalOutcome` member, client call sites (Layout.cs:770, Editor.cs:232) and tests; whether the test uses the block's pre-call `Done` or `nowDone`. | Readiness |
| 13 | Major | delta task-row-context-menu "The menu closes predictably" | A click inside the Custom window is outside the menu and submenu, so as worded it closes the menu and kills the window when the player clicks the number field. | Spec critic |
| 14 | Major | spec "Changing the date keeps the rule"; set-date path | Changing a task's date can leave an On-a-date end before the task's date; Custom and set-repeat refuse that state, set-date does not. No scenario; codec/import "invalid record" does not cover it. | Spec critic, Readiness (nit) |
| 15 | Major | delta codec-migration vs main "per-version defaulting lives in one named method" | Delta introduces "the codec's named defaulting method" without naming it; main says `ApplyPreV6Defaults` is the sole place. No v14 older-blob test requirement or scenarios for a true v14 bool on a tracker/assigned/undated block. Layout position of the v15 record relative to the existing trailing fields is ambiguous. | Spec critic, Readiness, Comprehension |
| 16 | Major | specs | Behavior the design and tasks promise has no scenario: submenu opens on hover/click, closes when the pointer leaves both panels, stays on screen; Custom number field input validation (empty, 0, 1000, non-numeric); legacy JSON `repeatYearly:true` and TSV `,yearly`; the `,repeat:..,until:/count:` TSV forms. | Spec critic, Comprehension (nit) |
| 17 | Major | spec "Completing a repeating task creates the next one" | Day stepping from a stored day past the month end is undefined (clamped or stored date). Only the monthly case has a scenario. | Spec critic |
| 18 | Major | spec "A repeat is a cadence and an end rule", `TrySetTaskRepeat` | A rule can be set on an already-checked (Keep) task or a checked task re-dated; checking it again after unchecking makes a second instance. | Comprehension |
| 19 | Major | spec "Independent subtasks are not adopted" | Under Independent the orphaned children attach positionally to whatever top-level task is above them; the scenario asserts only "not adopted". | Comprehension |
| 20 | Major | design "Presets and Custom", spec | Choosing a preset on a task whose cadence matches but has an end rule (Monthly, After 5) silently removes the end rule; the menu showed Custom, so Monthly looks like a no-op. Stated, but not called out as a user surprise. | Comprehension, Design critic (nit) |
| 21 | Major | design Non-Goals vs roadmap "Calendar documents never delete a task through the Completion Policy" | Change 5 plans "Delete behaves like Sink" on calendar documents; this change's Delete scenarios are written for every document. | Spec critic (unsure) |
| 22 | Major | tasks 3.1-3.3, Tests | No automated test for the mod layer (submenu, Custom window, optimistic revert, double preset), or for the editor-save path, member-7 compatibility, or the editor-lock insertion race. | Readiness |
| 23 | Nit | specs dated-task, notebook-task-dating, pinned-task-tab | Stale names: scenarios "Rollover after the date passes", "Late rollover lands on the anniversary"; requirement "Repeating does not change completion"; "Repeat yearly on the Pin Tab"; dated-task requirement title says "repeat flag". Main specs still say "Repeat yearly" in untouched requirements (Purpose, lines 20-29, 122, 276, 301-321, 353, 364-383; pinned-task-tab 259-261). | Spec critic, Comprehension, Readiness |
| 24 | Nit | tasks 3.4 | "About 18 keys" is not checkable; 13 locale files. Also design says "number field", tasks/spec say "number stepper". | Spec critic, Readiness |
| 25 | Nit | spec scenario "Stored day returns after a short month" | The shipped shape is uniform, so a clamped stored day 12 shown as 9 is a clamp, not a short-then-long month. | Comprehension |
| 26 | Nit | proposal "Capabilities" | Says "assigned-date requirements follow"; only "An assigned task's due date is fixed once it is sent" changes. | Comprehension |
| 27 | Nit | design Context, task 1.3 | `UniformCalendarShape.FromOrdinal` already exists as a non-interface method; test for the default must cover large years (interval 999). | Comprehension |
| 28 | Nit | delta task-row-context-menu | Pointer-leave rule and on-screen placement are in the design but not the requirement text. | Comprehension (merged into 16) |
| 29 | Nit | spec "same text and kind" | Other per-block payload (`ExtraInfo` and similar) not stated as copied or not. | Design critic |
| 30 | Nit | submenu/Custom window | No keyboard path defined (Up/Down/Right/Left, Tab order). | Design critic |
| 31 | Nit | tasks 4.1 | Archive order matters: `add-date-reminders` also modifies `pinned-task-tab` and `codec-migration`; say 5b archives after 4b. | Design critic |
| 32 | Nit | task 1.2 | State that depth is checked in `TrySetTaskRepeat` only, not in `IsDatable` or on read/import/clone (position is not data). | Readiness |
| 33 | Nit | design Context | `ToOrdinal` returns int while `FromOrdinal` takes long (merged into 5). | Design critic |
| 34 | Nit | spec Custom window | "Number stepper" vs field (merged into 24). | Readiness |

## Triage

| # | Verdict | Reason / proposed fix |
|---|---|---|
| 1 | Ask | Verified in `ToggleEditorTask`. Options: (A) editor completions do not repeat, stated in spec; (B) the editor inserts the instance into its scratch with a client-minted id and the client's world date, saved with the whole document (server unchanged for this path); (C) server diffs saved against stored document (cannot work under Delete). Recommend B limited to the editor view; the read view, HUD and Pin Tab stay server-inserted. Either way: remove the phantom "editor-sync completion path" wording and the "stop and raise" escape. |
| 2 | Ask | Verified (`MaxBlocks`, `CanAdd`). Fix regardless: compare the cap against the net block count after the policy acts; never write past a cap. Ask what the player sees when no instance can be made: silent skip, or a chat message. Recommend a message. |
| 3 | Ask | Server completion paths never check the lock. Options: (a) refuse completing a repeating task while another player holds the lock, with the standard locked message (consistent with date changes); (b) allow it and make the editor merge adopt server-inserted blocks; (c) allow it and accept the instance may be lost. Recommend (a). Needs the answer to 1 first for the editor holder's own completions. |
| 4 | Fix | Design/spec/tasks: the trigger is the document block's own `Done` before the call, inside `ApplyGivenDone`/`Decide`; pin done flag only picks the direction. Add scenarios: pin says undone but block already done (no instance), and the reverse; second player's pin on an already-completed task (no instance). |
| 5 | Fix | Design 1.4: name the result `ScribeNextOccurrence(Date, Remaining)`, drop the `Done` precondition, use long arithmetic and cap the year at 9999 before calling ordinal helpers; months/years: estimate steps from the month or year difference to today, test the candidate, adjust by at most one; add tests for clamped candidates. Add `FromOrdinal`/`ToOrdinal` long handling and a non-looping `ToOrdinal` default or require the uniform shape fast path. |
| 6 | Ask | Options: (a) count completions: each completion reduces Remaining by 1, the date still jumps to today if late, so "After 5" means five tasks you complete; (b) keep elapsed steps (a late completion consumes skipped occurrences). Recommend (a): predictable and matches the words. Either way, say what the Custom window shows (remaining count) and add a mid-series catch-up scenario. |
| 7 | Fix | Design/tasks 2.2: use `SetPin` then `ReorderPins` (no new store method); the limit is `MaxPinsPerPlayer`; position is directly after the completed task's pin under Keep and Sink and in its place under Delete/Unpin/UnpinSink; this overrides Pin Insert for the follow case; snapshot is taken from the new block; at the limit the instance is unpinned silently; add scenarios for the limit under Delete and under Keep. |
| 8 | Fix | Spec: Repeat follows the same surface rules as the date entries; add a completion scenario for a read-only document (no instance). Tablets cannot be dated, so this is a guard, not a new capability. |
| 9 | Fix | Design/tasks 2.3: add a bool member "has rule" (absent from older senders). When absent, member 7 true means set Yearly and false means clear; when present, interval 0 means none. Add an Atlas scenario for an old-sender message. |
| 10 | Fix | Specs and tasks 3.x: in the editor view Repeat presets and Custom apply to the scratch document, mark the editor dirty, send no message; the open submenu refreshes from scratch. Add scenario and Atlas/Core-level coverage as far as the layers allow. |
| 11 | Fix | Task 1.9/3.1: `ScribeRowMenuEntries.For` takes `isSubtask` (`block.Depth == 1`); list RowMenu.cs lines 66-74, 117, 199-200 as call sites. |
| 12 | Fix | Task 1.5: nullable optional parameters (null means no insert), `LocalOutcome` gains `Inserted`, list call sites (Layout.cs:770, Editor.cs:232) and tests; the trigger is the block's pre-call `Done`. |
| 13 | Fix | Spec: clicks inside the Custom window and its date picker do not close the menu; add a scenario. Reconcile with the picker's own outside-click rule. |
| 14 | Fix | Accept: a date change does not revalidate the end date; a series whose end is before its date simply ends at completion. Add a scenario and say the codec/import validators do not treat this as invalid. (Smallest rule; refusing would complicate the date picker.) |
| 15 | Fix | Name a second method (`ApplyPreV15Repeat`) in the delta and MODIFY the main requirement's "sole place" wording; add the v14 older-blob test requirement and scenarios (true bool on tracker, assigned, undated, subtask); state the record sits immediately after the date block it belongs to, before any later fields, and add the v15 row to the doc table. |
| 16 | Fix | Add scenarios: submenu hover/click open, pointer-leave, on-screen; Custom number validation (0, 1000, empty, non-numeric clamp); legacy JSON/TSV forms; TSV `until:` and `count:`. |
| 17 | Fix | Add a daily scenario from a stored day past the month end: day steps start from the stored date's ordinal (clamped). |
| 18 | Fix | Refuse set-repeat on a checked task (menu hides Repeat on checked tasks); add scenario. |
| 19 | Fix | Add to the Independent scenario: the children attach positionally to the task above them per `task-subtasks`; existing behavior, unchanged. |
| 20 | Fix | Keep the rule (preset clears the end rule) and add a sentence to the proposal and a scenario; no behavior change. |
| 21 | Fix | Add a sentence to the design and the Delete scenarios: on a calendar document Delete behaves like Sink (change 5), so the checked task stays and the instance is created as usual; re-read when change 5 is archived. |
| 22 | Fix | Task 3.x: extract the pure parts to Core (menu entry rules, preset-to-rule mapping, double-preset coalescing) and unit test them; add Atlas scenarios for the editor-save path (per answer to 1), old-sender message and the lock race (per answer to 3). Mod UI stays playtest. |
| 23-27 | Fix | Rename scenarios and requirement titles; sweep the "Repeat yearly" wording in main-spec requirements via MODIFIED deltas or add the sweep to a task; enumerate the lang keys in 3.4; pick "number field"; retitle scenario 25 ("Stored day shows clamped") and add a non-uniform shape Core test; reword proposal Capabilities; note `UniformCalendarShape.FromOrdinal` in 1.3. |
| 29 | Fix | State: the instance copies text and kind only; every other block field takes its default. |
| 30 | Contest | Keyboard navigation of row menus is not offered anywhere in Scribe today (design Non-Goals of the row menu change); out of scope here. Add one sentence to Non-Goals. |
| 31 | Fix | Task 4.1: note archive order 4b before 5b for the shared capabilities. |
| 32 | Fix | Task 1.2 wording. |
| 28, 33, 34 | Fix | Merged into 16, 5, 24. |

## Items for the user (Ask)
1. Editor view completions (finding 1).
2. After N: completions or elapsed steps (finding 6).
3. Block cap: silent skip or a message (finding 2).
4. Another player's editor lock at completion (finding 3).

## Resolution (2026-11-17)

User answers to the Ask items: editor view and lock handled together by the cheaper option (the editor inserts the instance into its own copy for its own completions, and the editor merge adopts server-inserted blocks, so server completions are never refused for the lock); After N keeps counting elapsed steps; a full document skips the instance and tells the player in chat.

Applied to the proposal, design, specs and tasks as triaged, with these exceptions:
- Findings 23-27 (renames): contested in part. A MODIFIED requirement must keep its main-spec header and every scenario name or `validate --strict` fails, so the dated-task, pinned-task-tab and notebook-task-dating scenario and requirement names ("Rollover after the date passes", "Repeat yearly on the Pin Tab", "Repeating does not change completion", "A block can carry an optional date and repeat flag") stay; their text is correct. The main specs' remaining "repeat state" wording is accurate, and no unmodified requirement still says "Repeat yearly". The "Stored day returns after a short month" scenario in the new capability was renamed.
- Finding 30 (keyboard path): contested; added to Non-Goals.
- Finding 14 (end date before a changed date): accepted; the series ends on completion, stated in the spec.
- `openspec validate add-repeat-cadences --strict` passes. This was the one allowed re-review round; remaining concerns are accepted trade-offs: instance placement in an open editor falls back to the end when its predecessor is gone, long absences can exhaust an After N series, and Keep and Sink leave a checked task per cycle.
