## Context

See proposal.md for the motivation. Today the "plain Task only" rule lives in six small predicates in `ScribeDateRules` (`IsDatable`, `ShowsDate`, `PinShowsDate`, `PinCanDate`, `DueDateToSend`, and `ScribeReminderInput.For`) plus `ScribePinStore.DatedSnapshot`. Everything else (row menu, chip builders, HUD, Pin Tab, Calendar filters and month bucketing, server set-date) already asks those predicates, so widening them is most of the change. `ScribeDateRules.Classify` already works for any completable block, and the codec, JSON, Scriptorium copy and `PinnedRef.Date` already carry a date for any kind.

## Goals / Non-Goals

**Goals:** Tracker and Link rows can be dated, show a chip, pin and remind, and appear on the Calendar, by changing the predicates once.

**Non-Goals:** repeat for these rows; assigned due dates for these rows; Craft rows; TSV carrying the date; moving the chip's layout for these rows beyond what in-game checking shows is needed.

## Decisions

**D1. One kind predicate, used by every date rule.** Add `ScribeDateRules.CanCarryDate(ScribeBlockKind)` (Task, Tracker, Link) and have `IsDatable`, `ShowsDate`, `PinShowsDate`, `PinCanDate` and the reminder input use it, keeping each rule's other conditions (not an assignment, not orphaned, not accepted assignment). Alternative: widen each predicate separately; rejected because the six copies are how the Task-only rule spread, and one named predicate is the single place a later kind is added.

**D2. Repeat gets its own Task-only predicate.** `ScribeDateRules.CanRepeat(block)` (a plain Task) gates the row menu's repeat entry and `ScribeDocument.TrySetTaskRepeat`, instead of reusing `IsDatable`. This keeps "dated only" true when `add-repeat-cadences` replaces the flag, which already says Trackers and Links never repeat.

**D3. Assignments stay Task-only.** `DueDateToSend` and the batch row's `DueDate()` keep returning a due date for a plain Task only. The cost is that a dated Tracker or Link on the Assignment Desk's Editor tab (which uses the same `IsDatable`) is sent undated, which the existing spec already states for other kinds. Alternative: send the date, which widens the wire row, the staged-row chip, the Inbox, the Task Notice and four requirements for a feature nobody asked for yet. This is a separable follow-up.

**D4. Ingredient trackers of a Craft are not special-cased.** They are Tracker blocks, so they become datable like any Tracker. `ReconcileCraftIngredients` matches them by item and sets counts, so it should leave a date alone; apply verifies that and, if reconcile rewrites a block, preserves the date there rather than hiding the entry.

**D5. Pin snapshot.** `ScribePinStore.DatedSnapshot` returns the date of any datable kind. The snapshot's dirty-check already compares `pin.Date`, so an existing pin of a dated Tracker picks the date up on the next reconcile with no save-format change.

**D6. Calendar needs no code.** `ScribeCalendarFilter`, `ScribeCalendarMonth` and the day-click creation all use `ShowsDate`, so widening it is the whole change there. The month view draws a task's text; a Tracker's text is empty (its label is the item), so the row's display text must be checked in-game and, if needed, taken from the same resolver the list uses.

## Risks / Trade-offs

- **Tracker rows have no text of their own** → the Calendar day box and list show an empty or blank line. Mitigation: use the row's item name via the existing resolver; checked in-game as a task.
- **Chip placement on Tracker and Link rows** (counter and link affordances share the row) → verify in-game on read, editor, Pin Tab and HUD before calling it done.
- **TSV drops the date** of a Tracker or Link (the reference cell is used) → a round trip through TSV loses it, JSON does not. Documented; unchanged.
- **Archive-order drift** with `add-repeat-cadences` on `notebook-task-dating` → reconcile headers on whichever archives second, as before.
- **Old clients and servers:** no new message or field, so mixed versions only differ in whether the menu offers the entry; a server that does not know the rule refuses the set-date.

## Open Questions

- Whether a Link's date should show while the Link is a quest link (a Link that generates objective rows). Defaults to the same chip; revisit if it reads badly.
