# 06 bug list (checker)

## B1 Probe runs write the Rally Editor's real settings save - FIXED (checker B)
- What: `useThrowawaySave: true` scenarios still rewrote `ProjectRallyShift/DebugSaveFiles/Global/Settings.json`
  (untracked, the Editor's Play-mode settings save).
- Steps: run `c06_walk` or `c06_rows` (scenarios/ here, pass the path to `run_scenario.sh`).
- Expected: the file is unchanged after the run. Actual: timestamp 2026-12-04T05:00Z, now holds BrightnessSetting -2.0,
  FpsCounterSetting 1, RenderScaleSetting 1.1, UpscalerSetting "off". No earlier copy exists, so it was not restored.
- Where: Rally's probe runner save swap, or Settings saving through a path the runner does not swap. Not checked which.
- Rerun after fix: any Rally PLAY row. Owner: press Reset to Defaults on Display and Graphics once in the Editor.
- Cause (checker B): the written file was the throwaway save, not the owner's. Save system v2 puts the debug folder
  next to `Assets` (`DebugSaveFiles/`), but `ProbeSaveIsolation.cs` still cleared the old `Assets/DebugSaveFiles`.
  So throwaway saves were never cleared and carried over from run to run. The owner's real Editor save is in
  AppData (`LocalLow/Abstract Pixel Studios/RallyShift/SaveFiles`).
- Fix: `ProbeSaveIsolation.cs` clears `DebugSaveFiles` (Rally `AgentScripts`, uncommitted like the rest of the Rally
  work, plus one README line). Checked: after c06 runs the folder is gone and `UseDebugPath` is back to 0.

## B2 Render Scale row reads "1%" in Rally - MOVED to ticket 07 "From ticket 06" (real; not from 06, since 2026-07-29)
- Still `stills/c06_rows_g_upscaler_open.png`: Upscaler Off, Render Scale slider value text "1%".
- Expected: 100% (or a clear unavailable look). Save holds 1.1. Check the slider's display mapping and whether a value
  above 1 is allowed, and how an unavailable row looks in Rally's menu.
- Cause (checker B): `RenderScaleSetting` maps 0.1-1.5 to a display range of 0.0-1.5 and the slider adds "%", so
  1.1 shows "1%", 0.52 shows "0%". The display range is also saved in every Registry asset (Rally's
  `SettingsRegistry.asset` line ~2210, the Template, the Lab's copy), so a code change alone does not fix Rally.
- Fix (not small: code + 3 Registry assets): display 10 to 150, in code and in each Registry; a test that 1.0 shows 100%.

## B3 Render Scale kept the URP asset's own value while the Upscaler was Off - FIXED (checker B, 5cd592a3)
- What: Upscaler Off, fresh throwaway save: URP `renderScale` stayed 1.1 (the asset's value), not full size 1.0.
- Why: the Registry's Setting objects live on between Plays (domain reload off). Render Scale ended the last Play
  unavailable, so the next Play started unavailable: no change, so `OnAvailabilityChanged` never wrote 1.0, and
  `ApplySettingLogic` skips unavailable Settings. In the Editor a low value left by an STP run would stay with Off.
- Fix: `BaseSetting.Initialize` sets `IsAvailable = true`. Test `InitializeMakesTheSettingAvailableAgain` failed first.
- Checked: Rally Play, Off: asset scale 1.0; c06_off PASS.

## Owner's Rally Editor save written by my mistake (checker B) - RESTORED (values, not bytes)
- A run of mine without `useThrowawaySave` wrote the real Editor save (AppData `.../RallyShift/SaveFiles/Global/Settings.json`):
  the runner switches the throwaway save off for such runs on purpose. It changed Upscaler (to FSR 1), Render Scale
  (to 0.1) and Graphics Preset (to Custom).
- Restored from the save's own backup (written one step earlier), with Upscaler back to Off: Graphics Preset 2,
  Render Scale 1.1, Upscaler off, every other value as loaded. The old file (1717 bytes, 2026-12-03 22:16) cannot be
  rebuilt byte for byte. Copy of the changed files: scratchpad `realsave-after-mistake`.

## B4 STP throws every frame in a Rally player build - FIXED (checker D, 1c1d9162 + 9256226d) (found in the build walk, checker C)
- What: picking STP in the dev player sets the URP filter to STP (read back), but every frame logs
  "Render Graph Execution error" + `NullReferenceException` at `STP.Execute` (core `Runtime/STP/STP.cs:1111`,
  `runtimeResources.setupCS` is null). 554 in about 6 s. Off or FSR 1 stops it. The Editor never shows it.
- Why: Unity strips STP's compute shaders from a build when no URP asset in the build has STP picked
  (`Editor/STP/STPResourceStripper.cs` reads `UniversalRenderPipelineAsset.isStpUsed`). Rally's URP assets all use
  Auto, so the build has no STP resources, yet the Upscaler still lists STP.
- Steps: build with `scenarios/checker-c/BuildSettingsDogfood06C.cs.txt`, launch, Settings > Graphics > Upscaler STP,
  read `Player.log`. Expected: STP upscales (or is not offered). Actual: errors every frame.
- Fix (not small: library code + a game choice):
  1. Library: offer STP only when its resources are in this build
     (`GraphicsSettings.TryGetRenderPipelineSettings<STP.RuntimeResources>`), so a saved STP falls back to Off with
     the existing log line. Also check the 6.7 `availableUpscalerIds` path the same way.
  2. Docs/README: "To offer STP in a build, set the Upscaling Filter of one URP asset in the build to STP."
  3. Owner: does Rally want STP? If yes, one of Rally's URP assets (quality levels) must pick STP.
- Rows to rerun: build-walk (STP row), stp stills in the player.
- Fix (checker D): `UrpUpscaler.StpCanRun()` asks `GraphicsSettings` for STP's resources (type found on the public `STP`
  class by name, since Unity keeps it internal; if Unity renames it, STP stays offered). `UpscalerChoices` drops STP
  when it is false, on both the 6.3 and the 6.7+ path. Test `StpHiddenWithoutShaders` failed first.
- Checked in the rebuilt dev player: list Off/FSR 1; a save holding `unity.stp` loads as Off with one log line; 0 errors.
- Still the owner's choice (item 3 above): to offer STP in Rally, set one of Rally's URP assets' Upscaling Filter to STP.
