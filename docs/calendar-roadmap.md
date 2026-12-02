# Calendar and dated tasks roadmap

Planning notes for the calendar block, dated tasks and date reminders. The driving request, from a
Scribe user: "a calendar you can place on the wall (like the chalkboard) and set tasks/reminders for a
specific date." Each numbered item below becomes its own OpenSpec change. Reference mods reviewed:
Calendar Handbook (TheJimmyBlaze) and Wall Calendar (nikok).

## Decisions

### Model
- **A date is an optional field on a task, not a new task kind.** Any document block can carry one
  in the data model. The UI offers dates on plain Tasks, Trackers and Links (never notes or quest objectives), and repeat on plain Tasks only. Assigned due dates travel with all three kinds. Reminder lines and the Calendar print each row's display text (a Tracker's `have / need` and item name, a Link's label). Removing a date turns the task
  back into a normal task, and its id never changes, so pins stay attached.
- **Dates are stored as year, month and day**, never as a day count since world creation.
  If the stored day is past the end of its month, it is shown clamped to the last day. This only
  matters if a world's days per month changes, which is not expected.
- **Displayed years count from 1** everywhere in Scribe, derived from `Calendar.TotalDays`, never the
  game's `Calendar.Year`, which counts from 0. The date text the server stores as an identity (Guest Book dedup,
  History, assignments) keeps its existing form and is never shown when a timestamp exists. Dates stored as
  text before timestamps existed keep their stored text. The month and year views run from Year 1 to Year 255.
- **Calendar shape comes from one place.** Vanilla Vintage Story always has 12 months, each with the
  world's days per month. The month length is asked for, never assumed, so a mod with uneven months
  (Solar Years) can be supported later.
- **Not supported:** multi-day tasks, durations, and Tablets (cuneiform font and small pin limit). An
  assigned task keeps the due date its assigner gave it (see "Dates on assigned tasks" under Later); a dated
  assigned pin is treated like any dated pin by reminders in 4b.

- **A Craft can be dated; its ingredients are not.** The Craft row carries the date, the Calendar day add dates the Craft and not
  its ingredient Trackers, and a Craft never repeats. An ingredient Tracker can still be dated by hand.

### Shared block, personal pins
- **A calendar block is shared** and shows only its own document's tasks, like the Chalkboard.
  Anyone can edit, using the existing editor lock. It is wall-mounted.
- **The personal view is your pins.** Pinned dated tasks show on the HUD and the Pinned tab, and only
  the pinning player is reminded.
- **The Calendar follows the Completion Policy.** It is not a special case: under Delete a completed
  task is removed, as on every other block.
- **Dates read as plans.** Chips say "Set for today", "In N days" and "Still open (N days)"; the HUD shows the
  status alone and Scribe windows add the date. Reminder lines keep their wording except the count line.
- **Clicking a calendar day creates a task dated for that day.** Creating an undated task first is
  still possible, and undated tasks appear in an "Undated" section of the list.
- **HUD order stays manual.** Date badges carry the urgency.

### Display
- **Dates use month names, never numbers**, so day-first and month-first cannot be misread.
- **Date order follows the language** (`scribe:date-format`). Vintage Story has a single `en`
  language, with no US or UK variant, and a mostly non-US audience, so the default stays day-first.
  A Setting can override the order: language default, day-month-year, month-day-year, or year-month-day.
- **Full month names first.** They are tried at a slightly smaller font on the HUD and Pinned rows.
  Short month names (12 new lang keys, translated per locale) are only added if that looks bad.
- **Completed dated tasks stay on the calendar,** struck through and dimmed.
- **The due state is steady text, not blinking:** `Due today: Plant flax`, with the prefix in an
  accent font color. Overdue uses a second, warmer color: `Overdue (2 days): Plant flax`.

### Reminders
- **Passive by default.** A pinned dated task always shows a relative badge ("in 2 days").
  At the reminder moment it enters the due state, and after its date passes while not done, the
  overdue state. Checking it off is the dismissal.
- **Chat reminders are opt-in** through Scribe Settings.
- **Reminder time is a Setting:** dawn (default), noon, dusk, or midnight. Dawn and dusk are read
  from the daylight at the player's position, falling back to a fixed hour (6 or 18) where they do not
  occur. Noon is half the world's hours per day. Midnight is when the date changes.
- **Remind days ahead is a Setting** (0 to 7, default 0).
- **A reminder fires once per date**, and on login for anything that came due while away, as a
  single "while you were away" line.
- **Reminders are computed on the client** from the pin snapshot, which gains the task's date.

### Repeats
- **Repeat is a submenu in the row menu, shown only on a dated, unchecked plain Task that is not a subtask**
  (never on notes, quest objectives, assigned tasks or the Pin Tab). It lists Does not repeat, Daily,
  Monthly, Yearly and Custom; Custom opens a window for "every N days, months or years" (1 to 999) with an
  end rule of Never, On a date or After N occurrences. A preset replaces any end rule with Never. Clearing
  the date clears the rule.
- **A repeat is a new task at a new time, not the same task coming back.** Checking off a repeating task
  completes it like any task, under the player's Completion Policy, and also creates the next instance:
  a new, unchecked task dated the first occurrence after the old date and on or after today, with the same
  text and rule. The next instance never has subtasks (subtasks are not copied) and sits below the completed
  task's subtasks so it never adopts one. Under Delete the checked task is deleted; under Keep it stays
  checked as a record. Nothing happens on load or view, so there is no rollover.
- **A task with subtasks may repeat; a subtask may be dated but never repeats.**
- Deleting or completing one instance leaves every other instance alone. The calendar shows each task on
  its own date.

