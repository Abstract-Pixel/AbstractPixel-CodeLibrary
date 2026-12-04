# 07 Optional packages: check report (checker A, CONTINUE, no verdict)

## Passes done
- State: Lab and Rally compile, lint once, EditMode 61/61, PlayMode 6/6, owner hashes (check/).
- Rally settings walk, part: every tab opens with names and values; the real save's values load (CHECKS.md).

## Found and fixed
- `MissingPackageReport.cs` (new in 07) added two new Unity 6.7+/7 warnings (UAL0010/UAL0013: static with no cleanup
  attribute). Added the guarded `NoAutoStaticsCleanup` like the other Settings statics. Library `48ebc754`.

## Still open
- No bug list. Rows UNVERIFIED in CHECKS.md: walk steps 2, 3 after a change, 4, 5; Rally build walk; 6.7 in GmStrangerTest; review.

## Seen, older than 07 (not this ticket's bugs; for the owner walk or a later ticket)
- Field of View row shows "64%" for FOV 70: its display range maps to a percent. Same maths before 07 (the builder only
  moved it into `FloatSliderSetting.DisplayValueFor`).
- Gameplay tab: the "Reset to Defaults" text is drawn over the Horizontal Sensitivity row (stills/c07_tabs_c07_tab4.png).
- Every Play on the owner's real save logs `[SaveSystem] 'Global/Achievements' is at format version 1, no upgrade step
  to 2`: Rally/save system, not Settings.

## Surprises
- none from this pass beyond BUILD-NOTES (nothing visible changed except Render Scale 10-150, which reads 110% in Rally).

## Handover (next checker)
- Library main `48ebc754`; Rally's clone is checked out on it (compile clean). Lab and Rally untouched otherwise.
- Owner save backup: Lab `Logs/mega-07-09/save-backup/s07chk-20261204-110152` (+ `.sha256`). Restored, 20/20 match.
  Restore by copying the folder back over `%LOCALAPPDATA%Low/Abstract Pixel Studios/RallyShift/SaveFiles` (no rm needed).
- Walk scenarios: `scenarios/make_walk.py` writes `c07_walk_change.json` and `c07_walk_reenter.json` (real save: back it
  up first). Pass the full path to Rally's `AgentScripts/Probes/run_scenario.sh`, then diff the save's Settings.json.
  - The opening needs a 1 s wait after the first DpadUp (already in the script) or the menu lands on Quit.
  - Fix before rerun: in `c07_walk_change` the South that should open the Resolution dropdown and the South that should
    confirm did not line up: the still shows the Resolution list still open, so later presses moved inside it.
    Step the Display tab first with a screenshot after each press (or use `waitUntil selected` on row names) and
    correct the counts. Graphics rows: Preset, Upscaler, Render Scale, Lighting, Shadow, Texture, Terrain, Software AA,
    Hardware AA, Motion Blur (9 DpadDown to Motion Blur). Display: Resolution, Screen Mode, Monitor, FOV, Brightness,
    UI Scale, Frame Rate, VSync, FPS Counter, Reset.
- Left: walk steps 2-5, the Rally build walk (BUILD-WALK.md, script `../06-upscaler-fps-reset/scenarios/checker-c/`),
  6.7 compile in GmStrangerTest, review (section 5), close.
