## Context

See proposal.md for the motivation. Today the "plain Task only" rule lives in small predicates in `ScribeDateRules` (`IsDatable`, `ShowsDate`, `PinShowsDate`, `PinCanDate`, `DueDateToSend`, `ScribeReminderInput.For`, `ShouldReportDateRefusal`) plus `ScribePinStore.DatedSnapshot` and the server's unresolvable-document pin fallback. Everything else (row menu, chip builders, HUD, Pin Tab, Calendar filters and month bucketing, server set-date) asks those predicates, so widening them is most of the change. `ScribeDateRules.Classify` already works for any completable block, and the codec, JSON, Scriptorium copy and `PinnedRef.Date` already carry a date for any kind.

Terms used here: a *datable row* is a Task, Tracker or Link that was not placed by an assignment. A *plain Task* is a Task that was not placed by an assignment. *Display text* is the text a row shows: a Task's text, a Tracker's have/need counter and item name, a Link's label or item name.

## Goals / Non-Goals

**Goals:** Tracker and Link rows can be dated, show a chip, pin and remind (naming themselves by display text), and appear on the Calendar, by changing the predicates once.

**Non-Goals:** repeat for these rows; TSV carrying the date; changing how a Tracker completes; moving the chip's layout beyond what in-game checking shows is needed.

## Decisions

**D1. One kind predicate, used by every date rule.** Add `ScribeDateRules.CanCarryDate(ScribeBlockKind)` (Task, Tracker, Link) and have `IsDatable`, `ShowsDate`, `PinShowsDate`, `PinCanDate` and the reminder input use it, keeping each rule's other conditions (not an assignment, not orphaned, not accepted assignment). Alternative: widen each predicate separately; rejected because the copies are how the Task-only rule spread.

**D2. Repeat gets its own Task-only predicate, used everywhere repeat is decided.** `ScribeDateRules.CanRepeat(block)` (a plain Task) gates: the row menu (`allowRepeat = view != PinTab && block is not null && CanRepeat(block)`, and `RunDateAction`'s RepeatYearly case returns unless `CanRepeat`), `ScribeDocument.TrySetTaskRepeat`, and `NextOccurrence` (a block that is not a plain Task never rolls over, so a stored repeat flag on a Tracker or Link from an imported document stays inert and nothing is rewritten). The server's refusal report takes the operation: `ShouldReportDateRefusal` reports a repeat change when `!CanRepeat`, and a set or clear when `!IsDatable`, the kind check before the no-op check.

**D3. Assignments carry the date of any datable kind.** `DueDateToSend(block)` returns the date of a plain row (a Task, Tracker or Link with no assignment, by `CanCarryDate`), and the batch row's `DueDate()` accepts the same three kinds, so a dated Tracker or Link is sent with its due date whether it was staged from a Notebook or taken from the Desk's own document (whose Editor tab offers the date entries on all three kinds, like any editor). The wire row, the store record and the sealed block already carry year, month and day for any kind, and the recipient's accepted copy takes `record.Date`, so there is no new field or save-format change. The Inbox, Sent History, staged-row and Task Notice chips follow `ShowsDate` and `DueDateToSend`, so they widen with D1. The recipient still cannot re-date an accepted row (`IsDatable` excludes assignments), the repeat flag is never sent, and an accepted assigned row sent on goes out undated. The main requirement headers "A sent Task row carries its due date" and "A sealed Task Notice carries each dated task row's due date" keep their wording so the delta locates them; their bodies say Task, Tracker or Link.

**D4. Craft ingredient Trackers are not special-cased.** They are Trackers, so they are datable like any Tracker, show on the Calendar and can remind. `ReconcileCraftIngredients` only changes target quantities on matched Trackers and does not rewrite the block, so their date survives a reconcile or a batch-size change; the tests say so. Excluding them would need the owning Craft in every predicate, which makes `CanCarryDate` more than a per-kind check.

**D5. Pin snapshot.** `ScribePinStore.DatedSnapshot` returns the date of any datable kind. The server's fallback for an unresolvable document (a Notebook) keeps the client-sent date for any datable kind, not only a Task. The snapshot's dirty-check already compares `pin.Date`, so an existing pin of a dated Tracker picks the date up on the next reconcile with no save-format change.

**D6. Display text is one thing, used by every surface.** A Tracker's text is empty (its label is the item), so any surface that prints a row's text must print the display text instead. Add one Mod helper that returns a block or pin's display text, built on `ScribeItemRef.ResolveDisplay` (item or link name, with the stored code as the fallback so it is never blank) and the have/need counter. The Calendar's day box and list, the reminder chat line, and the Task Notice rows use it. The counter for the reminder line is the carried count when the client can take it (`ScribeTrackerCounter.TryResolveIngredient` and `CountCarried`, as the HUD's own count does), else the pin's last-known `CurrentQuantity`. Reminders run with the HUD hidden, so the line must not depend on the HUD's count engine. The name part is shortened to 60 characters and chat-escaped as the task text is today; the counter is not counted. The "reminders while away" and "several at once" lines state counts only and are unchanged.

**D7. Tracker completion is unchanged.** Reminding, chips, Calendar status and filters follow the stored checked flag, exactly as for a Task. A Tracker whose carried count has reached its target but is unchecked still shows as due or overdue and still reminds until it is checked; whether the Tracker checks itself, or deletes at target, is the player's existing completion setting and is not touched. A Tracker pinned in a shared document whose pin is deleted at target orphans its pin and the reminder stops.

**D8. Archive order with `add-repeat-cadences`.** That change also modifies `notebook-task-dating` ("Date entries in the row menu", the server requirement) and `pinned-task-tab`, and it drops a repeat on a non-Task at read time. It archives first. This change then rebases its four modified requirements onto the cadences wording: this change's definition of a datable row wins, and the cadences repeat rules (read-time drop, the Repeat submenu) win. `CanRepeat` is then the cadences' rule rather than a second copy. "The Repeat yearly entry" header, modified here, is renamed by cadences; use whichever header the first archive left.

**D9. Calendar.** `ScribeCalendarFilter`, `ScribeCalendarMonth` and the day-click creation all use `ShowsDate`, so widening it covers bucketing and filters. The Calendar draws display text (D6). The `ScribeCalendarFilter` doc comment that says a tracker counts as undated is updated.

## Risks / Trade-offs

- **Tracker and Link rows have no text of their own** → handled by D6; checked in-game on the Calendar, the reminder line and the Task Notice.
- **Chip placement on Tracker and Link rows** (counter and link affordances share the row) → verify in-game on read, editor, Pin Tab and HUD, with a counter and a long chip, before calling it done.
- **Existing dated Trackers and Links become visible.** A document that already holds one (JSON import, Scriptorium copy) shows chips, Calendar entries and possible "already due" reminders on load. Accepted: the data is the player's own. A test loads such a document.
- **TSV drops the date** of a Tracker or Link (the reference cell is used) → a round trip through TSV loses it, JSON does not. Documented; unchanged.
- **A Craft's ingredient Trackers** can be dated, appear on the Calendar and remind; the date is lost if the Craft is deleted or the ingredient is removed. Accepted.
- **Old clients and servers:** no new message or field, so a mixed pair only differs in whether the menu offers the entry; an old server refuses the set-date with the usual refusal.

## Open Questions

None.
