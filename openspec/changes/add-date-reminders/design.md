## Context

Dated tasks, the date chip, the HUD and Pin Tab chips, and the repeat flag already exist. Chips always show the status, but nothing marks a pin that needs attention and nothing writes to chat. This change adds that.

Repeats are out of scope: `ScribeDateRules.NextOccurrence` stays uncalled until `add-repeat-cadences`.

Terms: *reminding* means a pin that has reached its reminder moment and is unchecked; *reminder moment* means the date minus Remind days ahead, at the Reminder time of that day; *recorded date* means the date a pin last reminded for (`RemindedDate`); *key* means (docId, taskId, date) of a pin.

## Goals / Non-Goals

**Goals:**
- A pinned dated task visibly changes state when it is time to act, and optionally says so once in chat.
- Reminders fire once per date, survive a relog and cover players who were offline.

**Non-Goals:**
- Exact reminder times or per-task lead time (roadmap "Later").
- Repeats (`add-repeat-cadences`).
- Reminders for unpinned dated tasks. The personal view is the player's pins.
- Sound or toast reminders; chat only.
- Reminders on document rows (Notebook, Lectern, Inbox): only the HUD and Pin Tab chips recolour.
- A cue other than colour. Accepted; a non-colour cue is a tracked later item in the roadmap, because the due-today and upcoming colours are playtest-tuned and not checked for colour-blind players.

## Decisions

- **Reminding is a pure function.** `ScribeDateRules.IsReminding(ScribeReminderInput input, ScribeDate today, double hourOfDay, double hoursPerDay, ScribePlayerSettings settings, IScribeCalendarShape shape)` in Core, where `ScribeReminderInput` holds the pin's date, done state, completable flag (true exactly when the pinned block's kind is Task) and orphaned flag. It is false for undated, orphaned, non-Task and checked pins. The moment is the clamped date's ordinal minus days ahead, compared as ordinals (never converted back to a date; an ordinal before the world's first day simply means the moment is already past), and on the moment's day the hour of day must have reached the reminder hour. It ignores `RemindedDate`. A second pure rule, `ScribeDateRules.ShouldFireReminder(bool reminding, ScribeDate date, ScribeDate? remindedDate)`, is true when reminding and the recorded date is not equal to the stored date (stored day, not clamped, so a days-per-month change cannot alter equality). Both are unit-tested without the game.

- **The hour comes from the world calendar, sampled once.** `hourOfDay` and `hoursPerDay` are `double`, read from `capi.World.Calendar.HourOfDay` and `HoursPerDay` (both `float` in the API) together with `TotalDays` in one place per tick, so day and hour cannot disagree across midnight. A small helper next to `ScribeWorldCalendar.Today` returns the pair. Midnight's moment is the start of its reminder day.

- **Fixed reminder hours.** `ScribeDateRules.ReminderHour(time, hoursPerDay)` returns a `double`: midnight 0, dawn a quarter, noon a half, dusk three quarters of the world's hours per day. Decided with the user: no daylight sampling. The game's `GetDayLightStrength(x, z)` returns only the current brightness, so a real dawn would need a scan through the day and would vary with season; fixed fractions are the same for everyone and testable.

- **Chip colour only; text unchanged.** The chip text already carries the status, and the roadmap's "steady text, not blinking" rule stands. Reminding recolours an *upcoming* chip with the existing due-today colour. No new colours, no new lang strings for the chip. The call sites that gain a "reminding" input are `ScribeRowChips.For` users in `ScribeDialogBase.PinTab.cs` (`BuildPinChip`) and `HudPinsContent`. The HUD, the Pin Tab and the ticker read one client-side state object (`ScribeReminderState`), which the ticker fills each second with the set of reminding keys; the HUD rebuilds when that set changes. The server re-sends the player's pins after a record, which rebuilds an open Pin Tab, so an open Pin Tab recolours when the push lands; that also matches the main spec's rule that the Pin Tab reflects a refreshed snapshot. Alternative: a "Reminder" prefix on the chip. Rejected: more text on a space-limited HUD row and a new key in 13 locales for no information the status does not give. The HUD's completion undo window affects only its chip (the row shows its checked form, not reminding); it does not delay or suppress a chat line, because the ticker works from the pin snapshot and a reminder moment falling inside an undo window is rare and harmless.

- **The client evaluates; the server remembers.** The roadmap says reminders are computed on the client from the pin snapshot, which stays true. But "once per date" and the login summary need memory that survives relogs and is per world, and the client config is shared across worlds. So the pin snapshot gains `RemindedDate` (`ScribeDate?`) in pin codec v11. The client sends one `ScribeMarkRemindedMessage` per tick carrying a list of (docId, taskId, year, month, day) entries. The server stores each on that player's pin only, requires the date to equal the pin's current date, skips a no-op write, marks the store dirty and re-sends the player's pins once for the whole message (not once per entry; a join with many reminding pins is one message and one push). Alternative: a client-side file keyed by world. Rejected: lost when the player changes machine and shared across worlds with the same name.

