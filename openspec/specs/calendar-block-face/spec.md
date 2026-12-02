# calendar-block-face Specification

## Purpose

Defines the drawn face of a placed Calendar block: the month and year, the grid of day rectangles, the today highlight and task dots shown on the block in the world, when they update, how they are placed and lit on the model, and the limits that keep it cheap and safe.

## Requirements

### Requirement: The face shows the month and year

A placed Calendar SHALL draw, on its face, the world's current month as its full localized name (the game's `month-*` names, as the Calendar dialog uses) followed by its year, with years counted from 1 as everywhere else in Scribe. A world date beyond the Calendar's last year SHALL show what the Calendar's month view shows for it. The face SHALL be readable without opening the dialog.

#### Scenario: Current month and year

- **WHEN** a Calendar is in view and the world date is in the third month of year 2
- **THEN** its face shows that month's localized name and the number 2

#### Scenario: Language change

- **WHEN** the player changes language and returns to the world
- **THEN** the face shows the month name in the new language

#### Scenario: A long month name

- **WHEN** the localized month name is wider than the face's header area
- **THEN** the name is reduced in size until it fits, and never overflows the face or is cut off

#### Scenario: Beyond the last year

- **WHEN** the world date is past the Calendar's last year
- **THEN** the face shows the same year and month as the Calendar's month view

### Requirement: The face shows a grid of empty day rectangles

The face SHALL draw one empty rectangle for each day of the world's current month, using the world's days per month, in reading order from the top left. The rectangles SHALL carry no weekday headings. When the month has fewer than 12 days, each rectangle SHALL show its day number centred; from 12 days up, the rectangles SHALL carry no numbers. Every rectangle SHALL lie inside the face area. The face SHALL draw without error for any days per month; layouts of up to 64 days SHALL keep each rectangle clearly separate.

#### Scenario: Default world

- **WHEN** the world has 9 days per month
- **THEN** the face shows 9 rectangles

#### Scenario: A different month length

- **WHEN** the world has 30 days per month
- **THEN** the face shows 30 rectangles, all inside the face area

#### Scenario: A very long month

- **WHEN** the world has more than 64 days per month
- **THEN** the face still draws one rectangle per day inside the face area, without error

### Requirement: Today is highlighted

The face SHALL always show the world's current month, and SHALL draw today's rectangle in a highlight colour that no other rectangle has.

#### Scenario: Today highlight

- **WHEN** the world date is day 4 of the displayed month
- **THEN** rectangle 4 is drawn in the highlight and no other rectangle is

#### Scenario: Highlight and task dot together

- **WHEN** today also has a task
- **THEN** rectangle 4 shows both the highlight and the task dot

### Requirement: Days with tasks carry a dot

The face SHALL draw one dot, in a colour that contrasts with the rectangle and the highlight, in every rectangle for a day on which the Calendar's month view would show at least one row, however many rows the day holds. The face and the month view SHALL agree: Tasks, Trackers and Links with a date count, a completed row counts, and a date past the month's end counts for the last day. Rows with no date, rows of other kinds and rows in other months SHALL NOT draw a dot.

#### Scenario: One dot per day

- **WHEN** the document has three tasks dated for day 6 of the displayed month
- **THEN** rectangle 6 shows a single dot

#### Scenario: Another month

- **WHEN** the document's only dated row is in a different month
- **THEN** no rectangle shows a dot

#### Scenario: Undated rows

- **WHEN** the document has only undated rows
- **THEN** no rectangle shows a dot

#### Scenario: Trackers, Links and completed rows

- **WHEN** a dated Tracker, a dated Link and a completed dated Task fall on three different days
- **THEN** each of those three rectangles shows a dot

#### Scenario: A date past the month's end

- **WHEN** a row is dated day 31 and the displayed month has 30 days
- **THEN** rectangle 30 shows a dot

### Requirement: The face updates without reopening anything

The face SHALL reflect a change of the world's day, month or year, and a change to the Calendar's document, within about one second plus the frame cap of the cheapness requirement, without the player opening the dialog or reloading the area, including after a time jump of several days. Nothing on the face SHALL animate.

#### Scenario: The day changes

- **WHEN** a Calendar is in view and the world date moves from day 4 to day 5
- **THEN** the highlight moves to rectangle 5 within about a second, with no transition

#### Scenario: A time jump

- **WHEN** the world date jumps forward several days or across a month
- **THEN** the face shows the new month, year and highlight within the same bound

