## ADDED Requirements

### Requirement: The row menu flips a row's depth

The row context menu's **Toggle indent** SHALL flip a row between depth 0 and depth 1 with the same effect as a tap on the row's
drag grip: only that row's `Depth` changes, other rows keep their depth and position, and the one-level bound
holds. A depth-0 row that owns a run MAY be flipped to depth 1; its depth-1 rows stay at depth 1 and the row
no longer owns them as a parent. A depth-1 row in the middle of a run MAY be flipped to depth 0 in place; the
depth-1 rows that follow it then form its owned run. The flip SHALL be available in views that have no grip
tap (the Read view and the Pin Tab).

#### Scenario: Promoting a middle subtask keeps its position
- **WHEN** a parent A has subtasks B, C and D, and the player chooses Toggle indent on C
- **THEN** C is a depth-0 row between B and D, A owns only B, and D is the only subtask of C

#### Scenario: Demoting a parent flattens its run
- **WHEN** a depth-0 row P has subtasks Q and R, the row above P is O, and the player chooses Toggle indent on P
- **THEN** P, Q and R are all depth-1 rows beneath O

#### Scenario: The bound is never exceeded
- **WHEN** the menu flips a depth-1 row
- **THEN** its depth becomes 0, and no flip produces a depth above 1
