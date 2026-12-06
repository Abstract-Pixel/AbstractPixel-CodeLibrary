# 18 make a copy handoff

## Result
Built and tested in the library, not closed. Copy a menu, copy a Row type, copy the Registry and make a new Setting from an old one all work in code and tests. Two must-haves are not met or not checked on a real controller: a plain menu copy still uses the library's Row prefabs, and the copied-menu navigation was judged against the library menu, not a real controller.

## What you can do now
- Copy a Setting's window: "Make a new Setting from this one" writes a new class that inherits the old one, and adds it to the Registry after compile with the old data.
- The Setting's "Copy…" button opens that window. "Change how it looks" copies a Row for the menu.
- Copy the menu: a copied menu works, with its own Row navigation and headers.
- Registry right-click: `Assets/Settings/Make a copy of this Registry` opens the copy window with the Preloaded Assets note.
- One-menu warning now names the menu roots (`MenuCopyInstance`, `BaseSettingsMenu`), not both as `TabButtons`.

## Surprises
- A plain menu copy still points its four Row slots at the library Row prefabs until "Copy a Row type" is used. This is by design, but the ticket's wording said nothing should point at library assets.
- The Mouse and Controller headers are on the Gameplay tab, not Controls. Controls holds only the rebinding placeholder.
- The new Setting's Save Key is the class name.

## Verification
- Unity 7 (Lab): Settings EditMode 205/205 (204 plus PageProblemText). Compile clean.
- Unity 6.7 (GmStrangerTest): compile 0 errors, 204/204 at `1e7329a7`. Not rebuilt for later commits.
- Lint on Settings: 0 errors, 0 warnings (`--since 5f32b6b3`).
- Checker, Play: one-menu warning PASS (after the name fix). Mouse and Controller headers PASS (already there). Row padding and spacing PASS on Display. Navigation PASS, but only compared with the library menu (see below). Registry right-click copy: window opens (stills).
- Counts: PASS 4 (one-menu warning, headers, padding, Registry entry), PASS by comparison 1 (navigation), NOT MET 1 (library asset pointers), UNVERIFIED 1 (Duplicate Save Key page flag on a real page, per the builder's note), NEEDS BUILD 1 (6.7 test run on the latest commits).
- Lab scratch objects were not saved; `Assets/_Check18` deleted.

## What changed
- Library code in `Modules/Settings/Editor/Copy/`: `NewSettingCopier.cs`, `NewSettingJob.cs`, `SettingTypes.cs`, the copy window, `RegistryCopyMenuItem.cs` (in `Copy/Window`), and the page flag for Duplicate Save Key.
- `TabController.cs`: menu names in the one-menu warning.
- `OwnLookCard`: `NoAutoStaticsCleanup` (6.7 guard) for an Unity 6.7 warning.
- Commits: part one `64bcde4a`, part two `1e7329a7`, batch 2 `b3c8bc05`, checker `2606e4e7`. Library HEAD is `2606e4e7` at the time of writing.

## Repo and editor state
- Library repo: branch `main`, HEAD `2606e4e7`. Nothing staged at the time of writing.
- The ticket 09 file `Editor/GameCopy/GameCopyMaker.cs` gets two 6.7 warnings (UAL0010, UAL0013). Fix: add `NoAutoStaticsCleanup` under the 6.7 guard. Not done; this file is not ticket 18's.
- Rally's library clone and GmStrangerTest's clone may still be behind `2606e4e7`. Sync before a 6.7 test.

## Decided without you
- The new Setting's Save Key is the class name.
- The one-menu warning now uses the menu root names.

## Not done / not verified
- A copied menu's navigation with a real controller. Carried to ticket 13. The virtual-input harness drops presses after the first (D-pad, and keys in some setups). The checker compared the copy with the library menu, same presses, same order, and both moved every time. Steps: open the copied menu in Play with a real pad, walk Display to Back and back.
- Page flag for Duplicate Save Key on a real page: not built or checked in Play. Owner item if it matters.
- A plain copy's Row prefab pointers: not met by design. Owner decides: keep as is, or copy the Row prefabs on Create.
- 6.7 test run on the latest commits: NEEDS BUILD. Steps: sync GmStrangerTest to `2606e4e7`, compile, run the Settings tests.
- Setting window still (`copy-window-setting.png`) is in `stills/`. Not re-checked on the latest build.

## Traps found
- Running one CLI command per press makes the Editor lag: selection moves after the next tick. Send presses in one run.
- Unity's `Start` message clashes with a method named `Start`. The window method is now `Begin`.

## Next session
- Ticket 13 (per TICKETS.md). First: real controller walk of a copied menu (see above).
- Do not redo the copy window or the Registry entry. Their tests pass.
- Before a 6.7 run, sync GmStrangerTest to `2606e4e7`.
