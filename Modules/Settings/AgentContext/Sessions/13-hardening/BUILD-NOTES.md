# 13 batch 1 (code-read fixes): build notes

Built (Settings module, library `main`, nothing committed, per the prompt):
- C02 `SettingsManager.RestoreData`: try/catch per Setting, error names the Setting, load continues.
- C03 `BaseSetting.MakeAllowed` hook, used on load and on Set. Sliders clamp to Min..Max; option lists fall back to the Default.
- C04 UI Scale and Camera Shake handlers call `ApplySettingLogic` (checks Enabled and Available).
- C05 `UrpAssetSnapshot` records and restores `upscalingFilter` (only in the Unity 6.3 branch, same guard as `UrpUpscaler.Use`).
- C07 `SceneVolumes.FindAll` now reads inactive Volumes too; `LocalVolumeOffsets.Rebuild` no longer skips them.
- C08 empty Row: error names the Row path, Row hides. `SettingsCatalog.Find(null)` returns null.
- C09 `ResetToDefaults`: store all, apply once, re-check rules once, raise Changed, one save.
- C10 per-frame read walks cached lists (filled on scene load/unload): no array or list made per frame.
- C14 `isSilentlyUpdatingPresetUI` deleted. C15 Custom keeps the active Unity quality level; `DominantBaselineTier` and `ReapplyLiveSettings` deleted (399 -> 301 lines).

Commits: none (orchestrator commits). Diff base d8acf1da.

Checked
- TEST C02, C03 x2, C04, C07, C08, C09: pass. `Tests/EditMode/Hardening/CodeReadFixTests.cs` (the checker's file, moved; Explicit mark removed). Full Settings run 213/213 on Unity 7 (Lab).
- Compile Unity 7: clean (console 0 errors). Lint Settings --since d8acf1da: 0 errors, 1 old warning (BaseSetting public members).
- Lint GameManagement: no scripts changed.

Not checked
- BLOCKED C05 test and Unity 6.3 compile: no 6.3 Editor here; the change is behind the 6.3-only guard.
- UNVERIFIED C14, C15, C10: no failing-first test (C15 needs 2 quality levels with different URP assets: only GmStrangerTest has them; C10 is a garbage measure). Steps: GmStrangerTest Play, Low preset, set AA 8x: Preset says Custom and the Unity level stays Low.
- UNVERIFIED Unity 6.7 compile, GmStrangerTest sync, Rally build walk. Steps: PIPELINE.md.
- C07 test was not seen failing first (written after the fix).

Surprises
- Test asmdef now references URP Core and Universal; allowlist line updated (Decided below).
- C10: Volumes created after a scene load (spawned in code) are not seen by the per-frame read until the next scene load or unload.
- ResetToDefaults: Changed is raised after all Defaults are stored, so a Preset and its children now agree.

Decided without you
- Added `Unity.RenderPipelines.Core.Runtime` and `.Universal.Runtime` to the Settings.Tests line of `asmdef-allowlist.txt` (the Runtime assembly already has them).
- C10 uses a cache read on scene changes, since URP has no list-filling call for Volumes.

Repo state: library changes above plus owner files I did not touch (two Base UI prefabs, Minimal Game scene, a PROMPT-checker.md).
