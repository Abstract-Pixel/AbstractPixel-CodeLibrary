# 07 Optional packages: check report (checkers A and B, CONTINUE, no verdict)

## Passes done
- State: Lab and Rally compile, lint once, EditMode 61/61, PlayMode 6/6, owner hashes (check/). (A)
- Rally settings walk steps 1 to 4 PASS (A: step 1; B: steps 2, 3, 4). Step 5 (deleted save) not run.
- Unity 6.7 in GmStrangerTest: 0 errors, only ticket 05's 2 CS0618 warnings in the Settings assemblies. (B)
- Details and evidence: CHECKS.md.

## Found and fixed
- `MissingPackageReport.cs` (new in 07) added UAL0010/UAL0013 warnings on Unity 6.7+/7: guarded
  `NoAutoStaticsCleanup` added. Library `48ebc754`. (A)
- **Gamepad: opening Settings selected Reset to Defaults** (from ticket 06's button, not 07's code). `TabPanel` picked
  the top-most option the same frame the panel switched on, before the rows were laid out, so the Reset button won. A
  player pressing A right after opening Settings reset the whole Display tab (resolution, mode, brightness, frame
  rate). `TabPanel.SetFirstElementSelected` now calls `Canvas.ForceUpdateCanvases()` first. Proven in Rally Play:
  before `selected = Reset To Defaults`, after `selected = Dropdown` (Screen Resolution row). Library `aa4480ee`. (B)
  Not rechecked: switching tabs with the shoulder buttons (same method, should also land on the first row now).

## Still open
- No bug list. UNVERIFIED in CHECKS.md: walk step 5, Rally build walk. Review (section 5) started, not finished.

## Seen, older than 07 (not this ticket's bugs; for the owner walk or a later ticket)
- Field of View row shows "64%" for FOV 70: its display range maps to a percent. Same maths before 07.
- Gameplay tab: the "Reset to Defaults" text is drawn over the Horizontal Sensitivity row (stills/c07_tabs_c07_tab4.png).
- Every Play on the owner's real save logs `[SaveSystem] 'Global/Achievements' is at format version 1, no upgrade step
  to 2`: Rally/save system, not Settings.
- In the test rig, gamepad presses inside an open dropdown list did not pick an entry (list stayed open, two runs).
  Not proven to happen with a real pad: a real pad needs the owner walk. The walk used real mouse clicks instead.
- Changing Hardware Anti Aliasing in Rally Play mode writes `antiAliasing` into Rally's `QualitySettings.asset`
  (Editor keeps QualitySettings changes). Reverted by editing line 25 back to 4.

## Review notes so far (section 5)
- Guards look right: every Cinemachine and BroAudio use sits behind `ABSTRACTPIXEL_CINEMACHINE` / `ABSTRACTPIXEL_BROAUDIO`;
  Setting classes stay in `AbstractPixel.Settings`, so Rally's Registry loads with no missing type.
- `MissingPackageReport` reports once per package, so with several volume Settings the error names only the first one
  (the package name is what matters; fine).
- Camera sensitivity and inversion Settings without Cinemachine report nothing: right, game code may read them without
  the applier.
- `RenderScaleDisplayTests` fail without the 10-150 change (builder saw it fail first). No test for the missing-package
  path; it is covered by the builder's scratch-project compile.
- Left: names against the glossary, null/destroyed objects, events.

## Surprises
- none from 07 beyond BUILD-NOTES. The Reset to Defaults selection above is a player-visible fix.

## Handover (next checker)
- Library main `aa4480ee` (+ this notes commit). Rally's clone and GmStrangerTest's clone are both checked out on
  `aa4480ee`; Rally compile FRESH. Lab Editor has not recompiled `TabPanel.cs`: run the Lab compile and the Settings
  EditMode + PlayMode suite once before close.
- Owner save: restored, 20/20 match (backup Lab `Logs/mega-07-09/save-backup/s07chk-20261204-110152`). Rally owner files
  31/31 match; the 3 Play-changed ones were copied back from
  `%TEMP%/claude/s/731971681263/scratchpad/rally-backup-20261204-100659` (same hashes).
- Walk scenarios: `scenarios/make_walk.py` (mouse clicks at 1280x800; points read off stills). Walk 5: move
  `Global/Settings.json` aside (back up the save first), run `c05_walk_fresh` from Rally's Scenarios, check defaults on
  screen and no `[Settings]` error, restore.
- Left: walk step 5, Rally build walk (BUILD-WALK.md; script `../06-upscaler-fps-reset/scenarios/checker-c/`; back up
  Rally's font and material files and the owner save first), finish review, close (map row 07 done, push).
