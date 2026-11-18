## ADDED Requirements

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

## MODIFIED Requirements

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
