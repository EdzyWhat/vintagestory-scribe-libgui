## Why

Playtesting the Calendar turned up three rough edges and one tone problem. A checked task's line in a month day box is struck through across the whole box, not just its text. Right-clicking a list task opens the row menu away from the click, as if it were anchored to the same task in the month grid. The Calendar's "completing never deletes" rule makes it the one host that ignores the player's Completion Policy, which the player does not want. And the date wording ("Due today", "Overdue") reads as pressure for something that is only a plan.

This lands before `add-calendar-block` and `add-link-tracker-dates` archive, so their delta specs can be corrected in place and the archived specs describe the final behavior.

## What Changes

- The strike-through on a checked task's line in a month day box covers only its text, not the full box width.
- The row menu opened from a Calendar list task anchors to the click and to the list row, never to the same task's line in the month grid.
- **BREAKING (unreleased Calendar behavior):** the Calendar follows the Completion Policy like every other host. Delete deletes. `DeleteBecomesSink`, its Calendar-only mapping and the "never deletes" requirement are removed.
- Date wording becomes gentler: "Due today" becomes "Set for today", upcoming reads "In N days", an unchecked past date reads "Still open (N days)", and the Overdue filter pill becomes "Still open". The same keys are updated in `en.json` and the 12 other locales.
- A date chip is two parts, the status ("when") and the day. Scribe interfaces show both ("Set for today · 1 May, Year 1"); the HUD shows the status alone ("Set for today"). A checked task shows just its date everywhere.
- The wording stays on the date chip beneath the task; it is never added to the task text.
- Reminders are untouched except one line: the count line "Tasks due: N" becomes "Tasks set for today: N". Other chat lines, the help text, timing and colours keep their wording. The Chat reminders setting already defaults to off and stays that way.
- The Pin Tab shows the full two-part chip; only the HUD shows the short one.
- Status names inside the code (`Overdue` and so on) stay as they are; only player-facing strings change.

## Capabilities

### New Capabilities
- `date-status-wording`: the player-facing words for a date's status (chip and Calendar filter pill) and the long and short chip forms, so the tone is defined in one place instead of in every spec that quotes a string.
- `calendar-row-interactions`: how a checked Calendar list row is struck through and where its row menu anchors.

### Modified Capabilities
<!-- None in the main specs. The Calendar and Link/Tracker date specs still live in unarchived changes, so their quoted strings and the "never deletes" requirement are edited in those changes' own delta specs (see tasks). -->

## Impact

- `src/Mod`: the month-grid day task line (strike-through), `ScribeRowMenuHost` mount lookup and `ScribeCalendarContent` (menu anchor), `BlockEntityScribeCalendar.HostPolicy`, the date-status text helpers and the HUD chip.
- `src/Core`: `ScribeDocumentPolicy.DeleteBecomesSink` and its effective-policy mapping removed, with their tests in `ScribeCalendarTests`.
- Lang: `scribe-datestatus-*`, `calendar-filter-overdue` and a new short-chip template key and `reminder-count-line` in 13 locale files; the 12 translations need native review.
- Docs and tests: `docs/calendar-roadmap.md`, `CHANGELOG.md`, and the TESTING.md items that quote the old words or test "completing never deletes".
- Sibling changes edited before archive: `add-calendar-block` (remove the "never deletes" requirement and scenarios, filter name, chip wording) and `add-link-tracker-dates` (chip wording).
