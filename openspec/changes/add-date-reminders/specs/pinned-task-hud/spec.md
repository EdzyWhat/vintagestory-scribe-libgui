## ADDED Requirements

### Requirement: A reminding pin's HUD chip shows the due-today colour
A HUD row whose pin is reminding (see `date-reminders`) SHALL draw its chip in the due-today colour when its status is upcoming. This overrides the rule of "HUD rows show the pinned task's date" that the chip colour follows the status alone, for an upcoming chip only; the four chip colours (due today, overdue, upcoming and done) are unchanged. The HUD SHALL rebuild when a pin starts or stops reminding or a reminder setting changes, in addition to the rebuild on a day change, and a HUD with no dated pins still never rebuilds for either reason.

#### Scenario: Reminder starts while the HUD is open
- **WHEN** the HUD is open and a pin due in 1 day starts reminding
- **THEN** its chip changes to the due-today colour without reopening the HUD

#### Scenario: Pending completion
- **WHEN** a HUD row is checked and in its completion undo window
- **THEN** it shows the checked chip form and is not reminding for its chip
