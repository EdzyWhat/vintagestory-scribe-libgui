# Review: add-link-tracker-dates   (2026-11-18, round 1)

## Paraphrase (from the comprehension reviewer, verbatim)

Today only a plain Task can be dated through the UI. This change would let Trackers (such as "gather 20 flax") and Links (a reference to an item's Handbook page) be dated the same way. In the row menu, a Tracker or Link not placed by an assignment would offer Add date, Change date and Clear date, on every surface that dates Tasks. A dated Tracker or Link would show the same date chip as a Task, in Notebook rows, the Pin Tab and the HUD. Pinning one would snapshot its date, and an unchecked pin would remind like a Task. The Calendar would list and bucket it automatically because it already keys off "shows a date". Repeat stays plain-Task-only, so the menu hides it and the server refuses it for Trackers and Links. Assignments still carry a due date only for plain Tasks. Under the hood, a new `CanCarryDate(kind)` predicate in `ScribeDateRules` replaces the "Task only" checks, a new `CanRepeat` predicate gates repeat, and `ScribePinStore.DatedSnapshot` widens. There is no save-format change.

Paraphrase mismatch: none. The one thing the reviewer could not place was the Calendar's relationship to this change (finding 1).

## Findings

Code claims were checked against the files before triage. All verified except where noted.

| # | Severity | Where | Finding | Raised by |
|---|---|---|---|---|
| 1 | Blocker | proposal "Impact", design D6, tasks 4.2; in-flight `add-calendar-block` and `add-calendar-day-click` specs | The proposal says the Calendar needs no change and the calendar-block specs are untouched. But those specs say rows are listed "by their text", date entries are offered on "every plain Task" (calendar-block spec line 88, day-click delta line 6), and `ScribeCalendarFilter`'s doc comment (line 18) says a tracker counts as undated. D6 and task 4.2 admit a Tracker's blank text. No spec says what a Tracker or Link shows on a day or in the list. Task 4.2 names only the day-click delta. | Comprehension, Spec critic, Readiness, Design critic |
| 2 | Blocker | delta `notebook-task-dating` vs main "The Repeat yearly entry" (main line 52) | Main says "On a dated datable task ... Repeat yearly". The delta widens "datable" to Tracker and Link but does not MODIFY this requirement, so after archive it contradicts the new "Repeat is offered on plain Tasks only". | Spec critic, Readiness, Design critic |
| 3 | Blocker | delta `notebook-task-dating` "Date chip content and status" vs main `assignment-multi-item-creation` (lines 135-137, 186) | The delta's chip surface list includes the Desk's staged rows, Inbox, Sent History and Task Notice for "Task, Tracker or Link". Main limits the staged chip and the sent due date to plain Tasks. A Tracker dated on the Desk's Editor tab is sent undated, silently, and the staged chip would have nothing to show. Task 3.2's "assigned Tracker" refusal has no spec scenario. | Spec critic, Comprehension, Design critic |
| 4 | Major | design D2, tasks 3.1 and 3.2; `ScribeDateRules.ShouldReportDateRefusal` (Core:43), `ScribeModSystem.PinOperations.cs:270` | The function reports only when `!IsDatable(task)` or read-only. Once Tracker and Link are datable, a repeat attempt on one is not reported, so the required in-game error never fires. No task changes the function or its test. | Readiness, Comprehension, Design critic |
| 5 | Major | delta `notebook-task-dating` server requirements | Overlap between main's "a repeat change on an undated task or to the value it already has shows no message" and the new "refuse any non-plain-Task row with the error". Order of checks undefined for `repeat=false` on a Tracker. "Plain Task" is never defined in a spec. | Spec critic, Design critic |
| 6 | Major | proposal "dated only, no repeat"; `NextOccurrence` (Core:101), `ScribeDocumentJsonCodec.cs:141` | JSON import keeps `RepeatYearly` for any kind with a date, and `NextOccurrence` only requires `IsCompletable`. A checked, dated Tracker or Link with the flag rolls over and unchecks. Nothing enforces "no repeat" on stored data. | Readiness, Spec critic, Comprehension, Design critic |
| 7 | Major | tasks 2.1; `ScribeModSystem.PinOperations.cs:54-58` | The unresolvable-document fallback keeps the client-sent date only for `Kind == Task`. Pinning a dated Tracker or Link from a Notebook creates an undated pin. D5 and task 2.1 cover only `DatedSnapshot`. | Readiness |
| 8 | Major | design D6, tasks 4.2; `ScribeModSystem.Reminders.cs:109`, `ScribeCalendarContent.cs`, Task Notice | A Tracker's text is empty. The reminder chat line prints `pin.LastKnownText`, so the headline reminder feature would name a blank task. D6 covers only the Calendar. No task lists every place text is shown. | Design critic, Readiness, Spec critic, Comprehension |
| 9 | Major | design D2, tasks 3.1; `ScribeDialogBase.RowMenu.cs:54-60, 188` | `allowRepeat` is a surface flag (`view != PinTab`), and `RunDateAction` tests `IsDatable`. The design does not say how `CanRepeat(block)` combines with them, or that the `RepeatYearly` case needs the guard. | Readiness, Comprehension |
| 10 | Major | proposal "Out of scope", design D4, tasks 1.3, 5.3 | Craft ingredient Trackers are out of scope and also the subject of a requirement. D4 leaves the outcome to the implementer. `ReconcileCraftIngredients` was checked: it only changes quantities on matches, so a date survives. A date on a derived row is odd UX, and each ingredient would appear on the Calendar and remind. No scenario states preservation. | Spec critic, Comprehension, Design critic, Readiness |
| 11 | Major | design Open Questions, delta scenarios | Whether a quest Link's date shows is unresolved, while the delta says every Link SHALL show a chip. | Comprehension, Design critic, Spec critic, Readiness |
| 12 | Major | specs `date-reminders`, `pinned-task-*`, design Risks | A Tracker's done state follows the player's completion setting (completes, deletes or nothing) and counts come from the local viewer. A met goal can stay unchecked, show Overdue and keep reminding; with Delete the pin orphans. Spec scenario "checking it stops it" ignores this. | Design critic |
| 13 | Major | design Risks, proposal Impact | Pre-existing dated Trackers and Links (from JSON import or Scriptorium copy) become visible at once: chips, Calendar entries, pin snapshot refresh, "already due" reminders on load. Not acknowledged. | Design critic |
| 14 | Major | design D2, "Archive order" | `add-repeat-cadences` restates "datable is a plain Task" in its own MODIFIED "Date entries in the row menu" and drops repeat on non-Tasks at read time. Whichever archives second overwrites the other, and the two bodies are opposed. The proposal says "reconcile headers" but not which body wins. | Comprehension, Design critic |
| 15 | Major | tasks 1.1, 2.2, 3.2 | Existing assertions flip and are not listed: `ScribeAssignedDatesTests.cs:28`, `ScribePinDatesTests.cs:48,60`, `ScribeReminderTests.cs:119-122`, `AssignedTaskDateScenarios.cs:48-77`. Nothing says which assignment scenarios must stay unchanged. | Readiness |
| 16 | Major | specs `pinned-task-tab`, `pinned-task-hud`, `date-reminders` | No scenario for dating, changing or clearing a date on an already pinned Tracker or Link updating the Pin Tab, HUD and reminder. No pinned Link scenario on the HUD or Pin Tab. | Spec critic, Readiness |
| 17 | Nit | delta wording | The chip is "under the task text" and "its text and counter", but Tracker and Link rows have no text. Reword to "under the row's content". | Readiness, Spec critic, Design critic |
| 18 | Nit | delta `pinned-task-tab` | The "completed assigned pin no longer records it was assigned" clause predates non-Task pins. | Comprehension |
| 19 | Nit | main `notebook-task-dating` Purpose | Purpose still says "date plain tasks". | Spec critic |
| 20 | Nit | main `dated-task` TSV export | Dates on Trackers and Links drop on TSV round trip, now far more reachable. Say so in a scenario or note. | Spec critic |
| 21 | Nit | delta `date-reminders` | Other reminder requirements may still say "task"; no Craft or checked-Tracker scenario although task 2.2 tests them. | Spec critic, Comprehension |
| 22 | Nit | design | Terminology ("datable", "shows a date", "plain Task", "completable") used loosely; add one glossary line. "Old clients" risk is unverified. | Comprehension |
| 23 | Nit | delta `pinned-task-hud` | State that HUD row-width and wrap rules apply to a Tracker row's chip. | Design critic |
| 24 | Nit | design D1 | `CanRepeat` will be superseded by the cadences rule; one line in Archive order. | Design critic |

## Triage

| # | Verdict | Reason / proposed fix |
|---|---|---|
| 1 | Fix | Add a `calendar-block` section to this change's decisions and edit the in-flight calendar specs. Both `add-calendar-block` (line 88) and `add-calendar-day-click` (line 6) get "offered on every plain Task" reworded to "every datable row". Add a requirement in `add-calendar-block` that a Tracker or Link shows its item or link label (the `DisplayName` the read-row builder already computes) in a day box and the list. Reword the proposal's "no Calendar-specific change" and Impact. Update the `ScribeCalendarFilter` comment in task 4.2. Touches proposal, design D6, tasks 4.2 and two other changes' specs. |
| 2 | Fix | Add a MODIFIED "The Repeat yearly entry" to the `notebook-task-dating` delta, restated in full, saying "dated plain Task". Fold the "Repeat is offered on plain Tasks only" ADDED requirement's menu half into it. |
| 3 | Ask | See question A. Whichever answer, add the spec scenario and state in the delta that staged, Inbox, Sent History and Task Notice chips are plain-Task only. |
| 4 | Fix | Add a D7 and a task: `ShouldReportDateRefusal` takes the operation; a SetRepeat on a row where `!CanRepeat` is reported, set and clear date only when `!IsDatable`. Update its unit test. |
| 5 | Fix | Specify the order: the plain-Task kind check first (refused with the error, whether setting or clearing), then the silent no-op rule for plain Tasks. Define "plain Task" in the delta (a Task that is not assigned). Add one scenario each. |
| 6 | Ask | See question B. |
| 7 | Fix | Add a task routing the fallback in `PinOperations.cs:54-58` through `CanCarryDate`, with a test that pinning a dated Tracker from a Notebook keeps its date. Name it in D5. |
| 8 | Fix | Add a task listing every place a block's text is shown (reminder line, Calendar day box and list, Task Notice) and resolving the item or link label when the text is blank. Add a test for the reminder line on a Tracker. Fold into the display decision of finding 1. |
| 9 | Fix | State in D2 that the menu model gets `allowRepeat = view != PinTab && block is not null && CanRepeat(block)` and that `RunDateAction`'s RepeatYearly case returns unless `CanRepeat`. Add a Core test on `ScribeRowMenuEntries.For`. |
| 10 | Ask | See question C. |
| 11 | Ask | See question D. |
| 12 | Fix | Decide in the design: status, filters and reminders follow the stored done flag, exactly as for a Task, and record the Tracker caveats (completion setting, per-viewer counts) as a known limitation in Risks with one scenario. A new rule would reach into Tracker completion, which is out of scope. |
| 13 | Fix | Acknowledge in proposal Impact and Risks. Accept (hidden dates become visible) and add a test that an old document with a dated Tracker loads, pins and classifies as expected. No stripping on load: the data is the player's own. |
| 14 | Fix | State the archive order: `add-repeat-cadences` archives first, then this change reconciles. For "datable", this change's body wins (Tracker and Link are datable). For repeat, the cadences body wins and this change's repeat guard becomes the cadences read-time rule. Add the reconciliation to the tasks. |
| 15 | Fix | List the exact assertions to flip in task 1.1 and 2.2, and state that the Atlas scenario at `AssignedTaskDateScenarios.cs:57` (a Tracker sent undated) passes unchanged. |
| 16 | Fix | Add a scenario to each of the Pin Tab, HUD and date-reminders deltas: dating, changing and clearing a date on a pinned Tracker or Link updates the chip and reminder, including clearing while reminding. Add a pinned-Link HUD scenario. |
| 17 | Fix | Reword "under the task text" to "under the row's content" in the delta and match task 4.1. |
| 18 | Contest | The clause is about an assigned task's pin. Assignments of Tracker and Link rows already exist (`DueDateToSend` handles non-Task staged rows), so the clause already covers them. No edit. |
| 19 | Fix | Update the Purpose line in the delta. |
| 20 | Fix | Add one scenario (a dated Link does not keep its date through TSV) in the `notebook-task-dating` delta, or a note in design Risks if a scenario would be a new requirement against `dated-task`. Use the Risks note. |
| 21 | Fix | Check `date-reminders` main text for "task"-only wording and add a Craft and a checked-Tracker scenario, or trim task 2.2. |
| 22 | Fix | Add a short glossary to design.md; verify the old-server behaviour or drop the claim. |
| 23 | Fix | One sentence in the HUD delta. |
| 24 | Fix | Fold into finding 14's archive-order text. |

## Questions for the user

- **A. Desk Editor tab.** A Tracker or Link dated on the Assignment Desk's Editor tab is sent undated. Options: (1) hide date entries on Trackers and Links on the Desk's Editor tab (recommended: consistent with assignments staying Task-only, no silent loss); (2) allow dating there and document that the date is dropped on send.
- **B. Stored repeat flag.** Options: (1) gate `NextOccurrence` on `CanRepeat` so a Tracker or Link never rolls over, and leave the stored flag inert (recommended: one line, no data rewrite); (2) also strip the flag on import and load.
- **C. Craft ingredient Trackers.** Options: (1) accept them as datable like any Tracker and add a scenario that reconcile keeps the date (recommended: matches D4 and needs no cross-row check); (2) exclude Craft-owned child Trackers from `CanCarryDate`, which needs the owning Craft and is no longer a per-block check.
- **D. Quest Links.** Options: (1) a quest Link shows and takes a date like any Link, with no special case (recommended); (2) quest Links are not datable.

## Resolution (2026-11-18)

The user answered every question with the recommendation (A: Desk Editor tab offers dates on a Task only; B: `NextOccurrence` gated on `CanRepeat`, stored flag left inert; C: Craft ingredient Trackers datable; D: quest Links dated like any Link) and approved the Fix items. All were applied to the proposal, design (D1-D9), tasks (1.1-5.4) and the four delta specs, plus wording edits to the in-flight `add-calendar-block` and `add-calendar-day-click` specs. Finding 18 was contested. User addition: the reminder chat line names a pin by the text its row shows (a Tracker's counter and item name, a Link's label), design D6, tasks 2.4-2.5. `openspec validate --strict` passes for all three changes. No re-review has been run.

### Revision (2026-11-18, after the review)

The user reversed question A: the Assignment Desk's Editor tab offers date entries on a Tracker and a Link, and
assignments carry the due date of any datable kind (a Notebook-staged row or the Desk's own document). Design D3,
tasks 1.4, 3.1, 4.3, 5.1 and 5.4, the proposal, `notebook-task-dating`, and new deltas for
`assignment-multi-item-creation` and `task-notice-item` were updated. Findings that assumed assignments stay
Task-only are superseded. No re-review was run.
