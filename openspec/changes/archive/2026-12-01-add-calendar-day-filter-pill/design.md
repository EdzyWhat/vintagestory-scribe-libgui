## Context

`GuiDialogScribeCalendar` keeps the view in a `ScribeCalendarView` record; `SelectedDay` is the day filter, and the content widget shows `activeFilter: null` while one is set. `OnCreateSubmit` and `TryDivertHandbookAdd` both end with `view.WithSelectedDay(...)`. The pills are built from `ScribeCalendarFilterRules.All` in `BuildListPane`.

## Decisions

**D1. Drop the two `WithSelectedDay` calls.** Nothing else changes in the create path: the optimistic copy and the message are untouched. A create while a day is selected leaves that day selected.

**D2. The day pill is a separate widget, not a new filter value.** `ScribeCalendarFilter` stays the set of rule-based filters; a day is not a rule, it is `SelectedDay`. The content widget takes the selected date (null when none) and builds one more pill after the others from the same pill layout, with a distinct active color so it reads as a different kind of filter. Rejected: adding a `Day` member to the filter enum, which would need a payload and touch the counting and ordering rules.

**D3. Clicking it clears through the existing path.** It calls the same clear the selected day's second click uses (`view.ClearSelectedDay()`), so the list returns to the remembered pill filter, which is also what that second click does in the code today. The spec scenario says "returns to the filter chosen before"; the day-click spec's "previous pill is not restored" is reworded accordingly.

**D4. Label.** The label is the shared date text, `ScribeWorldCalendar.Format` with the player's Date order setting, the same as the Guest Book, History and the create popup's title. It adds no lang key. The day is the clamped day.

**D5. The pill shows whatever month is viewed**, because the day filter does. It has no count.

## Risks

- A long label (a long month name in some languages) wraps the pill row; the row already wraps, so it takes its own line.
- Create no longer showing the new task can look like a failed create when a filter hides it. Accepted: it was the player's request, and the task is in the list under its own filter.
