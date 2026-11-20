## Context

`add-calendar-day-click` created the popup (`ScribeCalendarCreatePopup`) and `ScribeAddDatedTaskMessage`, which adds one dated Task to a document from the read view without the editor. Tracker, Link and Craft rows are created today only from the Handbook's "Add to Scribe" click (`ScribeModSystem.AddFromHandbook*`, `ScribeDialogBase.TryAddFromHandbook`), which resolves a surface (an open Scribe dialog first) and appends through the editor's scratch document. The Notebook's New Task caret lists the kinds, but a Tracker/Link/Craft entry only opens the Handbook with a hint (`DispatchItemKindGuide`). There is no embedded item picker.

## Goals / Non-Goals

**Goals:** create a Tracker, Link or Craft on a Calendar day, dated, from the day's popup, without the Edit tab.

**Non-Goals:** an embedded item picker, a quantity field, dating a Craft parent, quest Links, the year view.

## Decisions

**D1. The Handbook click decides the kind.** Create with the text field makes a Task. A caret beside Create lists Tracker, Link and Craft; each is only a prompt that opens the Handbook (the same call `DispatchItemKindGuide` makes), because the item or page and the Handbook's own button (Add to Scribe, Add Link, Add Crafting Task) determine the kind. This reuses the existing flow and needs no new picker. The entries do not promise a kind, and the popup says "Pick an item in the Handbook" while a day is remembered.

**D2. A remembered day, one add, popup stays open.** The Calendar dialog holds an `armedDay` (year, month, day) set when a caret entry is picked. The popup does not close: it stays under the Handbook with its Cancel, so there is no separate banner. The day clears after one Handbook add that reaches the Calendar (which also closes the popup), on Cancel, Escape or a click outside the popup, and when the dialog closes. The Calendar dialog stays open under the Handbook (VS stacks dialogs), so the existing "an open Scribe dialog receives the add" tier already routes the click to it.

**D3. The armed add skips the editor.** `ScribeDialogBase.TryHandbookAppend` is where an add normally enters editor mode. When the receiving dialog is the Calendar and a day is armed, the add is diverted before that: the dialog builds the blocks and sends one message to the server, as `ScribeAddDatedTaskMessage` does for a Task. The editor lock is not taken and the tab is not switched. Rejected: reusing the editor path then flushing (it takes the lock for a one-shot add and flashes the Edit tab, the reason day-click rejected it too).

**D4. A new message carrying built blocks.** `ScribeAddDatedBlocksMessage` carries the document id, the date and the blocks serialized with `ScribeDocumentCodec` (a Tracker or Link, or a Craft parent plus its ingredient Trackers, which only the client can build because `ScribeCraftRecipeProbe` resolves recipes on the client). The server checks the lock holder, read-only, the date, and that each block's kind is Tracker, Link, Craft or an ingredient Tracker under a Craft in the same message; it assigns fresh task ids, sets the date on datable blocks only (`CanCarryDate`, so a Craft parent stays undated), inserts at the New Task Insert position, marks dirty and re-sends the document. Every refusal re-sends the authoritative document so the client's optimistic copy reverts. Rejected: one message per kind (three handlers for the same checks) and a message that carries only an item code (the server cannot resolve a Craft recipe).

**D5. Craft dating.** A Craft parent cannot carry a date (`CanCarryDate` is Task, Tracker or Link). Its ingredient Trackers can, so each is dated the armed day. A Craft with many ingredients puts that many entries on one day; this is accepted, and a later change can make the parent datable.

**D6. No remembered type.** The caret holds no selection: Create is always the Task action and each caret entry acts immediately, so there is nothing to remember beyond the armed day.

**D7. The popup stays reusable.** The popup receives the date and the callbacks (`OnCreateTask(text)`, `OnArmDay(kind)` and `OnCancel`), so the year view binds the same popup to its day cells.

## Risks / Trade-offs

- **The Handbook add may arrive after the Calendar closed or the player left the world.** The armed day dies with the dialog, and an add with no Calendar open falls back to the normal flow.
- **Singleplayer pause.** The open Handbook pauses the integrated server, so the server's reply is delayed until it closes. The optimistic copy shows the new row at once and the reply reconciles, as in the day-click create.
- **Craft ingredients on one day** can crowd it (D5). Accepted.
- **Two Calendar-like surfaces.** Only the Calendar block's dialog arms a day; the same Handbook click in a Notebook is unchanged.
- **Another player's lock** is checked on the server, so the player sees the usual refusal only after the Handbook add.

## Open Questions

None.
