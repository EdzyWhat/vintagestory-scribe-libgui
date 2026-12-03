# Calendar and dated tasks: design decisions

The decisions behind the calendar block, dated tasks, reminders and repeats, all shipped in 1.5.0. Open work is in [`ROADMAP.md`](../../ROADMAP.md). The driving request, from a
Scribe user: "a calendar you can place on the wall (like the chalkboard) and set tasks/reminders for a
specific date." The work shipped as OpenSpec changes, now archived in `openspec/changes/archive/`. Reference mods reviewed:
Calendar Handbook (TheJimmyBlaze) and Wall Calendar (nikok).

## Decisions

### Model
- **A date is an optional field on a task, not a new task kind.** Any document block can carry one
  in the data model. The UI offers dates on plain Tasks, Trackers, Links and Crafts (never notes or quest objectives), and repeat on plain Tasks only. Assigned due dates travel with all four kinds. Reminder lines and the Calendar print each row's display text (a Tracker's `have / need` and item name, a Link's label). Removing a date turns the task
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
  assigned task keeps the due date its assigner gave it (assigned due dates are fixed at send time and cannot be changed afterwards); a dated
  assigned pin is treated like any dated pin by reminders.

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
- **Status is steady text, not blinking.** Chips read "Set for today", "In N days" and "Still open (N days)" (see "Dates read as plans"), with the reminding state in an accent colour.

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

### Calendar dialog details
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
