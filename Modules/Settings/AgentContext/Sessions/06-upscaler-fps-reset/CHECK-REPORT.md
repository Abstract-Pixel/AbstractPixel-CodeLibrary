# 06 check report (checker 1, part done, CONTINUE)

## Passes
State, lint, Lab compile, Lab EditMode 57/57 and PlayMode 6/6, Rally compile at 94847f8a, Rally PLAY part 1
(FPS counter, row labels). Not reached: Upscaler/Reset in Rally PLAY, stills at render scale 0.5, build walk, UI Scale
clip. See CHECKS.md.

## Found and fixed
1. FPS overlay static gave a new Settings warning on Unity 6.7+/7 (UAL0010/UAL0013). Added the guarded
   `NoAutoStaticsCleanup` attribute, as the other Settings statics have. Library 94847f8a.
2. Rally menu: the new Upscaler and FPS Counter rows were both labelled "Screen Space Ambient Occlusion" (copied row,
   text not changed). A player saw two SSAO rows and no Upscaler or FPS row. Labels now "Upscaler" and "FPS Counter"
   (2 lines in Rally `SettingsMenu.prefab`, uncommitted like the rest of tickets 05/06 Rally work).
3. Rally Registry: Upscaler and FPS Counter had an empty name and description, so the Description panel showed nothing.
   Filled both (Rally `SettingsRegistry.asset`, uncommitted).

## Still open
- BUG-LIST B1 (probe runs rewrite the Rally Editor settings save), B2 (Render Scale shows "1%").
- Not from 06: `BaseSettingsMenu.prefab` import error (4 missing nested prefab guids) is already in a1568240.
- Not from 06: ticket 05's `CanvasScalerSizes.cs` 2 CS0618 warnings on Unity 7 / 6.7.

## FSR 2/3/4 on NVIDIA (GmStrangerTest, 6.7b4)
Why: Unity's own upscaler classes decide it. `FSR2IUpscaler` sets `isSupportedOnDevice` from
`AMDUnityPlugin.IsLoaded()` and `AMD.GraphicsDevice.CreateGraphicsDevice()`; FSR3/4 log "not available on this device"
the same way (core package `Runtime/Upscaling/FSR/`). On this NVIDIA card the AMD plugin gives no device, so URP lists
FSR 2/3/4 (they are registered) but they return no context and do nothing.
Not a small fix: URP keeps the upscaler objects in an `internal` field (`UniversalRenderPipeline.upscaling`), and
`availableUpscalerIds` has no support flag. Hiding them needs reflection on URP internals or a call into the AMD
module (a new optional dependency). Owner choice:
- A. Hide upscalers that cannot run on this device (needs one of the two ways above; next ticket).
- B. Keep them listed (today); a player on NVIDIA picks FSR 2/3/4 and sees no change.

## Surprises
- Rally rows: Upscaler is row 2 on Graphics (after Graphics Preset); FPS Counter is the last Display row (after VSync).
- FPS counter draws over the Settings menu too (43 FPS shown top-right while Settings is open).
- Builder's `s06_walk.json` had a wrong scene path and off-by-one row navigation; it changed Game Brightness, not UI Scale.

## Handover (next checker)
- Rally library clone is on 94847f8a. Rally fixes above are on disk, uncommitted.
- Scenarios: `scenarios/c06_rows.json` (pass its full path to `run_scenario.sh`). Fix before rerun: Graphics tab
  needs 2 DpadDown to reach Upscaler; East from Settings returns to the pause menu, but Start there did not resume
  (still `game_fsr1` shows PAUSED): resume with South on Resume.
- Left: Upscaler Off/FSR 1/STP in Rally Play with URP asset read-back and stills at render scale 0.5; render scale
  unavailable while Off (B2); Reset on Display tab; build walk; UI Scale clip (OWNER-REQUESTS item 2); B1 first, so
  runs stop writing the Editor save.
