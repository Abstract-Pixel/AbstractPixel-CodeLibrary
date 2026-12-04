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

## Builder 2b (2026-12-04, after the window reset)

Start size 89k. Start commit 768c73f9.
- [x] MH1/3 assets: Upscaler Quality in template (38413a96) and Rally registry (uncommitted, see below); AA per preset — ctx 120k
- [x] MH7 Rally Graphics tab: "Upscaling" heading, Upscaler, Upscaler Quality, Render Scale (Rally SettingsMenu.prefab) — ctx 150k
- [x] MH8 scroll: library code 376849ee + 56aa19b8; Rally SettingsMenu.prefab scroll area + bar — ctx 175k
- [x] MH5/6 Rally PLAY + clips (videos/), stills (stills/) — ctx 210k
- [ ] MH7/8 in the library template prefabs: BLOCKED, see Handover 2
- [ ] GmStrangerTest 6.7 DLSS row; B1 in a Rally dev player; older 07 bugs; Lab registry

## Handover 2

Stopped at ctx 210k (WRAP_AT 250k) with the rows below still open.
Next rows, in order:
1. Library template prefabs (`Runtime/Prefabs/BaseSettingsMenu.prefab`, `GraphicSettingsPanel.prefab`): every row
   in them is a nested prefab whose source (guids 27c95c21..., 5d25eafe...) only exists in Rally
   (`Assets/[1]Project/ProjectServices/Settings/IndividualPrefabs/UiDropdownSetting.prefab`, `UiSliderSetting.prefab`).
   Outside Rally they load as "Missing Prefab". Commit 4a901173 "Removed base prefabs of the settings" did it.
   Adding rows there needs the placeholder row prefabs from tickets 18/09 first. Owner clip 3 (GmStrangerTest) waits too.
   Copy the Rally layout when they exist: scroll recipe = `scroll.cs` below.
2. GmStrangerTest (6.7) DLSS chosen on this NVIDIA card. Rally 6.3 offers only Off / FSR 1 / STP, so Rally picks FSR 1.
3. B1 in a Rally dev player (Master 0.5 -> BroAudio mixer -6 dB after a fresh launch). NEEDS BUILD.
4. Older from 07: FOV 64%, Reset text over Sensitivity, Low + VSync -> Medium.
5. Lab registry (`Assets/SaveSystemLab/Settings/LabSettingsRegistry.asset`) has no Upscaler rows at all; left alone.

How the Rally menu was changed (Editor C# run through `unity command eval_file`, Rally's old pipeline names):
- Graphics tab order: Visual heading, Preset, Lighting, Shadow, Texture, Terrain, "UpSCaLinG" heading (same mixed case
  as the other headings), Upscaler, Upscaler Quality (copy of the Upscaler row, target type swapped), Render Scale,
  AA heading, Software AA, Hardware AA, Post Processing heading, Motion Blur, Reset.
- `All Setting Pannels` got Image (clear, for wheel hits), RectMask2D (padding -80 left, -40 right: panels sit left
  of the holder), ScrollRect (vertical, clamped, sensitivity 40, viewport = itself), ScrollSelectionIntoView.
  A Scrollbar sibling right of it (12 px, auto hide, no navigation so the pad never lands on it, minimum handle size).
