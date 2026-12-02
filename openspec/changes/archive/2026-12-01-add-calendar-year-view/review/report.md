# Review: add-calendar-year-view   (2026-11-19, round 1)

## Paraphrase (from the comprehension reviewer, verbatim)
The Calendar dialog has a left filterable task list and a right-hand month view. This change adds a Year button to the month view's header row. Clicking it swaps the right-hand side for a year view: twelve small month grids showing only day numbers. Days that hold at least one dated task (done ones included) get one highlight color, with no count scale, and today keeps the accent border. Clicking a day opens the month view on that month with that day selected, which filters the list. Clicking a month name opens that month with no day selected. The year view has previous year, next year and Today buttons and a title with the year. The range is Year 1 to today's year plus 10. The view mode and viewed year are dialog-only and are not saved. Under the hood, a new pure Core model, `ScribeCalendarYear`, computes the marked days and the year navigation. The dialog and `ScribeCalendarContent` gain the view flag, the layout and the click handlers, and new lang keys are added in 13 locales.

No paraphrase mismatch.

## Findings
| # | Severity | Where | Finding | Raised by |
|---|---|---|---|---|
| 1 | Major | spec: day click; design D3; task 2.2 | A year-view day click says "select" but the month view's `OnDayFilter` toggles; reusing it would clear an already-selected day. "Exactly as the month view does" is wrong. | Spec critic, Design critic, Readiness, Comprehension |
| 2 | Major | spec/design/tasks | Open create popup (`createDay`) and armed Handbook day (`armedDay`) are not cleared when entering the year view; `TryDivertHandbookAdd` would still fire. | Spec critic, Design critic, Readiness |
| 3 | Major | spec: no way back | The only exits from the year view are a day or month-name click; nothing returns to the month view unchanged. | Spec critic, Readiness |
| 4 | Major | spec/design D5/tasks 2.1, 3.1 | Header order contradicts itself. The real month header is Today, previous, next, title. The year docs say "previous, next, Today"; "Year after Today" is ambiguous; task 3.1 has no replacement text. | all four |
| 5 | Major | design D5 | Small-cell behavior has no floor, no hit-target rule, no overflow rule, no large-days-per-month scenario; widget count on every rebuild is unconsidered. | Spec critic, Design critic, Readiness, Comprehension |
| 6 | Major | design D2; spec | "An existing palette entry" is unnamed; precedence of today border, selected day and has-task fill is undefined. | Comprehension, Design critic, Readiness |
| 7 | Major | spec: draws twelve months | The selected day is not shown in the year view while the list stays filtered by it. | Comprehension, Spec critic, Design critic |
| 8 | Major | spec/design D4 | The year range hides tasks and months beyond today + 10 (month view reaches 9999), and Year clamps the viewed year silently. Design gives no rationale; `LastYear` must also cap at 9999. | Design critic, Spec critic, Comprehension |
| 9 | Major | spec; add-calendar-day-click | The in-flight "Day clicks are one behavior for every day view" requirement names the year view and says it filters or creates exactly like the month view. This change differs. | Spec critic, Readiness |
| 10 | Major | proposal; tasks 3.1 | Task 3.1 edits another in-flight spec in place; archive order is unstated. Roadmap item 6 still says "shaded, stronger with more tasks". | Comprehension, Design critic, Readiness |
| 11 | Major | spec/tasks 2.3 | New lang keys are unnamed. The existing `calendar-month-title` is "{0}, Year {1}", so a year title needs its own key. | Comprehension, Readiness |
| 12 | Major | design D1; task 1.1 | Core API underspecified (return type, signatures, `LastYear(today)`, clamping today with `shape.Clamp`). | Readiness, Design critic |
| 13 | Major | design D3; tasks | Dialog transitions (enter year, day pick, month pick, clamp) are untested logic in the Mod layer. | Design critic, Readiness |
| 14 | Major | spec: view state | Whether the year view survives a tab switch (the month view restores across tabs) is undefined. | Spec critic, Readiness |
| 15 | Major | spec | Repeating tasks: the year view marks only the stored date; future repeats are not shown. | Comprehension |
| 16 | Major | design D3; spec | A month-name click clears the selected day, an unrequested change to the list. "or today's month" in D3 is unexplained. | Design critic |
| 17 | Nit | spec | Today button visibility in the year view (month spec: always shown; `IsTodaysMonth` comment says hidden). | Design critic, Readiness |
| 18 | Nit | spec | Right-click and other buttons in the year view unspecified. | Spec critic |
| 19 | Nit | spec/tasks | Missing scenarios: Previous stops at Year 1; done-only day is marked; world year advances while open (range moves, re-clamp); task dated outside the range; today and a marked day on one cell. | Comprehension, Spec critic, Design critic, Readiness |
| 20 | Nit | design D1 | Year model should be a single pass over the blocks and be tested against the union of twelve month models. | Design critic |
| 21 | Nit | spec | The day-change rebuild covers the highlights and range too; D6's claim about `OnRenderGUI` is unverified. | Comprehension, Spec critic |

