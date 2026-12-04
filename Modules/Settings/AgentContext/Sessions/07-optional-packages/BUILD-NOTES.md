# 07 build notes

## Built
- Settings asmdefs (Runtime, Editor, both Tests) drop the Cinemachine and BroAudio `defineConstraints`; URP stays. The
  Runtime versionDefines still set `ABSTRACTPIXEL_CINEMACHINE` and `ABSTRACTPIXEL_BROAUDIO`.
- Every Setting class stays in `AbstractPixel.Settings` (Registry type names unchanged). Package code is behind `#if`:
  volume Settings (BroAudio call only; Unity mixer groups still work), Camera Shake, `ImpulseListenerGains`,
  `CinemachineCameraAxisApplier` (whole file), the Cinemachine branch of `FOVSettingApplier`, the `[NeedsApplier]`
  line on camera sensitivity and inversion.
- New `Runtime/Logging/MissingPackageReport.cs`: one error per missing package per Play, naming the package.
- From 06: Render Scale display 10-150 (code, Template, Lab copy, Rally Registry); `FloatSliderSetting.DisplayValueFor`
  holds the mapping; lint rule allows explicit interface properties (sample added in lint-rules r01).
- Lint clean-ups in touched UI files: `ShowBackendValue`, `ShowDisplayValue`, `HandleAvailabilityChanged`, access words,
  `Debug.LogError` to `SettingsLog.Error`.

## Commits
- Library main `9180d1bd` (code). Notes commit after it.

## Checked
- TEST: `RenderScaleDisplayTests` failed first (0.96 vs 100), pass now. EditMode 61/61, PlayMode 6/6 (Lab).
- BUILD (compile): scratch project on Unity 6.7.0b4, outside every repo: URP only 0 errors; +Cinemachine 3.1.8 0 errors;
  +BroAudio 0 errors; no Settings warnings. First URP-only run found 3 errors (duplicate Tooltip, `NeedsApplier`
  typeof) - fixed. Scratch project deleted.
- Lab compile clean (Unity 7). Rally compile clean (6.3) at library `9180d1bd`.
- PLAY (Rally, gamepad, scenario c06_rows): Settings opens, rows show; Render Scale reads 110% (save 1.1):
  `stills/rally_render_scale_110.png`. No Settings error, no missing Settings type in the run log.
- Lint `--since 19d0aa12 --module Settings`: 0 errors, 0 warnings. `test_lint.sh`: all PASS.

## Not checked
- UNVERIFIED: full Rally settings walk (master volume audible, FOV, restart, levels 2 and 9, deleted save). The c06_rows
  run timed out at step 92 (pause menu did not reopen after leaving Settings; same scenario as 06, not a Settings
  error). Steps: PIPELINE.md "The Rally settings walk".
- NEEDS BUILD: Rally build walk (checker's job, PIPELINE.md).
- UNVERIFIED: 6.7 run in GmStrangerTest itself; the 6.7 check used a fresh 6.7.0b4 scratch project instead.
- Not done (planned API change): renaming `ApplySettingLogicInstantly`, `LoadFromDataTransferObject`,
  `RemoveFromDataTransferObject` (ISettingBackend, 6 files). FSR on NVIDIA choice and 6.7 Play stay with the owner.

## Surprises
- A project without Cinemachine prints one error on every Play if its Registry has Camera Shake enabled (the
  Template has it on). Disable it on the Settings page to silence it.
- Without BroAudio, volume Settings still drive Unity Audio Mixer Groups, and print one error naming BroAudio.
- Without Cinemachine, objects holding a Cinemachine Camera Axis Applier show Missing Script (type does not exist).

## Decided without you
- Error on load, not hiding from "Add Setting": the classes must exist so the Registry keeps loading.
- 6.7 compile in a scratch project (also covers "URP only"), not by changing GmStrangerTest's library copy.

## Repo state
- Library main: `9180d1bd` + notes. Uncommitted, not mine: `Minimal Game.unity`, 06 `PROMPT-checker.md`, `RUN-LOG.tsv`, untracked metas.
- Lab: `Assets/SaveSystemLab/Settings/LabSettingsRegistry.asset` (Render Scale 10/150, mine, uncommitted: Lab commits are the orchestrator's).
- Rally: `SettingsRegistry.asset` Render Scale 10/150 (mine, uncommitted, Rally commits only the pointer; other diffs in
  that file are the owner's). Library clone detached at `9180d1bd` (pointer shows modified).
