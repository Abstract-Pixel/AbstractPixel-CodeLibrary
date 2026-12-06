# 17 batch 5 build notes (rows 4 and 5, Rally)

Start commit 4ef8a66c (library). Rally Editor 6.3, Steam closed, no Rally commit.

## Built
- Nothing new in the library. Rally's Settings menu already had AutoSpatialNavigation on its root (HEAD) with the three tab lists nested as AutoVerticalNavigation, like the library prefab. No prefab edit needed.
- Rally's library clone (736a6874, save v1) cannot take main. I copied the 12 Core navigation files (batches 1-3) into it, uncommitted: Core/Runtime CommonUtilities InputDeviceTracker, SelectionMemory/, UiUtilities AutoSelectUIOnEnable, Deprecated/, SpatialNavigation/, StayInLineOnLeftRight; old AutoSpatialNavigation.cs and AutoVerticalNavigation.cs removed (GUIDs kept). Rally compiles clean (6.3).

## Checked
- Row 4 PLAY PASS: `settings_dropdown_controller` (virtual pad) 72/73 steps; the 1 fail is noNewErrors from Rally's own registry (UIScale/FpsCounter rows not in SettingsRegistry, Steam init), not navigation. New `kb_probe` (keys) PASS 54/54, 6 asserts. Stills `stills/b5-*`.
- Row 5 BUILD: dev player (Mono) built, Result Success. Virtual pad (reflection, `virtual-pad-player.sh.txt`) in the player: Settings opens with row 1 selected; Down and Up walk all 10 Display rows (Reset To Defaults included) in order and loop; sliders change with Left/Right (64>73>82>91>82); dropdown opens with South; tabs switch with shoulders. Player.log: 0 exceptions in run 2. Save 20/20 hashes match after restore.

## Not checked / findings
- FINDING 1: East with a dropdown list open closes the list AND leaves Settings (main menu, PLAY selected). Repro: Settings, South on Screen Resolution, East. Row 3 fails in Rally. Not compared with the old code.
- FINDING 2: shoulder tabs: Right on the last tab (Controls) leaves nothing selected; going back, Gameplay is selected "none" (Audio and Graphics fine).
- FINDING 3: keyboard first Up in the Editor main menu selects PLAY or QUIT depending on timing (flaky).
- Mouse after gamepad; real OS keys in the player; level-2 and quit/relaunch: UNVERIFIED.

## Surprises
- Rally library clone now holds uncommitted Core files; Rally scenario `AgentScripts/Probes/Scenarios/kb_probe.json` added (untracked).
- The build rewrote 5 owner fonts/materials; restored from backup, all 18 match.

## Decided without you
- Copy files instead of moving the clone to main (main cannot compile in Rally).
