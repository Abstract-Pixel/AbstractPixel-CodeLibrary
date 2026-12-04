# 07b check report (checker 1)

## Passes
State (compile, lint, tests), Lab PlayMode, Rally Play walk of the Graphics tab, Rally scroll in every tab, GmStrangerTest
6.7 DLSS, the three clips. Not done: code review, close.

## Found and fixed
1. **All 6 Settings PlayMode tests failed in the Lab** (189d0b76). `PresetUpscaling` used `SettingsActions.Get`, which
   logs an error when the Registry has no Upscaler row (the Lab Registry has none). Every Graphics Preset apply and
   preset check logged "UpscalerSetting is not in Registry". Now it looks the Upscaler rows up quietly; 6/6 pass.
2. **BroAudio not set up gave 5 extra errors per Play** (f26b9950). The B1 fix started BroAudio's manager on every
   volume apply; in a project with BroAudio installed but no `SoundManager.prefab` (GmStrangerTest) BroAudio logged
   "Initialize failed" each time. Now it only starts BroAudio early when the prefab exists; BroAudio's own single error
   at start (older than 07b) is all that is left.

## Still open
- B07b-1 Controls tab does not scroll (big). B07b-2 pad reveal half a row short (small). See BUG-LIST.md.

## The three clips
- `rally_pause_graphics_preset.mp4`: preset changes Low > Medium > High with the child rows, Upscaler, Upscaler
  Quality and AA rows changing. Matches its name.
- `rally_pause_graphics_upscaler.mp4`: Upscaler Off / FSR 1 / STP and Upscaler Quality list. Matches.
- `rally_pause_settings_scroll.mp4`: Graphics tab scrolls by wheel and bar. Matches its name, but it shows only the
  Graphics tab; the Controls tab does not scroll (B07b-1).

## Repo notes
- Rally and GmStrangerTest library clones now sit on f26b9950 (Rally pointer was already uncommitted).
- My Rally Play run rewrote the owner's three Exo2 font assets, the TWOFOLD font asset and two skybox materials
  (already owner-modified before; Play mode churn). I took no backup first, so they could not be restored byte for
  byte. `QualitySettings.asset` (my churn) was restored.

VERDICT: FAIL (open bug B07b-1)
