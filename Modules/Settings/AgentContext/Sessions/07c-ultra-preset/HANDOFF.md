# 07c handoff: Ultra Graphics Preset

## Result
Ticket 07c is done. Checker B gave VERDICT PASS (CHECK-REPORT.md, second part). The Graphics Preset has a fourth tier,
Ultra (then Custom). Ultra is the Unity quality level, its URP asset, and the option values of the Shadow, Lighting and
Terrain Settings. The Settings page's "Add Ultra" button adds all of it to a project that lacks it, with Undo. Old
saves keep their meaning. Onboarding's Ultra step was removed by the owner (2026-12-05) and moved to ticket 09.
Open items: one NEEDS BUILD (Rally build walk) and one OWNER item (watch the clip). Map row 07c says done.

## What you can do now
See OWNER-SUMMARY.md, section "What you can do now".

## Surprises
- Add Ultra also writes a new URP asset file "<name> Ultra.asset" next to the highest level's. Undo removes the quality
  level and the tier, but not that file (Unity cannot undo asset creation).
- With Ultra added, High's Upscaler Quality reads "Quality" (it was "Native" with three tiers). Ultra takes "Native".
- Ultra is heavier than High on the GPU: 4096 shadow maps, 250 m shadow distance, 4 cascades, bigger Terrain base map and
  more mesh trees.
- Lighting Ultra equals High (8 lights per object is URP's limit). The player sees "Ultra" on that row with no change.
- The preset is saved by tier name ("Ultra", "Custom"), not by list position. A build from before 07c reads a name save as
  missing and falls back to its Default preset (downgrade only).
- Rally's Render Scale reads "1" on the page, and "1%" in the in-game slider for 1.1. Rally's Registry has display range
  0..1.5; the library template has 10..150 (page shows 100). Rally data, not a 07c bug.
- Rally's Settings menu logs 8 Settings errors in Play (four Settings missing from its Registry, B2). Older than 07c.

## Verification
- Verdict: PASS (checker B). Verified code commit: 52f1f35b (last code change). Close notes 4307bc20; map close ae7fce32.
- Counts (CHECKS.md, final row state): PASS 13, FIXED 1, MOVED 1, GONE 1, OWNER 1, NEEDS BUILD 1, UNVERIFIED 0.
  PASS: lint, Settings suite, rows 1, 2, 3, 5, 7, 6.3, 6.7, the 08b slider and picker rows, B1/2 (Rally Play), old save.
  FIXED: owner correction (861650c9). MOVED: row 4 (onboarding Ultra to ticket 09). GONE: asmdef link removed by the owner
  correction. OWNER: row 6 clip recorded, owner to watch. NEEDS BUILD: Rally build walk.
- Tests: Settings EditMode 130/130, PlayMode 6/6 (Lab, Unity 7a16). Lint 0 errors, 0 warnings (12 files since b1f13151).
- Compile: Lab 0 errors. Rally (6.3, 6000.3.15f1) clean at 52f1f35b. GmStrangerTest (6.7, 6000.7.0b4) clean at 52f1f35b.
- Real input: Rally Play used the virtual gamepad and Unity's own mouse events on the Add Ultra button. Real OS mouse and
  keys were NOT used: a Windows Firewall prompt for rallyshift.exe blocked them. Not a real-mouse pass.
- Old-save check: a pre-Ultra save holding 2 loads High for Graphics Preset, Lighting, Shadow and Terrain.

## What changed
- Runtime, `Modules/Settings/Runtime/Implementations/GraphicsSetting/`: `UltraTier` (builds Ultra from High, per Setting),
  `GraphicsPresetUltra`, `GraphicsPresetSaveForm` (new, internal: save by name, old number saves shifted past Ultra),
  `GraphicsPresetSetting` (`CustomTierIndex`, `ReplaceTiers`, `PresetCount`, hidden `ultraAddedAtIndex`). Shadow, Lighting
  and Terrain Settings get an "Ultra" option at the end of their lists (`UltraOptions`).
- Editor, `Modules/Settings/Editor/Ultra/`: `UltraQualityLevel.AddWhereMissing` (quality level copied from the highest,
  URP asset copy, tier, options; Undo on the level and tier), `UltraPipelineAsset` (shadow distance 250, matches Shadow).
  Settings Page Setup card: "Add Ultra" button. Slider Defaults show the number the player sees (Render Scale 100).
- Tests added: UltraTierTests, UltraSaveTests, UltraHandChangeTests, UltraOptionTests, SliderDisplayTextTests.
- Developer effect: a game made from the template gets Ultra options only when it presses Add Ultra (the template Registry
  keeps three options). New Settings added from code get four. Settings.Editor has no new module link (the owner
  correction removed the EditorModules.Onboarding reference and its allowlist line).

## Repo and editor state
- Library (`LocalPackages/AbstractPixelLibrary`): branch main, HEAD ae7fce32, in sync with origin/main (fetched this
  hand-off). 07c code is on main. Uncommitted and not 07c's commit: `PROGRESS.md` in this folder (the builder's log,
  edited after commit), and many other sessions' .meta files and files (06 PROMPT-checker.md, RUN-LOG.tsv, Minimal Game.unity,
  SaveSystem C2/C3/C4, Settings 02-core-cleanup metas, WORKFLOW-INBOX.md). Left alone; stage by path.
  07c's own BUILD-NOTES-batch2.md, BUILD-NOTES-bugs.md, PROMPT files and several .meta files are untracked, not committed.
  Not recorded who commits them. See Not done.
