## Why

Scribe has dated tasks, date chips and reminders, but no place to see them laid out by day. Players asked for "a calendar you can place on the wall (like the chalkboard) and set tasks/reminders for a specific date." This is roadmap change 5: the shared, wall-mounted calendar block and the dialog that shows its tasks as a list beside a month view.

## What Changes

- **A new wall-mounted Calendar block.** It hosts one shared Scribe document, exactly like the Chalkboard: same server-authoritative editor lock, autosave, guestbook, title, task kinds and pins (per player). It mounts on a wall like a painting. This change ships placeholder art only: a chalkboard-shaped model with its own simple texture and its own name. Drawing the month on the block's face is a later change (roadmap item 7). It is obtainable in creative only for now; a survival recipe and handbook entry come later.
- **A Calendar view is the landing view of the block's dialog.** It is a split view. The left side lists the block's tasks ordered by date with filter pills: All, Today, Upcoming, Past, Overdue, Completed, Incomplete, Undated. The right side is a month view: one rectangle per day with the day number top-left, wrapped to the world's days per month (there are no weekdays), an accent border on today, previous and next month buttons, and a Today button shown when the view is not on today's month.
- **Tasks are still created and edited in the existing Edit tab.** The Calendar view does not create or open tasks itself; clicking a day filters the list, and creating a task by clicking a day is the follow-up `add-calendar-day-click`. Right-click a task for the existing row menu (Add or Change date, Clear date, Pin, Delete). How a calendar-aware editor should look is left for a follow-up change once the month view exists. The Edit, Pinned and Guest Book tabs stay; undated tasks appear under an "Undated" section of the list.
- **A calendar document never deletes a task through the Completion Policy.** On a calendar block, Delete behaves like Sink. A task is only removed when a player deletes it by hand.
- **The month view shows each task on its own date**, completed ones struck through and dimmed, using the existing date chip rules and status colours.
- **Out of scope:** click a day to create a task and click a task to edit it (a follow-up, with the editor's design), the year view (item 6), the drawn block face (item 7), drag to reschedule (item 8), repeat cadences (5b), a survival recipe, handbook entry and wiki page, and any change to the date model or save formats. No save-format change: a calendar block stores an ordinary document.

## Capabilities

### New Capabilities
- `calendar-block`: the wall-mounted shared calendar block, its Calendar view (filterable task list, month view, Today button, row menu), the Delete-behaves-like-Sink rule, and its placement and registration.

### Modified Capabilities
- `scribe-document-policy`: a document policy can say its host never deletes on completion (Delete maps to Sink); the calendar host reports it and leaves caps and pins uncapped.

## Impact

- Core: a new pure month-view model (days of a month, tasks per day, today and clamped days) and a calendar list filter rule with unit tests, built on `ScribeDateRules.Classify` and `IScribeCalendarShape`; a `ScribeDocumentPolicy` flag and the effective-policy mapping used by `ScribeCompletion` callers.
- Mod: `BlockScribeCalendar`, `BlockEntityScribeCalendar`, `GuiDialogScribeCalendar` (thin subclasses over the writing-station and dialog bases), a new Calendar view in `ScribeDialogBase`, the registration in `ScribeModSystem`, the server and client completion call sites that apply the effective policy.
- Assets: block type JSON, shape and textures (placeholders), GUI background, lang keys in all 13 locales, creative-inventory entry.
- Tests: Core model and filter tests, Atlas scenarios for the Delete-as-Sink rule on server completion, lock and pin behaviour; the dialog itself is playtested.
- Compatibility: no format change, so no downgrade risk. Older builds do not know the block and show it as missing.
