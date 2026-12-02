# task-repeat Specification

## Purpose
TBD - created by archiving change add-repeat-cadences. Update Purpose after archive.

## Requirements

### Requirement: A repeat is a cadence and an end rule

A dated, unchecked plain Task that was not placed by an assignment and is not a subtask MAY carry a repeat rule: a cadence of every N days,
months or years (N from 1 to 999) and an end rule of Never, On a date (inclusive), or After N occurrences (N
from 1 to 999, counting the task's current dated occurrence as the first). A task with subtasks MAY repeat.
A subtask SHALL NOT be given a rule, and a checked task SHALL NOT be given one. A task without a date SHALL carry no repeat rule, and clearing a task's
date SHALL clear its rule. A note, tracker, link, craft, quest objective and an assigned task SHALL NOT
carry one. There are no weekday cadences. A rule that is invalid, or sits on a block that is not a dated
plain Task or was placed by an assignment, SHALL be dropped when a document is read, imported or cloned. A
task that already has a rule and then becomes a subtask (for example by indenting it) keeps the rule, which
does nothing while the task is a subtask. Changing a task's date SHALL NOT revalidate its end rule: a rule
whose On a date end is before the new date stays valid and ends the series when the task is completed.

#### Scenario: Setting a rule on a dated task
- **WHEN** a player sets "every 2 months, ends after 5 occurrences" on a dated task
- **THEN** the task stores that cadence and end rule, with 5 occurrences remaining

#### Scenario: A task with subtasks can repeat
- **WHEN** a player sets Monthly on a dated task that has two subtasks
- **THEN** the task stores the rule and its subtasks are unchanged

#### Scenario: Clearing the date clears the rule
- **WHEN** a repeating task's date is cleared
- **THEN** the task has no date and no repeat rule

#### Scenario: An out-of-range interval is refused
- **WHEN** a repeat with an interval of 0 or 1000 is submitted for a task
- **THEN** the server refuses it and the task is unchanged

#### Scenario: A task that cannot repeat
- **WHEN** a repeat is submitted for an assigned task, a subtask, an undated task, a checked task, a note or a tracker
- **THEN** the server refuses it and the task is unchanged

#### Scenario: Changing the date keeps the rule
- **WHEN** a player changes the date of a repeating task
- **THEN** the task keeps its rule and remaining count

#### Scenario: A date moved past the end date
- **WHEN** a player moves a task's date to after its On a date end
- **THEN** the task keeps its rule and, when completed, makes no next instance

### Requirement: The row menu offers a Repeat submenu

On a dated, unchecked plain Task that is not a subtask and not assigned, in the same places the date entries
are offered (so not on a read-only read view, a wet Tablet or a staged Create Assignments row), the row menu SHALL include **Repeat**, which
opens a second menu beside it, on hover or click, listing Does not repeat, Daily, Monthly, Yearly and Custom. The submenu SHALL close when the
pointer leaves both panels and SHALL stay on screen. The entry matching
the task's current rule SHALL be marked: a rule of every 1 day, month or year that never ends marks Daily,
Monthly or Yearly, no rule marks Does not repeat, and any other rule marks Custom. Choosing Does not repeat,
Daily, Monthly or Yearly SHALL apply at once and close both menus; a preset replaces any end rule with
Never. Repeat SHALL NOT be offered on an undated task, a checked task, a note, a quest objective, an assigned task, a
subtask, or on the Pin Tab. A task with subtasks is offered Repeat. The open menu SHALL always show the
document's current rule, including after another player changes it. In an editor view a choice applies to the
editor's own copy of the document and sends no message.

#### Scenario: Choosing a preset
- **WHEN** a player opens Repeat on a dated task and chooses Monthly
- **THEN** the task repeats every 1 month, never ends, and the menus close

#### Scenario: A preset replaces an end rule
- **WHEN** a task repeats monthly ending after 5 occurrences (the menu marks Custom) and a player chooses Monthly
- **THEN** the task repeats monthly and never ends

#### Scenario: A custom rule marks Custom
- **WHEN** a task repeats every 3 days and a player opens its Repeat submenu
- **THEN** Custom is marked

#### Scenario: Submenu opens and closes with the pointer
- **WHEN** a player hovers or clicks Repeat, then moves the pointer away from both panels
- **THEN** the submenu opens beside the entry, stays on screen, and closes when the pointer has left both panels

#### Scenario: Offered on a task with subtasks
- **WHEN** a player right-clicks a dated task that has subtasks
- **THEN** the menu includes Repeat

#### Scenario: Not offered where it cannot apply
- **WHEN** a player right-clicks an undated task, a checked task, a note, a subtask or a Pin Tab row
- **THEN** the menu has no Repeat entry

#### Scenario: Another player clears the date while the menu is open
- **WHEN** a menu with Repeat is open and another player clears the task's date
- **THEN** the open menu shows Add date and no Repeat

#### Scenario: Choosing a preset in the editor view
- **WHEN** a player chooses Daily from the row menu in an editor view
- **THEN** the editor's copy of the task repeats daily, the editor is marked as changed, and no message is sent

### Requirement: The Custom window edits the rule

Choosing Custom SHALL open a window with "Repeat every" a number field (1 to 999) and a unit (day, month or
year), and an Ends group with Never, On a date and After N occurrences. On a date SHALL show a date picker
and After SHALL show a number field (1 to 999). A number outside 1 to 999 SHALL be clamped into range, and an empty or non-numeric field SHALL keep its previous value. The window SHALL start from the task's current rule (showing the
remaining count for After), or from every 1 month ending never for a task without one. Applying After N SHALL
set the remaining count to N. An On a date end before the task's own date SHALL be refused with a message
and the window stays open. Applying SHALL set the rule and close both the window and the menu; cancelling
SHALL change nothing. Escape SHALL close the innermost open layer first (date picker, then window, then
submenu, then menu). A click inside the window or its date picker SHALL NOT close the menu. The window SHALL NOT open while another player holds the document's editor lock, and
SHALL close without changing the task if the lock is taken, the row is removed, the task loses its date or
the dialog closes.

