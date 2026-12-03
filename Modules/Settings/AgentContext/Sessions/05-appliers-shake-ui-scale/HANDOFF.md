# 05 Appliers know their Setting; Camera Shake and UI Scale with zero setup handoff

## Result

Ticket 05 is done. CHECK-REPORT.md verdict: PASS. Verified code commit is library 828e11dd; library main is pushed at
9ef0d1ae (notes and verdict commit on top). Map row 05 is `done`.

## What you can do now

not recorded (OWNER-SUMMARY.md is not in the session folder).

Plain-words facts from the checks (CHECKS.md, BUILD-WALK.md):
- Camera Shake (Gameplay, 0 to 100%) scales each car camera Impulse Listener's designed Gain. Gain checked at 0, 0.5 and 1
  (builder) and 0.8 at 80% (checker C). Settings save file reads back after restart.
- UI Scale (Display, 80 to 130%) resizes screen-space canvases, including canvases spawned under an existing object
  (after fix B1). World Space canvases are skipped.
- FOV and camera sensitivity change the car camera in level 2 (FOV 70 to 100 read back in the build).
- Rally's Settings menu has rows for both new Settings.

## Surprises

- Camera inversion is now "player switch XOR device default". Before, Invert did nothing on a gamepad. Behaviour change
  nobody asked for; probably a fix. (CHECK-REPORT owner item 4)
- FOVSetting does nothing unless a FOV Setting Applier is in the scene (its targetType field was removed). The
  NeedsApplier attribute records this.
- Terrain Quality applies to Terrain.activeTerrains always.
- UI Scale looks for new canvases at most 4 times a second (only when the scale is not 100%).
- Template Registry was re-serialized; old unused fields dropped.
- At 130% UI Scale, Rally's Settings menu and main-menu logo run off the left edge at 1280x800 (owner call).
- Rally's driving HUD is World Space, so UI Scale never changes it. A player may expect it to grow.

## Verification

- Verdict: PASS (CHECK-REPORT.md). Verified code commit: 828e11dd.
- Checks (CHECKS.md, final rows): PASS 9, UNVERIFIED 0, NEEDS BUILD 0, OWNER 1.
  - PASS: tests-lint-compile, appliers-rally, camera-shake, ui-scale-look, rows-in-registry, ui-scale-child-spawn,
    rally-settings-walk, unity-6-7-compile, rally-build-walk.
  - OWNER: camera-shake-build-feel.
- Superseded rows in CHECKS.md: ui-scale-child-spawn FAIL (51165620, fixed by 828e11dd); rally-settings-walk,
  unity-6-7-compile and rally-build-walk were UNVERIFIED before checker B and C ran them.
- Numbers: EditMode 50/50, PlayMode 6/6, lint 0 errors and 0 warnings over 31 files. Lab and Rally compile clean.
  Unity 6.7 batch compile (6000.7.0b4) passes; its only errors are NavMeshAgent lines from a throwaway project missing
  the AI module (same as ticket 04).
- Rally build walk (BUILD-WALK.md, checker C): PASS for settings, values saved and restored after quit. Camera Shake
  movement at the finish gate is OWNER.

## What changed

- Code (library, commits 51165620, 828e11dd):
  - `SettingApplier<TSetting>` base with `SettingBinding` (bind on enable, unbind on disable, wait for Loaded, re-apply
    on Changed). A kind writes only `Apply(TSetting)`.
  - FOV, camera axis (sensitivity and inversion) and terrain Appliers rewritten under the same class names and GUIDs.
  - Settings keep no lists of scene objects.
  - New `CameraShakeSetting` (ImpulseListenerGains) and `UIScaleSetting` (CanvasScalerSizes, LoadedSceneObjects,
    IgnoreUIScale component).
  - `NeedsApplier` attribute on FOV, terrain, sensitivity and inversion Settings (the one place scene setup reads).
  - B1 fix (828e11dd): `CanvasScalerSizes` uses `FindObjectsByType<CanvasScaler>`, throttled to 4 searches a second.
    This is the one lint exception, allowed for that class only (orchestrator decision). `UnityEngine.UI` allowed for
    Settings tests.
- Assets: Template Registry and Rally Registry have both new Settings. Rally `SettingsMenu.prefab` has Rows (UI Scale
  under Game Brightness; Camera Shake under the inversion Rows).
