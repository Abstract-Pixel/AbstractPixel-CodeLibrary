# 07b Upscaler Quality presets that follow the Graphics Preset and the graphics card

Type: implement      Blocked by: 07
Risk: medium (touches the Graphics Preset, which many Settings follow)
Models: builder claude-sonnet-5-5, low · checker claude-sonnet-5-5, high · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 150000 · checker 160000 · fix reserve 60000
Owner request (2026-12-04): players know Quality / Balanced / Performance, not raw render scale.

## Read first
- Ticket 06 hand-off and `Sessions/06-upscaler-fps-reset/CHECK-REPORT.md` (Upscaler, render scale, FSR on NVIDIA).
- The Graphics Preset code and the anti-aliasing Setting from ticket 04.

## Must-haves
1. A new **Upscaler Quality** Setting: Native (100%), Quality (about 67%), Balanced (about 58%), Performance (50%),
   Ultra Performance (about 33%), Custom. Picking a mode sets render scale underneath. Moving the Render Scale slider
   by hand sets the mode to Custom. Render Scale stays as the advanced choice; both rows show the same truth.
2. **Picks the right upscaler for the card.** A small, tested rule reads `SystemInfo.graphicsDeviceVendorID`
   (NVIDIA 0x10DE, AMD 0x1002, Intel 0x8086) and the upscalers that are installed and can run, then picks:
   NVIDIA: DLSS (newest installed), else FSR 1 / STP. AMD: FSR (newest that runs), else STP. Intel or unknown: STP,
   else FSR 1. Used for the default on first start and when a Graphics Preset is applied. A player's own pick of
   Upscaler is kept until the next preset change.
3. **The Graphics Preset sets all three together:** upscaler (from rule 2), Upscaler Quality, and anti-aliasing
   (type and quality). Starting table (builder may tune, writes the final table in BUILD-NOTES):
   | Preset | Upscaler Quality | Anti-aliasing when the upscaler is Off |
   |---|---|---|
   | Low | Performance | FXAA |
   | Medium | Balanced | SMAA medium |
   | High | Quality | SMAA high / TAA |
   | Ultra | Native (upscaler as anti-aliasing only, e.g. DLAA/FSR native) | TAA high or MSAA 4x |
   While a temporal upscaler runs, anti-aliasing is shown as handled by the upscaler (MSAA off, as ticket 06 does).
4. Changing any one of these rows by hand marks the Graphics Preset as Custom, the way other Settings already do.
5. Tests for the vendor rule and the preset table (logic only). Rally PLAY rows: each preset sets the three rows;
   hand-changing a row shows Custom; Quality modes change the image at the expected render scale. GmStrangerTest
   (6.7): DLSS chosen on this NVIDIA card.
6. Owner clip (OWNER-VIDEO.md rules): Graphics Preset Low > Medium > High > Ultra in Rally pause menu, showing the
   Upscaler, Upscaler Quality and anti-aliasing rows change, ~3 s each.
7. **Upscaling group in the Graphics tab (owner, 2026-12-04).** The Graphics tab gets a heading "Upscaling" with
   two rows under it: Upscaler (Off, FSR, DLSS, STP...) and Upscaler Quality (Native ... Custom). Upscaler Quality is
   shown greyed out and cannot be picked while the Upscaler is Off; it turns on as soon as an upscaler is chosen.
   Render Scale stays the advanced row (under the group, or hidden behind Custom; builder picks, writes why).
8. **Every tab of the settings menu scrolls (owner, 2026-12-04).** The library's menu template (and Rally's copy)
   gets a vertical scroll bar in each category tab, so tabs with more rows than fit on screen still work. Must work
   with mouse wheel, dragging the bar, and keyboard/controller: moving the selection to a row off screen scrolls it
   into view. This is placeholder UI until the Settings copy and duplicate work (tickets 18 and 09) adds more rows.
   Rally PLAY row: a tab with more rows than the screen (add test rows in a throwaway save or use UI Scale large)
   scrolls by wheel, bar and controller.

## From ticket 07

Checks to add (details in `Sessions/07-optional-packages/BUILD-WALK.md`, section B1):
- B1 (older than 07, player-visible): after a restart the saved master volume never reaches BroAudio.
  `AudioVolumeSetting` calls `BroAudio.SetVolume` while Settings load, before BroAudio's `SoundManager` exists, and
  BroAudio drops the call (`Manager?.SetVolume`). Rally dev player: Master Volume 0.5, BroAudio mixer Master 0 dB.
  Fix: re-apply the volume Settings once BroAudio's manager exists (or create it first); test that a saved 0.5 gives
  -6 dB on BroAudio's mixer after a fresh launch, in a Rally dev player.
- Older, seen in 07: Field of View shows "64%" for FOV 70; Gameplay tab "Reset to Defaults" text drawn over Horizontal
  Sensitivity; preset Low then VSync change switches quality Low to Medium (CHECK-REPORT.md "Seen").

## Closed (2026-12-04)
Done, checked in Rally. Deferred by the orchestrator to the placeholder-prefab tickets 18 and 09: must-haves 7 and 8 in
the library template prefabs (the Upscaling group and scroll bars), and owner clip 3 (GmStrangerTest scroll). Rally has
both. Open owner items: image sharpness at each render scale (OWNER), B1 BroAudio volume in a Rally dev player (NEEDS BUILD).
