## ADDED Requirements

### Requirement: A document policy can make Delete behave like Sink

A `ScribeDocumentPolicy` SHALL carry a flag stating that its host never removes a task through the
Completion Policy. Where the flag is set, a completion under the player's Delete policy SHALL behave as
Sink: the task is checked and moved below the unchecked tasks, and its pins follow Sink's pin rule. The
other policies (Keep, Sink, Unpin, Unpin and Sink) are unaffected. The flag SHALL NOT stop a player from
deleting a task by hand with the delete control or the row menu. The flag SHALL be false in every existing
preset (Unlimited, Tablet, Uneditable tablet) and in the Chalkboard policy. The calendar host SHALL report it
set, with no block cap and no pin cap.

#### Scenario: Delete policy on a flagged host
- **WHEN** a player whose Completion Policy is Delete checks a task in a document whose policy has the flag
- **THEN** the task stays in the document, checked and moved below the unchecked tasks, exactly as under Sink

#### Scenario: Other policies are unchanged
- **WHEN** a player whose Completion Policy is Keep or Unpin checks a task in a flagged document
- **THEN** the result is the same as in an unflagged document

#### Scenario: Unflagged hosts keep Delete
- **WHEN** a player whose Completion Policy is Delete checks a task in a Notebook, Lectern or Chalkboard
- **THEN** the task is removed as before

#### Scenario: Manual delete still works
- **WHEN** a player deletes a task by hand in a flagged document
- **THEN** the task is removed
