# 07c builder 3: bug round (B1)

## Built
- Shadow Quality, Lighting Quality and Terrain Quality now have a 4th option "Ultra", added at the END of each list, so
  option numbers saved by older games (Low 0, Medium 1, High 2) keep their meaning.
  - Shadow Ultra: 4096 main + additional shadow maps, distance 250 m (High: 2048, 150 m), 4 cascades.
  - Terrain Ultra: base map 4000, detail distance 250, billboard start 200, fade 30, 200 mesh trees (High: 2000/150/100/20/100).
  - Lighting Ultra: 8 lights per object, same as High: 8 is URP's most per object, so there is no higher value.
- `UltraOptions.AddTo` appends Ultra to an old three-option Registry Setting. The Ultra tier now maps these three to
  option 3 (`UltraOptions.ULTRA_OPTION`).
- Add Ultra (Settings Page) also appends the options; on a Registry whose Ultra tier already exists (Rally, made by the
  last build) it moves that tier's Shadow/Lighting/Terrain to the Ultra option (`GraphicsPresetUltra.PickUltraOptions`).
- `UltraPipelineAsset` shadow distance raised 150 -> 250 so it matches the Shadow option; its 4096 now holds in play.

## Commits (library main)
- a8c21230 Ultra options + tier mapping + Add Ultra appends options
- 52f1f35b Add Ultra upgrades an existing Ultra tier

## Checked
- TEST: EditMode Settings 130/130 in the Lab. New: UltraOptionTests (NewListsEndWithUltra, UltraShadowsAboveHigh,
  OldListGetsUltraOnce, OldHighSaveStillHigh, OtherSettingsUntouched), UltraTierTests.OldUltraTierMovesUp; UltraAtOrAboveHigh updated.
- Lint: 0 errors, 0 warnings since b1f13151. Lab compile clean.
- Rally 6.3 (library clone at 52f1f35b): compile clean; Add Ultra run on Rally's SettingsRegistry (same call as the
  button, via run_script): upgraded; second run "nothing to add".
- PLAY Rally, virtual gamepad (probes/c07c_ultra_b3.json): level 2, pause > Settings > Graphics, Graphics Preset > Ultra.
  PASS 58/58: PC_RPAsset Ultra, MSAA 4, mainLightShadowmapResolution 4096, shadowDistance 250, render scale 1.1.
  Report probes/c07c_ultra_b3-report.txt; stills stills/bugs/ (Lighting, Shadow, Terrain rows read "Ultra").
- OWNER clip row 6: videos/graphics_preset_low_to_ultra.mp4, 854x480, 17.7 s, 1.49 MB. Low > Medium > High > Ultra,
  then scrolls the rows (probes/c07c_ultra_clip.json).
- 6.7 compile: GmStrangerTest (library at 52f1f35b): clean.

## Not checked
- PlayMode tests not rerun (no PlayMode code changed).
- OWNER: watch the clip.

## Surprises
- Rally's SettingsRegistry.asset gains the three Ultra options and its Ultra tier moves to them (uncommitted Rally data,
  with its other uncommitted changes).
- The library template Registry still stores three options per Setting (no Ultra); a game gets them when it presses
  Add Ultra. New Settings added from code get four.
- Console in Rally Play: the 8 known B2 errors + Steam init (Steam closed on purpose). Nothing new.

## Decided without you
- Ultra values above (250 m shadows, terrain numbers): my pick, a clear step above High.
- B2 left alone (Rally data, as told).

## Repo state
- Library: committed. Session files here (notes, probes, stills, video) committed with these notes.
- Rally: library clone detached at 52f1f35b; SettingsRegistry.asset changed by Add Ultra (uncommitted, Rally data).
- GmStrangerTest: library clone detached at 52f1f35b.
