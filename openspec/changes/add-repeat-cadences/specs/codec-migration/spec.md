## ADDED Requirements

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

## MODIFIED Requirements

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
