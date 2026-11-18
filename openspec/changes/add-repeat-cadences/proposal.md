## Why

A dated task can only repeat yearly, and the flag does nothing: no code moves the date forward (`ScribeDateRules.NextOccurrence` exists and is unit-tested but is not called). Players want the Google Calendar repeat model (daily, monthly, yearly, or every N of a unit, with an end rule) and a repeat that actually repeats. A repeat is a new task at a new time, not the same task coming back: completing a repeating task creates the next one. This is roadmap change 5b, planned after the calendar block (change 5), and it settles what Delete does to a repeating task.

## What Changes

- **A repeat is a cadence plus an end rule.** Cadence is *every N days, months or years* (N from 1 to 999). End rule is *Never*, *On a date* or *After N occurrences*. There are no weekdays, because the world has none. The single "Repeat yearly" flag is replaced.
- **Repeat submenu in the row menu.** A dated task's menu (a plain Task that is not itself a subtask; it may have subtasks) shows **Repeat** with a second menu beside it: Does not repeat, Daily, Monthly, Yearly and Custom. The current choice is ticked. Choosing a preset replaces any end rule with Never. Custom opens a small window: "Repeat every N [day/month/year]" and an "Ends" group (Never, On a date, After N occurrences).
- **Completing a repeating task creates the next one, under every completion policy.** When a repeating task is checked and its series has not ended, the server inserts a new task: new id, same text, the same cadence and end rule (an After N count reduced by the occurrences stepped), no check, **no subtasks**, dated the first occurrence strictly after the old date and on or after today. It sits below the completed task's run of subtasks so it never adopts one. The completed task then follows the player's Completion Policy and Subtask Behavior as for any task (Delete removes it; Keep leaves it checked as a record) and no longer carries the rule. The completing player's pin follows to the new task. It works from the read view, HUD, Pin Tab and the editor view (the editor inserts into its own copy, and an open editor adopts instances the server inserts). If the document is full, the completion still goes ahead and the player is told no next task was made. There is no rollover and no server hook on load or view: nothing changes unless someone completes the task.
- **Tasks with subtasks may repeat; subtasks cannot.** A parent repeats without copying its subtasks. A subtask can be dated but is never offered Repeat.
- **Save format.** The document codec moves to v15 to carry the repeat rule. Existing "Repeat yearly" tasks load as *Yearly, every 1, never ends*. JSON and TSV import and export carry the rule.
- Assigned tasks, notes, trackers, links, crafts and subtasks never repeat. An assignment carries only a due date.
- **Out of scope:** reminders (4b, separate change), copying subtasks to the next instance, repeating subtasks, weekdays, how the calendar block lists repeats (it shows each task's own date).

## Capabilities

### New Capabilities
- `task-repeat`: the repeat rule, its end rules, the next instance made on completion, the pin rule, and the Repeat submenu and Custom window.

### Modified Capabilities
- `dated-task`: the next-occurrence requirement generalizes from yearly to every cadence; the persistence, TSV and invalid-date requirements speak of a repeat rule.
- `notebook-task-dating`: the Repeat yearly entry is replaced by the Repeat submenu; the row menu, lock, one-operation (including the older client's Repeat flag) and assigned-date requirements follow; "Repeating does not change completion" now also creates the next instance.
- `task-row-context-menu`: submenu and Custom window close rules.
- `pinned-task-tab`, `assignment-multi-item-creation`: wording follows the repeat rule (no other main requirement restates Repeat yearly; remaining "repeat state" wording stays accurate).
- `codec-migration`: document codec v14 to v15, and the progressive-read requirement allows a second named defaulting method.

## Impact

- Core: new `ScribeRepeat` value type; `ScribeBlock`/`ScribeDocument` (replace the `RepeatYearly` flag, set and read the rule); `ScribeDateRules.NextOccurrence`; `ScribeCompletion` (inserts the next instance on completion); `ScribeDocumentCodec` v15, JSON and TSV codecs; `ScribeRowMenuEntries`.
- Mod: row menu host gains a submenu and the Custom window; the server's completion paths and the editor's own completion insert the instance, the editor merge adopts server-inserted blocks, and the server pins it; `ScribeSetTaskDateMessage` carries the rule.
- Lang: the keys listed in tasks 3.4 in 13 locales; the obsolete Repeat yearly key is removed.
- Tests: Core rule tests, codec golden bytes, Atlas scenarios for each completion policy, pins, subtasks and a locked document.
- Downgrade: a v15 document is unreadable by older builds; release notes carry the warning.
