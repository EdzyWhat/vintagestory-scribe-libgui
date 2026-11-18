# Review: add-date-reminders   (2026-11-17, round 1)

Four fresh reviewers (comprehension, spec critic, design critic, readiness). Code claims were checked before triage.

## Paraphrase (from the comprehension reviewer, verbatim)
A player's pinned, dated, unchecked Task becomes "reminding" once its reminder moment arrives. That moment is the task's date minus the player's "Remind days ahead" setting, at the player's "Reminder time" (dawn, noon, dusk or midnight). A reminding pin that is still upcoming gets its HUD and Pin Tab chip recoloured to the existing "due" colour. The chip text stays the same. If the player turns on "Chat reminders" (off by default), a reminding pin writes one chat line, once per date. On joining a world, everything that came due while the player was away is rolled into one "while you were away" line. Three new client-local Settings control this. To make "once per date" survive a relog, each pin snapshot stores the date it last reminded for (pin store v10 to v11), and the client sends a "mark reminded" message after it fires. Repeat rollover and per-task lead time are explicitly out of scope.

Mismatch with the intent: none. The reviewer also could not tell how "the due colour" relates to the four-colour HUD palette (finding 17).

## Findings
| # | Severity | Where | Finding | Raised by |
|---|---|---|---|---|
| 1 | Blocker | design: When it fires; tasks 2.1, 3.1 | The client re-evaluates every second and learns `RemindedDate` only from a later server push. Nothing keeps a local "already fired" record, and the server is not required to re-push or to reject a mismatched date. A slow, lost or ignored mark message repeats the chat line and the message every second. | Spec, Comprehension, Design, Readiness |
| 2 | Blocker | tasks 1.4, 2.1 | `ScribePinStore` is in `src/Mod`, not Core, so the "Core tests" for `MarkReminded` and the preservation cases cannot exist. Only Atlas covers the store. | Spec, Design, Readiness |
| 3 | Major | spec: Reminders missed while away; design: When it fires, Migration | "Only pins that began reminding while the player was away" cannot be implemented (no start time is stored). "First evaluation after join" is undefined: pins arrive after join, so a first tick may see an empty list. A pin dated or pinned already overdue, and every pin after the v11 upgrade, look the same as an away reminder. | all four |
| 4 | Major | design: Dawn and dusk; spec: Reminder times; task 1.3, 3.1 | The rule needs a crossing hour, but `IGameCalendar.GetDayLightStrength(x, z)` returns only the current strength (verified in vsapi). The algorithm is left to the implementer, the "cave vs open sky" risk is probably false (the call takes x and z only), and a position-dependent hour makes the reminding state flip. | all four |
| 5 | Major | design: When it fires; task 3.1 | The ticker is "started with the HUD", and the HUD tick returns when the HUD is closed (`HudScribePins.cs:114`). Reminders and marks would stop whenever the HUD is hidden, empty or closed. | Spec, Comprehension, Design, Readiness |
| 6 | Major | design: Reminding is a pure function; task 1.2 | The fire decision (reminding and `RemindedDate` != date) has no Core home and no test; the signature differs between design and tasks; the compared date (stored or clamped) is unstated. A→B→A date edits are unspecified. | all four |
| 7 | Major | spec: Chat reminders are opt-in | The design relies on sending the mark even when chat is off (so turning chat on later does not replay), but no requirement or scenario says so. | Spec |
| 8 | Major | tasks 3.2; pinned-task-tab delta | The Pin Tab computes chips when it builds (main spec), so it does not recolour live; the delta is silent. The HUD rebuild trigger is described as a day-change extension but reminding changes within a day. The chip call sites are not named (`ScribeRowChips.For`, `HudPinsContent`, `ScribeDialogBase.PinTab.BuildPinChip`). | Spec, Comprehension, Readiness |
| 9 | Major | pinned-task-hud delta | A row in the HUD undo window shows the checked chip while the snapshot is still unchecked, so it counts as reminding and could fire a chat line. | Spec |
| 10 | Major | spec: first requirement | "Reminding lasts until it is checked or its date changes" is wrong when Remind days ahead is lowered or time moves backward. Month/year boundaries, hours-per-day other than 24, and backward time jumps have no scenario. | Spec, Readiness |
| 11 | Major | design: Risks; spec | Many pins starting at once after a time skip (sleep, `/time`) write one line each. Pinning an already-overdue task mid-session is unspecified. | Comprehension, Design |
| 12 | Major | tasks 1.5; codec-migration delta | Existing golden-byte hex constants all change at the version byte and must be regenerated, not just one test added. The v11 field is read after the date. `PriorPinVersion` and the migration stub are not mentioned. The pin list is also pushed to clients, so an older client rejects a v11 push. | Spec, Design, Readiness |
| 13 | Major | design: Risks; proposal | The pin store downgrade hazard (older builds load the store empty and overwrite it) is accepted with release notes only, with no justification in the artifacts. | Design |
| 14 | Major | tasks 3.3, 1.1; settings-tab delta | Task says "Behavior section" and "stepper"; the real section is Mod Behavior (`BuildModBehaviorSection`) and the numeric control is `NumericField`. `Normalized()` must be wired for the new normalizers. The "unknown value loads as default" scenario is missing, and the player-pins "preferences are client-local" requirement does not list the new ones. | Spec, Comprehension, Readiness |
| 15 | Major | tasks 3.4; spec: Reminders missed while away | Key count disagrees (proposal 16, tasks 12), and the "N tasks" line needs plural forms in 13 locales. | Spec, Comprehension, Design, Readiness |
| 16 | Nit | pinned-task-hud / -tab deltas | Written as ADDED but they touch the four-colour mapping; say explicitly the four colours are unchanged. | Spec |
| 17 | Nit | design: Chip colour only | Only the HUD and Pin Tab chips recolour; document rows do not, and colour is the only cue. List the unchanged surfaces as accepted. "Due colour" should read "due-today colour". | Design, Comprehension |
| 18 | Nit | tasks 4.1 | The roadmap already lists 4b and 4c; the task should be "verify". | Readiness |
| 19 | Nit | main codec-migration spec | The main spec still says "pin v5"; stale but not caused by this change. | Spec |

