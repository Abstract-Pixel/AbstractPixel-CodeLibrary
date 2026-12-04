# 06 progress (builder)
Start commit: a1568240 (Lab library main). Rally library clone moved to 9ef0d1ae (main) before work.
Start size: 120k (over START_MAX 80k: ~70k fixed tools/system prompt; reads: DESIGN 7, research 3+5, BaseSetting, SettingsManager, SettingsActions).

- [x] 1 Upscaler setting (6.3 path + 6.7 path, saved id, fallback to Off) - code + TEST pass. ctx 185k
- [x] 2 Render scale unavailable while Off; MSAA off while temporal, restored after - code + Template rules. ctx 195k
- [x] 3 FPS counter setting + overlay + counter maths - code + TEST pass. Not played yet.
- [x] 4 Reset button on 3 tabs of BaseSettingsMenu.prefab (061f5540; Unity 7 font swap reverted by hand). ctx 125k
- [x] 5 Rally Registry (Upscaler, FPS, both rules) + Rally SettingsMenu.prefab rows ([UpscalerSetting] before render scale, [FpsCounterSetting] after VSync) + Reset button on 4 tabs. Uncommitted in Rally (on top of ticket 05's uncommitted Registry/menu changes). Rally compile clean. ctx 150k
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

## Builder 2 notes
- Rally Play BLOCKED: runner refuses, MainMenu scene in Rally Editor has unsaved changes (likely from my prefab saves); discarding them was denied by the permission check. Scenario ready: AgentScripts/Probes/Scenarios/s06_walk.json (UI scale small/large, FPS, Upscaler FSR1/STP/Off at render scale 0.5).
- GmStrangerTest library moved to 061f5540; Editor opened with unity open.
- 6.7 compile failed then fixed (1b4ab09a); 6.7 PLAY of UrpUpscaler path ok. Lab Editor stuck on save dialog; Rally Play blocked. BLOCKED. ctx ~215k

## Blocked rows (orchestrator 2026-12-04: owner decides)
- BLOCKED Rally PLAY rows (Upscaler/FPS/Reset in Rally, stills at render scale 0.5) and the on-screen UI Scale clip: Rally MainMenu has unsaved changes; owner decides. Scenario ready: Rally AgentScripts/Probes/Scenarios/s06_walk.json.
- BLOCKED Lab EditMode tests + Lab compile after 1b4ab09a: Lab Editor modal "Scene(s) Have Been Modified" (owner's Minimal Game) ignores automated Cancel.
- NOT POSSIBLE 6.7b4 DLSS / FSR 2-4 and the Off/FSR/DLSS clip: URP 17.7 in 6000.7.0b4 compiles the upscaler framework out (ENABLE_UPSCALER_FRAMEWORK undefined), so packages cannot register. Packages not installed. Retry on a 6.7 build whose URP has the framework.
- Done: Rally Registry + menu rows, Rally 6.3 compile, 6.7 compile + PLAY of FSR1/STP path, lint 0.
