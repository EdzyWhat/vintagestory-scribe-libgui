# pinned-task-tab Specification

## Purpose
TBD - created by archiving change scribe-pin-editor. Update Purpose after archive.

## Requirements

### Requirement: A Pin Tab nav view lists all of the player's pins

The system SHALL provide a **Pin Tab** — a selectable view in the Lectern dialog's central region,
reached from the right-column `scribepin` navigation button, that lists **all** of the opening player's
pins across every document, regardless of which document or block each pin references. The Pin Tab SHALL
be a peer view alongside the read and editor views (a distinct central-region state selected by the nav,
not an overlay), so switching to it swaps the central content the way switching to the read or editor
view does. It SHALL read the same authoritative per-player pin set the corner HUD reads (the
server-synced `MyPins`), SHALL NOT derive pins locally, and SHALL present them in the player's current
pin-list order. It SHALL show every pin the player holds with no maximum-row cap (unlike the HUD's
bounded, "+N more"-summarized view). When the player's pin set changes (a pin added, removed, edited,
reordered, orphaned, or its snapshot refreshed), the Pin Tab SHALL reflect the updated set.

#### Scenario: The Pin Tab lists pins from every document
- **WHEN** a player who has pinned tasks in several different documents switches to the Pin Tab
- **THEN** the Pin Tab lists all of that player's pins together in their current pin-list order,
  regardless of which document each references, with no row-count cap

#### Scenario: Selecting the Pin Tab swaps the central region
- **WHEN** a player activates the `scribepin` navigation button
- **THEN** the Lectern's central region switches to the Pin Tab view (as read/editor switching does),
  and the same navigation switches back to read or editor

#### Scenario: The Pin Tab updates when the pin set changes
- **WHEN** the player's pin set changes while the Pin Tab is open (for example a pin is completed,
  edited, reordered, or its snapshot refreshes)
- **THEN** the Pin Tab re-renders to reflect the updated pin set

### Requirement: Pin Tab rows are editable by default with complete, edit-text, delete, unpin, and reorder

Each row in the Pin Tab SHALL be editable by default (not behind a separate "edit" mode), reusing the
editor view's row rendering but sourced from the player's pin set rather than the current document. Each
row SHALL provide: a control to complete the task, a directly-editable text field for the task's text, a
control to delete the underlying task, a control to unpin (remove the pin without deleting the task), and
an affordance to reorder the pin within the player's list. Each control SHALL act on the pin by its stable
identity `(DocId, TaskId)` and SHALL drive the server-authoritative pin operations lock-free
(complete / edit-text / delete / unpin / reorder), never through the document's edit lock and never by
mutating pins locally without the server round-trip. Tab / Shift+Tab traversal within the Pin Tab SHALL
visit only the rows' editable text fields, in row order; it SHALL NOT stop focus on a row's completion
checkbox (the checkbox remains operable by mouse click). Because a Pin Tab row reuses the editor's
multi-line text field, its caret navigation SHALL match the editor's: the Up / Down arrows SHALL move the
caret between the row's visual lines (to the text start / end when already on the first / last line),
within the row, without moving focus to another row or committing the edit.

#### Scenario: A row exposes every edit action
- **WHEN** a player views any pin row in the Pin Tab
- **THEN** the row offers complete, a directly-editable text field, delete, unpin, and reorder affordances
  for that pin

#### Scenario: Editing a row's text drives the identity-addressed edit
- **WHEN** a player edits a row's text and commits it
- **THEN** the Pin Tab sends the edit addressed by that pin's `(DocId, TaskId)` and the row reflects the
  server-synced result

#### Scenario: Tab traversal skips the row checkbox
- **WHEN** the player presses Tab or Shift+Tab to move between rows in the Pin Tab
- **THEN** focus moves directly from one row's editable text field to an adjacent row's editable text
  field, never landing on a row's completion checkbox

#### Scenario: Up/Down navigate lines within a pin row
- **WHEN** the player presses Up or Down while editing a multi-line pin row
- **THEN** the caret moves to the adjacent visual line within that same row (or to the text start/end
  at the first/last line), without moving focus to another pin row or committing the edit

#### Scenario: Unpin removes only the pin
- **WHEN** a player uses a row's unpin control
- **THEN** that player's pin is removed without deleting the underlying task, distinct from the delete
  control which removes the task itself