## Triage
| # | Verdict | Reason / proposed fix |
|---|---|---|
| 1 | Fix | design and spec: the client keeps a session set of fired (docId, taskId, date) and does not re-fire from it; the server refuses a mark whose date differs from the pin's current date, skips a no-op write, and re-pushes the pin list after storing. New scenario: a rejected mark does not repeat. Tasks 2.1 and 3.1. |
| 2 | Fix | Move `MarkReminded` and the preservation cases to Atlas scenarios (task 2.1). Task 1.4 keeps only `ScribePinnedRef` and codec work in Core. Verified: `src/Mod/ScribePinStore.cs`. |
| 3 | Ask | Behavior choice for a pin that is already due when pinned, dated or upgraded (see Ask A). The definition fix is a Fix: "join" = first evaluation after the first pin push of the session; "away" = reminding and not yet reminded at that evaluation; drop "began reminding while away". |
| 4 | Ask | Fixed hours vs real daylight (see Ask B). Either way the cave claim is dropped. |
| 5 | Fix | Ticker runs from the client mod system independent of the HUD; HUD and Pin Tab read a shared reminding source. New scenario: closed or empty HUD still reminds. Verified `HudScribePins.cs:114`. |
| 6 | Fix | Add `ScribeDateRules.ShouldFireReminder` in Core comparing stored dates (not clamped); define one `IsReminding` input struct. Scenarios for A→B→A (no refire unless B was reached) and date moved earlier into the past. |
| 7 | Fix | Add scenario: chat off still marks; chat turned on later writes nothing for old dates; the login summary with chat off marks silently. |
| 8 | Fix | State the open Pin Tab does not update live (matches the main spec); HUD rebuild trigger is "reminding set changed"; task 3.2 names the call sites. |
| 9 | Fix | Add scenario: a pending-completion HUD row shows the checked chip and does not start a reminder. |
| 10 | Fix | Reword to "while the conditions hold"; add scenarios for a lowered days-ahead, backward time, month/year boundary, hours-per-day other than 24. |
| 11 | Fix | Any tick that newly reminds more than one pin writes one summary line (same machinery as login). The single-pin mid-session case follows Ask A. |
| 12 | Fix | Task 1.5 regenerates all pin golden hex constants, states the read order, keeps `PriorPinVersion`; design adds that an older client rejects a v11 push. |
| 13 | Fix | Write the justification into the design: the guard is its own roadmap item and this build is not released until the roadmap is worked through, so the guard can land before release. |
| 14 | Fix | Use "Mod Behavior", `NumericField` and `Dropdown`, wire `Normalized()`, add the unknown-value scenario, add the three to the player-pins preferences requirement. The "no stepper" claim is false (`NumericField` exists). |
| 15 | Fix | Count-aware away line (one/other keys), list all keys in task 3.4, correct the proposal count. |
| 16 | Fix | One sentence in each delta. |
| 17 | Fix | Add a "surfaces that do not recolour" note to the design; "due-today colour". |
| 18 | Fix | Task 4.1 becomes verify only. |
| 19 | Contest | Pre-existing stale text in a main spec, outside this change. |

