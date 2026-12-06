# Build notes, ticket 18 copy window (part 2 of 2)

## Built
- "Make a new Setting from this one": writes `class <Name> : <Old> {}` (new Save Key = class name), after compile adds it under the original with the original's data (`Editor/Copy/NewSettingCopier.cs`, `NewSettingJob.cs`, `SettingTypes.cs`).
- Setting's "Copy…" button opens the window with the two choices; "Change how it looks" copies a Row for the menu.
- Fixed a part-one bug: `MakeCopyWindow.Start(request)` clashed with Unity's `Start` message (Console error). Renamed `Begin`.
- `OwnLookCard` got `NoAutoStaticsCleanup` (6.7 guard): it was a new UAL0013 warning.

## Commits
- Part one 64bcde4a. Part two: NOT COMMITTED. The commit was denied by the auto-mode classifier. Files are staged in the library (`git add` done); run `git commit` to finish.

## Checked
- TEST: 4 new tests (NewSettingTests), Settings assembly 204/204 on Unity 7. Lint (Settings, --since 5f32b6b3) 0 errors.
- LOOK: copy-window-setting.png (two choices, name, folder).
- PLAY (partly): real Make-a-copy run in the Lab made FOVSettingCopy; Play: set copy to 77, FOV stayed 120, keys differ. Done through the Settings API, not menu clicks.

## Not checked
- BLOCKED: Unity 6.7 compile and tests in GmStrangerTest: needs the commit first (clone syncs from main).
- NOT DONE: Play of a copied menu (one-menu warning, headers, padding, virtual-stick navigation); Fill Rows with a copied Row; page flag for duplicate Save Keys (SaveKeyCheck.Duplicates into card 1); Registry right-click entry.

## Surprises
- A new Setting writes a .cs file in the chosen folder and triggers a recompile.
- Lab test files restored after the probe (script and registry removed).

## Repo state
- Library main: staged, uncommitted (see above). Lab Assets unchanged by me; its M files were there before.
