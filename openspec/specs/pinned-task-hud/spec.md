# pinned-task-hud

## Purpose

An always-available on-screen overlay (a LibGUI HUD) that lists the current client player's own
pinned tasks — sourced from the already-synced per-player pin set, using each pin's last-known
text/done snapshot — so a player's top goals stay ambient without opening any block, and so a pin
whose source lectern is far away, broken, or in an unloaded chunk is still visible and actionable.
This capability was created via spec sync from change `add-pinned-task-hud`.

## Requirements

### Requirement: The HUD lists the player's own pinned tasks
The system SHALL render an on-screen HUD listing the current client player's own pinned tasks,
sourced from that player's synced pin set. Each rendered row SHALL show the pinned task's last-known
text and a completed/not-completed indicator, using the last-known snapshot so a pin whose source
document is unresolvable (unloaded chunk, broken block) is still shown. The row SHALL be presented
with the task's text legible over the game world (for example via a text glow/outline) and SHALL NOT
require a manual removal control. A player SHALL only ever see their own pins on the HUD.

#### Scenario: A pinned task appears on the HUD
- **WHEN** the player pins a task and the server pushes the updated pin set
- **THEN** the HUD shows a row for that task with its text and completion indicator

#### Scenario: An unresolvable pin still renders from its snapshot
- **WHEN** a pinned task's source document is in an unloaded chunk or its block is broken
- **THEN** the HUD still shows the task from its last-known text/done snapshot

#### Scenario: The HUD shows only the current player's pins
- **WHEN** another player pins tasks in a shared/multiplayer world
- **THEN** those pins do not appear on this player's HUD

### Requirement: The HUD orders pins automatically, sinking completed tasks
The system SHALL present the HUD rows in a deterministic order derived from the single per-player
pin list: the player's pin order, with completed tasks ordered below not-completed tasks, using the
same ordering rule the Pin Tab uses (a stable partition of the shared pin list — not-completed pins
first in their pin-list order, then completed pins in theirs). The HUD SHALL NOT maintain any
HUD-only or session-only ordering overlay; its resting order SHALL be a pure function of the shared
per-player pin list and each pin's completion state, so the HUD and the Pin Tab render one and the
same order. When a task is completed from the HUD, the system SHALL keep its row briefly in place (a
short undo window in which the player can revert the completion) before re-ordering it to the bottom,
and SHALL visually de-emphasize a completed task's row (for example by muting its text). Because the
resting order is a pure function of completion state, un-completing a previously sunk task SHALL
return it to its prior position in the list. The HUD SHALL NOT offer manual reordering; manual
ordering is provided elsewhere (the Pin Tab).

#### Scenario: A completed task sinks to the bottom
- **WHEN** the player completes a pinned task from the HUD and its completion is retained (the pin is
  not removed by the completion policy)
- **THEN** the row is de-emphasized and, after a brief undo window, moves below the not-completed rows

#### Scenario: Completion can be undone within the window
- **WHEN** the player re-toggles a just-completed row's control within the undo window
- **THEN** the task returns to not-completed and to its prior position

#### Scenario: Un-completing a sunk task returns it to its prior position
- **WHEN** a completed pinned task has settled below the not-completed rows and the player later
  un-completes it (after the undo window has elapsed)
- **THEN** the task returns to its prior position among the not-completed pins (its persisted pin-list
  slot), rather than remaining at the bottom

#### Scenario: The HUD and Pin Tab render the same order
- **WHEN** the player views their pins on both the HUD and the Pin Tab, across pinning from multiple
  documents and across sessions
- **THEN** both surfaces render the pins in the same order, because both derive it from the one
  persisted per-player pin list with no HUD-only overlay

### Requirement: The HUD refreshes when the pin set changes
The system SHALL update the HUD to reflect the current pin set whenever a fresh pin set or settings
push arrives, without requiring the player to reopen anything. This refresh SHALL NOT be deferred by
the game being paused — a pin added, removed, or changed while the game is paused (for example,
singleplayer auto-pause while the Handbook is open) SHALL become visible on the HUD immediately, with
no dependence on the player unpausing or closing whatever paused the game.

#### Scenario: Completing a task updates the HUD live
- **WHEN** the player completes one of their pinned tasks (from the HUD or their own lectern edit) and
  the server re-pushes their pin set
- **THEN** the HUD reflects the change (the row updates its completion indicator, or is removed if the
  completion policy cleared the pin or deleted the task) without a manual refresh

#### Scenario: A pin added while paused appears immediately
- **WHEN** the player pins a task from an open Notebook/Lectern while the game is paused
- **THEN** the HUD shows the new pin row without waiting for the player to unpause

