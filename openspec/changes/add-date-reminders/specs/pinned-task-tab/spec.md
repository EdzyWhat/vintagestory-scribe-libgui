## ADDED Requirements

### Requirement: A reminding pin's Pin Tab chip shows the due-today colour
A Pin Tab row whose pin is reminding SHALL draw its chip in the due-today colour when its status is upcoming. This overrides the rule of "Pin Tab rows show the pinned task's date" that the chip is computed by status alone, for an upcoming chip only. The four chip colours are unchanged and the row's text and chip wording are unchanged. The chip is evaluated when the Pin Tab builds, and an open Pin Tab rebuilds when the server's pin push arrives after a reminder is recorded, so it recolours then.

#### Scenario: Reminding row
- **WHEN** the Pin Tab builds with a pin due in 2 days that is reminding
- **THEN** its chip reads "in 2 days" and the date in the due-today colour

#### Scenario: Open tab recolours on the pin push
- **WHEN** a pin starts reminding while the Pin Tab is open and its record reaches the server
- **THEN** the chip changes to the due-today colour when the server's pin push arrives, without reopening the tab