- **The decision table is a pure planner.** `ScribeReminderPlanner.Plan(current, previous, sentKeys, isFirstEvaluation, settingsStamp, chatOn)` in Core takes the pins' inputs, the previous tick's map and returns the keys to record, the keys to announce, and the line kind and count. `previous` maps a key to (reminding, done, settingsStamp) from the last tick; `settingsStamp` is a value that changes when Remind days ahead or Reminder time changes. For each pin that is reminding and for which `ShouldFireReminder` is true:

  | Situation | Action |
  |---|---|
  | First evaluation after the session's first pin list | report (one away line, chat on only) and record |
  | Key not in `previous` (newly pinned, newly dated, date changed, orphan resolved) | record silently |
  | Key in `previous` but its done state or `settingsStamp` differs (unchecked, or a setting changed) | record silently |
  | Key in `previous`, same done and settings, was not reminding, now reminding (time passed) | announce (chat on), record |
  | Key already in the session `sentKeys` | nothing |

  Announced pins in one tick: one line, or one count line for two or more. The ticker only wires the planner to the game: samples the calendar and settings, sends the batched message, writes chat and fills `ScribeReminderState`. This keeps the intricate logic unit-testable (Core never references the game).

- **The client never repeats itself.** `sentKeys` is a session set of (docId, taskId, date) keys the client has already recorded or announced; a key stays until its pin disappears, so a slow, lost or refused record cannot repeat the line within the session. After a relog the recorded date alone decides, so a refused or lost record, or a pin that reminded for A, then for B, then is set back to A, may write a line again. Accepted.

- **The ticker belongs to the mod system, not the HUD.** The existing HUD tick returns early when the HUD is closed, so reminders cannot hang off it. A client-side tick registered at world join runs the planner once per second over `MyPins`. Pins beyond the HUD row limit remind like any other. The first evaluation after the first pin list of the session arrives is the join report; the server always sends a list (empty when the player has no pins), and an empty first list reports nothing.

- **Upgrade backlog.** Existing pins load with no recorded date. The pin codec reports the version it read; the store keeps a "loaded from an older version" flag. When the server's world calendar is available (the first game tick if it is not at load; confirmed at implementation), the store records, for every dated pin whose clamped date is strictly before today, that date, then clears the flag, so the pass runs once. Pins dated today or later are not recorded: a pin dated today still reminds at its own time, and a pin dated today whose time has already passed may announce once on the first login if chat is on. Upgrade announces nothing for dates already passed under any setting. Future dates inside a player's client-local Remind days ahead window may announce as well; the server cannot know that setting.

- **Settings are client-local.** The three preferences are properties on `ScribePlayerSettings`, with defaults when absent from JSON, `NormalizeReminderTime` and `NormalizeRemindDaysAhead` (clamp 0..7) wired into `Normalized()` like the other numeric settings, and controls in the Mod Behavior section (`BuildModBehaviorSection`) using `Dropdown`, `IntField` and `HuggingCheckbox`, the widgets the file already uses. Label keys follow `settings-<name>` with a matching `-help` key. A change to Reminder time or Remind days ahead changes `settingsStamp`; pins that start reminding because of it are recorded silently, and a change never clears a recorded date.

- **Chat line.** One line for one pin: the status text (reusing the chip's status wording) and the task text, truncated to 60 characters with an ellipsis and with markup characters escaped. The count line and the away line are number-neutral ("Tasks due: 3", "Due while you were away: 3") so they need no plural forms in any locale.

## Risks / Trade-offs

- [Pin store downgrade] v11 is unreadable by older builds; an older build loads the store empty and its next save replaces every player's pins. The pin pushes to clients carry the same blob, so an older client receiving a v11 list shows no pins. The downgrade-safety guard is its own roadmap item and is a release gate for this change (task 4.5); release notes carry the warning.
- [Reminder time is not real daylight] Dawn and dusk are fixed fractions of the day, so they do not match the sun in the sky. Accepted for predictability.
- [Most players see no change at first] With defaults the reminding colour equals the due-today colour already shown, and chat is off, so the visible change appears only with chat reminders or Remind days ahead. The server still records a date for each reminder. Accepted: the records are small, and recording regardless keeps a later switch-on of chat from replaying old reminders.
- [Colour-only cue] See Non-Goals.
- [Chat spam] Several pins reminding in one tick collapse into one line; pins starting in different ticks write one line each. Accepted.
- [Reminded state for an unpinned task] Unpinning drops the snapshot and its recorded date; re-pinning an already-due task records silently. Accepted.
- [Time jumps] Setting world time backward stops reminding and the pin reminds again on the way forward, but the session set and the recorded date prevent a second line.
- [A reminder in an undo window] A chat line can be written for a row the player has just checked on the HUD and may undo. Accepted.

## Migration Plan

Pin codec v11 with older-blob, newer-blob and golden-byte tests (every existing pin golden hex changes at the version byte; the splice-built dated fixture is rebuilt) and the `docs/CODEC-MIGRATION.md` example. The first load of a pre-v11 store records the dates already passed once the server calendar is available. Rollback is not shipping the build; a downgrade loses the pin store.

## Open Questions

- Whether the server's calendar is ready at `OnSaveGameLoaded`; the design runs the upgrade pass on the first game tick if it is not.