### Requirement: The HUD is bounded by a configurable maximum row count
The system SHALL display at most the player's configured maximum number of HUD rows (defaulting to 3,
clamped to at most **30**). When the player has more pins than the maximum, the system SHALL show the
first maximum-count pins and indicate that additional pins exist rather than growing without bound.

#### Scenario: Pins beyond the maximum are summarized
- **WHEN** the player has more pinned tasks than their configured maximum HUD rows
- **THEN** the HUD shows exactly the maximum number of rows and indicates that further pins exist

#### Scenario: Changing the maximum is honored
- **WHEN** the player's maximum-HUD-rows setting changes and is synced
- **THEN** the HUD shows up to the new maximum on its next refresh

#### Scenario: Config can stay at 30
- **WHEN** the player sets maximum HUD rows to 30 (in Settings or client config) and reloads
- **THEN** the value remains 30 and is not clamped back to 10

### Requirement: The HUD's screen position is configurable

The system SHALL anchor the HUD to one of seven screen positions — top-left, top-middle, top-right,
middle-left, middle-right, bottom-left, bottom-right — defaulting to **top-left**, as a client-local
per-player preference. Each anchor SHALL support a configurable pixel X/Y offset so the HUD can be
nudged clear of other on-screen overlays (the minimap, coordinate overlay, and block-info overlay).
The top-right anchor SHALL be pre-offset far enough to the left that the HUD does not render
underneath the default top-right minimap **at any GUI Scale setting the player has chosen** — the
clearance SHALL be a small, consistent visual gap, not an amount that only happens to be correct at
one particular GUI Scale value and drifts (overlapping, or sitting an excessive/inconsistent distance
away) at others. The HUD's task-row area SHALL be a fixed width. Selecting the anchor and offsets
from an in-mod settings UI is out of scope for this change (the values are config-editable now; the
UI is a later change).

#### Scenario: The default position clears the minimap

- **WHEN** the player has pins and has not changed the HUD position preference
- **THEN** the HUD renders anchored top-left, with no minimap-clearance pre-offset applied (the
  default minimap is top-right, so there is nothing to clear)

#### Scenario: The top-right anchor clears the minimap at any GUI Scale

- **WHEN** the player selects the top-right anchor, the minimap is shown, and the player's GUI Scale
  setting is not the game's reference value
- **THEN** the HUD still renders clear of the minimap by a small, consistent gap — neither
  overlapping it nor sitting a noticeably larger gap away from it than at the reference GUI Scale

#### Scenario: Changing the anchor is honored

- **WHEN** the player changes the HUD anchor preference (e.g. to bottom-right) and reloads
- **THEN** the HUD renders at the new anchor on its next show

#### Scenario: An offset nudges the HUD clear of an overlay

- **WHEN** the player sets a nonzero X/Y offset for the active anchor
- **THEN** the HUD is displaced by that offset from the anchored corner/edge

#### Scenario: An existing saved top-right preference is unaffected by the default change

- **WHEN** a player's client-local config already has an explicit `TopRight` anchor preference saved
  (whether they chose it deliberately or it was written while top-right was still the default)
- **THEN** their HUD continues to render top-right, with the corrected (GUI-Scale-consistent) minimap
  clearance from this change, and is not silently moved to top-left

### Requirement: The HUD auto-shows when there are pins and is collapsible
The system SHALL show the HUD automatically whenever the player has at least one pin, and SHALL hide it
entirely when the player has zero pins. Separately from that automatic hidden-at-zero behavior, the
system SHALL let the player **collapse** the HUD — minimizing it to a compact affordance that remains
visible and can re-expand it — rather than hiding it outright. Collapse SHALL be toggleable from two
entry points: a rebindable hotkey and an on-HUD collapse control. The collapsed preference SHALL
persist across sessions (as a client-local preference), and the collapse/expand transition SHALL be
animated.

#### Scenario: HUD appears with the first pin and disappears at zero
- **WHEN** the player pins their first task
- **THEN** the HUD becomes visible; and **WHEN** the player later has no pins, the HUD hides

#### Scenario: Collapsing minimizes rather than hiding
- **WHEN** the player collapses the HUD while it has pins
- **THEN** the task rows are hidden but a compact affordance remains on screen from which the player
  can re-expand the HUD

#### Scenario: Both the hotkey and the on-HUD control toggle collapse
- **WHEN** the player presses the HUD toggle hotkey, or activates the on-HUD collapse control
- **THEN** the HUD collapses (or expands if already collapsed) and the collapsed preference is recorded

#### Scenario: The collapse preference persists across sessions
- **WHEN** the player collapses the HUD and later restarts the game
- **THEN** the HUD's collapsed/expanded state matches what the player last set

