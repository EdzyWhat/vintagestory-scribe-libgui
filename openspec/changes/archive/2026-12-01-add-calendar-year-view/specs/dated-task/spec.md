## MODIFIED Requirements

### Requirement: Invalid stored dates read as undated

When a saved document, a synced document or an import contains a date with a year below 1 or above 255, a month
outside 1 to 12, a day below 1, or an unreadable date value, that block SHALL load as undated with the
repeat flag cleared, and the rest of the document SHALL load normally. A repeat flag without a date SHALL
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