#### Scenario: Applying a custom rule
- **WHEN** a player chooses Custom, sets every 14 days, ends after 4 occurrences, and applies
- **THEN** the task repeats every 14 days with 4 occurrences remaining

#### Scenario: End date before the task's date
- **WHEN** a player sets an On a date end earlier than the task's date and applies
- **THEN** the window stays open with a message and the task is unchanged

#### Scenario: Out-of-range number
- **WHEN** a player types 1000 in the interval field and 0 in the After field
- **THEN** the fields show 999 and 1

#### Scenario: Clicking a field in the window
- **WHEN** the Custom window is open and a player clicks its number field
- **THEN** the window and the menu stay open

#### Scenario: Cancelling
- **WHEN** a player opens Custom, edits the fields and cancels
- **THEN** the task's rule is unchanged

#### Scenario: Locked document
- **WHEN** another player holds the editor lock and a player chooses Custom
- **THEN** the standard locked message appears and the window does not open

### Requirement: Completing a repeating task creates the next one

When a repeating, dated, unassigned plain Task that is not a subtask changes from unchecked to checked, from
the read view, HUD, Pin Tab or an editor view, and its series has not ended, a **next instance** SHALL be
inserted and then the player's Completion Policy and Subtask Behavior applied to the completed task exactly
as for a task that does not repeat. The change is judged on the document block's own checked state before the
completion, never on a pin's remembered state. The next instance is a new task: a new id (minted by the
server, or by the editor for its own completions), the same text and kind, no check and no subtasks. Its date SHALL be the first occurrence strictly after the completed task's stored
date and on or after today, where an occurrence is the stored date stepped forward by the interval in days,
months or years; month and year steps keep the stored day, so a clamped day returns to the original day in a
longer month, and day steps count from the stored date's clamped day. It SHALL carry the same cadence and end rule, with the remaining count of an After N end
reduced by the number of occurrences stepped (at least 1). It SHALL be inserted immediately below the
completed task's run of subtasks (the subtasks that follow it), so it never adopts a subtask. The completed
task SHALL NOT keep the rule: the rule moves to the next instance, so checking and unchecking the completed
task again creates nothing. A client SHALL NOT insert the next instance optimistically in the read view; the server's
refreshed document supplies it. No instance SHALL be made on a read-only document, nor when the document
(counted after the Completion Policy acts) cannot take another block because of its capacity (15 on a Chalkboard or Tablet, 1000 in any document); then the completion
still goes ahead and the completing player is told in chat that the next task could not be created because the
document is full. A server completion is not refused because another player holds the editor lock.