### Requirement: The Pin Tab fulfills the HUD's deferred manual reorder and manual unpin

The Pin Tab SHALL be the surface that provides the manual pin reordering and manual pin removal that the
corner HUD deliberately omits. The HUD orders pins automatically and offers no manual reorder or manual
unpin control; the Pin Tab SHALL provide both, permuting the per-player pin list order (not any document's
block order) and removing pins by explicit control rather than only as a completion-policy side effect.

#### Scenario: Manual reorder that the HUD does not offer
- **WHEN** a player reorders their pins in the Pin Tab
- **THEN** their per-player pin list is permuted into the chosen order (persisted and re-synced), while no
  document's block order changes — providing the manual ordering the HUD defers to this surface

#### Scenario: Manual unpin that the HUD does not offer
- **WHEN** a player unpins a task from the Pin Tab without completing it
- **THEN** the pin is removed by that explicit action, independent of any completion policy

### Requirement: The Pin Tab exposes the completion-policy control

The Pin Tab SHALL surface the "on completing a task" completion-policy control (the same
`ScribeCompletionPolicy` choice — keep-and-sink, keep-in-place, unpin, or delete — offered by the Scribe
Settings window), because the Pin Tab is where that policy's effect on checking a task off is most
directly observed. The control on the Pin Tab and the control in the Settings window SHALL edit the one
shared per-player completion-policy preference; changing it in either place SHALL update the same stored
value and take effect for both.

#### Scenario: Changing the policy from the Pin Tab
- **WHEN** a player changes the completion policy using the control on the Pin Tab
- **THEN** the shared per-player completion-policy preference is updated (and persisted client-local),
  and the Settings window reflects the same value

#### Scenario: The policy governs Pin Tab completions
- **WHEN** a player completes a task from the Pin Tab under a given completion policy
- **THEN** the completion is applied under that policy (kept-and-sunk, kept-in-place, unpinned, or the
  task deleted) exactly as the same policy governs completions elsewhere

### Requirement: The Pin Tab completes with no undo delay

Unlike the corner HUD, which applies a client-side undo window before a completion settles, the Pin Tab
SHALL apply completion (and every other row action) with no undo delay: the action SHALL take effect
immediately with no client-side sink timer. The HUD's undo-window behavior SHALL remain unchanged; the
no-undo behavior is specific to the Pin Tab.

#### Scenario: Completing in the Pin Tab is immediate
- **WHEN** a player completes a task from a pin row in the Pin Tab
- **THEN** the completion is applied immediately with no undo delay or sink-timer window

#### Scenario: The HUD keeps its undo window
- **WHEN** a player completes a task from the corner HUD (not the Pin Tab)
- **THEN** the HUD's existing client-side undo window still applies, unchanged by this capability

### Requirement: The Pin Tab complements the corner HUD

The Pin Tab SHALL complement, not replace, the always-on corner HUD. The HUD SHALL keep its existing
behavior as the tiny glanceable view (including its undo window and automatic ordering), and both surfaces
SHALL read the same authoritative per-player pin set so an action in one is reflected in the other.
Opening or using the Pin Tab SHALL NOT alter, hide, or reconfigure the HUD.

#### Scenario: HUD and Pin Tab stay in lockstep on the same pin set
- **WHEN** a player completes, edits, deletes, unpins, or reorders a pin in the Pin Tab
- **THEN** the corner HUD reflects the same change (because both read the same server-synced pin set),
  and the HUD's own behavior is otherwise unchanged

#### Scenario: The HUD remains the glanceable view
- **WHEN** the Pin Tab is opened
- **THEN** the corner HUD continues to display as before, unmodified — the Pin Tab adds a full editable
  surface without replacing the HUD

### Requirement: Pin Tab row removal animates immediately with no undo window
When a pin is removed from the Pin Tab — by completing it (under a completion policy that removes
it), unpinning it, or deleting the underlying task — the departing row SHALL animate out (its height
collapsing so the rows below move up smoothly to fill the space) rather than vanishing in a single
frame. The Pin Tab SHALL take **immediate** removal action with no undo/grace window: the animation
begins as soon as the removal is initiated, and the action is not held for a revert period. This
differs deliberately from the pinned-task HUD, which delays completion behind an undo window; the
Pin Tab shows and lets the player change the Completion Policy and provides discrete unpin and delete
controls, so its choices are affirmative and need no misclick grace.

