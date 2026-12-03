# 06 progress (builder)
Start commit: a1568240 (Lab library main). Rally library clone moved to 9ef0d1ae (main) before work.
Start size: 120k (over START_MAX 80k: ~70k fixed tools/system prompt; reads: DESIGN 7, research 3+5, BaseSetting, SettingsManager, SettingsActions).

- [x] 1 Upscaler setting (6.3 path + 6.7 path, saved id, fallback to Off) - code + TEST pass. ctx 185k
- [x] 2 Render scale unavailable while Off; MSAA off while temporal, restored after - code + Template rules. ctx 195k
- [x] 3 FPS counter setting + overlay + counter maths - code + TEST pass. Not played yet.
- [ ] 4 Reset to Defaults button on each tab of BaseSettingsMenu.prefab (script ResetCategoryButton exists; prefab not edited)
- [ ] 5 Rally Registry + Rally menu rows + Rally menu reset button
- [ ] Checks: Rally compile, PLAY walk, build walk, stills, owner videos, Unity 6.7 compile

## Handover
Done: a0544b28 (scripts + tests), cc11b14c (render scale rule + Template Registry). Lab compile clean, Settings EditMode 57/57, lint 0 errors.
Next row: 4. Add a Button with ResetCategoryButton (category per tab) to each tab of Runtime/Prefabs/BaseSettingsMenu.prefab; then row 5 in Rally.
Row 5 steps: Rally Registry: add UpscalerSetting (Graphics), FpsCounterSetting (Display), DependencyRule_UpscalerOn on RenderScaleSetting, DependencyRule_NoTemporalUpscaler on HardwareAntiAliasingSetting (same eval as $TMP/reg.cs, reg2.cs: reflection on BaseSetting<T>.dependencyRulesList). Rows for both in Rally's menu prefab; reset button by hand.
Open findings / to check:
- Unity 7 (Lab): `upscalingFilter` still exists but is [Obsolete]; `availableUpscalerIds` and `SetUpscaler` are INSTANCE members of UniversalRenderPipeline (research said static). Lab lists unity.auto, bilinear, point, amd.fsr1, unity.stp: no DLSS package installed. 6.7 compile not run: confirm the same instance shape there (GMAC/Sessions/04-stability-gate/HANDOFF.md method).
- Rally (6.3) compile not run yet (UrpUpscaler #else path uses upscalingFilter).
- On 6.7+ the list is finished at the first rendered frame (beginContextRendering); a saved id is held until then and re-applied with SettingsActions.Set. Needs a PLAY check with a saved STP.
- FPS overlay uses TMP default font (TMP_Settings); check it shows in a build.
Uncommitted: none of mine.