### Requirement: HUD rows complete by stable identity under the player's policy
The system SHALL let the player complete a task directly from its HUD row, addressed by
`(DocId, TaskId)` so no block resolution is required, using the same identity-addressed completion the
read view uses. Completion SHALL record the completed state in the player's own pin store (so it works
even when the source is unresolvable) and write through to the source document when it is resolvable.
The outcome SHALL follow the player's completion policy: *sink* keeps the row (see the ordering
requirement), *unpin* removes the pin and the row leaves the HUD, *delete* removes the underlying task
and the row leaves the HUD. The HUD SHALL NOT provide a separate manual unpin control; removal is a
consequence of the policy.

#### Scenario: Completing a task under the sink policy
- **WHEN** the player activates the completion control on a HUD row and their policy is *sink*
- **THEN** the task is marked complete by identity and the row remains, de-emphasized and re-ordered
  to the bottom after the undo window

#### Scenario: Completing a task under the unpin policy
- **WHEN** the player activates the completion control on a HUD row and their policy is *unpin*
- **THEN** the task is marked complete by identity, the player's pin is removed, and the row leaves the
  HUD

#### Scenario: Completing a task under the delete policy
- **WHEN** the player activates the completion control on a HUD row and their policy is *delete*
- **THEN** the underlying task is deleted and the row leaves the HUD

### Requirement: The HUD reflects temporal instability

The pinned-task HUD SHALL read client-side temporal state each refresh and reflect it visually: it
SHALL corrupt its rendered text while an instability trigger (active temporal storm, or personal
stability below 0.50) is present, and SHALL display the storm call-to-action title while a storm is
active. This reflection SHALL be read-only with respect to game state — the HUD SHALL NOT modify
storm or stability values. When the effect setting is disabled, the HUD SHALL render exactly as it
did before this capability existed.

#### Scenario: HUD reacts to an active storm

- **WHEN** a temporal storm begins while the HUD is visible
- **THEN** the HUD title swaps to the storm call-to-action and its text renders corrupted, with no
  change to the underlying pinned-task data

#### Scenario: HUD returns to normal after the storm

- **WHEN** the storm ends and personal stability is at or above 0.50
- **THEN** the HUD title reverts to "Scribe Pins" and all text renders normally

### Requirement: A pinned Craft parent shows have/need on the HUD
A pinned `Craft` row SHALL show the same live have/need counter as a pinned Tracker (carried count
versus target), in addition to its Craft label. A pinned Link SHALL NOT show a counter.

#### Scenario: Craft parent counter on the HUD
- **WHEN** the player pins a Crafting Task whose output target is 16 and they carry 4 of that output
- **THEN** the HUD row shows a have/need readout of 4/16

### Requirement: The HUD title is Scribe Pins and matches row type size
The HUD header title SHALL be the localized string **Scribe Pins** (storm title unchanged). The
header title font size SHALL equal the HUD row font size (base HUD font × the player's HUD font
scale), not a smaller unscaled size.

#### Scenario: Title reads Scribe Pins
- **WHEN** the HUD is expanded and no temporal-storm title swap is active
- **THEN** the header text is "Scribe Pins"

#### Scenario: Header scales with HUD font
- **WHEN** the player increases HUD font scale
- **THEN** the header title grows by the same factor as the pin row text

### Requirement: The HUD settings gear can be hidden
The player SHALL have a client-local boolean (default on) that shows or hides the HUD header's
settings gear. When hidden, the Lectern/Notebook/Scriptorium Settings surface SHALL remain available.
A pinned note on the HUD SHALL render as text only: no checkbox and no unpin control.

#### Scenario: Gear hidden
- **WHEN** the HUD gear visibility setting is off
- **THEN** the HUD header has no settings gear

#### Scenario: Pinned note has no HUD checkbox
- **WHEN** the player has pinned a Text note
- **THEN** the HUD shows the note text without a completion checkbox or unpin affordance

### Requirement: HUD rows show the pinned task's date
A HUD row for a Task, Tracker or Link that has a date SHALL show a date chip beneath the row's content (a Task's text, a Tracker's counter and item name, a Link's name), built from the
pin's snapshot so it appears with the source document unloaded: for an unchecked task the status and the
date, and for a checked task the date alone, dimmed with the rest of a resting checked row. The date SHALL be
formatted in the player's Date order with years counted from 1. The chip SHALL use the HUD's own palette of
four colors (due today, overdue, upcoming and done) that are four different values and different from the
HUD's text color; the exact values are tuned in playtest. The chip is the Notebook chip's size scaled by the
HUD's existing font scale, wraps within the HUD's configured row width, and is part of the row, so a row with
a chip is taller than one without and a row without one is exactly as tall as before dates; the HUD's
row-count limit, anchoring and sizing apply unchanged. While a completion is pending in its undo window, a
dated row that was just checked shows the checked form (the date alone, dimmed) and returns to its status
form if the completion is undone. The chip fades with the row's text while a removal is pending, and the
row's collapsing snapshot keeps the chip so the collapse starts at the row's real height. A pinned accepted assigned task shows the
chip for the due date its assigner gave it. Rows of other kinds (notes, quest objectives), undated rows and orphaned pins show no chip. The temporal-instability corruption
applies to the task text only, not to the chip.

