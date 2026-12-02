# codec-migration Specification

## Purpose
TBD - created by archiving change codec-migration-scaffold. Update Purpose after archive.

## Requirements

### Requirement: Document codec accepted-version window is documented in one place
`ScribeDocumentCodec`'s class-level XML doc-comment SHALL contain an accepted-version table
that lists: the current version number, each accepted prior version number, and the fields
added in each version transition. This table SHALL be the single authoritative reference for
what the reader accepts. No other file SHALL maintain a parallel version registry.

#### Scenario: Accepted-version table is present and current in the doc-comment
- **WHEN** the `ScribeDocumentCodec.cs` source is read
- **THEN** the class doc-comment contains an explicit table with current version, accepted
  prior versions, and per-transition field history (verifiable by code review / inspection)

### Requirement: Pin codec migration scaffold is in place
`ScribePinCodec` SHALL read every accepted prior pin version through progressive reads (`version >= N`
blocks, one per format bump, oldest accepted version `MinPinVersion`), so the next pin-format version
bump has a clear, documented home: raise `PinVersion`, add one `version >= N` read after the previous
block, and update the type summary and `docs/CODEC-MIGRATION.md`. There is no separate prior-version
constant or migration helper; a blob older than the current version loads with the absent fields
defaulted.

#### Scenario: Pin codec compiles and its round-trip tests pass after scaffold is added
- **WHEN** a pin-format bump adds a `version >= N` read block
- **THEN** all existing `ScribePinCodecTests` pass without modification, apart from regenerated golden bytes

### Requirement: Codec migration how-to documentation exists
A `docs/CODEC-MIGRATION.md` file SHALL exist and SHALL cover: the append-only version
discipline (never reorder, never two versions with the same number), how to update the
accepted-version window when bumping the version, the named-migration-step pattern, and a
worked example using the v4→v5 title addition as the reference case.

#### Scenario: CODEC-MIGRATION.md is present in the repo
- **WHEN** the repo is inspected after this change lands
- **THEN** `docs/CODEC-MIGRATION.md` exists, is non-empty, and contains the four elements
  described above (verifiable by inspection / code review)

