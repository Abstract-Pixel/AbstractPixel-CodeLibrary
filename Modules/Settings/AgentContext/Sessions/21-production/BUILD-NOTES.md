# 21 Production-ready: build notes

## Built
- Pass 1 (13a6a481): template volumes get their own mixer parameters; Lighting High 6 / Ultra 8; Borderless default; build puts a missing Registry back into Preloaded Assets.
- Mixer warning (33ddf2f1): a volume whose mixer lacks the exposed parameter warns once, naming the parameter, the mixer and the fix. Catalog page and troubleshooting say so.
- Upscalers (staged): 6000.7.0b11 removed `ENABLE_UPSCALER_FRAMEWORK`, so our guard sent b11 down the old URP-filter path, which offered only FSR 1 and STP. Every 6.7+ now uses URP's registered list (`UNITY_6000_7_OR_NEWER`). The ids match URP 17.7 on b11 (read from its source): fsr1/2/3/4, stp, dlss4, plus new MetalFX spatial and temporal. b11 returns an empty list (not null) before upscaling starts, which is now treated as "not ready, ask again" instead of a menu with only Off.
- Save safety (staged): a save with missing parts (null sections) gives one warning and loads what is there (it used to throw in every Setting). Values of Settings removed in an update stay in the file (CaptureData starts from the last loaded data). New file `Runtime/BackEnd/SettingsDataRepair.cs`.

## Checked
- TEST: Settings EditMode 254/254 in the Lab (Unity 7). New: SaveSafetyTests (3; two seen failing first), UpscalerChoicesTests.KnowsEveryB11Upscaler.
- Already covered by older tests: clamping (C03), bad option index, renamed key, missing key, a Setting that throws while loading. Missing or corrupt file: the SaveSystem's backup/defaults path.
- Compile clean in the Lab; lint 0 errors.
- Runtime cost: code scan of the 4 Update methods (SettingsRunner, FpsCounterOverlay, description trigger, row background) found no allocations.

## Not checked (for the checker)
- BLOCKED / NEEDS BUILD: upscalers on b11 in GmStrangerTest. The staged work must be on library main first (my commits were refused). Then: sync the library, build a release player, and for each upscaler: pick it in the menu, check the frame changes and `activeUpscalerName`, restart, and check it is kept. DLSS needs an NVIDIA GPU and FSR 4 needs RDNA4, so these must be hidden on other hardware. Also check MSAA turns off with temporal upscalers, and that the preset table and render scale still line up.
- Unity 6.3 compile (Rally): the guard change only narrows code to 6.7+; not compiled there.
- NEEDS BUILD: Borderless first launch; Registry repair after taking it out of Preloaded Assets; Profiler in a build for per-frame allocations (Settings, Appliers, menu open).
- Save safety in a player: hand-edit the Settings file (truncate it, set a section to null, add an unknown key), launch, and check one warning and kept values.

## Surprises
- Old 6000.7.0b4 projects (with the define) still work, but b4 projects without it now also take the new path (needs URP 17.7's list API, which b4 had only with the define): b4 without the define would not compile. Both stranger projects are on b11.
- Removed Settings' values now stay in the save file forever (small, by design).

## Decided without you
- Kept Exclusive Fullscreen as an option; lights 2/4/6/8.

## Repo state
- Staged in the library: UpscalerChoices.cs, UrpUpscaler.cs, UrpAssetSnapshot.cs, UpscalerChoicesTests.cs, catalog/volumes.md, SettingsManager.cs, BackEnd/SettingsDataRepair.cs(+meta), SaveSafetyTests.cs(+meta). Reason: commit refused by the permission check.
- `Samples/01 Settings Menu/Scenes/Settings Menu.unity` was already modified before my session started, so it is not mine. I left it alone rather than revert someone else's work.