#### Scenario: Removing a Pin Tab row collapses instead of snapping
- **WHEN** the player completes (with a removing policy), unpins, or deletes a task from the Pin Tab
- **THEN** that row's height collapses to zero and the rows below move up to fill the space, rather
  than the row disappearing and the list snapping in a single frame

#### Scenario: Pin Tab removal is immediate, not delayed
- **WHEN** the player removes a Pin Tab row
- **THEN** the collapse begins immediately with no undo window held before it, unlike the HUD's
  delayed completion

#### Scenario: The underlying completion/unpin/delete semantics are unchanged
- **WHEN** the player removes a Pin Tab row
- **THEN** the same completion, unpin, or delete action is performed as before (same authoritative
  effect on the pin set), with only the visual removal now animated

### Requirement: Pinned notes appear on the Pin Tab and can be unpinned there
The Pin Tab SHALL list pinned Text notes. A note row SHALL offer unpin (and delete, following the
existing delete-from-Pin-Tab path). The row SHALL NOT complete the note (notes have no done flag).
Ticking a note's Pin Tab checkbox, if one is shown, SHALL unpin the note rather than marking it done.

#### Scenario: Unpin a note from the Pin Tab
- **WHEN** the player unpins a Text note from the Pin Tab
- **THEN** the note leaves the pin set and the HUD, and the source document still contains the note

### Requirement: Pin Tab rows show the pinned task's date
In a dialog that offers dates (every Scribe dialog with a Pin Tab except a Tablet), a Pin Tab row
for a Task, Tracker or Link that has a date SHALL show the same date chip a Notebook row shows, built from the pin's
snapshot (so it appears with the source document unloaded): for an unchecked task the status and the date,
and for a checked task the date alone, dimmed. The date SHALL be formatted in the viewing player's Date
order with years counted from 1. The chip sits beneath the row's content (a Task's text, a Tracker's counter and item name, a Link's name), wraps with it, and does not change the
row's other controls; a row without a chip is exactly as tall as it was before dates. A pin of an accepted
assigned task shows the chip for the due date its assigner gave it, like any dated task, beneath the text
with the assigned-info marker keeping its leading slot. Rows of other kinds (notes, quest objectives), undated rows and orphaned pins
show no chip, and a Tablet shows none on any row. The chip is display-only. A deleted or unpinned row's departing animation keeps the chip so
the row collapses at its real height. The chip is computed when the Pin Tab builds, so a Pin Tab left open
across a day change updates on its next rebuild.

#### Scenario: A pinned dated task shows its date
- **WHEN** a player opens the Pin Tab with a pinned task dated for three days from today
- **THEN** its row shows the status (for example "in 3 days") and the date beneath the text

#### Scenario: A checked task shows only the date
- **WHEN** a pinned dated task is checked off and rests on the Pin Tab
- **THEN** its chip shows the date alone, dimmed

#### Scenario: The date changes while the Pin Tab is open
- **WHEN** a pinned task's date is changed from a notebook while the Pin Tab is open
- **THEN** the row's chip shows the new date without reopening the Pin Tab

#### Scenario: A pin whose source is unloaded still shows its date
- **WHEN** a pinned dated task's source document cannot be resolved
- **THEN** the row still shows the chip from the pin's snapshot

#### Scenario: Undated and other-kind pins show no chip
- **WHEN** the Pin Tab lists an undated task, an undated tracker and a note
- **THEN** none of those rows shows a date chip, and the undated rows are the height they were before dates

#### Scenario: A pinned assigned task shows its assigner's due date
- **WHEN** the Pin Tab lists a pinned accepted assigned task dated by its assigner
- **THEN** its row shows the date chip beneath the text, and the assigned-info marker is still at the row's
  leading edge

#### Scenario: An orphaned pin shows no chip
- **WHEN** a pinned dated task's task has been permanently deleted and its pin is orphaned
- **THEN** its row shows no chip

#### Scenario: A Tablet shows no chip
- **WHEN** the Pin Tab is shown in a Tablet and lists a pinned dated task
- **THEN** its row shows no chip

#### Scenario: A pinned dated tracker shows its date
- **WHEN** the Pin Tab lists a pinned tracker dated for three days from today
- **THEN** its row shows the status and the date beneath its counter and item name, and its have/need counter is unchanged