## Ask items
- **A.** A pin that is already due the moment it is pinned or dated (or after the v11 upgrade): mark silently with no chat line (recommended), or write one line?
- **B.** Dawn and dusk: fixed fractions of the day (6/24 and 18/24, same for everyone, testable, recommended), or real daylight at the player's position (needs a sampling scan and varies)?

## Resolution (round 1)
- Ask A: already-due pins record silently (no chat line), including at upgrade; the server pre-records dates of today or earlier on the first v11 load.
- Ask B: fixed fractions of the day; no daylight sampling.
- Finding 14 (partly contested): the main `player-pins` preferences requirement says "including at least" and needs no change; the settings-tab delta now names Mod Behavior, `NumericField` and the unknown-value scenario.
- All Fix items applied to proposal, design, specs and tasks; `openspec validate --strict` passes. Findings 19 and 13's guard sequencing are recorded as accepted trade-offs.


---

# Review: add-date-reminders   (2026-11-17, round 2)

Four fresh reviewers (comprehension, spec critic, design critic, readiness). Counts: 1 Blocker, 17 Major, 10 Nit
(28 distinct findings after deduplication, from 57 raw). Code claims checked before triage: `ScribePinCodec` is v10
with progressive reads and has no `PriorPinVersion` or `ApplyPinMigrations` (false claim in the change; those names
appear only in the main codec-migration spec); `IGameCalendar.HoursPerDay` and `HourOfDay` are `float`;
`ScribeWorldCalendar` has no hour accessor; `DatedPinListHex` is derived by splicing `PinListHex[..^2]`;
`MaxPinsPerPlayer = 500`; `TryDeserializeStore` returns no version.

## Paraphrase (from the comprehension reviewer, verbatim)

