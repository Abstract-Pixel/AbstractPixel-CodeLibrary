# 06 Upscaler, FPS counter and Reset to Defaults handoff

## Result
Done. Checker D verdict PASS (2026-12-04, CHECK-REPORT.md). Map row 06 is `done`. Library main HEAD 19d0aa12.
Ticket 07 is the next open ticket (see Next session).

## What you can do now     (from OWNER-SUMMARY.md, plain words)
- Graphics > Upscaler: Off, FSR 1 and STP work in Rally. Lab (Unity 7) lists what is installed. Unity 6.7 with the
  upscaler framework on (GmStrangerTest) lists Off, FSR 1, STP, FSR 2, FSR 3, FSR 4, DLSS 4.
- Render Scale is unavailable while the Upscaler is Off (back to full size 1.0).
- MSAA is forced off while a temporal upscaler runs, and restored after.
- Display > FPS Counter: Off / FPS / FPS and frame time. Checks used Off and FPS; frame-time option not separately checked.
- Reset to Defaults button on each tab of the plain menu prefab and on Rally's menu.

## Surprises
- Reset to Defaults on Display also resets resolution and screen mode (window jumps to fullscreen 1920x1080).
- First launch with no save: 90 FPS. Reset gives 60 FPS (its default).
- FPS counter draws over the Settings menu too.
- Picking an Upscaler or moving Render Scale turns Graphics Preset to Custom.
- Rally Render Scale row does not look greyed while Off; only gamepad navigation skips it.
- Rally Render Scale text shows "1%" for 1.1 (old bug B2, not fixed; moved to ticket 07).
- FSR 2/3/4 are listed on NVIDIA but do nothing (owner choice, see below).
- STP in a build threw NullReferenceException every frame (B4, fixed: hidden where its shaders are not in the build).
- Rally "R to reset" banner moves off the bottom at UI Scale 130% (Rally layout, not fixed).
- Unity 7 swapped the plain menu title font on save; builder restored the original.
- A probe run without the throwaway save wrote the owner's Rally Editor save (values restored, bytes not).

## Verification
- Verdict: PASS (CHECK-REPORT.md, checker D).
- Counts from CHECKS.md: PASS 21, OWNER 3, UNVERIFIED 0, NEEDS BUILD 0, FAIL 0.
- Verified commits: 9256226d (Rally build walk, STP row rerun, dev player); d40ffdb8 (Lab EditMode 59/59, PlayMode 6/6,
  Lab and Rally compile, lint). Commits after d40ffdb8 are notes and the map only (19d0aa12).
- OWNER rows: fsr-nvidia-6.7 / 67-fsr234-nvidia (owner choice, recorded), uiscale-clip (clip delivered, owner to look).
- Lint: 0 errors in new code; 5 old errors in BaseSetting.cs carried to ticket 07.
- Earlier UNVERIFIED and NEEDS BUILD rows in BUILD-NOTES.md (Lab compile/tests after 1b4ab09a, Rally PLAY rows, Rally
  build walk) were all closed by later checks: lab-editmode-2, lab-playmode-2, the rally PLAY rows, build-walk PASS.

## What changed
- Code (library): Upscaler setting and choices (Off, FSR 1, STP; 6.7+ path with `SetUpscaler`, guarded by
  `UNITY_6000_7_OR_NEWER`); STP offered only when the build has its shaders (`UrpUpscaler.StpCanRun`, reflection on one
  internal Unity type, safe fallback to offer STP); render scale and MSAA rules; FpsCounterOverlay (no per-frame
  allocation, removed in Deconstruct, `NoAutoStaticsCleanup`); ResetCategoryButton on the plain menu tabs; Template
  Registry entries.
- `BaseSetting.Initialize` sets every Setting available at each Play (B3).
- `UpscalerSetting` resets `listIsFinal` and `savedIdWaiting` at each OnInitialize (domain reload off).
- Rally (uncommitted): Upscaler and FPS Counter rows in SettingsMenu.prefab, Registry names and descriptions,
  Reset buttons on 4 tabs, `ProbeSaveIsolation.cs` clears `DebugSaveFiles` next to Assets (B1).
- Developer-facing: a saved Upscaler the machine cannot run falls back to Off with one `[Settings]` log line.

## Repo and editor state
- Library `AbstractPixelLibrary`, branch main, HEAD 19d0aa12. 06 commits a0544b28 .. 19d0aa12. Uncommitted, not 06 code:
  `Modules/GameManagement/Samples/01 Minimal Game/Scenes/Minimal Game.unity` (modified, not recorded why; left alone);
  06 session `PROMPT-checker.md` and ledger `Wayfinder/RUN-LOG.tsv` (left alone); untracked `.meta` files in
  GameManagement and SaveSystem `C2` (other tickets). This hand-off commit adds only HANDOFF.md and OWNER-SUMMARY.md.
