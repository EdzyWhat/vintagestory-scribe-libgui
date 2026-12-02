## Why

A Craft task ("craft 5 of item X") cannot carry a date, so adding a Crafting Task on a Calendar day dates the generated ingredient Trackers and leaves the Craft itself undated. Playtesting showed this is backwards: the player is planning the Craft, so the date belongs on the top-level Craft row, and the ingredient shopping list underneath should stay undated.

## What Changes

- A Craft task can carry a date, like a Task, Tracker or Link: it is datable from the row menu (Add or Change date, Clear date), shows the date chip, appears on the Calendar's day and list, marks its day on the Calendar block's face, can be pinned and shows its chip on the Pin Tab and HUD, and reminds like any dated pin.
- A Crafting Task added on a remembered Calendar day is dated that day on the Craft row; its generated ingredient Trackers stay undated. **BREAKING (unreleased Calendar behavior):** this reverses the day-add behavior that dated the ingredients.
- A Craft cannot repeat, and an assigned Craft is not datable by the assignee, exactly as for a Tracker or Link.
- A date on an ingredient Tracker that the player set by hand is still kept when the Craft's ingredients are reconciled.

## Capabilities

### New Capabilities
- `craft-task-dating`: a Craft row can carry, show and be reminded about a date, and a Craft added on a Calendar day is dated on the Craft row.

### Modified Capabilities
<!-- None in the main specs. The requirement that a Craft added on a day dates its ingredients and leaves the Craft undated lives in the unarchived add-calendar-typed-create change, and the "notes, crafts never carry a date" wording lives in the unarchived add-link-tracker-dates change; both are edited in place (see tasks). -->

## Impact

- `src/Core`: `ScribeDateRules.CanCarryDate` (adds Craft), `ScribeDocument.TryAddDatedBlocks`, and the Calendar add path that decides which blocks of a Craft get the date.
- `src/Mod`: nothing structural expected; chips, menu entries, pins, reminders and the Calendar read `CanCarryDate`/`IsDatable`.
- Tests: Core tests for the date rules and the day-add, Atlas scenarios that expect a Craft date to be refused (`add-link-tracker-dates` task 3.2) and the day-add Craft scenario.
- Sibling changes edited before archive: `add-calendar-typed-create` (the Craft day-add requirement and scenario) and `add-link-tracker-dates` (the kinds that can carry a date, its Atlas task 3.2).
- Docs and tests: `docs/calendar-roadmap.md`, `CHANGELOG.md`, TESTING.md (items `000001a5` and the Craft-ingredient reconcile item).
