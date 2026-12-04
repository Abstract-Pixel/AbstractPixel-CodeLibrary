# 07 Optional packages: check report (checkers A, B and C)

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
- None for 07. Every row in CHECKS.md is PASS.
- B1, older than 07 (carried to ticket 07b as "From ticket 07"): after a restart the saved master volume never reaches
  BroAudio, because Settings apply before BroAudio's `SoundManager` exists and `BroAudio.SetVolume` drops the call.
  Proven in the Rally dev player (BUILD-WALK.md). The player hears BroAudio sounds at full volume until they move a
  volume slider. 07 did not cause it: it only put that line behind the BroAudio guard.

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
- Names: `ShowBackendValue`, `ShowDisplayValue`, `DisplayValueFor`, `MissingPackageReport` read plainly; the error's
  "disable this Setting on the Settings page" matches the glossary's Enabled / Settings Page. No duplicate: errors go
  through the existing `SettingsLog`. Events: `AbstractSettingUI` adds and removes the same three handlers.
  Null: `FOVSettingApplier` falls back to the Unity Camera with `TryGetComponent`. Every file that names
  `Unity.Cinemachine` or `Ami.BroAudio` is guarded (grep). No finding. (C)

## Surprises
- none from 07 beyond BUILD-NOTES. The Reset to Defaults selection above is a player-visible fix.

## Checker C
- Walk step 5 PASS (stills/c07_walk5_fresh_display.png). Rally build walk PASS (BUILD-WALK.md) with B1 above.
- Close: Lab compile FRESH (0 errors, only ticket 05's CS0618), EditMode 61/61, PlayMode 6/6. Rally 31/31 and Lab
  owner files match; owner save 20/20. A Lab test run reset the owner's Lab `QualitySettings.asset` antiAliasing 4 to
  0; rebuilt byte for byte (hash match) and restored; trap added to TRAPS.md.

VERDICT: PASS
