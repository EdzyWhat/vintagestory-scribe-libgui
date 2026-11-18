## ADDED Requirements

### Requirement: A pin remembers the date it last reminded for
A pin's snapshot SHALL carry the date it last reminded for, or none, in addition to the task's date. The recorded date SHALL be kept when the task's text, done state or position changes and when the task's date changes; a pin whose recorded date differs from its current stored date is not yet reminded for it. A recorded date SHALL belong to one player's pin and SHALL NOT affect another player's pin of the same task. Unpinning a task drops its snapshot and recorded date.

#### Scenario: Recorded once
- **WHEN** a pin reminds for the date 5 Month 5
- **THEN** its snapshot holds 5 Month 5 as the reminded date and a later evaluation with the same date does not remind

#### Scenario: Date changes
- **WHEN** the task's date changes to 6 Month 5
- **THEN** the pin is not considered reminded for it and reminds again at the new moment, and the recorded date stays 5 Month 5 until the next reminder is recorded

#### Scenario: Other players
- **WHEN** one player's pin records a reminder
- **THEN** another player's pin of the same task is unchanged

### Requirement: The server records reminders in one batched message
The client SHALL record reminders with one message carrying every (document, task, date) it reminded for in that evaluation. For each entry the server SHALL store the date on the sender's pin only, and SHALL ignore an entry for an unknown pin, an invalid date, an orphaned pin, or a date that differs from the pin's current date, and not write when the date is already recorded. After processing the message the server SHALL mark the store dirty and send the sender their pins once.

#### Scenario: Batched record
- **WHEN** a client records three pins in one message
- **THEN** all three are stored and the player receives their pins once

#### Scenario: A stale record
- **WHEN** a client sends a record for a date the pin no longer has
- **THEN** the server ignores that entry and processes the others

### Requirement: Upgrading records already-passed reminder dates
When the server loads a pin store older than v11, then once its world calendar is available, it SHALL record for every dated pin whose date is strictly before today that date as reminded, exactly once, so that upgrading does not announce reminders for dates already passed. Pins dated today or later SHALL be left unrecorded.

#### Scenario: Upgrade
- **WHEN** a v10 pin store with a pin dated yesterday loads for the first time
- **THEN** that pin's reminded date is its date and no reminder is announced for it

#### Scenario: A pin dated today
- **WHEN** the same store holds a pin dated today
- **THEN** it has no reminded date and reminds at its own reminder time

#### Scenario: Loaded again
- **WHEN** the upgraded store is saved and loaded again
- **THEN** the pass does not run a second time
