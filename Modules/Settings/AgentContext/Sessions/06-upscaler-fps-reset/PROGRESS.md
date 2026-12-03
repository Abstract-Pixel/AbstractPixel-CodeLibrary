# 06 progress (builder)
Start commit: a1568240 (Lab library main). Rally library clone moved to 9ef0d1ae (main) before work.
Start size: 120k (over START_MAX 80k: fixed overhead ~70k tools/system prompt; reads: DESIGN 7, research 3+5, BaseSetting, SettingsManager, SettingsActions).
5-hour window at start: 70% used.

- [ ] 1 Upscaler setting (6.3 path + 6.7 path, saved id, fallback to Off)
- [ ] 2 Render scale unavailable while Off; MSAA off while temporal, restored after
- [ ] 3 FPS counter setting + overlay + counter maths
- [ ] 4 Reset to Defaults button on each tab of BaseSettingsMenu.prefab
- [ ] 5 Template Registry + Rally Registry + Rally menu rows and reset button
- [ ] Checks: compile Lab/Rally, tests, lint, Rally walk, build walk, videos