#### Scenario: A task is added elsewhere

- **WHEN** another player adds a task dated day 7 and the change syncs to this client
- **THEN** rectangle 7 shows a dot without this player doing anything

#### Scenario: A change that does not alter the face

- **WHEN** the document changes in a way that does not change which days have rows
- **THEN** the face is not redrawn

### Requirement: The face is placed by block data and follows the block's mounting

The face's position, size and depth SHALL come from data on the block type, in model units for the block's authored orientation, and its orientation SHALL follow the placed block's own mounting angle, so a different model needs only different data. The face SHALL appear on the front of the board for every one of its four wall facings, upright, with the header reading left to right as seen from the front, and SHALL NOT be visible from behind. A missing or invalid placement SHALL draw no face and SHALL NOT raise an error.

#### Scenario: All four facings

- **WHEN** Calendars are placed on walls facing north, east, south and west
- **THEN** each face is on the front of its board, upright and not mirrored

#### Scenario: Swapping the model

- **WHEN** the block type's placement data is changed to a new rectangle
- **THEN** the face is drawn in that rectangle with no code change

#### Scenario: Missing placement

- **WHEN** the block type has no face placement, or a size of zero or less
- **THEN** no face is drawn and the block works as before

#### Scenario: Seen from behind

- **WHEN** the player looks at the back of a placed Calendar
- **THEN** no face is visible

### Requirement: The face is a transparent overlay lit like the model

The drawn face SHALL be transparent except for its header text, rectangle outlines, the today highlight and the dots, so the model's art shows through. It SHALL be shaded by the block's light as the model is, so it is dark where the model is dark, and shading SHALL NOT change which faces are shared.

#### Scenario: A dark place

- **WHEN** a Calendar stands in a dark cave
- **THEN** its face is dark like its board

#### Scenario: Different light, same face

- **WHEN** two Calendars show the same face in different light
- **THEN** each is shaded by its own light

### Requirement: Identical faces share one texture

Calendars that would show the same face (same month, year, today, language, days per month and set of marked days) SHALL use one texture between them. A face with different marks SHALL have its own texture. A texture that no Calendar holds SHALL be freed.

#### Scenario: Identical calendars share

- **WHEN** several Calendars show the same month, today and marked days
- **THEN** they use one texture between them

#### Scenario: Different documents

- **WHEN** two Calendars show the same month but have rows on different days
- **THEN** each has its own face, and neither shows the other's dots

#### Scenario: After a turnover

- **WHEN** the day changes and no Calendar still shows the old face
- **THEN** the old texture is freed

#### Scenario: Unload

- **WHEN** the last Calendar holding a face's texture is broken or its chunk unloads
- **THEN** that texture is freed

#### Scenario: Leaving the world

- **WHEN** the player leaves the world
- **THEN** every face texture is freed

### Requirement: Drawing is limited by range, view and a per-frame cap

A face SHALL be drawn only for a Calendar within the engine's render range and in the camera's view, and a Calendar leaving range SHALL release its texture. No more than 32 face textures SHALL be created in one frame. A face waiting for its turn SHALL draw nothing until its texture exists.

#### Scenario: Out of view

- **WHEN** a Calendar is out of range or out of the camera's view
- **THEN** no new face is drawn for it

#### Scenario: Many calendars change day together

- **WHEN** more than 32 Calendars need a new face at once
- **THEN** no frame creates more than 32 textures, and every Calendar shows its new face within a few frames

### Requirement: A face never breaks the block

A failure while building or drawing a face SHALL leave the block working, SHALL be logged once per failure kind, and SHALL NOT be raised from a render callback. A Calendar whose document has not synced yet, or is empty, SHALL draw its grid with no dots.

#### Scenario: A draw failure

- **WHEN** creating a face's texture fails
- **THEN** the block still opens its dialog, an error is logged once, and no exception reaches the game

#### Scenario: An empty document

- **WHEN** a Calendar's document is empty
- **THEN** the face shows the month, the rectangles and the highlight, and no dots

### Requirement: The face does not change how the block is used

Clicking, looking at or placing a Calendar SHALL behave as it did without a face. The face SHALL show only what the document already shows any nearby player, and SHALL use a bundled or game-supplied font, never an operating-system or generic family.

#### Scenario: Opening the dialog

- **WHEN** the player uses the Calendar block with a face on it
- **THEN** the Calendar dialog opens as before
