## Context

`ScribeDateRules.CanCarryDate` is the single gate for "this kind can carry a date": it decides menu entries (`IsDatable`), chip display (`ShowsDate`), the Calendar month, year and filter views, the face marks, pin chips and reminders (`PinShowsDate`, `PinCanDate`, the reminder input) and what an assignment sends. It names Task, Tracker and Link. The codecs store a date on any kind, so a Craft's date persists with no format change. `TryAddDatedBlocks` (the Calendar day add) sets the date only on blocks that pass `CanCarryDate`, which is why a Craft stays undated today and its ingredient Trackers take the day.

## Goals / Non-Goals

**Goals:** make the Craft row datable everywhere dated tasks work; date the Craft, not its ingredients, on a Calendar day add.

**Non-Goals:** repeating a Craft; dating through assignments beyond what Trackers and Links already do; changing how ingredients are generated or reconciled; Quest objectives and notes stay undatable.

## Decisions

**D1. Add Craft to `CanCarryDate`.** One edit makes the menu, chip, Calendar, face, pin and reminder paths accept a Craft, because they all ask this predicate. `CanRepeat` stays Task-only, so no Repeat entry appears. A Craft is already completable, so its status uses the same classification as a Tracker.

**D2. The day add dates the Craft row.** In `TryAddDatedBlocks` the date goes on the Craft parent and not on its depth-1 ingredient Trackers. The ingredient rule is expressed by depth: only the depth-0 block of the batch takes the date. A plain Tracker or Link added on a day is depth 0 and still takes it. Alternative considered: date both. Rejected: the shopping list would crowd the Calendar with one entry per ingredient, which is the reverse of what the player asked for.

**D3. Hand-dated ingredients are already safe.** Reconcile matches ingredient rows by item and keeps their other fields, as the existing "a Craft's ingredient Tracker's date survives a reconcile" check covers. This change only adds a test.

**D4. Edit the siblings in place.** `add-calendar-typed-create` carries the requirement that a Craft day add dates its ingredients, and `add-link-tracker-dates` states that crafts never carry a date and has an Atlas task that refuses one. Neither is archived, so both are edited before they archive; `craft-task-dating` states the final behavior.

## Risks / Trade-offs

- **A date on a Craft with many ingredients may read oddly on the HUD** (the row is long). Mitigation: the chip is the same size and wrapping as for a Tracker.
- **Assignment staging of a Craft:** a Craft that is staged sends its due date through `DueDateToSend`, which now returns it. Mitigation: a Core test pins this, and the Atlas scenario in `add-link-tracker-dates` is extended to cover it.
- **Existing documents:** none carry a date on a Craft, so nothing changes on load.

## Migration Plan

Ship with the Calendar before its first release. No save-format change.
