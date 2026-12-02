## ADDED Requirements

### Requirement: A Handbook add on a remembered Calendar day bypasses the editor

When a Calendar dialog has a remembered day and a Handbook add (Add to Scribe, Add Link or Add Crafting Task) arrives, the add SHALL be sent to the Calendar's document dated that day and SHALL NOT enter the editor, take the editor lock or switch the Calendar's tab. The remembered day SHALL clear afterwards. With no remembered day the existing target resolution (an open Scribe dialog, then a carried writeable Scribe item) SHALL apply unchanged.

#### Scenario: Armed Calendar
- **WHEN** the Calendar has a remembered day and the player clicks Add to Scribe on an item page
- **THEN** the item is added to the Calendar's document dated that day, with no editor entry

#### Scenario: No remembered day
- **WHEN** an open Calendar has no remembered day and the player clicks Add to Scribe
- **THEN** the add enters the editor as before