#### Scenario: Checked on its date
- **WHEN** a player checks off a daily repeating task on its date
- **THEN** a new unchecked task with the same text, dated tomorrow, appears below it, and the checked task has no repeat rule

#### Scenario: Checked early
- **WHEN** a player checks off a daily repeating task dated 3 days from now
- **THEN** the new instance is dated 4 days from now, one occurrence after the old date

#### Scenario: Checked late
- **WHEN** a player checks off a daily repeating task 3 days after its date
- **THEN** the new instance is dated today

#### Scenario: Several periods skipped
- **WHEN** a monthly task dated on day 5 of month 3 is checked on day 6 of month 6
- **THEN** the new instance is dated day 5 of month 7

#### Scenario: Stored day shows clamped
- **WHEN** the world has 9 days per month and a monthly task stored on day 12 is completed
- **THEN** the new instance stores day 12 and shows day 9

#### Scenario: Daily from a stored day past the month end
- **WHEN** the world has 9 days per month and a daily task stored on day 12 of month 3 is completed on its shown date
- **THEN** the new instance is dated the day after the clamped day, day 1 of month 4

#### Scenario: Skipped occurrences count toward the end
- **WHEN** a task repeats daily ending after 3 occurrences with 3 remaining and is checked 5 days after its date
- **THEN** no next instance is created

#### Scenario: A catch-up inside the series
- **WHEN** a task repeats daily ending after 10 occurrences with 10 remaining and is checked 3 days after its date
- **THEN** the new instance has 6 occurrences remaining

#### Scenario: Unchecking and checking again
- **WHEN** a player unchecks a completed repeating task whose next instance was created, then checks it again
- **THEN** no further instance is created

#### Scenario: Manual delete or an unchecked task makes nothing
- **WHEN** a player deletes a repeating task by hand, or leaves one unchecked past its date
- **THEN** no next instance is created and the task is unchanged

#### Scenario: An assigned task never repeats
- **WHEN** a player completes an accepted assigned task
- **THEN** no next instance is created

#### Scenario: A stale pin
- **WHEN** a player's pin says the task is unchecked but the document block is already checked, and the player completes it from the HUD
- **THEN** no next instance is created

#### Scenario: Completed in the editor view
- **WHEN** a player checks off a repeating task in an editor view and saves
- **THEN** the saved document holds the checked task and the new instance dated by the rules above

#### Scenario: Completed from the HUD while another player edits
- **WHEN** another player holds the editor lock and a player checks off a repeating task from the HUD
- **THEN** the completion goes ahead, and the instance appears in the other player's open editor and survives their save

#### Scenario: A read-only document
- **WHEN** a repeating task on a read-only source is completed
- **THEN** no next instance is created

#### Scenario: A full document
- **WHEN** a repeating task is checked in a document that cannot take another block under the player's policy
- **THEN** the task is completed as for any task, no instance is created, and the player is told in chat that the document is full

#### Scenario: A full document under Delete
- **WHEN** a document at its capacity has a repeating task checked under the Delete policy
- **THEN** the checked task is deleted and the new instance takes its place

### Requirement: A series ends by its end rule

A series SHALL end when no further occurrence remains: After N occurrences with none left, On a date when
the next occurrence is after that date (compared on clamped days), or a step past year 9999. Whether a
series has ended is computed when the task is completed and is not stored. Completing the last occurrence
SHALL create no next instance, apply the Completion Policy as for any task, and leave the completed task
without a rule. Nothing throws.