Code claims checked: the month header order is Today, previous, next, title (`ScribeCalendarContent.cs:301-308`); `calendar-month-title` is "{0}, Year {1}" (`en.json:305`); `ScribeDate.MaxYear` is 9999; `armedDay` is read in `TryDivertHandbookAdd` without a view check. All true.

## Triage
| # | Verdict | Reason / proposed fix |
|---|---|---|
| 1 | Fix | Year-view day click sets the selection, never toggles; add the already-selected scenario; drop "exactly as the month view does". Spec, design D3, task 2.2. |
| 2 | Fix | Entering the year view clears `createDay` and `armedDay`; the year layout never receives the popup; `TryDivertHandbookAdd` ignores a day while the year view shows. Spec scenario, design D3, task 2.2, playtest. |
| 3 | Ask | Options: a Month button in the year header; or the Year button toggles. |
| 4 | Fix | Month header: Today, Year, Previous, Next, title. Year header: Today, Previous year, Next year, title. State both in the spec and give the replacement sentence in task 3.1. Depends on 3 if a Month button is added. |
| 5 | Fix | Set concrete rules: whole cell is the hit target; font a fixed fraction of the cell with a floor; below the floor the numbers are dropped and the cell stays clickable; no scrolling; scenarios for 9 and 30+ days per month. Floor value is a number to tune in-game and recorded as such in the design. |
| 6 | Fix | Name the palette entry in the design at implementation time from the existing scheme (a fill that keeps the number legible); precedence: has-task fill, then today border, then selected border, all of which can show at once. |
| 7 | Ask | Show the selected day with the heavier border (matches the month view) or not at all. |
| 8 | Ask | Options: keep today + 10 and say so, with the cap at 9999; or let the range include the viewed year. |
| 9 | Fix | Reword the day-click requirement in add-calendar-day-click in place so the year view is an explicit exception (a separate "open month at day" callback). Task 3.1. |
| 10 | Fix | Task 3.1 also rewrites the roadmap year-view description (one colour, day click); proposal and tasks state the apply order (add-calendar-block, day-click and typed-create before this). |
| 11 | Fix | Name keys: `calendar-year` (button), `calendar-year-title` ("Year {0}"), reuse `calendar-today`; previous and next reuse the month view's arrows. List them in task 2.3. |
| 12 | Fix | Give signatures in design D1: `ScribeCalendarYear.Build(year, blocks, today, shape)` returning twelve `ScribeCalendarMonthGrid` (month, day count, marked and today flags per day); `LastYear(today)` capped at `MaxYear`; `Clamp(year, today)`. Use `shape.Clamp(today)`. |
| 13 | Fix | Put the transitions in a Core `ScribeCalendarView` record with pure methods (enter year, pick day, pick month, clamp) and unit-test them. Task 1.1. |
| 14 | Fix | The year view and viewed year survive a tab switch, like the month and filter. Spec scenario, design D3. |
| 15 | Fix | State repeats are not projected (as the month view) and add a scenario. |
| 16 | Ask | Month-name click: clear the selected day, or keep it. |
| 17 | Fix | Today is always shown in both views; remove the "hidden" wording from the spec; scenario. |
| 18 | Fix | Only left-click acts in the year view. |
| 19 | Fix | Add each scenario listed. |
| 20 | Fix | Design D1: one pass; task 1.1 adds a test that the marked days equal the union of the twelve month models. |
| 21 | Fix | Spec: the rebuild updates the border, highlights and range. Task 2.2 verifies the existing check redraws the year view. |

Asks 3, 7, 8 and 16 are the user's call.

## Resolution (round 1)
Asks answered by the user: (3) a Month button in the year header plus the month-name click leave the year view; (7) the selected day gets the month view's heavier border; (8) one cap of Year 255 for both views (`ScribeDate.MaxYear` 9999 to 255, replacing today + 10); (16) a month-name click clears the selected day.
All Fix items were applied to the proposal, the new `calendar-year-view` and `dated-task` delta specs, the design and the tasks. `openspec validate --strict` passes.
