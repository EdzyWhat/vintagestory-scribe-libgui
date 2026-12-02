## 1. Calendar list row

- [x] 1.1 Make a checked task's line in a month day box cover only its text (`ScribeCalendarDayTask`), as in the `calendar-row-interactions` scenarios. Verify in game with a one-character task and a long task.
- [x] 1.2 Change `ScribeRowMenuHost` so a press carries its row's surface and the open menu, picker and Custom window follow that surface's mount, not the newest entry for the `TaskId`. Update `Open`, the follow and close-on-vanish paths and the anchor class. Verify in game: right-click a list task whose day shows in the grid (menu at the click), right-click the grid line (menu at the line), scroll the list with the menu open, and open the menu on other surfaces (Lectern, Pin Tab, HUD) unchanged.

## 2. Follow the Completion Policy

- [x] 2.1 Remove `DeleteBecomesSink`, its effective-policy mapping and the Calendar's `HostPolicy` override; update every caller. Remove or rewrite the tests in `ScribeCalendarTests` that assert it, and the Atlas scenarios that expect a Delete-policy Calendar completion to stay.
- [x] 2.2 Edit the `add-calendar-block` delta spec: remove the requirement "Completing a task on a Calendar never deletes it" and its scenarios, and tick its section 3 tasks as superseded with a note pointing here.

## 3. Wording

- [x] 3.1 Update `en.json`: the five date status keys and `calendar-filter-overdue`, add `scribe-datechip-short`, and change `reminder-count-line` to "Tasks set for today: {0}", per design D4. Leave every other reminder key unchanged.
- [x] 3.2 Let the HUD chip use the short template and keep the long one everywhere else (`ScribeDateChipText`, `ScribeDateChip`, `HudPinsContent`); Core tests for both forms, including a checked task. Verify in game: a dated task reads "Set for today · <date>" in a Notebook and on the Pin Tab and "Set for today" on the HUD, and the task text itself is unchanged.
- [x] 3.3 Update the same keys in the 12 other locale files, including the short template and `reminder-count-line`, and run `build/check-locales.py`. Verify no "due" or "overdue" word remains in the chip, filter and count-line keys for any locale.
- [x] 3.4 Grep `src/` for code or comments that quote the old chip strings and update them; keep internal status names unchanged.
- [x] 3.5 Edit the `add-calendar-block` and `add-link-tracker-dates` delta specs to quote the new chip and filter wording.
- [x] 3.6 Confirm `ScribePlayerSettings.ChatReminders` still defaults to off and add a Core test that pins it.

## 4. Docs and verification

- [x] 4.1 Update `docs/calendar-roadmap.md` and `CHANGELOG.md` (Changed: gentler date wording, Calendar follows the Completion Policy; Fixed: Calendar list strike-through and right-click anchor).
- [x] 4.2 Update TESTING.md: retire or rewrite the "complete under Delete" items (`00000182` to `00000185`), refresh any item quoting "Due today" or "Overdue", and add items for the new wording, strike-through and right-click anchor.
- [x] 4.3 Core and Mod builds, the Core suite and the Atlas suite pass; run restage.
