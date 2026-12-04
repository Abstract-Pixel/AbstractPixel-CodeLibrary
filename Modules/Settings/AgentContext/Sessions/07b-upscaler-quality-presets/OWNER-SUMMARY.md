# 07b: Upscaler Quality presets (owner summary)

## The short story

The graphics settings used to ask you for a raw "render scale" number. Now the game asks for a word instead:
Native, Quality, Performance. Picking a graphics preset (Low, Medium, High) now sets the upscaler, the quality word
and the anti-aliasing all at once. The game also picks a sensible upscaler for your graphics card on its own. Every
settings tab can now be scrolled, so a tab with too many rows no longer cuts them off. The checks in Rally passed.

## What you can do now

- **Upscaling group in the Graphics tab.** It has an Upscaler row and an Upscaler Quality row. Quality is greyed out
  while Upscaler is Off. Pick an upscaler and it turns on.
- **Upscaler Quality words:** Native, Quality, Performance (the other words in the list exist but the presets do not
  use them). Render Scale is still there under the group for people who want the raw number.
- **Presets set three things:** Low = Performance + FXAA, Medium = Quality + SMAA Medium, High = Native + SMAA High.
- **Hand changes show Custom.** Move any of those rows by hand and the preset name changes to Custom.
- **Scroll in every tab.** Mouse wheel, dragging the bar, or the controller all work. Moving the selection to a row
  off screen scrolls it into view.
- **Graphics card rule.** On an NVIDIA card with DLSS, the game picks DLSS. In Rally (Unity 6.3, no DLSS) it picks FSR 1.
- **B1 fix (BroAudio).** The saved master volume is meant to reach BroAudio after a restart. Not yet checked in a
  real Rally build (see below).

## Needs your decision

1. **Ultra preset is gone.** Your ticket asked for Low, Medium, High and Ultra. The build has three: Low, Medium, High.
   The top one is Native. Medium uses Quality, not Balanced. Say if you want a fourth preset back.
2. **High uses SMAA High, not TAA.** TAA made the menu text look doubled, so High does not use it.
3. **Doubled text in the menu.** In the Rally screenshots some menu text looks like a ghost, about 12 px off. It was
   there with TAA and still there with FXAA. Nobody could prove which effect causes it. Please look at it in the live game.

## Owner list (things to look at or decide)

- **Rally changes are not committed yet.** The Settings menu prefab (Upscaling group, scroll area, Controls height),
  the Rally settings registry rows, and the Rally test-runner files all sit uncommitted in the Rally project.
  The Rally project also has owner font and skybox files changed by Play mode testing (see the hand-off).
- **Doubled-text ghost:** judge it live (decision 3 above).
- **Reset to Defaults over Horizontal Sensitivity:** an older bug from ticket 07, still there on the Gameplay tab.
  Not fixed in 07b.
- **Deferred to tickets 18 and 09:** the library's menu template prefabs do not have the Upscaling group or the scroll
  bars yet, because their rows are only in Rally for now. The GmStrangerTest scroll clip waits for the same work.
- **Image sharpness at each render scale:** not checked. The clips are 480p, too small to judge.
- **B1 BroAudio volume:** needs a Rally dev build. Set Master to 0.5, restart, and check BroAudio's mixer reads -6 dB.

## Clips and pictures

- `videos/rally_pause_graphics_preset.mp4`: presets Low, Medium, High change the rows.
- `videos/rally_pause_graphics_upscaler.mp4`: Upscaler Off, FSR 1 and STP, with Quality greyed out when Off.
- `videos/rally_pause_settings_scroll.mp4`: the Controls tab scrolls by wheel, bar and controller.
- `stills/s07b_check_grid.jpg`, `stills/c07b2_pad_grid.jpg`, `stills/c07b2_mouse_grid.jpg`: the check pictures.
