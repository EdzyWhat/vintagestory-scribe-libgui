## 1. Core

- [x] 1.1 Add Craft to `ScribeDateRules.CanCarryDate`; keep `CanRepeat` Task-only. Core tests: `IsDatable`, `ShowsDate`, `PinShowsDate`, `PinCanDate` and the reminder input accept a Craft; an assigned Craft is not datable; a note and a quest objective still are not; a Craft has no repeat.
- [x] 1.2 In `ScribeDocument.TryAddDatedBlocks` date only the depth-0 block of the batch (a Craft parent, a Tracker or a Link) and leave ingredient rows undated. Core tests: a Craft day add dates the Craft and not its ingredients, a Tracker and a Link day add still date theirs, and the doc comment is updated to match.
- [x] 1.3 Core test: a hand-dated ingredient Tracker keeps its date through `ReconcileCraftIngredients`.

## 2. Server and Atlas

- [x] 2.1 Atlas scenario: a Craft is dated, changed and cleared through the date message, a repeat set on it is refused, and an accepted assigned Craft is refused; a Craft day add through the Calendar lands dated on the Craft with undated ingredients.

## 3. Sibling edits

- [x] 3.1 Edit `add-calendar-typed-create`: replace the requirement "A Craft added on a day dates its ingredients" and its scenario with the Craft-dated, ingredients-undated behavior, and update its tasks and design wording that mention it.
- [x] 3.2 Edit `add-link-tracker-dates`: its statement of which kinds carry a date now includes a Craft, and its Atlas task 3.2 no longer expects a Craft to be refused; update any spec scenario that says a craft cannot be dated.

## 4. Docs and verification

- [x] 4.1 `docs/calendar-roadmap.md` and `CHANGELOG.md` (Changed: a Craft can be dated; a Craft added on a Calendar day is dated on the Craft).
- [x] 4.2 TESTING.md: rewrite `000001a5` ("Craft on a day") for the new behavior and add items for dating a Craft from the menu, its chip on a Notebook, the Calendar and HUD, no Repeat entry, and an undated ingredient list.
- [x] 4.3 Core and Mod builds, the Core suite and the Atlas suite pass; run restage.
