# Build notes, ticket 18 copy window (part 2 of 2)

## Built
- "Make a new Setting from this one": writes `class <Name> : <Old> {}` (new Save Key = class name), after compile adds it under the original with the original's data (`Editor/Copy/NewSettingCopier.cs`, `NewSettingJob.cs`, `SettingTypes.cs`).
- Setting's "Copy…" button opens the window with the two choices; "Change how it looks" copies a Row for the menu.
- Fixed a part-one bug: `MakeCopyWindow.Start(request)` clashed with Unity's `Start` message (Console error). Renamed `Begin`.
- `OwnLookCard` got `NoAutoStaticsCleanup` (6.7 guard): it was a new UAL0013 warning.

## Commits
- Part one 64bcde4a. Part two 1e7329a7 (peer committed). Page flag, tests and stills after it: staged, peer commits.

## Checked
- TEST: Settings assembly 205/205 expected on Unity 7 (204 + PageProblemText, passed); Unity 6.7.0b4 (GmStrangerTest at 1e7329a7): compile 0 errors, 204/204. Lint 0 errors.
- LOOK: copy-window-setting.png; stills/copied-menu-display-tab.png (copy of the library menu after Fill Rows: 7 Rows on Display, spacing even).
- PLAY: copied menu opened in Play; with the old menu also on, the one-menu warning appears. New Setting: copy set to 77, FOV stayed 120, own Save Keys. Fill Rows on the copy added 27 Rows. Menu copy's Row navigation is Explicit, Down of Resolution = Screen Mode row.

## Own Rows (owner decision, follow-up)
- "Copy the menu" now also copies the four BaseUi*Setting Rows into the same folder and points the copy's slots at them; a Row already there is reused, never overwritten; Rows already in Assets stay. Test LibraryMenuCopy_OwnsRows (written with the code, no red run). Settings 206/206 on Unity 7. Still: stills/copied-menu-own-rows.png (looks the same as before).

## Not checked
- BLOCKED: virtual-stick/keyboard presses after the first did not move the selection in the Lab (also not with the keyboard), so I cannot tell the menu from the tool. Wiring is right. Needs a real controller or the Rally player.
- NOT DONE: Mouse/Controller headers (Controls tab) still; Registry right-click entry.

## Findings
- The one-menu warning names both menus 'TabButtons' (same object name): not helpful. Suggest naming the root menu.
- 6.7 warnings UAL0010/UAL0013 in Editor/GameCopy/GameCopyMaker.cs (ticket 09 file, not mine): add NoAutoStaticsCleanup under the 6.7 guard.
