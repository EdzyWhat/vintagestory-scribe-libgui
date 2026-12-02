# calendar-hover-affordances Specification

## Purpose
TBD - created by archiving change add-calendar-hover-affordances. Update Purpose after archive.

## Requirements

### Requirement: Previous and next are compact arrows

In the month view and the year view, the previous and next controls SHALL be arrows drawn without a background at rest. While the pointer is over one, it SHALL show a circular background of low opacity that hugs the glyph with little padding. The two arrows SHALL sit side by side with no gap between them, so the pair is about half as wide as two solid buttons. Each SHALL keep its previous behavior: previous and next month in the month view, previous and next year in the year view, stopping at the ends of the range. The Today, Year and Month controls SHALL remain regular buttons.

#### Scenario: At rest
- **WHEN** the pointer is not over either arrow
- **THEN** both show only their glyph, with no background, directly beside each other

#### Scenario: Hovering one arrow
- **WHEN** the pointer is over the next arrow
- **THEN** a circular low-opacity background shows behind that arrow only

#### Scenario: Clicking
- **WHEN** a player clicks next in the month view
- **THEN** the following month shows, as before

### Requirement: Clickable calendar elements show hover feedback

In the month view, a day number, a task line in a day box and the day rectangle SHALL each change appearance while the pointer is over them: the number and the task line change text color, and the rectangle changes its fill. In the year view, a day number and a day cell SHALL do the same. The change SHALL be subtle, SHALL stay legible on light backdrops, and SHALL not hide the highlight fill, the today border or the selected border. It SHALL end when the pointer leaves. Hover SHALL NOT change what any click does.

#### Scenario: A day number
- **WHEN** the pointer is over a day number in either view
- **THEN** the number's color changes, and changes back when the pointer leaves

#### Scenario: A task line
- **WHEN** the pointer is over a task in a month-view day box
- **THEN** the task text changes color

#### Scenario: A day box
- **WHEN** the pointer is over a day rectangle or a year-view cell
- **THEN** its fill changes, and a highlighted year-view cell still reads as highlighted

#### Scenario: Hover survives a rebuild
- **WHEN** the dialog rebuilds while the pointer rests on a day
- **THEN** the day keeps its hover appearance without the pointer moving

#### Scenario: Behavior unchanged
- **WHEN** a player clicks a hovered number, task or day box
- **THEN** it does exactly what it did before hover feedback existed
