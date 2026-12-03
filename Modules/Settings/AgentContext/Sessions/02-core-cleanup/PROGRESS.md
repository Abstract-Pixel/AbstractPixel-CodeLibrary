# 02 Core cleanup progress
Start ctx 97k (above START_MAX 80k: system prompt, tools, skills ~65k before any read; biggest read PIPELINE.md 1-98).
- [x] 1 ISettingBackend face, type switches gone (grep "is BaseSetting<" = 0 hits) ; ctx 205k
- [x] 2 Hooks optional, empty overrides deleted (library + Rumble; Rally not yet) ; ctx 205k
- [x] 3 Defaults in constructors ; ctx 205k
- [x] 4 Save Keys + shipped save test (EditMode) ; ctx 205k
- [x] 5 Resolution "w x h" + index conversion ; ctx 205k
- [x] 6 Duplicate + missing-setting bugs (SettingsCatalog) ; ctx 205k
- [x] 7 IsActive -> IsAvailable ; ctx 205k
- [x] 8 OptionsSetting<TOption> ; ctx 205k
- [x] 9 Folder/file typos (git mv with .meta) ; ctx 205k
- [x] 10 Registry moves to Rally (same GUID), library template, Lab copy (part 2) ; ctx ~190k
- [x] 11 Rally compiles, RunTimerSetting is a 4-line constructor, shipped save loads in Rally Play (part 2) ; ctx ~205k
ctx 225k at wrap (WRAP_AT 250k reached before rows 10-11 could fit).

## Handover
Done: rows 1-9, library commit 7d607eb6 (main, not pushed). Lab compiles clean; 17/17 new EditMode tests pass.
Next row: 10, then 11.
- Row 10: library `Modules/Settings/SettingsRegistry.asset` (+ .meta, same GUID) moves to Rally
  `Assets/[1]Project/ProjectServices/Settings/` in one step (delete in library commit, add in Rally). It holds Rally
  classes (CarVolumeSetting, RunTimerSetting) and Rumble's two Settings. Then a new library Template Registry (new
  GUID, library Settings only) and a Lab copy for `Runtime/SettingsTestScene.unity` (check which Registry the scene
  points at first).
- Row 11: Rally's clone of the library is at bc744fc3, with owner changes: record hashes first (GMAC PIPELINE
  "The owner's files"), fetch and check out the new commit. Rally `RunTimerSetting.cs` becomes a constructor with
  `DefaultValue = true;`. CarVolumeSetting already fine. Rally callers: RunTimerUI, StateAudioVolumeController,
  DevBuildGpuProbePreset (all use GetSetting/CurrentValue: should still compile). Then Rally compile + settings walk.
Open findings: PlayMode test run printed nothing twice (UNVERIFIED). Lint: 1 error left, pre-existing (CameraSensitivity folder has 9 scripts).
Uncommitted: none of mine. `AgentContext/Wayfinder/RUN-LOG.tsv` was already modified at start (orchestrator's).

## Part 2 (builder 2)
Rows 10-11 done. Found and fixed two load bugs from part 1 in Rally Play mode (see BUILD-NOTES). No handover needed.
