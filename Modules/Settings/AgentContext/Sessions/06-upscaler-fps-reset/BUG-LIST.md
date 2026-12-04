# 06 bug list (checker)

## B1 Probe runs write the Rally Editor's real settings save - OPEN
- What: `useThrowawaySave: true` scenarios still rewrote `ProjectRallyShift/DebugSaveFiles/Global/Settings.json`
  (untracked, the Editor's Play-mode settings save).
- Steps: run `c06_walk` or `c06_rows` (scenarios/ here, pass the path to `run_scenario.sh`).
- Expected: the file is unchanged after the run. Actual: timestamp 2026-12-04T05:00Z, now holds BrightnessSetting -2.0,
  FpsCounterSetting 1, RenderScaleSetting 1.1, UpscalerSetting "off". No earlier copy exists, so it was not restored.
- Where: Rally's probe runner save swap, or Settings saving through a path the runner does not swap. Not checked which.
- Rerun after fix: any Rally PLAY row. Owner: press Reset to Defaults on Display and Graphics once in the Editor.

## B2 Render Scale row reads "1%" in Rally - OPEN (not proven a bug)
- Still `stills/c06_rows_g_upscaler_open.png`: Upscaler Off, Render Scale slider value text "1%".
- Expected: 100% (or a clear unavailable look). Save holds 1.1. Check the slider's display mapping and whether a value
  above 1 is allowed, and how an unavailable row looks in Rally's menu.
