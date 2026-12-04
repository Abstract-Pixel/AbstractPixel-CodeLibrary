# 06 build notes (builder 2 - BLOCKED on Editor dialogs; parts 1+2)
Built: part 1 (Upscaler, FPS counter, rules, ResetCategoryButton, Template Registry). Part 2: Reset button on 3 tabs of
BaseSettingsMenu.prefab; Rally Registry + Rally SettingsMenu rows + Reset buttons (4 tabs); 6.7 compile fix.
Commits: a0544b28, cc11b14c, 061f5540 (prefab), 1b4ab09a (6.7 fix). Base a1568240. Rally changes UNCOMMITTED (see Repo state).
Checked:
- Compile Rally 6.3 clean (DLL 02:47 newer than code; no CS errors) - before 1b4ab09a, which does not touch the 6.3 path.
- Compile Unity 6.7 (GmStrangerTest 6000.7.0b4) clean after 1b4ab09a (Logs/Editor.log, no error CS). It FAILED before:
  availableUpscalerIds/SetUpscaler sit behind ENABLE_UPSCALER_FRAMEWORK in 6.7b4 URP; nothing defines it there.
- PLAY 6.7 (GmStrangerTest, RollABall): UrpUpscaler lists off, amd.fsr1, unity.stp; each sets URP upscalingFilter Auto/FSR/STP.
  Asset value restored. No Settings Registry in that project, so the Setting itself and the menu were not run there.
- Lint 0 errors.
Not checked:
- UNVERIFIED Lab (Unity 7) compile + EditMode tests after 1b4ab09a: Lab Editor stuck on a "Scene(s) Have Been Modified"
  save dialog for the owner's unsaved Minimal Game scene (opened by the test run); Cancel via AcceptUnityDialog.ps1 does
  not take. Owner: press Cancel/Don't Save yourself, then run the EditMode tests.
- UNVERIFIED all Rally PLAY rows + owner clips: run_scenario refuses (MainMenu scene has unsaved changes, likely from my
  SettingsMenu.prefab saves). Discarding them was denied by the permission check. Steps: save or reload MainMenu in the
  Rally Editor, then `bash AgentScripts/Probes/run_scenario.sh s06_walk` (scenario written: UI Scale small/large on the
  level-2 HUD, FPS counter, Upscaler FSR1/STP/Off at render scale 0.5, records Recordings/Probes/s06_walk_*.mp4).
- NOT POSSIBLE on 6.7b4: DLSS / FSR 2-4 - URP 17.7 in 6000.7.0b4 compiles the upscaler framework out (no
  ENABLE_UPSCALER_FRAMEWORK), so no package can register them. Packages NOT installed for that reason.
- NEEDS BUILD: Rally build walk (checker).
Surprises:
- Unity 7 swapped the plain menu's title font to its own new default on save; I pointed it back to the original font.
- Rally Reset buttons are copies of Rally's Back button (sound, feedback) with a dark box and a heading-font label.
- Rally rows: Upscaler sits right above Render Scale; FPS counter right below VSync.
- (part 1 surprises still hold: MSAA/render scale keep the player's choice while unavailable; Off = unity.auto on Unity 7.)
Found, not mine: ticket 05's CanvasScalerSizes.cs gives 2 CS0618 warnings on 6.7 (FindObjectsSortMode obsolete).
Decided without you: 6.7 without the framework uses the old upscalingFilter path (Off, FSR 1, STP), same as 6.3.
Repo state: library main 1b4ab09a, all mine committed. Rally: SettingsRegistry.asset and SettingsMenu.prefab modified
(ticket 05's uncommitted work + mine), Rally library clone at 061f5540 (needs 1b4ab09a). GmStrangerTest library clone
at 061f5540 + UrpUpscaler.cs copied in (uncommitted, = 1b4ab09a); its PC_RPAsset.asset change is the owner's.