#### Scenario: A pinned dated task shows its date on the HUD
- **WHEN** a player pins a task dated for tomorrow
- **THEN** its HUD row shows the status ("in 1 day") and the date beneath the text

#### Scenario: A checked task shows only the date
- **WHEN** a pinned dated task is checked off and rests at the bottom of the HUD
- **THEN** its chip shows the date alone and the row is dimmed

#### Scenario: A pending completion shows the checked form
- **WHEN** a player checks a pinned dated task and the undo window has not elapsed
- **THEN** its chip shows the date alone, dimmed, and returns to the status and date if the player unchecks it

#### Scenario: The chip wraps within the row width
- **WHEN** a pinned task's chip is longer than the configured row width allows on one line
- **THEN** the chip wraps beneath the text within the row width and the row grows to fit

#### Scenario: A row with a chip collapses from its true height
- **WHEN** a dated pinned task's row leaves the HUD after a removing completion
- **THEN** the row collapses from its full height including the chip

#### Scenario: Undated, other-kind and orphaned pins show no chip
- **WHEN** the HUD lists an undated task, an undated tracker, a note and an orphaned pin of a dated task
- **THEN** none of those rows shows a date chip, and the undated rows are the height they were before dates

#### Scenario: A pinned assigned task shows its assigner's due date
- **WHEN** the HUD lists a pinned accepted assigned task dated by its assigner
- **THEN** its row shows the date chip

#### Scenario: A pinned dated tracker shows its date on the HUD
- **WHEN** a player pins a tracker dated for tomorrow
- **THEN** its HUD row shows the status ("in 1 day") and the date beneath its counter and item name, and its have/need counter is unchanged

#### Scenario: A pinned dated link shows its date on the HUD
- **WHEN** a player pins a link dated for tomorrow
- **THEN** its HUD row shows the status and the date beneath the link's name, and the name still opens its Handbook page

#### Scenario: A tracker's chip wraps within the row width
- **WHEN** a pinned dated tracker's row has a counter and a long chip
- **THEN** the chip wraps beneath the content within the configured row width and the row grows to fit

#### Scenario: Dating or clearing a pinned tracker or link
- **WHEN** a player dates, changes or clears the date of an already pinned tracker or link from its Notebook
- **THEN** its HUD chip appears, changes or disappears when the server's refreshed pin set arrives

### Requirement: HUD chips follow the world's day and the Date order
The HUD SHALL rebuild its chips when the in-game day changes while at least one displayed pin has a date, so
a HUD left open does not keep a stale status. The day is the whole in-game day of the world calendar, the
same day the Notebook chip counts from; a day that moves backward (for example by a time command) rebuilds
the same way. A closed HUD does not rebuild, and a HUD with no dated pins does not rebuild on a day change.
The chips SHALL also show the new order when the player changes the Date order setting, without any other
action.

#### Scenario: The status follows the day
- **WHEN** the HUD stays open while the in-game day passes the date of an unchecked pinned task
- **THEN** its chip changes from "Due today" to the overdue status without any other action

#### Scenario: A backward day change
- **WHEN** the in-game day moves back to before a pinned task's date
- **THEN** the chip shows the upcoming status again

#### Scenario: A day change with no dated pins
- **WHEN** the in-game day changes and no displayed pin is dated
- **THEN** the HUD does not rebuild

#### Scenario: A hidden HUD
- **WHEN** the in-game day changes while the HUD is not open
- **THEN** nothing is rebuilt, and the chips are current when the HUD next opens

#### Scenario: The Date order setting
- **WHEN** the player changes the Date order setting while the HUD is showing a dated pin
- **THEN** the HUD's chip shows the date in the new order

### Requirement: A reminding pin's HUD chip shows the due-today colour
A HUD row whose pin is reminding (see `date-reminders`) SHALL draw its chip in the due-today colour when its status is upcoming. This overrides the rule of "HUD rows show the pinned task's date" that the chip colour follows the status alone, for an upcoming chip only; the four chip colours (due today, overdue, upcoming and done) are unchanged. The HUD SHALL rebuild when a pin starts or stops reminding or a reminder setting changes, in addition to the rebuild on a day change, and a HUD with no dated pins still never rebuilds for either reason.

#### Scenario: Reminder starts while the HUD is open
- **WHEN** the HUD is open and a pin due in 1 day starts reminding
- **THEN** its chip changes to the due-today colour without reopening the HUD

#### Scenario: Pending completion
- **WHEN** a HUD row is checked and in its completion undo window
- **THEN** it shows the checked chip form and is not reminding for its chip