- Lab (`Abstract_Pixel_Lab`): branch main, HEAD 542b5d3. Modified: `Assets/SaveSystemLab/Settings/LabSettingsRegistry.asset`
  (08b's still script, owner's file), `ProjectSettings/ProjectSettings.asset`, `ProjectSettings/QualitySettings.asset` (not
  recorded why), `LocalPackages/AbstractPixelLibrary` pointer (not recorded). Untracked `Assets/_Recovery/` (not 07c).
- Rally (`ProjectRallyShift`): branch main, HEAD b6b60aba6. Its library clone is detached at 52f1f35b. 07c left these
  uncommitted Rally files: `Assets/[1]Project/ProjectServices/Settings/SettingsRegistry.asset` (Ultra tier and the Ultra
  options), `ProjectSettings/QualitySettings.asset` (Ultra level), `Assets/General/Settings/PipelineSettings/PC_RPAsset Ultra.asset`
  (+ .meta, new). Not 07c: `SettingsMenu.prefab` (B2 rows), other owner and session files.
- GmStrangerTest (6.7 project): library clone detached at 52f1f35b. The project already has Ultra from a builder run
  (`ProjectSettings/QualitySettings.asset`, `Assets/S06SettingsRegistry.asset`, `Assets/Settings/PC_RPAsset Ultra.asset`).
  Path not recorded in the session files.
- Editor pop-up: Windows Firewall prompt for `ProjectRallyShift/Builds/SettingsDogfood/dev/rallyshift.exe` was open during
  checks. Its answer is the owner's (see Traps).

## Decided without you
- Anti-aliasing for Ultra: SMAA High + MSAA 4x. TAA left out (it smears the menu over the moving game).
- Ultra values (builder's pick, a clear step above High): shadows 4096 and 250 m, 4 cascades; Terrain base map 4000, detail
  distance 250, billboard 200, fade 30, 200 mesh trees; Render Scale at least 1.0; Texture Full; Upscaler Quality Native.
- Ultra is appended at the end of each list and placed before Custom, so saved numbers keep meaning.
- Add Ultra on a Registry that already has an Ultra tier moves that tier to the new options (builder 3).
- Hand change after a preset sets Custom (test UltraHandChangeTests).
- Owner correction (2026-12-05): onboarding Ultra step removed from game management setup; the Add Ultra button stays.

## Not done / not verified
- NEEDS BUILD, Rally build walk. Reason: not run in checker B re-check. Where carried: `Wayfinder/tickets/13-hardening-fixes.md`,
  "Carried from 07c". Steps: PIPELINE.md, "The Rally build walk". In the Rally player: Graphics Preset Ultra, read
  QualitySettings level "Ultra" and mainLightShadowmapResolution 4096; quit, relaunch: Ultra is back.
- OWNER, row 6: `videos/graphics_preset_low_to_ultra.mp4` (854x480, 17.7 s, 1.49 MB) recorded by the builder. Steps in
  OWNER-SUMMARY.md, "Owner items".
- OWNER, real mouse: Add Ultra and the Graphics Preset in Rally with your own mouse. Blocked until the firewall prompt is
  answered. Not a 07c pass.
- Not checked: the Rally Settings walk (PIPELINE.md) at 52f1f35b, not recorded in CHECKS.md.
- Moved: onboarding Ultra (row 4) is ticket 09's PLAY row, not 07c.
- Not committed: 07c's notes and metas listed under Repo and editor state. Not committed by the hand-off writer (only its own
  files were staged).

## Traps found
- The Windows Firewall prompt for Rally's dev build dims the screen and takes real clicks. Checker A could not use OS input.
  The owner must answer it (Private networks only). Do not answer it from a script.
- Add Ultra's URP asset file survives Undo. Delete it by hand if Ultra must go.
- A build from before 07c reads the new preset name save as missing (downgrade only).
- Do not launch a Rally player with Steam open (Steam Cloud took test saves before).
- Do not call SaveAssets in still scripts (08b rewrote the Lab registry that way).
- Rally's and the Lab's library clones are detached. The library has many unrelated changes; stage by path.
- Rally's Unity rewrote `.slnx` (churn) during checks.
- UltraTier uses hard-coded option indexes (SMAA_HIGH = 4, MSAA_4X = 2, option 3 for Shadow/Lighting/Terrain). They match
  the library lists, not a game that edited its lists (checker B note 1). Fit for ticket 09 or hardening.

## Next session
- Next ticket per map.md: 09 (Create Settings, Game Copy, Fill Rows and the game management hook), blocked by 08b (done), M7.
  Its section "Ultra quality level (owner, 2026-12-05)": the Settings onboarding checks for an "Ultra" Unity quality level and,
  if missing, runs `UltraQualityLevel.AddWhereMissing` and says so on its last page. Game management's setup must not add it.
  PLAY: a fresh GmStrangerTest 6.7 project.
- First: start from a fresh GmStrangerTest project. The current one has Ultra from a run (see Repo and editor state), so restore
  its QualitySettings.asset and S06SettingsRegistry.asset and delete `Assets/Settings/PC_RPAsset Ultra.asset*` first.
- Do not redo: UltraTier, Add Ultra action, the save-by-name logic, the Ultra option lists, the slider display (07c code).
  09 reuses them.
- Also before 09 closes, or in hardening: the Rally build walk (NEEDS BUILD above) and the B2 Rally data question (owner).
