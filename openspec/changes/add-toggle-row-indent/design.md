## Context

Rows carry `Depth` (0 or 1). The editor's grip tap flips it on the scratch copy (`OnGripTap`); the Read view
and Pin Tab have no grip tap. The row menu (`ScribeRowMenuEntries.For`, `ScribeDialogBase.RowMenu.cs`) already
has three views, with date entries applied through a codec round-trip copy in the Read view and a server
message for the Pin Tab. Pins (`ScribePinnedRef`) carry their own `Depth`, but `ScribePinStore` overwrites it
from the source block on every sync, and `ScribePinInsert` / `ScribePinOrdering` use it to gather children and
validate reordering. See proposal.md for motivation.

## Goals / Non-Goals

**Goals:**
- One menu entry that flips depth in all three views, for every block kind.
- The Pin Tab depth is the pin's own, so a player can arrange their pins without touching shared documents.

**Non-Goals:**
- No new depth levels, no moving rows when depth changes, no changes to the grip tap or to Subtask Behavior.
- No menu on the Assignment Desk's Create Assignments tab, which has its own menu requirement.
- No keyboard shortcut (Tab / Shift+Tab); possible later.

## Decisions

**One entry with a fixed label.** A single action `ToggleIndent`, labelled "Toggle indent", flips the row between
depth 0 and depth 1. The player first said "promote/demote", then settled on indent wording; a fixed label
describes the action for every row kind, including notes and trackers, and is one lang key. Alternatives: "Make
subtask" / "Make task" (wrong for non-task rows), and "Indent" / "Unindent" shown by depth (two keys, and the
label changes under the player).

**The entry acts on the depth at the moment of choosing.** With a fixed label there is no stale label to protect,
so the handler reads the row's current depth by `TaskId` and flips it. If another surface changed the depth while
the menu was open, the choice flips the new value.

**No grouping rules.** The flip changes one `Depth`. A parent flipped to depth 1 leaves its run at depth 1
(flat siblings); a middle subtask flipped to depth 0 keeps its place and adopts the depth-1 rows below it. This
is exactly what the grip tap does, so the two paths share one Core helper (`ScribeBlock.Depth` set with the
existing clamp) rather than a second rule. Alternatives: hide the entry on a parent, or move the promoted row
after its run. Both were declined: fewer special cases, and the player can drag a row afterward.

**Read view reuses the date path, with its own message.** The Read view applies the flip to a codec round-trip
copy of the document and sends a new identity-addressed `ScribeToggleTaskIndentMessage { DocId, TaskId }`, behind
the existing editor-lock refusal. A whole-document edit cannot be used: the server accepts those only from the
editor-lock holder. The server flips the depth the row has when the message arrives (so a stale menu never flips
the wrong way), refuses while another player holds the editor lock or the document is read-only, and re-sends the
authoritative document. The entry is hidden when the view is read-only, as Edit and Delete are.

**Editor view mutates scratch.** Same as `OnGripTap`; `isDirty` is set and the body rebuilds. The grip tap and
the menu entry call one private method so they cannot drift.

**Pin depth is independent.** `ScribePinStore` stops copying `block.Depth` into an existing pin and the dirty
check drops the depth comparison; depth is set only when a pin is created. The Pin Tab entry sends a new
per-player message `ScribeSetPinDepthMessage { TaskId, Depth }`, handled beside `ScribeSetPinMessage`: it sets
the pin's depth for that player, persists the pin store and returns the updated pin list as the other pin
operations do, and the HUD redraws from the list. Alternative: write the flip to the source row. Rejected on the
player's request: the Pin Tab is personal and shared documents should not change from it. Existing stored pins
need no migration; they hold the depth they last mirrored.

**Hidden when nothing can change.** A Pin Tab entry is offered whenever the pin exists; the Read view entry is
offered when the document is editable (same predicate as Delete); the Editor view entry is always offered.

## Risks / Trade-offs

- [A pin no longer follows its source row's depth, so a nested row can appear flat on the HUD and Pin Tab, or
  the reverse] → Documented in the proposal and the handbook; the player owns the pin's arrangement.
- [A pin's depth can disagree with its position, such as depth 1 at the top of the pin list] → The grip tap
  and the existing Pin Tab renderer already show a leading subtask indented with no parent; same as documents.
- [Flipping a parent flattens its run, which can surprise] → Same as the grip tap today; the player can flip
  the children back.
- [Subtask Behavior (Bound) completes the owned run, so a flip changes what completing a row affects] →
  Expected; the owned run is computed from depths each time.

## Migration Plan

None. No save-format change. Rolling back the pin change only restores the mirroring; stored depths remain
valid.
