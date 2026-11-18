## MODIFIED Requirements

### Requirement: A pin reminds when its reminder moment is reached
A pinned Task, Tracker or Link whose snapshot has a date and is not done SHALL be *reminding* while the current world time is at or after its reminder moment. The reminder moment is the task's date (clamped to its month's end) minus the player's "Remind days ahead" in days, at the player's "Reminder time" of that day, compared as day numbers (a moment before the world's first day is already past). Reminding is re-evaluated against the current settings and time, so it stops if the task is checked, its date moves to one whose moment has not come, Remind days ahead is lowered, or world time moves backward. A checked pin, an orphaned pin, an undated pin and a pin of a block that is not a Task, Tracker or Link (a note or craft that carries a date) SHALL NOT remind. A pin of an accepted assigned task SHALL remind like any other dated pin. A pin is *already due* when it is reminding the first time the client sees it with that date and done state (pinned, dated, unchecked or loaded).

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

#### Scenario: A dated note does not remind
- **WHEN** a pinned text note carries a date that has passed
- **THEN** it is not reminding

#### Scenario: Lowering Remind days ahead
- **WHEN** a pin dated in 3 days is reminding with Remind days ahead 3, and the player sets Remind days ahead to 1
- **THEN** it stops reminding at the next evaluation

#### Scenario: World time moves backward
- **WHEN** a reminding pin's task is dated today and the world time is set to before the reminder time
- **THEN** it stops reminding, and it reminds again at the reminder time without writing a second chat line

#### Scenario: Midnight
- **WHEN** Reminder time is midnight
- **THEN** a pin starts reminding at the start of its reminder day, in the world's day