## Changes

| # | Change | Depends on |
|---|---|---|
| 1 | `add-task-row-context-menu`: right-click menu on task rows (Edit, Pin/Unpin, Delete) | none |
| 2 | `add-dated-task-core`: date field, save-format bump, calendar shape, date formatting, status rules | none |
| 3 | Notebook dating: Add/Change/Clear date and Repeat yearly in the row menu, date chip, date picker | 1, 2 |
| 4a | `add-pinned-task-dates`: the pin snapshot carries the date, Pin Tab and HUD rows show the date chip, HUD chips follow the day | 2, 3 |
| 4b | `add-date-reminders`: reminding chip colour, opt-in chat alerts, login summary, reminder Settings | 4a |
| 5 | `add-calendar-block`: wall block, split view (filterable list plus month view), Today button. Month view: clicking a day to create a task is `add-calendar-day-click`, and adding a Tracker, Link or Craft to that day from the Handbook is `add-calendar-typed-create`; the editor's look around a calendar is a follow-up | 2, 3 |
| 5b | `add-repeat-cadences`: Repeat submenu (Does not repeat, Daily, Monthly, Yearly, Custom), Custom window with end rules, completing a repeating task creates the next instance | 3, 5 |
| 6 | `add-calendar-year-view`: Year button in the month header, 12-month grid with one highlight for days with tasks, a day click opens its month with the day selected, year navigation (Year 1 to 255), Today and Month buttons | 5 |
| 7 | `add-calendar-block-face`: month name, day grid, today marker, marks on days with tasks (shipped in 1.5.0) | 5 |

### Calendar dialog details (changes 5 and 6)
- **Left side:** the block's tasks ordered by date, with filters: all, today, upcoming, past,
  still open, completed, incomplete, undated.
- **Right side:** the month view or the year view.
- **Month view:** day rectangles with the day number top-left, wrapped to fit the world's days per
  month (there are no weekdays). Today has an accent border. Click a day's number or a task to filter the
  list to that day (an extra pill at the end of the filter pills then names the date, and clicking it clears the day), click empty space in a day to create a plain task dated for it (a small popup; creating does not filter),
  right-click for the row menu, previous and next month, a Year button, and
  a Today button, always shown, on one row with Year, previous, next and the left-aligned title.
- **Year view:** 12 small months with day numbers only. Days with tasks share one highlight, however many
  tasks they hold. Clicking a day opens its month with that day selected; clicking a month's name opens it
  with no day selected. The Year button in the month header swaps to Month here. Previous and next year
  (Year 1 to 255), and a Today button. There is no create popup.
- **Block face:** drawn in the world following the vanilla Sign's text renderer. This is new
  rendering work for Scribe.

## Later
Open work of every kind is tracked in [`outstanding.md`](./outstanding.md).

- **Drag to reschedule in the month view** (formerly change 8). Drag a task onto another day to change its date.
- **Assign in the row menu.** The `assignment-desk-block` spec makes the Create Assignments tab the only
  place assignments are created, so "Assign..." must route into that tab rather than create one directly.
- **Date picker improvements.** The first picker has month, day and year steppers; a month dropdown is a later option. Later
  options are quick choices (Today, Tomorrow, +3 days, Next month, First day of next season) and a mini
  month grid popover reusing the calendar's month view. Typed dates are out because parsing them in
  every language costs too much.
- **Exact reminder times.** These could be a Clockmaker's Notebook feature, matching how timers are
  gated. Time of day is simple enough technology (sundial-level) that it should not require a temporal
  gear.
- **Per-task lead time and reminder time.**
- **A non-colour reminder cue.** Reminding recolours the chip only; a glyph or text cue would help colour-blind players and the due-today and upcoming colours are not yet checked for contrast.
- **Month colors and seasonal art.**
- **Event colors** (a small fixed palette that reads on Scribe's backdrops).
- **Short month names**, only if full names do not fit.
- **Dates on assigned tasks (shipped).** The assigner dates the task before
  sending, in the source Scribe item or on the Assignment Desk's Editor tab (the Desk's own document, which
  now offers dates). The due date travels with the assignment, is fixed at send time and shows as a separate
  chip beside the assignment info on the recipient's copy, the Sent Assignment History row, the Inbox row,
  the Task Notice, the Pin Tab and the HUD. The assignee cannot edit an assigned task at all, including its
  due date, and nobody can change it after sending, so `IsDatable` keeps excluding assignments (it governs
  who may edit); chip visibility gets its own predicate. Changing the due date after sending (an assigner
  edit that pushes into the recipient's copy), and dating a staged row on the Desk, stay later options.
- **A "Dated" filter with date sections on read views.** A new filter on read views only (not the editor,
  HUD or Pin Tab) that shows just the tasks that have a date. It also adds the first grouped read view:
  collapsible accordion sections named "Upcoming & Overdue", "Today" and "Past", each with a caret and a
  header bar, in the style of Salesforce's activity timeline. Open points for when it is planned: the order
  and default open state of the sections, whether sections show counts, how the rows inside a section
  sort (by date), and how subtasks sit under a dated parent. The sections should reuse the existing
  collapsible and the date rules (`ScribeDateRules` status) so a task lands in the same section the chip
  says. This overlaps the calendar block's left-side filters (all, today, upcoming, past), so plan it after
  change 5 and share one filter rule with it.
- **Sorting the HUD by date** as an option.
- **Uneven month lengths** (Solar Years compatibility).

## Not planned
Moon phase, season band, multi-day tasks and durations.
