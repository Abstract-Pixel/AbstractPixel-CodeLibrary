# 06 owner summary: Upscaler, FPS counter, Reset to Defaults

Status: done. Checker verdict PASS (2026-12-04). Map row 06 is `done`. Library main HEAD 19d0aa12.

## What you can do now

- **Graphics > Upscaler.** Off, FSR 1 and STP work in Rally. In the Lab (Unity 7) the list shows what is installed.
  On Unity 6.7 with the upscaler framework on (test project GmStrangerTest) the list is Off, FSR 1, STP, FSR 2, FSR 3,
  FSR 4 and DLSS 4.
- **Render Scale** is unavailable while the Upscaler is Off. The render scale goes back to full size (1.0).
- **MSAA** is forced off while a temporal upscaler (STP, FSR 2+, DLSS) runs, and comes back when you pick Off or FSR 1.
- **Display > FPS Counter.** Off, FPS, or FPS and frame time. It draws in the top-right corner and counts real frames
  over the last 0.5 s. Checks used Off and FPS; the frame-time option was not separately checked.
- **Reset to Defaults** button on each tab of the plain menu prefab. Rally's own menu has the same button on its tabs.
- Upscaler and FPS Counter rows are labelled in Rally's menu, with descriptions in the Registry.

## Your choice, recorded

- **FSR 2, FSR 3 and FSR 4 do nothing on an NVIDIA card** (checked on an RTX 5070 Ti with Unity 6.7b4). The list still
  shows them and a player who picks one sees no change. You chose to keep them listed. Ticket 07b picks the upscaler by
  graphics card.

## Surprises

- **Reset to Defaults on the Display tab also resets resolution and screen mode.** In a window the game jumps to
  fullscreen 1920x1080. That is what "Defaults" means, but a player may not expect it.
- Frame Rate: a first launch with no save gives 90 FPS; Reset gives 60 FPS (its default).
- The FPS counter also draws over the Settings menu.
- Picking an Upscaler, or moving Render Scale, turns the Graphics Preset to Custom.
- In Rally's menu the Render Scale row does not look greyed while the Upscaler is Off. Only gamepad navigation skips it.
- **Rally Render Scale shows "1%" for a value of 1.1.** This is an older bug (B2), not fixed here. It moved to ticket 07.
- **STP in a built game** used to throw an error every frame. Unity strips STP's shaders from a build unless a URP
  asset in the build picks STP. Now STP is not offered in such builds, and a saved STP falls back to Off with one log line.
- The Rally "R to reset to stable ground" banner moves off the bottom of the screen at UI Scale 130%. This is a Rally
  layout issue, not fixed here.
- Unity 7 swapped the plain menu's title font on save. The builder put the original font back.
- **A probe run wrote your Rally Editor save** (Upscaler, Render Scale and Graphics Preset changed). The values were
  restored from the save's backup. The file bytes were not, so the file is not byte-identical to before.

## What you need to do

1. In the Rally Editor, press Reset to Defaults on the Display and Graphics tabs once, to be sure the save is clean.
2. Decide whether Rally wants STP. If yes, one of Rally's URP assets must set its Upscaling Filter to STP. Until then a
   Rally build offers only Off and FSR 1.
3. Compare the FPS counter with the NVIDIA overlay (ticket 16).
4. Look at the owner clips: the UI Scale clip (`videos/level2_ui_scale_100_80_130_100.mp4`) and the upscaler clip
   recorded in BUILD-NOTES.md.
5. Nothing from ticket 06 is committed in Rally yet. See HANDOFF.md, "Repo and editor state".
