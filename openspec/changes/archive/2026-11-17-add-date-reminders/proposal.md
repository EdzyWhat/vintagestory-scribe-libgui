## Why

Dated pins show a chip, but nothing tells a player when a task comes due unless the HUD happens to be in view. This is roadmap change 4b; it adds reminders before the calendar block (change 5) builds on dated tasks. Repeats are a separate change (`add-repeat-cadences`, roadmap 5b).

## What Changes

- **Reminders.** A pinned, dated, unchecked task enters a *reminding* state once its reminder moment is reached: the date minus "remind days ahead", at the chosen time of day. A reminding pin's HUD and Pin Tab chip uses the due-today colour (the text still says "in 2 days" or "Overdue (3 days)"). A checked task never reminds. A dated assigned pin reminds like any dated pin. With the defaults (Remind days ahead 0, chat off) the reminding colour equals the colour a due-today chip already has, so most players see no change until they turn chat reminders on or raise Remind days ahead; the server still records a date for each pin that reminds, which keeps chat reminders correct if they are turned on later.
- **Chat reminders (opt-in).** When a pin starts reminding as time passes, one chat line names the task. It fires once per date. On login, everything that came due while the player was away is one "while you were away" line. A task that is already due the moment it is pinned, dated or unchecked, a pin that starts reminding because a setting changed, and every pin whose date had already passed at upgrade, reminds silently.
- **Fixed reminder hours.** Dawn, noon, dusk and midnight are fixed fractions of the world's day (6/24, 12/24, 18/24 and 0), not real daylight.
- **Reminder Settings.** Three new client-local settings: Chat reminders (off by default), Reminder time (dawn default, noon, dusk, midnight) and Remind days ahead (0 to 7, default 0).
- **Remembering a reminder.** The pin snapshot gains the date it last reminded for, so a reminder fires once per date, survives a relog and refires when the date changes. This bumps the pin store to v11.
- No change to the date chip text, to who may edit a date, or to how repeating tasks behave.

## Capabilities

### New Capabilities
- `date-reminders`: when a pin is reminding, the reminder moment, chat reminders, the login summary and once-per-date firing.

### Modified Capabilities
- `settings-tab`: adds the three reminder preferences and lists them in the Mod Behavior section.
- `player-pins`: the snapshot carries the date it last reminded for; reminders are recorded in a batch; the upgrade pass.
- `pinned-task-hud`: a reminding pin's chip uses the due-today colour (stated as overriding the status-only colour rule).
- `pinned-task-tab`: the same on the Pin Tab, and an open tab recolours when the server's pin push arrives.
- `codec-migration`: pin store v10 to v11, and the pin scaffold requirement corrected to the real progressive-read pattern.

## Impact

- Core: `ScribePlayerSettings` (3 settings), `ScribePinnedRef` and `ScribePinCodec` (v11, loaded version exposed), `ScribeDateRules` (reminding rule and reminder hour), a pure `ScribeReminderPlanner` for the ticker's decisions.
- Mod: HUD and Pin Tab chip colour, a client reminder ticker (independent of the HUD) with a chat line, one batched "mark reminded" message, an upgrade pass in the pin store, `ScribeSettingsContent`.
- Lang: 13 new keys in 13 locales (`build/check-locales.py`).
- Tests: Core rules, planner and codec golden bytes; Atlas scenarios for the pin store (record, per-player, preserved, refused, upgrade).
- Downgrade: a pin store written as v11 is unreadable by older builds (same hazard as the roadmap's "store downgrade safety" item, which becomes a release gate for this change).