- Developer effect: Appliers no longer need a `targetSetting` field (dropped without errors in Rally).

## Repo and editor state

- Library (`Modules/Settings` in AbstractPixelLibrary): branch main, HEAD 9ef0d1ae, pushed. Working tree has other
  tickets' and orchestrator files (Wayfinder RUN-LOG.tsv and map.md, many untracked .meta files from other sessions).
  None of this ticket's paths are uncommitted. Do not commit them under 05.
- Rally (ProjectRallyShift): branch main, HEAD b6b60aba6. Library submodule pointer at 62395b93 (code 828e11dd) is
  modified and not committed. Also modified and not committed: `SettingsRegistry.asset` and `SettingsMenu.prefab`
  (the two new Settings and the Rows). Rally commits only the pointer and these two files, when the owner or
  orchestrator says so.
- Rally asset files modified by the build walk (fonts, `MainMenuSkyboxMat.mat` and others): checker C says owner files
  were restored and hashes match. Whether these are this ticket's changes is not recorded; leave them to the owner. Lab: not recorded.

## Decided without you

- Designed Gain and reference resolution memory lives in a helper owned by each Setting (not a registry of objects).
- Camera Shake row placed above the sensitivity section (the panel's sensitivity groups have zero height).
- B1: orchestrator chose option 1 from BUG-LIST.md: `FindObjectsByType<CanvasScaler>` in `CanvasScalerSizes` only, at
  most 4 searches a second, one lint exception.
- `SpawnedChildCanvasScales` test written first; it failed before the fix and passes after.

## Not done / not verified

- camera-shake-build-feel (OWNER). Reason: the short finish-gate impulse was not visible to the outside probe; the
  builder's Editor clips show it. Carried in BUILD-WALK.md ("OWNER") and CHECK-REPORT.md "Owner items".
  Exact steps: run `Builds/SettingsDogfood/Dev/RallyShift.exe` with Steam closed (move the owner save aside first).
  Settings > Gameplay > Camera Shake 0%, drive level 2 through the finish gate: the camera must not jolt. Repeat at
  100%: it jolts.
- Owner item: 130% UI Scale runs Rally menus off the left edge at 1280x800. Lower the max or fix Rally layouts.
- Owner item: Rally's driving HUD is World Space, so UI Scale skips it by design.
- Owner item: camera inversion behaviour change (see Surprises). Confirm it is wanted.
- Hardening list: no UNVERIFIED or NEEDS BUILD rows exist for this ticket, so nothing appended.

## Traps found

- The Lab test run opened "Scene(s) Have Been Modified" (library Sample 01 scene, in memory only). Save, Don't Save and
  Cancel did not close it. Fix that worked: kill the Lab Editor and run `unity open .`. Nothing lost on disk.
- That test run left `Assets/InitTestScene*.unity` in the Lab. Checker A said to delete them before close; whether this
  was done is not recorded.
- The throwaway save keeps values between runs. Scenarios set the slider from a known end. Slider steps are 10%.
- In Rally Settings, Start does not close the menu; East twice does.
- Rally build writes TMP fonts and `MainMenuSkyboxMat.mat`. Back them up before any build walk, restore after.
- Old code, not this ticket: VSync change moves the Graphics preset to Custom; Render Scale shows "1%" for 1.1.

## Next session

- Next ticket per map.md: 06 "Upscaler, FPS counter and Reset to Defaults" (`tickets/06-upscaler-fps-reset.md`), Blocked
  by 05 (now done), mega group M3. Start from that ticket file.
- Do first: commit nothing for 05. Read Rally's pending pointer and two modified Settings files before any Rally work,
  since they are not committed.
- Do not redo: the Rally build walk, the Unity 6.7 compile, the Settings walk, and the UI Scale and Camera Shake checks.
  Their results are in CHECKS.md and BUILD-WALK.md.
- Half set up: Rally library clone at 62395b93 (code 828e11dd). Owner's camera-shake feel check (above) is still open.
- Stale if (ticket header): LIB/Modules/Settings/Runtime, Rally's Settings and CarPrefabs assets.

Ledger: no lines for ticket 05 in mega-07-09/LEDGER.md. Inbox: none recorded by this session.