Pinned, dated, unchecked tasks gain a "reminding" state once their reminder moment arrives (the date minus "Remind days ahead", at a fixed fraction of the world's day: dawn 1/4, noon 1/2, dusk 3/4, or midnight). While a pin is reminding, its chip on the HUD and the Pin Tab uses the existing due-today colour. The chip text is unchanged. Players also get three client-local settings: Chat reminders (off by default), Reminder time, and Remind days ahead (0..7). With chat reminders on, a pin that starts reminding writes one chat line. On login, pins that came due while the player was away produce one "while you were away" line. Pins that are already due when pinned, dated, or upgraded are recorded silently. Under the hood, a client-side 1-second ticker evaluates every pin, independent of the HUD. It tells the server which date it reminded for through a new `ScribeMarkRemindedMessage`. The server stores that as `RemindedDate` on the player's pin, which bumps the pin codec from v10 to v11. A pre-v11 store is also backfilled on its first load.

Paraphrase mismatches: none material.

## Findings

| # | Severity | Where | Finding | Raised by |
|---|---|---|---|---|
| 1 | Blocker | delta codec-migration | The delta ADDS a pin-store requirement while the main spec's existing pin-store requirement says versions through 10 are read and a blob newer than 10 is rejected. After archive both stand and contradict (a v11 blob "rejected"). | Design critic |
| 2 | Major | design "Migration Plan", task 1.5; main codec-migration | The change cites `PriorPinVersion` and a migration step "per the existing scaffold"; neither exists in `ScribePinCodec` (progressive `version >= N` reads, `MinPinVersion = 1`). The main spec also still states the scaffold and "pin codec current is v5". | Readiness, Comprehension |
| 3 | Major | design "When it fires", tasks 3.1 | The ticker rule ("newly seen is silent, seen-not-reminding then reminding announces") contradicts the stated scenario that dating or re-dating a pin to a past date is silent: such a pin was seen not reminding. Previous-tick map key undefined. Same for uncheck of an overdue task, and for a pin already recorded on date A re-dated to past date B. | Design critic, Readiness, Comprehension, Spec critic |
| 4 | Major | settings; design | Raising Remind days ahead or changing Reminder time flips pins from not reminding to reminding with no date change. Whether chat announces is unspecified. | Readiness, Spec critic |
| 5 | Major | pinned-task-hud "Pending completion"; design "ticker belongs to the mod system" | The HUD's checked-in-undo-window state is HUD-local; the mod-system ticker reads the snapshot and cannot see it, so it would write a chat line the HUD spec says is not written. "One shared source" claim is not backed by a named accessor. Starts-reminding-during-the-window-then-undone is unspecified. | Readiness, Comprehension, Spec critic |
| 6 | Major | design "Upgrade backlog", task 2.3, player-pins "Upgrade" | (a) The loader exposes no blob version, so "first load of a pre-v11 store" cannot be detected and no task adds that plumbing; (b) it records pins dated "today or earlier", which silences a pin dated today whose reminder moment has not come; (c) the server's calendar may not be valid at `OnSaveGameLoaded`; (d) "the upgrade announces nothing" is false when a player's client-local days-ahead is above 0; (e) idempotence if loaded twice before a save. | Design critic, Readiness, Comprehension, Spec critic |
| 7 | Major | spec pinned-task-tab "Open tab does not update"; design "Chip colour only" | The server re-sends the pin list after each recorded reminder, which re-renders an open Pin Tab, so the tab recolours; the main pinned-task-tab spec already says the tab reflects refreshed snapshots. The design's "as its main spec already says" is false. | Spec critic |
| 8 | Major | tasks 2.1/2.2/3.1 | One `ScribeMarkRemindedMessage` per pin and one full pin-list re-send per record: a join or time skip with N pins is N messages and N pushes of up to 500 pins, each firing `MyPinsChanged`. | Design critic, Readiness, Comprehension, Spec critic |
| 9 | Major | design "Reminding is a pure function", task 3.1 | `hourOfDay`/`hoursPerDay` have no stated source or type (`float` in the API, no accessor in `ScribeWorldCalendar`); day and hour must come from one sample per tick; return type of `ReminderHour` unstated. | Readiness, Comprehension, Design critic |
| 10 | Major | design "When it fires" | The join report (report every unrecorded reminding pin on the first evaluation) and the newly-seen silent rule conflict on the first tick; empty first list unspecified. The "while you were away" wording is also wrong when the reminder began while the player was online but the list arrived late. | Comprehension, Spec critic |
| 11 | Major | spec "A pin SHALL NOT cause a second line for the same stored date"; player-pins "Date changes" | A to B to A after both reminded fires A again (one recorded date); a refused record re-announces after relog and on A-B-A. The requirement sentence is stronger than the mechanism. | Comprehension, Spec critic |
| 12 | Major | delta settings-tab, scribe-locales | The delta adds a requirement while the main "Settings are grouped" and "Each preference maps to a labeled control" requirements stay unchanged; the locale delta is missing though 14 keys in 13 locales change. | Comprehension |
| 13 | Major | spec date-reminders | "Already due" is not defined (pinned tomorrow after noon with days-ahead 1 is silent; before noon it announces at noon). | Comprehension |
| 14 | Major | tasks 3.1, Tests | The most intricate logic (join vs tick, silent vs announce, count line, session set, refused record) lives in the mod ticker with no automated test. | Readiness, Spec critic |
| 15 | Major | spec first requirement | Only checked, orphaned and undated pins are listed as not reminding; non-Task kinds (a dated note, tracker, link) are in the design but not the spec, and `ScribeReminderInput.completable` is not tied to `Kind == Task`. | Spec critic, Readiness (nit) |
| 16 | Major | deltas pinned-task-hud, pinned-task-tab, player-pins | The ADDED requirements change behavior the main specs define (chip colour by status only, HUD rebuild rules, snapshot contents). They should MODIFY, or state precedence. The player-pins requirement bundles four behaviors. | Design critic, Spec critic |
| 17 | Major | proposal/user surprise | With defaults (days-ahead 0, chat off) a reminding chip already has the due-today colour, so default users see no change, while the server still writes a record for every due pin (store churn and the v11 downgrade hazard). Not acknowledged. | Design critic |
| 18 | Major | design Decisions | Reminding is a colour-only cue; no check that the colours are distinguishable for colour-blind players; reminding upcoming chips read "in 2 days" in the due colour. | Design critic |
| 19 | Major | tasks 3.4 | "One" and "other" plural forms for the away line; several of the 13 locales have more plural categories and no plural mechanism was found in the locales spec; key list not enumerated. | Design critic, Readiness, Comprehension, Spec critic |
| 20 | Major | task 1.5, `StoreCodecGoldenBytesTests` | `DatedPinListHex = PinListHex[..^2] + "01030000000519"`: once v11 appends `hasRemindedDate` that splice no longer yields a valid blob; same for `PinStoreHex`. "Regenerate" is not enough. | Readiness |
| 21 | Nit | task 1.2 | Reminder date for an early date minus up to 7 days gives a negative ordinal; compare on ordinals and add a test. | Design critic, Spec critic |
| 22 | Nit | spec "Chat reminders" | Chat line content, length cap and escaping of player-authored task text are unspecified (VTML). | Readiness, Spec critic |
| 23 | Nit | tasks 3.3 | Names `NumericField`; the settings file uses `IntField`/`HuggingCheckbox` and a `-help` key pattern. | Readiness |
| 24 | Nit | tasks 4.3 | No playtest item for "Reminder starts while the HUD is open" or "Live change"; "HUD row heights do not change" has no check. | Readiness |
| 25 | Nit | design Risks | "This build is not released until the roadmap is worked through" is a scheduling assumption, not a mitigation. | Design critic, Comprehension |
| 26 | Nit | tasks 4.1 | "Confirm 4b/5b" is unclear while the roadmap is modified in the working tree. | Design critic, Comprehension |
| 27 | Nit | spec "Several at once" | State that the count line is only used for two or more; a dated Text note scenario; the shared accessor (`ScribeReminderState`) is unnamed. | Comprehension |
| 28 | Nit | design | A pin refused by the server re-announces after relog (merged into 11); orphaned or unpinned pin re-pin records silently, with no spec scenario or Atlas task. | Design critic, Readiness |

## Triage

| # | Verdict | Reason / proposed fix |
|---|---|---|
| 1 | Fix | Replace the ADDED pin-store requirement with a MODIFIED one carrying the full main text updated to "through 11"; keep every existing scenario name. |
| 2 | Fix | Task 1.5 uses the real pattern: `PinVersion = 11`, a `version >= 11` block after the date block, update the type summary. Drop `PriorPinVersion`/`ApplyPinMigrations` from design and spec. The stale main scaffold requirement: add a MODIFIED delta that removes the false claim or REMOVED with reason; decide on reading it during edit. |
| 3 | Fix | Design: key the previous-tick map by (docId, taskId, date); a change of key is "newly seen". Write the tick as an explicit table of (previous state, current state, recorded date) to {silent record, announce, nothing}; unchecking an overdue task is silent too; add the A to B to A and the date-moved-to-past cases to the planner's tests. |
| 4 | Ask | Options: (a) a settings change never announces: pins that start reminding because of a setting record silently; (b) a settings change announces like a time crossing. Recommend (a): changing a setting should not produce a burst of chat lines. |
| 5 | Ask | Options: (a) reword the specs so the undo window only affects the chip colour and the chat line still fires (rare: checking within seconds of the moment); (b) the ticker reads a shared pending-completion set, so a row in the window waits, and an undone row announces when the window ends. Recommend (a): simpler, the line is harmless, and it keeps the ticker independent of the HUD. |
| 6 | Ask | The mechanism fixes are mechanical (plumb the loaded blob version out of the codec, lazy run on the first client-independent tick after the calendar is ready, idempotent by the version flag). The rule is the user's call: (a) record only dates strictly before today, so a pin due today before its moment still reminds on its own, and a pin due today already past its moment may announce once at join; (b) record while evaluating `IsReminding` at default settings (needs the hour at load; calendar readiness unverified). Either way reword "announces nothing" to "announces nothing for dates already passed under default settings". Recommend (a). |
| 7 | Fix | Accept that an open Pin Tab recolours when the pin re-send lands (the pin is reminding at that moment anyway); drop the "keeps its colour until the tab next builds" scenario and state the interaction with the main spec's refresh rule. |
| 8 | Fix | One batched `ScribeMarkRemindedMessage` carrying a list of (docId, taskId, date); the server records all and re-sends the pin list once; client sent-set keyed (docId, taskId). |
| 9 | Fix | Design/tasks 3.1: use `double` for both, name `capi.World.Calendar.HourOfDay`/`HoursPerDay`, take one sample of `TotalDays` and hour per tick, state `ReminderHour` returns a double, hour 0 for midnight. |
| 10 | Fix | State that on the first evaluation only, unrecorded reminding pins are reported (join line, neutral wording: "Due while you were away or before the list loaded" worded per lang); the silent rule applies to later ticks; an empty first list means nothing to report and the server always sends a list. |
| 11 | Fix | Narrow the requirement to "once per recorded date and session", state that A-B-A with both reminded fires A again, and that a refused or lost record repeats the line after relog. |
| 12 | Fix | MODIFY the main settings-tab requirements (sections list, control types) with full text; add a scribe-locales MODIFIED delta, or state that the locale check covers it, decided on reading the main spec. |
| 13 | Fix | Define "already due" as "reminding at first sight" with a scenario for each side of the moment. |
| 14 | Fix | Add a pure Core planner (`ScribeReminderPlanner.Plan(previous, current, sentKeys, isFirstEvaluation, chatOn)` returning record keys, announce keys, line kind and count) and unit tests for the cases in 3, 4, 10, 11; task 3.1 only wires it. Name the shared state accessor (`ScribeReminderState`) used by HUD, Pin Tab and tick. |
| 15 | Fix | Add non-Task kinds to the requirement text, define `completable` as `Kind == Task`, add a dated note scenario. |
| 16 | Fix | Convert the pinned-task-hud, pinned-task-tab and player-pins deltas to MODIFIED with full text; split the player-pins requirement into record message, refusal and retention, upgrade. |
| 17 | Ask | Default users see no change in colour (days-ahead 0 and chat off) and the server still records every due pin. Options: (a) accept and say so in the proposal (the feature pays off when chat or days-ahead is on); (b) record only while Chat reminders is on (a later switch-on then announces nothing already recorded... but would announce past ones); (c) drop recording until chat has been enabled. Recommend (a). |
| 18 | Fix | Record the colour-only decision as accepted with a tracked follow-up under Later in the roadmap (a non-colour cue); no change to this change's behavior. |
| 19 | Fix | Phrase the away and count lines number-neutrally, or cite the project's plural convention after checking `scribe-locales`; enumerate the 14 keys in 3.4. |
| 20 | Fix | Task 1.5: change the golden derivation (new splice for `DatedPinListHex` and `PinStoreHex`) and add a golden hex for a pin with a recorded date. |
| 21 | Fix | Compare on ordinals; clamp negatives to "never earlier than the world's first day"; add a unit test. |
| 22 | Fix | Spec the chat line (reuse `ScribeDateChipText` status), cap the task text at 60 characters with an ellipsis, escape `<`; verify chat markup handling at implementation. |
| 23 | Fix | Name `IntField`, `HuggingCheckbox` and the `settings-<name>` plus `-help` key pattern. |
| 24 | Fix | Add playtest items for the two scenarios; drop the row-height check or tie it to a playtest item. |
| 25 | Fix | Replace the sentence with a gate task: release is blocked until the downgrade guard lands (roadmap Later item becomes a gate). |
| 26 | Fix | The roadmap edit (row 5b, Repeats section) is intended and part of this session's uncommitted work; reword 4.1 to "verify". |
| 27, 28 | Fix | Count line only for two or more; add the dated-note and re-pin scenarios and an Atlas task. |

## Items for the user (Ask)
1. Settings changes: announce or record silently (finding 4).
2. HUD undo window versus the chat line (finding 5).
3. Upgrade backfill rule (finding 6).
4. Default-user invisibility and record churn (finding 17).

## Resolution (2026-11-17)

User answers to the Ask items: a setting change records silently; the HUD undo window affects only the chip, and the chat line still fires; the upgrade pass records only dates strictly before today; default users seeing no change is accepted and stated in the proposal.

- **Finding 1 is contested and dropped.** The main requirement the design critic quoted ("accept versions 1 through 10, and a blob newer than version 10 SHALL be rejected") is "The assignment store codec carries an optional due date", not a pin store requirement. No main spec states the pin store's current version, so the delta's ADDED requirement stands. The real stale text, found while checking it, is the "Pin codec migration scaffold is in place" requirement (it claims `PriorPinVersion` and `ApplyPinMigrations` exist), which the delta now MODIFIES to describe the progressive-read pattern the code uses (finding 2).
- All other findings were applied to the proposal, design, specs and tasks as triaged; Asks per the answers above. Findings 7 (Pin Tab recolours on the pin push) and 8 to 14 of the table follow the Fix verdicts. Deltas for `pinned-task-hud` and `pinned-task-tab` were kept as ADDED with an explicit precedence sentence rather than converted to MODIFIED, because the contradicting sentence in each main requirement is one clause; the settings-tab sections requirement is MODIFIED with its full text.
- `openspec validate add-date-reminders --strict` passes. This is the one allowed re-review round; remaining concerns are accepted trade-offs: a chat line can fire for a row in its undo window, most players see no visible change at defaults, colour is the only cue (roadmap Later item added), and the upgrade pass may announce a pin dated today once.