### Requirement: Document codec reads an accepted window of prior versions via progressive reads
`ScribeDocumentCodec` SHALL read any format version within an accepted window
`[MinVersion, Version]` using **progressive append-only reads**: each
version's trailing fields are read only behind a `version >=` threshold, and fields absent from
an older-but-accepted blob are set to their documented defaults by named defaulting
methods (`ApplyPreV6Defaults` for fields added up to v6, `ApplyPreV15Repeat` for the repeat rule), each of which SHALL be the sole place defaulting for its fields lives.
Ad-hoc inline branching on a `bool isCurrent` flag SHALL NOT be used. A version below
`MinVersion` or above `Version` SHALL fail-safe (`TryDeserialize` returns `false`) rather than
partially reading. `MinVersion` advances only when the oldest shipped layout is deliberately
dropped; shipped v5 documents (v1.1.1) live in real saves, so the window must not narrow below
them silently. (Mirrors `ScribePinCodec`'s progressive window.) Comments, XML docs, and
`docs/CODEC-MIGRATION.md` SHALL name the same window as the code's current `MinVersion` and
`Version` constants, and SHALL be updated in the same change that bumps either.

#### Scenario: Accepted older versions are read via progressive gates and defaulted
- **WHEN** bytes written in an accepted older version (v5, v6, or v7) are deserialized
- **THEN** deserialization succeeds, fields that version does not carry (tracker/link fields for
  v5; the per-block link label for v6; `RecipeSignature` for v7) are set to their documented defaults via
  `ApplyPreV6Defaults`, and no other field differs from a current-version document with the same
  blocks

#### Scenario: Current-version bytes bypass migration steps
- **WHEN** bytes written in the current `Version` are deserialized
- **THEN** no defaulting method is invoked and every field is read directly from the byte stream

#### Scenario: A version outside the accepted window fails to deserialize
- **WHEN** bytes written below `MinVersion` (e.g. v3 or v4) or above `Version` are deserialized
- **THEN** `TryDeserialize` returns `false` (fail-safe) rather than partially reading

#### Scenario: Docs and comments match the code window
- **WHEN** `ScribeDocumentCodec.cs` comments, `ScribeDocumentCodecTests` comments, and
  `docs/CODEC-MIGRATION.md` are inspected
- **THEN** they state the same `Version` and `MinVersion` as the code constants

### Requirement: Each accepted prior version has a dedicated older-blob unit test
For every prior-version format that `ScribeDocumentCodec` accepts, `ScribeDocumentCodecTests`
SHALL contain a test that hand-builds a byte array in exactly that prior format and asserts
specific field values on the deserialized document — not merely that deserialization returns
`true`. The test name SHALL make the version and the defaulting being verified obvious (e.g.
`TryDeserialize_V5Bytes_Succeeds_AndDefaultsTrackerLinkFields`,
`TryDeserialize_V6Bytes_Succeeds_AndDefaultsLinkLabel`,
`TryDeserialize_V7Bytes_Succeeds_AndDefaultsRecipeSignature`). A version outside the accepted window
SHALL likewise have a fail-safe test (e.g. `TryDeserialize_V4Bytes_FailsSafely`).

#### Scenario: v5 older-blob test asserts tracker/link fields default
- **WHEN** a hand-built v5 byte array (with no tracker/link fields) is deserialized
- **THEN** the test asserts the specific defaulted values of the tracker/link fields on the
  restored blocks (not merely `ok == true`)

#### Scenario: v6 older-blob test asserts link label defaults
- **WHEN** a hand-built v6 byte array (with no per-block link label) is deserialized
- **THEN** the test asserts the defaulted link-label value on the restored blocks (not merely
  `ok == true`)

#### Scenario: v7 older-blob test asserts RecipeSignature defaults
- **WHEN** a hand-built v7 byte array (with no `RecipeSignature` field) is deserialized
- **THEN** the test asserts the restored block's `RecipeSignature` is empty (not merely `ok == true`)

#### Scenario: Below-floor version test asserts fail-safe
- **WHEN** a hand-built v4 byte array (below `MinVersion`) is deserialized
- **THEN** the test asserts `TryDeserialize` returns `false` (not a partial read)

### Requirement: Codec how-to documents the v8 and pin-v5 bumps
`docs/CODEC-MIGRATION.md` SHALL describe the v7→v8 document bump (`RecipeSignature` appended per block) and the pin-codec v4→v5 bump (`Depth` appended per pin). Its summary table SHALL list `ScribeDocumentCodec` current version **v8** with accepted window **v5–v8**, not v7 / v5–v7.

#### Scenario: How-to table matches the code
- **WHEN** a developer reads the summary table in `docs/CODEC-MIGRATION.md`
- **THEN** document codec current is v8, window is v5–v8, and pin codec current is v5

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

### Requirement: The pin store's v11 adds the reminded date
The pin store blob SHALL be version 11, appending per pin `bool hasRemindedDate; if hasRemindedDate: int year, byte month, byte day` after the v10 date. Versions 1 to 10 SHALL load with no reminded date; a stored reminded date outside the valid ranges SHALL load as none with later pins intact; a blob newer than 11 SHALL be rejected like every other versioned codec. `PinVersion` becomes 11 and a `version >= 11` read follows the v10 date read, as every earlier pin version does. The codec SHALL report the version of the blob it read, so the store can tell an older store from a v11 one. `docs/CODEC-MIGRATION.md` SHALL document the bump with a worked example, and golden bytes for every pin-list fixture SHALL be regenerated for the new version (a fixture built by splicing bytes into another fixture is rebuilt, and a pin with a reminded date gets its own golden).

#### Scenario: Old blob
- **WHEN** a v10 pin store loads
- **THEN** every pin has no reminded date and the codec reports version 10

#### Scenario: Round trip
- **WHEN** a pin with a reminded date is saved and loaded
- **THEN** it has the same reminded date

#### Scenario: Invalid stored date
- **WHEN** a v11 pin holds month 13
- **THEN** it loads with no reminded date and the following pins are intact

#### Scenario: Newer blob
- **WHEN** a pin store version 12 is read
- **THEN** it is rejected

### Requirement: Document codec writes v15 and reads v5 through v15

`ScribeDocumentCodec` SHALL write version 15 and read versions 5 through 15. Version 15 SHALL append, for
every block that has a date in the stream (whether or not the date validated), an optional repeat record
after the v14 date fields: `hasRepeat`, then unit, interval, end kind, optional end date and remaining count.
In a v15 blob the v14 repeat-yearly bool SHALL be written false and ignored on read, so the rule comes only
from the record. A v14 or older blob with a true repeat-yearly bool SHALL load as every 1 year, never ending,
through the named defaulting method `ApplyPreV15Repeat`. The record sits immediately after the block's v14 date fields and before any later trailing fields. An invalid record (unknown unit or end kind, interval outside
1 to 999, remaining below 1, or a missing or invalid end date for an On a date end) SHALL load as no repeat
and SHALL NOT stop the rest of the document reading. A document newer than v15 SHALL be rejected. Opening and
saving a v14 document re-saves it as v15. `docs/CODEC-MIGRATION.md` and the accepted-version table in
`ScribeDocumentCodec.cs` SHALL list v15 with a worked example, and golden bytes SHALL cover a v15 block.

#### Scenario: v14 older-blob test
- **WHEN** a hand-built v14 byte array with a true repeat-yearly bool on a task is read
- **THEN** the test asserts the task repeats every 1 year and never ends, and that the same bool on a tracker, an assigned task and an undated block yields no rule

#### Scenario: v14 yearly document
- **WHEN** a v14 document with a repeating-yearly task is read
- **THEN** the task repeats every 1 year and never ends

#### Scenario: v15 round trip
- **WHEN** a task with every 2 months ending after 5 occurrences is written and read
- **THEN** the cadence, end rule and remaining count are unchanged

#### Scenario: Invalid record
- **WHEN** a v15 block's repeat record has an interval of 0
- **THEN** that block loads with its date and no repeat and following blocks read normally

#### Scenario: A v15 block with a true bool and an invalid record
- **WHEN** a v15 block's v14 bool is true and its record is invalid
- **THEN** it loads with no repeat

#### Scenario: Invalid date with a record
- **WHEN** a v15 block has an out-of-range date and a repeat record
- **THEN** it loads undated with no repeat and following blocks read normally

#### Scenario: Newer than v15
- **WHEN** a document with version 16 is read
- **THEN** it is rejected
