# 08a builder notes (batch 1 rows 1-5, batch 2 rows 6-9)
## Built
Batch 1: page, card 1, card 2 list (search, tabs, rows, drag). See git 4988431b..279c6357.
Batch 2: card 1 status lines come from `SetupStatus` (no Registry, not preloaded, two Registries + which one is used); `SettingsRegistryLookup` split into `FindPreloaded` and `RegistryPathsInAssets`. Cards 3-5 in `LaterCards.cs`, every control greyed with "Comes in a later ticket". Unticked row fades at once. `SettingsListCard` gets `[NoAutoStaticsCleanup]` (6.7 guard) to clear 3 Unity 7 warnings.
## Commits
Batch 1: 4988431b, 210a94be, 279c6357. Batch 2: bc68c0f2 (code), notes commit after it.
## Checked
- 1-5: see batch 1 (stills/page-*.png, search-fov-760.png; tests SettingsSearchTests, SettingsListOrderTests).
- 6 PLAY (Lab): set row 2's tick box off through its Toggle; Registry YAML went to exactly one `IsEnabled: 0`; Undo put it back to 1. stills/untick-row-zoom.png shows the row at 50%. Found and fixed: the fade waited for the page rebuild.
- 7 TEST: SetupStatusTests (5): none, preloaded, one not preloaded, two none preloaded (names the first), two one preloaded.
- 8 LOOK: stills/lower-cards-lab.png, matches approved-lower-cards-760 titles, controls and hints.
- Drag (leftover): pointer down/move/up sent into the panel on row 1's handle: Display row 1 moved to 2, badges updated, Undo "Move Setting" put it back. Same in the clip.
- Tests 88/88 (Lab EditMode, Settings). Compile clean: Lab (7), Rally (6.3, library at bc68c0f2), GmStrangerTest (6.7; only the old CanvasScalerSizes warnings). Lint 0 errors 0 warnings.
- Owner clip: videos/settings-page-fov-tab-drag.mp4 (480p, 9 s, 114 KB): search "fov", Display tab, drag by handle.
## Not checked
- UNVERIFIED with a real mouse: the Unity click permission timed out (owner away), so tick and drag were driven by UI events in the Editor, not the OS mouse. Steps: open the page, untick a row, drag row 1 by ≡ onto row 2, Ctrl+Z.
- The clip is Editor captures joined at 4 fps: no mouse pointer in it.
- 480 px width for cards 3-5 not looked at.
- Did not call the ui-uitk / codebase-design skills.
## Surprises
- With the Editor in the background the page does not rebuild after a change until the Editor ticks (delayed rebuild). In use the Editor has focus, so this should not show; the fade fix covers the tick box.
- Card 1 now shows a second line when there are two or more Registries, also when one is preloaded (green: which one is used).
- Card 3 shows only hints (no fake menu status lines), because the real check comes later.
## Decided without you
- `SetupStatusLine` in its own file (lint), test names shortened to the lint's limit.
## Repo state
Library main at the notes commit. Rally's library submodule checked out at bc68c0f2 (not committed in Rally). GmStrangerTest's library clone put back to f26b9950. Lab Registry asset restored to its earlier (owner's) working copy after each check; Lab `LabSettingsRegistry.asset`, `ProjectSettings.asset`, `_Recovery/` were already modified before me. Library: `Minimal Game.unity` and `06-.../PROMPT-checker.md` modified, not mine.
