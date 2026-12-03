## 1. Core

- [x] 1.1 Add a `ToggleIndent` entry to `ScribeRowMenuAction` and place it after Pin or Unpin and before the
  date group in `ScribeRowMenuEntries.For` for the Read, Editor and Pin Tab views, hidden on a read-only
  surface; add Core.Tests cases for each view, read-only, and ordering, and verify `dotnet test` on Core passes.

## 2. Menu wiring

- [x] 2.1 In `ScribeDialogBase.RowMenu.cs`, add the "Toggle indent" label and a handler that flips the row's current depth by `TaskId`; verify by opening
  the menu on a depth-0 and a depth-1 row in the Notebook.
- [x] 2.2 Editor view: route the entry and `OnGripTap` through one method that flips the depth on the
  scratch row, marks dirty and rebuilds; verify the grip tap still toggles and the menu flip saves.
- [x] 2.3 Read view: apply the flip to the round-trip copy and send `ScribeToggleTaskIndentMessage` behind the
  editor-lock refusal, like the date path; verify with an Atlas scenario (flip saved, flip refused under another player's lock).
- [x] 2.4 Verify parent flatten and mid-run promote keep depths and positions as in the specs, with an Atlas
  scenario for each.

## 3. Pin depth

- [x] 3.1 Stop `ScribePinStore` from mirroring `block.Depth` into an existing pin (remove it from the dirty
  check and the copy); keep the copy when a pin is created; verify with a test that a source depth change
  leaves the pin's depth alone and a new pin copies it.
- [x] 3.2 Add `ScribeSetPinDepthMessage`, its registration and server handler (set the player's pin depth,
  clamp to [0, 1], persist, refresh pin list and HUD); verify with an Atlas scenario including a depth that
  survives a reconnect.
- [x] 3.3 Pin Tab menu: send the message for the entry and update the row from the refreshed pin list; verify
  the source row's depth is unchanged afterward.

## 4. Text and docs

- [x] 4.1 Add the label key to every shipped language file and verify the locale check passes.
- [x] 4.2 Update the English Right-Click handbook article and add a CHANGELOG entry for the menu entry and the
  independent pin depth; verify the handbook text lists Toggle indent.
- [ ] 4.3 Run `build/restage.sh Debug`, then playtest the three views, the lock refusal, and the pin
  independence in game; record the items in TESTING.md.