#### Scenario: Last occurrence completes
- **WHEN** the final occurrence of an After 3 series is checked
- **THEN** no new task appears

#### Scenario: Next date past the end date
- **WHEN** a task repeating every 1 month ends on a date and its next occurrence would be after that date
- **THEN** no new task appears

#### Scenario: End date equals the next occurrence
- **WHEN** a task's next occurrence falls exactly on its On a date end
- **THEN** that occurrence is created

#### Scenario: Past the last year
- **WHEN** a yearly task dated in Year 9999 is completed
- **THEN** no new task appears and nothing throws

### Requirement: The next instance follows the completion policy and subtask behavior

The next instance SHALL be inserted before the Completion Policy and Subtask Behavior act on the completed
task, and those SHALL NOT move, check, unpin or delete it. Under Delete the completed task is deleted and
the next instance stays. Under Keep it stays checked in place. Under Sink it moves to the bottom with its
subtasks as for any task. Under Unpin and UnpinSink the completing player's pin on the completed task is
removed. The completed task's subtasks follow the Subtask Behavior (Bound, Independent or Discard) for the
completed task as they do today, and the next instance SHALL NOT adopt any of them, including when the
completed task is deleted and its subtasks stay in place. A completion with no resolvable source SHALL
remove the pin only and create no instance.

#### Scenario: Delete keeps the next instance
- **WHEN** a player whose policy is Delete checks off a repeating task
- **THEN** the checked task is gone and the new task remains

#### Scenario: Keep leaves the completed task
- **WHEN** a player whose policy is Keep checks off a repeating task
- **THEN** the checked task stays in place and the new task sits below it

#### Scenario: Sink moves only the completed task
- **WHEN** a player whose policy is Sink checks off a repeating task
- **THEN** the checked task moves to the bottom and the new task stays where it was inserted

#### Scenario: A parent repeats without its subtasks
- **WHEN** a player checks off a repeating task that has two subtasks, under Keep
- **THEN** the new instance has no subtasks and sits below the completed task's subtasks

#### Scenario: Independent subtasks are not adopted
- **WHEN** a player whose policy is Delete and whose Subtask Behavior is Independent checks off a repeating parent with two subtasks
- **THEN** the parent is deleted, the subtasks stay where they are and belong to whatever top-level task is above them as for any deleted parent, and the new instance sits below them without taking them as its subtasks

#### Scenario: Discard and Bound act on the completed task only
- **WHEN** a player completes a repeating parent under Subtask Behavior Bound or Discard
- **THEN** the subtasks are handled for the completed task as for any parent, and the new instance has none

#### Scenario: Unresolvable source
- **WHEN** a pinned repeating task is completed but its document cannot be resolved
- **THEN** the pin is removed and no instance is created

### Requirement: An open editor adopts the next instance

While a player's editor is open, a next instance that the server inserted into the document SHALL appear
in the editor's copy, after the task that precedes it in the document (at the end if that task is not in the
copy), and the editor SHALL be marked as changed so the instance survives its save. The editor SHALL NOT
bring back a task its player deleted and has not yet saved. The completed task's rule SHALL be cleared in the
editor's copy with its checkmark.

#### Scenario: Adopted into an open editor
- **WHEN** an editor is open and another player's HUD completion inserts a next instance
- **THEN** the instance appears in the editor and remains after the editor saves

#### Scenario: A deleted task is not resurrected
- **WHEN** an editor's player deletes a task, and before saving a completion elsewhere changes the document
- **THEN** the deleted task is not brought back

### Requirement: The next instance is pinned for the player who completed the task

When the player who completed a repeating task had it pinned, the server SHALL pin the next instance for that
player, as long as the player's pin count is below the pin limit (500), and the completed task's pin follows the Completion Policy as usual.
The new pin takes its snapshot from the new task and sits directly after the completed task's pin when that pin remains (Keep and Sink), and in its place when it is removed;
this overrides the Pin Insert setting. At the limit the instance is not pinned and nothing else happens.
A player who completed an unpinned task gets no pin. Another player's pin on the completed task follows the
Completion Policy and the task's fate as for any task and does not move to the next instance.

