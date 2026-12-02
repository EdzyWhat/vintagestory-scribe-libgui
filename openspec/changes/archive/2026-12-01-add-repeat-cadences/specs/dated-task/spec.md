## MODIFIED Requirements

### Requirement: A block can carry an optional date and repeat flag

Any document block SHALL be able to carry an optional date made of a year (1 or later), a month (1 to 12)
and a day of the month (1 or later), and an optional repeat rule (see `task-repeat`). A block without a date SHALL behave exactly
as before. Adding, changing or removing a date by a player SHALL NOT change the block's identity, kind,
text, done state or pins. The repeat rule SHALL only exist on a dated block: removing a date SHALL clear it.

#### Scenario: Removing a date keeps the task
- **WHEN** a dated task has its date removed
- **THEN** it is the same task with the same identity, and pins to it still resolve

#### Scenario: Removing a date clears the repeat flag
- **WHEN** a repeating dated task has its date removed and a date is later added again
- **THEN** the task does not repeat until a repeat rule is set again

#### Scenario: Undated documents save identically
- **WHEN** a document with only undated blocks is saved, reloaded and exported as JSON and TSV
- **THEN** every block's fields are unchanged, and the JSON and TSV exports match those of the same
  document exported before dates existed, apart from the JSON version number

### Requirement: Dates survive saving, syncing and copying

A block's date and repeat rule SHALL survive world save and load, network sync, Scriptorium copy (replace
and append), and Scriptorium JSON export and import. Documents saved before dates existed SHALL load with
no dates and no other change. Import from an export without dates SHALL produce undated blocks.

#### Scenario: Save and reload
- **WHEN** a world containing a dated, repeating task is saved and reloaded
- **THEN** the task has the same date and repeat rule

#### Scenario: Old saves load
- **WHEN** a document saved by a Scribe version without dates is loaded
- **THEN** it loads with all its blocks undated and otherwise unchanged

#### Scenario: Copy keeps dates
- **WHEN** a Scriptorium copies a document with dated tasks, replacing or appending to the target
- **THEN** the copied tasks have new identities and the same dates and repeat rules

#### Scenario: JSON round trip
- **WHEN** a document with dated blocks of several kinds is exported as JSON and imported again
- **THEN** each block keeps its date and repeat rule

### Requirement: TSV export carries dates for plain tasks only

The TSV export SHALL carry the date and repeat rule of plain task rows. Dates on other block kinds SHALL
be dropped from TSV, because those kinds already use the TSV reference cell.

#### Scenario: TSV round trip for a plain task
- **WHEN** a dated, repeating plain task is exported as TSV and imported again
- **THEN** it keeps its date and repeat rule

#### Scenario: TSV drops a tracker's date
- **WHEN** a dated tracker row is exported as TSV and imported again
- **THEN** it imports as an undated tracker with its item and count intact

### Requirement: Invalid stored dates read as undated

When a saved document, a synced document or an import contains a date with a year below 1 or above 255, a month
outside 1 to 12, a day below 1, or an unreadable date value, that block SHALL load as undated with the
repeat rule cleared, and the rest of the document SHALL load normally. A repeat rule without a date SHALL
read as not repeating. A day past its month's end is valid (see the calendar shape requirement).

#### Scenario: Bad month in a saved document
- **WHEN** a saved document contains a block dated month 13
- **THEN** the document loads, and that block is undated

#### Scenario: A year past the cap
- **WHEN** a saved document contains a block dated Year 256
- **THEN** the document loads, and that block is undated

#### Scenario: Malformed JSON date
- **WHEN** a JSON import contains a block whose date text is not a valid year-month-day
- **THEN** the import succeeds, and that block is undated

#### Scenario: Malformed TSV date
- **WHEN** a TSV import contains a plain task whose date cell is malformed
- **THEN** the import succeeds, and that task is undated

### Requirement: A repeating task's next occurrence is defined

For a completable task with a repeat rule whose series has not ended, the system SHALL define its next
occurrence, when the task is completed, as the stored date stepped forward by the rule's interval in days,
months or years until the result is strictly after the stored date and its clamped date is on or after
today, as the `task-repeat` capability specifies. A task whose series has ended SHALL have no next
occurrence. A date never changes a block's done state, and no block's date moves by itself: the next
occurrence is the date of a new task made when the repeating task is completed. An unchecked repeating task
whose date has passed SHALL stay overdue on its date.

#### Scenario: Rollover after the date passes
- **WHEN** a yearly task dated 5 May, Year 3 is completed on 6 May, Year 3
- **THEN** its next occurrence is 5 May, Year 4

#### Scenario: Checked early
- **WHEN** a yearly task dated 5 May, Year 3 is completed on 2 May, Year 3
- **THEN** its next occurrence is 5 May, Year 4

#### Scenario: Late rollover lands on the anniversary
- **WHEN** a yearly task dated 5 May, Year 3 is completed on 5 May, Year 4
- **THEN** its next occurrence is 5 May, Year 4, and it is due today

#### Scenario: Several years skipped
- **WHEN** a yearly task dated 5 May, Year 3 is completed on 1 June, Year 6
- **THEN** its next occurrence is 5 May, Year 7

#### Scenario: Unchecked past date stays overdue
- **WHEN** a yearly task dated 5 May, Year 3 is unchecked and today is 6 May, Year 3
- **THEN** its date stays 5 May, Year 3 and it is overdue by 1 day

#### Scenario: Stored day carries forward
- **WHEN** the world has 9 days per month and a yearly task stored as 25 May, Year 3 is completed
- **THEN** its next occurrence is stored as 25 May, Year 4 and shown as 9 May, Year 4
