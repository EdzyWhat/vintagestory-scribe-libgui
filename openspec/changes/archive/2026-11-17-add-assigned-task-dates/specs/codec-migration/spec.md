## ADDED Requirements

### Requirement: The assignment store codec carries an optional due date

The assignment store's blob (the save-game store and the pushed per-player lists) SHALL accept versions 1
through 10, and version 10 SHALL append an optional due date (year, month and day) to each record. A blob
written before the due date existed SHALL load with every record undated, a stored due date outside the
supported ranges SHALL load undated with the rest of the blob intact, and a blob newer than version 10 SHALL
be rejected without crashing, leaving the store empty as the other versioned codecs do. The bump SHALL be
described in `docs/CODEC-MIGRATION.md`, with an older-blob test, a newer-blob test and a golden-byte test.

#### Scenario: A blob from before the due date loads undated
- **WHEN** the store reads a blob written before the due date field existed
- **THEN** every record loads, undated, with its state and its sent, received and accepted dates intact

#### Scenario: A stored due date round-trips
- **WHEN** a record with a due date is saved and loaded
- **THEN** the loaded record has the same due date

#### Scenario: An invalid stored due date loads undated
- **WHEN** the store reads a blob whose record due date has month 13
- **THEN** that record loads undated and the following records read correctly

#### Scenario: A newer blob is rejected safely
- **WHEN** the store reads a blob whose version is newer than 10
- **THEN** reading fails without an exception and no records load
