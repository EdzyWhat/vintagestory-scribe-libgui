# date-reminders Specification

## Purpose
TBD - created by archiving change add-date-reminders. Update Purpose after archive.

## Requirements

### Requirement: A pin reminds when its reminder moment is reached
A pinned Task, Tracker, Link or Craft whose snapshot has a date and is not done SHALL be *reminding* while the current world time is at or after its reminder moment. The reminder moment is the task's date (clamped to its month's end) minus the player's "Remind days ahead" in days, at the player's "Reminder time" of that day, compared as day numbers (a moment before the world's first day is already past). Reminding is re-evaluated against the current settings and time, so it stops if the task is checked, its date moves to one whose moment has not come, Remind days ahead is lowered, or world time moves backward. A checked pin, an orphaned pin, an undated pin and a pin of a block that is not a Task, Tracker, Link or Craft (a note that carries a date) SHALL NOT remind. A pin of an accepted assigned task SHALL remind like any other dated pin. A pin is *already due* when it is reminding the first time the client sees it with that date and done state (pinned, dated, unchecked or loaded).

#### Scenario: Reminding starts at the reminder time
- **WHEN** a pin is dated tomorrow, Remind days ahead is 1 and Reminder time is noon, and the in-game time passes noon today
- **THEN** the pin is reminding

#### Scenario: Not yet
- **WHEN** the same pin is evaluated before noon today
- **THEN** it is not reminding

#### Scenario: Days ahead of zero
- **WHEN** Remind days ahead is 0 and a pin is dated today
- **THEN** it reminds from the reminder time today and stays reminding after its date passes while unchecked

#### Scenario: Days ahead crossing a month and a year
- **WHEN** a pin is dated the 2nd day of the first month of Year 3 and Remind days ahead is 5
- **THEN** its reminder day is 5 days earlier, in the last month of Year 2, counted with the world's days per month

#### Scenario: Before the world's first day
- **WHEN** a pin is dated the 3rd day of the first month of Year 1 and Remind days ahead is 7
- **THEN** its reminder moment is before the world's first day, so it is reminding from the start, and nothing throws

#### Scenario: Checked tasks do not remind
- **WHEN** a reminding pin's task is checked
- **THEN** it stops reminding

#### Scenario: A dated tracker or link reminds
- **WHEN** a pinned tracker is dated today, unchecked, and the in-game time passes the reminder time
- **THEN** it is reminding, and checking it stops it

#### Scenario: A met tracker still reminds until it is checked
- **WHEN** a pinned tracker is dated today, its carried count has reached its target, and it is unchecked
- **THEN** it is reminding, because reminding follows the checked flag, and checking it stops it

#### Scenario: A dated note does not remind
- **WHEN** a pinned text note carries a date that has passed
- **THEN** it is not reminding

#### Scenario: A dated craft reminds
- **WHEN** a pinned, unchecked craft carries a date that has passed
- **THEN** it is reminding

#### Scenario: Reminding follows a changed date on a tracker or link
- **WHEN** a pinned tracker is reminding and its date is cleared, or moved to a future date whose moment has not come
- **THEN** it stops reminding at the next evaluation, and its chip returns to the status for its new date

#### Scenario: Lowering Remind days ahead
- **WHEN** a pin dated in 3 days is reminding with Remind days ahead 3, and the player sets Remind days ahead to 1
- **THEN** it stops reminding at the next evaluation

#### Scenario: World time moves backward
- **WHEN** a reminding pin's task is dated today and the world time is set to before the reminder time
- **THEN** it stops reminding, and it reminds again at the reminder time without writing a second chat line

#### Scenario: Midnight
- **WHEN** Reminder time is midnight
- **THEN** a pin starts reminding at the start of its reminder day, in the world's day

### Requirement: Reminder times are fixed fractions of the world's day
The reminder hour SHALL be a fixed fraction of the world's hours per day: midnight 0, dawn one quarter, noon one half and dusk three quarters. It SHALL NOT depend on daylight or the player's position. The day and the hour SHALL come from one sample of the world calendar per evaluation.

#### Scenario: Default day length
- **WHEN** the world has 24 hours per day
- **THEN** dawn is hour 6, noon hour 12, dusk hour 18 and midnight hour 0

#### Scenario: A different day length
- **WHEN** the world has 20 hours per day
- **THEN** dawn is hour 5, noon hour 10, dusk hour 15 and midnight hour 0

### Requirement: A reminding pin's chip shows the due state
While a pin is reminding, its chip text SHALL be unchanged (status and date), and its colour SHALL be the due-today colour when its status is upcoming. A due-today pin keeps the due-today colour and an overdue pin the overdue colour. A HUD row in the completion undo window shows its checked form and SHALL NOT count as reminding for its chip; the undo window does not affect whether a chat line is written.

#### Scenario: Upcoming and reminding
- **WHEN** a pin due in 2 days is reminding
- **THEN** its chip reads "in 2 days" and the date in the due-today colour

#### Scenario: Upcoming and not reminding
- **WHEN** a pin due in 2 days is not yet reminding
- **THEN** its chip uses the upcoming colour

#### Scenario: Other surfaces
- **WHEN** a reminding task is shown in a Notebook, Lectern or Inbox row
- **THEN** its chip is unchanged; only the HUD and the Pin Tab recolour

### Requirement: Reminders run for every pin, independent of the HUD
The client SHALL evaluate every pin once per second while in a world, whether or not the HUD is open, collapsed or showing that pin. Reminding and the chat line SHALL NOT depend on the HUD's row limit or visibility.

#### Scenario: HUD closed
- **WHEN** the HUD is hidden and Chat reminders is on and a pin crosses its reminder moment
- **THEN** one chat line is written and the reminder is recorded

#### Scenario: Beyond the HUD row limit
- **WHEN** a pin is not among the HUD rows because of the row limit and it crosses its reminder moment
- **THEN** it reminds like any other pin

### Requirement: Chat reminders are opt-in and fire once per date
With Chat reminders on, a pin that is reminding and has not reminded for its current date, because time passed since the previous evaluation, SHALL cause one chat line naming the pin and its status. The name is the pin's *display text*, the text its row shows on the HUD: a Task's text; a Tracker's have/need counter followed by its item's name (the count is the player's carried count when it can be taken, else the pin's last-known count); a Link's label or its item's name. The name or text is shortened to 60 characters (the counter is not counted) and has markup characters escaped. A pin that is already due, a pin whose date or checked state just changed, and a pin that starts reminding because Reminder time or Remind days ahead changed SHALL be recorded without a chat line. The client SHALL record the date it reminded for on the pin through the server, whether or not Chat reminders is on, and SHALL remember in the session which (task, date) it already recorded or announced so that a slow, lost or refused record cannot repeat the line within the session. A pin SHALL NOT cause a second line for the same date within a session; across sessions the recorded date decides, so a date that was replaced as the recorded date by another date's reminder can remind again, and a lost or refused record repeats the line after a relog. When several pins start reminding in the same evaluation, one line SHALL state how many came due instead of one line each (the single line is used for one pin). The line wording needs no plural forms. With Chat reminders off, nothing is written to chat, the chip state still applies, and turning Chat reminders on later writes nothing for dates already recorded.

#### Scenario: A tracker's line shows its counter and item
- **WHEN** a pinned tracker for 40 flax, of which 12 are carried, starts reminding with Chat reminders on
- **THEN** the chat line names it with "12 / 40" and the flax's name, and its status

#### Scenario: A link's line shows its name
- **WHEN** a pinned link to a Handbook page or an item starts reminding with Chat reminders on
- **THEN** the chat line names it with the link's label or the item's name, not a blank

#### Scenario: A link or tracker whose item cannot be resolved
- **WHEN** a pinned tracker's item no longer exists (a removed mod)
- **THEN** the chat line names it with the stored item code, not a blank

#### Scenario: One line per date
- **WHEN** a reminding pin stays reminding across several in-game days and a relog
- **THEN** exactly one chat line was written for it

#### Scenario: A new date reminds again
- **WHEN** a reminded pin's task is given a different date and that date's reminder moment arrives
- **THEN** a new chat line is written

#### Scenario: Dated A, then B, then A again
- **WHEN** a pin reminded for date A, was changed to date B (whose moment had not come) and then back to A, in the same session
- **THEN** no new line is written, because A is still recorded and in the session set

#### Scenario: Dated A, B reminds, then A again
- **WHEN** a pin reminded for A, was changed to B and reminded for B, and is then changed back to A
- **THEN** A is already due when it returns, so the reminder is recorded without a chat line

#### Scenario: Chat reminders off
- **WHEN** a pin starts reminding with Chat reminders off
- **THEN** no chat line is written, its chip shows the due-today colour, and the reminder is recorded

#### Scenario: Chat turned on later
- **WHEN** a pin reminded silently with Chat reminders off and the player turns Chat reminders on
- **THEN** no line is written for that date

#### Scenario: A record that the server refuses
- **WHEN** the server ignores the record for a pin
- **THEN** the client does not write the line or send the record again for that task and date in the session

#### Scenario: Several at once
- **WHEN** three pins start reminding in the same evaluation, for example after the world time is set forward
- **THEN** one line states that three tasks came due, and one message records all three

#### Scenario: Already due when pinned, dated or unchecked
- **WHEN** a player pins a task that is already overdue, a task's date is changed to one already past, or an overdue task is unchecked
- **THEN** the reminder is recorded and no chat line is written

#### Scenario: A setting change does not announce
- **WHEN** the player raises Remind days ahead from 0 to 2 while a pin is dated tomorrow, and the pin starts reminding
- **THEN** the reminder is recorded and no chat line is written

#### Scenario: A reminder moment during an undo window
- **WHEN** a HUD row is checked and in its undo window when its pin's reminder moment passes
- **THEN** the row's chip stays in its checked form, and a chat line is written if Chat reminders is on

#### Scenario: A re-pinned task
- **WHEN** a player unpins a reminded task and pins it again while it is still due
- **THEN** the pin has no recorded date and the reminder is recorded without a chat line

### Requirement: Reminders missed while away are one line
The first evaluation after the first pin list of a session arrives SHALL report every pin that is reminding and has not reminded for its current date as a single line stating how many are due, instead of one line each, and SHALL record them in one message. This report replaces the "already due" silence for that evaluation only; a pin that starts reminding later in the session is handled as in "Chat reminders are opt-in". The line is written only when Chat reminders is on and at least one pin is reported. A player with no pins receives an empty list, and nothing is reported.

#### Scenario: Several pins came due offline
- **WHEN** three pins are reminding and unrecorded at the first evaluation after join and Chat reminders is on
- **THEN** one "while you were away" line states that three tasks are due, and none of the three is reported again

#### Scenario: A single pin came due offline
- **WHEN** one pin is reminding and unrecorded at the first evaluation after join
- **THEN** the "while you were away" line is used with a count of one

#### Scenario: The pin list arrives late
- **WHEN** the client joins and its pin list arrives a few seconds later
- **THEN** the join report is made on the first evaluation after the list arrives, not on an empty list

#### Scenario: Chat reminders off at join
- **WHEN** the first evaluation finds unrecorded reminding pins and Chat reminders is off
- **THEN** the reminders are recorded and no line is written

#### Scenario: No pins
- **WHEN** a player with no pins joins
- **THEN** no line is written and nothing is sent to the server