- Rally `ProjectRallyShift`, branch main, HEAD b6b60aba6 (no 06 commit). Uncommitted 06 work: `AgentScripts/Probes/Tools/
  ProbeSaveIsolation.cs`, `AgentScripts/README.md`, `Assets/[1]Project/ProjectServices/Settings/SettingsMenu.prefab`,
  `SettingsRegistry.asset`, and the `LocalPackages/AbstractPixelLibrary` pointer (recorded at 9256226d; not recorded
  as moved to d40ffdb8). Also uncommitted, not 06: MainMenu.unity, GameManagment.prefab, font assets, UniStorm material.
- GmStrangerTest (Unity 6000.7.0b4), branch save-system: uncommitted `ProjectSettings.asset` (define
  ENABLE_UPSCALER_FRAMEWORK), `Packages/manifest.json` and `packages-lock.json` (com.unity.modules.amd 1.0.0,
  com.unity.modules.nvidia 1.0.0), `Assets/S06SettingsRegistry.asset` (+meta, test copy of the template),
  `PC_RPAsset.asset` (owner's change, leave it). Its library clone is at 061f5540 with UrpUpscaler.cs copied in (equal to
  1b4ab09a); fast-forward to main was refused by the permission check.
- Nothing pushed.

## Decided without you
- Unity 6.7 without the framework define uses the old upscalingFilter path (Off, FSR 1, STP), same as 6.3.
- Builder 3 added the define and installed the AMD and NVIDIA modules in GmStrangerTest only (owner asked for the install).
- B3, B4 and the save-state reset fixes, each with a test first where the logic allows.
- FPS counter, Reset buttons, Rally labels and Registry names fixed by checkers (CHECK-REPORT).
- Lint: test names shortened and a public test class made internal (d40ffdb8).

## Not done / not verified
- B2 Render Scale "1%" display range (Rally, Template and Lab Registry assets). Not done. Carried in ticket 07 "From ticket 06".
  Steps: display range 10 to 150 in code and each Registry; test that 1.0 shows 100%.
- Old lint errors in BaseSetting.cs (5). Carried to ticket 07. Steps: fix the lint rule for explicit interface members;
  rename the three ISettingBackend names as a planned API change.
- OWNER: FSR 2/3/4 on NVIDIA: owner choice kept listed; 07b picks by graphics card. Steps: none for 06.
- OWNER: FPS counter vs NVIDIA overlay (ticket 16). Steps: run Rally at steady scene, compare the number.
- OWNER: Rally STP. Steps: set one Rally URP asset's Upscaling Filter to STP if Rally wants STP.
- OWNER: Reset to Defaults once on Display and Graphics in the Rally Editor (save cleanup after B1). Steps: press it once.
- OWNER: UI Scale clip recorded (videos/level2_ui_scale_100_80_130_100.mp4). Look at it.
- UNVERIFIED on AMD: FSR 2/3/4 (no AMD GPU here; FSR not available on NVIDIA in 6.7b4).
- Not checked: resolution 1280x720 and windowed/fullscreen by hand (ticket 05 walk covered them on same code).
- Rally Upscaler menu navigation: first visit only has 2 DpadDown after RightShoulder; later visits differ.

## Traps found
- Probe scenarios need `useThrowawaySave: true`. Without it the runner writes the owner's real Rally Editor save (AppData).
- Domain reload off: Setting objects live between Plays (B3, listIsFinal, savedIdWaiting).
- STP: Unity strips STP shaders from a build unless a URP asset in the build picks STP; the Editor always lists STP.
- Unity 6.7b4 compiles the upscaler framework out unless ENABLE_UPSCALER_FRAMEWORK is set.
- Rally player builds: do not launch with Steam open (it writes Steam Cloud). Owner save backup before each build.
- Builder's `s06_walk.json` had a wrong scene path; checker scenarios are in `scenarios/`.
- `BaseSettingsMenu.prefab` import error (4 missing nested prefab guids) was already in a1568240. Not from 06.
- Ticket 05's `CanvasScalerSizes.cs` gives 2 CS0618 warnings on 6.7. Not from 06.

## Next session
- Next ticket: 07 "Optional packages and Unity 6.7" (map.md row 07, status open, blocked by 06 which is now done).
  Then 07b (Upscaler quality presets by graphics card).
- Start with the "From ticket 06" section of `Wayfinder/tickets/07-optional-packages.md`: B2 Render Scale display range,
  the 5 old lint errors in BaseSetting.cs. Owner choices to remember: FSR 2/3/4 kept listed; STP for Rally.
- Do not redo: 06 checks (CHECKS.md), the STP fix, FPS counter, Reset buttons, Rally labels.
- Half set up: GmStrangerTest has the define, the AMD and NVIDIA modules, and a test Registry asset (uncommitted). The
  Rally repo has 06 changes uncommitted (listed above). Nothing from 06 is committed in Rally yet; decide with the owner
  before 07 touches Rally.
- Hardening list: 0 rows appended. No UNVERIFIED or NEEDS BUILD row is open; the open items moved to ticket 07.
- Workflow inbox: 0 lines appended; the session recorded none.