#### Scenario: The completing player's pin follows
- **WHEN** a player whose policy is Delete completes a pinned repeating task
- **THEN** the completed task and its pin are gone and the next instance is pinned for that player in its place

#### Scenario: Keep leaves two pins
- **WHEN** a player whose policy is Keep completes a pinned repeating task
- **THEN** the completed task stays pinned and checked, and the next instance is pinned directly after it

#### Scenario: At the pin limit
- **WHEN** a player at the pin limit completes a pinned repeating task under Keep
- **THEN** the next instance is created but not pinned, and no error is shown

#### Scenario: Another player's pin
- **WHEN** another player has the completed task pinned and the first player completes it under Delete
- **THEN** the other player's pin is removed and the next instance is not pinned for them

#### Scenario: Unpinned completion
- **WHEN** a player completes an unpinned repeating task
- **THEN** the next instance is inserted with no pin

### Requirement: Repeat rules survive saving, syncing and copying

A task's repeat rule SHALL survive the document save, syncing, Scriptorium copy and append, JSON import and
export, and TSV import and export. A task saved with the earlier "Repeat yearly" flag SHALL load as every 1
year, never ending, including from JSON `repeatYearly` and the TSV `,yearly` suffix. The TSV form for other
rules is `,repeat:<N><d|m|y>` with an optional `,until:Y-M-D` or `,count:N`. An invalid stored rule SHALL load as no repeat without losing the rest of the document.
Imported rules SHALL be validated: an out-of-range interval, a remaining count below 1, an invalid end date,
or a rule on an undated, assigned or non-Task block is dropped.

#### Scenario: Round trip
- **WHEN** a task with a custom rule is saved and loaded, or exported and imported as JSON or TSV
- **THEN** its cadence, end rule and remaining count are unchanged

#### Scenario: TSV end forms
- **WHEN** a task repeating every 2 months until a date, and another ending after 4 occurrences, are exported as TSV and imported
- **THEN** each keeps its end rule

#### Scenario: Earlier Repeat yearly task
- **WHEN** a document saved with the Repeat yearly flag is loaded
- **THEN** the task repeats every 1 year and never ends

#### Scenario: Legacy import forms
- **WHEN** a JSON import carries `repeatYearly: true` or a TSV row ends in `,yearly`
- **THEN** the imported task repeats every 1 year and never ends

#### Scenario: Invalid rule
- **WHEN** a stored rule has an unknown unit or an interval of 0
- **THEN** the task loads with its date and no repeat, and later tasks read normally

#### Scenario: Import validation
- **WHEN** a JSON import carries a rule with interval 5000 on a tracker
- **THEN** the imported tracker has its date and no repeat rule

### Requirement: Repeat pill
A repeating, unchecked task SHALL show a small pill beside its date chip in the read and editor views, the Pin
Tab and the HUD. The pill has a loop arrow and the cadence: "Daily", "Monthly" or "Yearly" for an interval of 1, else
"Every N days", "Every N months" or "Every N years". The end rule is not shown, and there is no week unit. A pin
SHALL carry its task's rule so the Pin Tab and HUD show the pill without the source document, and it SHALL follow
the task when the rule changes. The HUD pill is an outline with no fill, one size smaller than the date chip. A
checked task and a task that does not repeat show no pill.

#### Scenario: Preset and custom wording
- **WHEN** a task repeats every 1 month, and another every 14 days
- **THEN** their pills read "Monthly" and "Every 14 days"

#### Scenario: Pinned task
- **WHEN** a repeating task is pinned and its rule is later cleared
- **THEN** the Pin Tab and HUD show the pill, then stop showing it

#### Scenario: Checked task
- **WHEN** a repeating task is checked off
- **THEN** it shows no pill, and the next instance shows one