#### Scenario: A pinned dated link shows its date
- **WHEN** the Pin Tab lists a pinned link dated for three days from today
- **THEN** its row shows the status and the date beneath the link's name

#### Scenario: Dating or clearing a pinned tracker or link
- **WHEN** a pinned tracker or link is dated, changed or cleared from its Notebook while the Pin Tab is open
- **THEN** the row's chip appears, changes or disappears without reopening the Pin Tab

### Requirement: Pin Tab rows can be dated from the row menu

The Pin Tab row menu SHALL offer **Add date** on a pin of an undated Task, Tracker or Link and **Change date** and
**Clear date** on a pin of a dated one, when the dialog offers dates and the pin is not orphaned.
The date entries SHALL sit between Unpin and the separator before Delete, with no extra divider. **Repeat
yearly** SHALL NOT be offered. The picker SHALL open at the pin's date, or today when the pin has none,
and Set, Clear date, Today and Cancel SHALL behave as in a Notebook. Choosing Set or Clear date SHALL send
the date operation to the server by the pin's owner document and task, whether or not the document is
loaded on the client. The row's chip SHALL change when the server's refreshed pin set arrives, not before.
The date entries SHALL NOT be offered on a Pin Tab in a Tablet, on a pin of a note or
quest objective, on a pin of an accepted assigned task, or on an orphaned pin. A pin of an assigned task, tracker or link that
has since been completed no longer records that it was assigned, so what the menu offers for it is
unspecified; whenever such a change is sent, the server SHALL refuse it, leave the pin's date as it was, and
the pinning player SHALL see an in-game error saying the task's date can't be changed. A discarded assigned
task's pin is orphaned and offers no entries.

#### Scenario: Dating an undated pin
- **WHEN** a player right-clicks the Pin Tab row of an undated pinned task and chooses Add date, then Set
- **THEN** the picker opens at today, and after the server applies the date the row, the HUD row and the
  task in its Notebook all show the date

#### Scenario: Changing and clearing
- **WHEN** a player right-clicks a dated pin's row
- **THEN** the menu lists Unpin, Change date, Clear date, a separator and Delete, and Change date opens the
  picker at the pin's date

#### Scenario: Another player holds the editor lock
- **WHEN** another player is editing the pinned task's Lectern document and the player sets a date from the
  Pin Tab
- **THEN** the server refuses, the standard locked message shows, and the pin's date does not change

#### Scenario: The source document is gone or unresolvable
- **WHEN** the server cannot find the pinned task's document
- **THEN** it ignores the operation and the pin's date does not change

#### Scenario: Dating a pinned link from the Pin Tab
- **WHEN** a player right-clicks the Pin Tab row of an undated pinned link and chooses Add date, then Set
- **THEN** the date is applied to the link in its document, and the row, the HUD row and the Notebook row show it

#### Scenario: Repeat yearly on the Pin Tab
- **WHEN** a player right-clicks a dated pin
- **THEN** the menu has no Repeat entry

#### Scenario: Surfaces and pins without date entries
- **WHEN** a player right-clicks an orphaned pin, a pinned note, a pinned accepted assigned task, or any row
  of a Pin Tab in a Tablet
- **THEN** the menu has no date entries

#### Scenario: A date change sent for a finished assigned task's pin is refused with a message
- **WHEN** a date change is sent from the Pin Tab for the pin of an assigned task that was completed
- **THEN** the server refuses, the pin's date does not change, and the player sees an in-game error that the
  date can't be changed

### Requirement: A reminding pin's Pin Tab chip shows the due-today colour
A Pin Tab row whose pin is reminding SHALL draw its chip in the due-today colour when its status is upcoming. This overrides the rule of "Pin Tab rows show the pinned task's date" that the chip is computed by status alone, for an upcoming chip only. The four chip colours are unchanged and the row's text and chip wording are unchanged. The chip is evaluated when the Pin Tab builds, and an open Pin Tab rebuilds when the server's pin push arrives after a reminder is recorded, so it recolours then.

#### Scenario: Reminding row
- **WHEN** the Pin Tab builds with a pin due in 2 days that is reminding
- **THEN** its chip reads "in 2 days" and the date in the due-today colour

#### Scenario: Open tab recolours on the pin push
- **WHEN** a pin starts reminding while the Pin Tab is open and its record reaches the server
- **THEN** the chip changes to the due-today colour when the server's pin push arrives, without reopening the tab
