## Context

The month view's day box is one bordered container. Its day-filter state (`selectedDay`) and the `OnDayClicked` callback already exist; the whole box currently filters. Dating a task from the read view goes through its own client message, `ScribeSetTaskDateMessage`, because the read view has no scratch document: the client applies an optimistic copy and the server is authoritative, enforcing the editor lock. Adding a task has no such path today: the editor adds to its scratch document and saves it whole.

## Goals / Non-Goals

**Goals:**
- Three distinct click areas per day box: number, task, empty space.
- Create a dated plain Task from the Calendar without entering the Edit tab.
- Reusable by the year view.

**Non-Goals:**
- Creating Link, Tracker or Craft tasks, or notes (they need pickers; they stay in the Edit tab and can be dated from the row menu).
- Dragging, editing text in place, or the year view itself.

## Decisions

**A new `ScribeAddDatedTaskMessage` and server handler, rather than entering the editor behind the scenes.** The message carries the document id, the text and the date. The server resolves the document, applies the same checks as `ScribeSetTaskDateMessage` (editor lock held by another player, read-only), inserts a Task through a new `ScribeDocument.TryAddDatedTask(text, date)` in Core, and re-sends the document, as it does after a date operation. The client applies the same insert to a codec round-trip copy optimistically, as `ApplyRowDate` does. Rejected alternative: opening the editor, inserting and saving: it takes the editor lock for a one-shot add, disturbs the dialog state and flashes the Edit tab. This follows the vanilla block pattern the project requires (client packet, server-authoritative, `MarkDirty`).

**Insert position follows the player's New Task Insert setting**, the same rule as the editor's footer Add, so a created task lands where an added task would. The Calendar list is ordered by date, so the position only matters in the Edit tab.

**Text limit and cleaning** use the existing task text rules (trim, the document's text length cap); an over-long entry is truncated by the same Core path the editor uses rather than rejected. No block cap applies (Calendar policy is unlimited).

**Hit areas by nesting gesture detectors**: the box background is the create target; the number and each task line sit inside it with their own tap, which filters. Right-click on a task keeps its existing row menu anchor. If nested detectors do not give the innermost child priority in LibGUI, the fallback is one tap handler on the box that classifies the position against the number's and each line's rectangles (the heights are already computed: `lineHeight`, `boxLines`). Task 1.x verifies which applies before the rest is built.

**The popup is a small widget layered over the month pane** (not the whole dialog): an invisible click-away layer (no dimming, like the other popups) that closes it on click, a card with the date title, a text input, Create and Cancel. State lives in the dialog (`createDay`), like `selectedDay`, so it survives the rebuild that follows a message round trip. The text field takes focus on open and Enter creates.

**Two callbacks, `OnDayFilter(year, month, day)` and `OnDayCreate(year, month, day)`,** are passed into the content widget; the month view binds them to its boxes and the year view will bind them to its day cells. The existing `OnDayClicked` becomes `OnDayFilter`.

**A create leaves the view alone**: it does not set `selectedDay` or change the filter, because only a click that opens no create popup or editor is a filtering click. If the server refuses and re-sends, the optimistic copy is replaced, as with dates.

## Risks / Trade-offs

- Nested gestures in a small box may be fiddly on crowded days. A day whose box is full (tasks plus the "+N more" line) has almost no empty space to click, so creating on it needs a free pixel or two; the number and tasks still filter. Accepted for now and watched in playtest; a visible "+" affordance is a later option.
- A new network message adds a protocol surface. Mitigation: it mirrors `ScribeSetTaskDateMessage`, and the integration suite gets scenarios for the lock refusal and the insert.
- The Escape key and click-outside must both close the popup without leaving the dialog's focus nodes stale; verified in playtest.
