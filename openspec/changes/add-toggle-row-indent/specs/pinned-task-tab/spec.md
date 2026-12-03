## ADDED Requirements

### Requirement: A pin's depth is its own

A pin SHALL take its subtask depth from its source row when the pin is created, and SHALL keep that depth
until the player changes it from the Pin Tab row menu. A later change to the source row's depth (in any
document view, by a grip tap, a menu entry or an import) SHALL NOT change the pin's depth, and the Pin Tab's
Toggle indent SHALL change only the pin's depth, for the player who owns the pin, and SHALL NOT
change the source row. The pin's depth SHALL persist with the pin, appear in the Pin Tab and on the HUD, and
sit within the same one-level bound as a row's depth. Pins that exist when this behavior ships SHALL keep the
depth they already carry.

#### Scenario: Pin Tab depth leaves the source alone
- **WHEN** a player chooses Toggle indent on a Pin Tab row
- **THEN** the pin renders indented in the Pin Tab and on the HUD, and its row in the source document keeps its
  own depth

#### Scenario: A source depth change does not move the pin
- **WHEN** a pinned row's depth is changed in its document
- **THEN** the pin keeps the depth it had

#### Scenario: A new pin copies the source depth
- **WHEN** a player pins a depth-1 row
- **THEN** the new pin has depth 1

#### Scenario: Depth survives a reload
- **WHEN** a player makes a pin a subtask and then reconnects
- **THEN** the pin is still a subtask
