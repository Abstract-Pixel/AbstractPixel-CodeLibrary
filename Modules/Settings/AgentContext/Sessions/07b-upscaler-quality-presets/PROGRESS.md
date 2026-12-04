# 07b builder progress

Start size: 104k (above START_MAX 80k: system prompt, tools and the long memory index; no big file reads).
Start commit: aae825d9

- [x] MH2 vendor rule (TEST) — UpscalerForCardTests 7/7 — commit 4744c223 — ctx 144k
- [x] MH1 Upscaler Quality Setting logic (TEST) — UpscalerQualityModesTests 4/4 — 4744c223
- [x] MH3/4 Graphics Preset sets Upscaler + Quality, hand change -> Custom (code) — 4744c223, not played
- [x] B1 BroAudio volume at start (code) — 2d59d6a9, not played — ctx 185k
- [ ] MH1/3 assets: add UpscalerQualitySetting to SettingsRegistryTemplate.asset + Lab registry + Rally registry, with DependencyRule_UpscalerOn; AA mappings per tier
- [ ] MH7 Graphics tab: "Upscaling" heading, Upscaler + Upscaler Quality rows (GraphicSettingsPanel.prefab, Rally copy)
- [ ] MH8 scroll view per tab (BaseSettingsMenu.prefab + Rally copy), selection scrolls into view
- [ ] MH5 Rally PLAY rows, GmStrangerTest 6.7 DLSS row
- [ ] MH6 owner clip, MH8 scroll clip
- [ ] Older from 07: FOV 64%, Reset text over Sensitivity, Low+VSync -> Medium

## Handover

Reason: 5-hour plan window at 80% and context 185k with all asset/UI/Play work still ahead; a fresh builder from disk
is cheaper than finishing here (one-batch-per-builder rule).

Done: commits 4744c223 (logic + 11 tests, Settings EditMode 72/72) and 2d59d6a9 (B1). Lab compile clean, lint clean.

How the code works (read this, not the diff):
- `UpscalerForCard.Pick(vendorId, offeredIds)`: NVIDIA dlss4 > fsr1 > stp; AMD fsr4 > 3 > 2 > 1 > stp; others stp > fsr1; else Off.
- `UpscalerQualityModes`: Native 1.0, Quality .67, Balanced .58, Performance .5, Ultra Perf .33, Custom. Preset level
  table: lowest Performance, highest Native, second highest Quality, rest Balanced.
- `UpscalerQualitySetting` (OptionsSetting<int>): picking a mode Sets Render Scale; a Render Scale change shows the
  matching mode or Custom. Render Scale is the saved truth.
- `UpscalerSetting.UseBestForCard()`; first start (no saved Upscaler) calls `GraphicsPresetSetting.ApplyUpscalingOnly()`.
- `PresetUpscaling.Apply/Matches` is called from GraphicsPresetSetting Apply and its Custom check (it also listens to
  AnySettingChanged for the two Upscaler rows, since they are not tier mappings).

Next row: the registry assets. Anti-aliasing per preset is still data (tier mappings in the registry asset), set it there
to the ticket table. Then the menu prefab rows and the scroll view. Then pull library main into Rally's submodule and play.

Open findings / not checked:
- Not played anywhere yet. Watch for: preset Apply while the Upscaler list is not final (6.7 first frame) — UseBestForCard
  uses the placeholder list then; first start re-runs after the list is final, a preset change before the first frame
  would not.
- B1 in Rally dev player: Master 0.5 -> BroAudio mixer -6 dB after fresh launch, not yet checked.

Uncommitted paths: none of mine.

## Builder 2 (2026-12-04)

Start size 102k. 5-hour plan window already at 82% (resets 09:30 UTC, in 1h36m). The rows left (registry assets,
two prefabs, scroll view, Rally Play checks, two owner clips) need Editor work and a Rally player, far more than the
18% left. Window guard: started no row, nothing changed. Next builder: start after the reset, from the row
"MH1/3 assets" above; the handover above still holds.
