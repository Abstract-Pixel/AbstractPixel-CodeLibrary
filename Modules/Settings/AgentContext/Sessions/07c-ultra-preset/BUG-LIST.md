# 07c bug list

## B1 Ultra shadows equal High: the Ultra URP asset's 4096 shadow maps are overwritten at once (FIXED a8c21230, 52f1f35b; VERIFIED by checker B in Rally Play: Ultra 4096 / High 2048)
- What: Add Ultra makes "PC_RPAsset Ultra.asset" with shadow maps 4096. When the player picks Ultra, the Shadow Quality
  Setting applies its own option (it has only Low, Medium, High; High = 2048, distance 150) to the live URP asset. So
  Ultra plays with 2048 shadows, the same as High. The shadow raise in `UltraPipelineAsset` has no effect in a game that
  has Shadow Quality in its Registry (every game made from the template).
- Where: `Settings/Editor/Ultra/UltraPipelineAsset.cs` (raises shadows), `Runtime/.../ShadowSetting/ShadowQualitySetting.cs`
  (lines 70-75 write shadowDistance and both shadowmap resolutions), `UltraTier.cs` (Shadow max(High, 2) = High).
- Steps: Rally, library 861650c9, Add Ultra; Play level 2, pause > Settings > Graphics, Graphics Preset > Ultra; read
  `QualitySettings.renderPipeline.mainLightShadowmapResolution`.
- Expected: 4096 (Ultra above High, as BUILD-NOTES says). Actual: 2048. Evidence: probes/c07c_ultra-report.txt step 56.
- Fix ideas (owner or builder): give Shadow Quality an "Ultra" option (4096, longer distance) and map Ultra to it, or drop
  the shadow raise from `UltraPipelineAsset` so it does not promise something it cannot keep. Same question for
  Lighting and Terrain (3 options; Ultra = High). Not a SMALL_BUG: adding an option changes saved option lists in games.
- Rows to rerun: 2 (and the clip, row 6).

## B2 Rally's Settings menu asks for 4 Settings its Registry does not have (OPEN, older than 07c, Rally data)
- What: every Rally Play run logs 8 Settings errors: UIScaleSetting, UpscalerSetting, UpscalerQualitySetting and
  FpsCounterSetting "is not in Registry" plus "Could not bind". The two Upscaler rows show "Option A".
- Where: Rally `Assets/[1]Project/ProjectServices/Settings/SettingsMenu.prefab` (uncommitted, has the rows) vs
  `SettingsRegistry.asset` (never had them: not in HEAD, not in the working copy).
- Steps: Rally Play level 2, pause > Settings > Graphics. Expected: no Settings error. Actual: 8 errors.
- Fix: add the 4 Settings to Rally's Registry with the Settings Page "+ Add Setting" (the picker offers them, which is
  right), or remove the rows from the prefab. Rally data only; the owner decides. Not part of 07c.
- Rows to rerun: Rally settings walk.
