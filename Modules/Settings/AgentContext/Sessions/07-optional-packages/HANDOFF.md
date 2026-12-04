# 07 optional packages and Unity 6.7 handoff

## Result
- Done. Checker C closed the ticket: verdict PASS (CHECK-REPORT.md). Map row 07 is `done`.
- Verified code commit: `aa4480ee` (library main). Later commits (`f2785ce2`, `aae825d9`) are checker notes, the map and the 07b ticket lines only.
- Library main HEAD: `aae825d9`.

## What you can do now     (from OWNER-SUMMARY.md, plain words)
- The Settings code compiles without Cinemachine and without BroAudio. Those parts switch on only when the package is in the project.
- If a Setting's package is missing, the project logs one clear error per package on Play, naming it. Turn the Setting off on the Settings page to silence it.
- Render Scale shows 10 to 150 percent (1.0 shows 100%). Rally's and the Lab's Render Scale Registry assets were changed to match.
- A gamepad opens Settings on the first row, not on Reset to Defaults.
- Full details: OWNER-SUMMARY.md in this folder.

## Surprises
- With Camera Shake enabled in a Registry but no Cinemachine in the project, every Play prints one error. Disable the Setting to silence it. (BUILD-NOTES)
- Without BroAudio, volume Settings still drive Unity Audio Mixer Groups, and print one error naming BroAudio. (BUILD-NOTES)
- Without Cinemachine, objects that hold a Cinemachine Camera Axis Applier show Missing Script. (BUILD-NOTES)
- On a first launch with no save, the Display tab shows defaults (1920 x 1080 Exclusive Fullscreen) without forcing them on the window. (BUILD-WALK)
- Changing VSync after preset Low switches the Graphics Preset to Custom and the quality level to "Meduim" (Rally's own spelling). Old preset code from an earlier ticket. (BUILD-WALK)
- Changing Hardware Anti Aliasing in Rally Play mode writes `antiAliasing` into Rally's QualitySettings.asset. Reverted by hand (line 25 back to 4). (CHECK-REPORT)

## Verification
- Verdict: PASS (CHECK-REPORT.md, checker C). Source of rows: CHECKS.md, all 16 rows.
- PASS: 16. UNVERIFIED: 0. NEEDS BUILD: 0. OWNER rows in CHECKS.md: 0.
- Owner items carried from earlier tickets (not rows in CHECKS.md): 2. See "Not done / not verified".
- Checks that passed: Lab compile (0 errors), Rally compile (0 errors), lint (`--since 19d0aa12`, 0 errors, 0 warnings), EditMode 61/61, PlayMode 6/6, Rally settings walk (steps 1 to 5), gamepad selection fix, Rally build walk (dev player with Cinemachine and BroAudio), Unity 6.7 compile in GmStrangerTest (0 errors in Settings), owner files match (31 hashes), owner save 20/20 restored.
- Earlier BUILD-NOTES "UNVERIFIED" rows (full Rally settings walk, Rally build walk, 6.7 in GmStrangerTest) are closed by the checkers. They are not carried.

## What changed
- Code (library `9180d1bd`): asmdef `defineConstraints` for Cinemachine and BroAudio dropped; `versionDefines` switch the package code on. Every Setting class stays in `AbstractPixel.Settings`, so Registry type names do not change.
- New `Runtime/Logging/MissingPackageReport.cs`: one error per missing package per Play.
- Render Scale display 10 to 150 (library code, Template, Lab copy, Rally Registry). `FloatSliderSetting.DisplayValueFor` holds the mapping. Lint rule allows explicit interface properties.
- Lint clean-ups in touched UI files.
- `48ebc754`: `MissingPackageReport` gets a guarded `NoAutoStaticsCleanup` (fixes UAL0010/UAL0013 on 6.7+ and 7).
- `aa4480ee`: `TabPanel.SetFirstElementSelected` calls `Canvas.ForceUpdateCanvases()` first (gamepad fix).
- Developer-facing: a project without a package gets an error, not a crash. Settings classes behave as before in Lab and Rally.

## Repo and editor state
- Library (AbstractPixelLibrary), branch `main`, HEAD `aae825d9`. Modules/Settings modified and not ours: `Sessions/06-upscaler-fps-reset/PROMPT-checker.md`, `Wayfinder/RUN-LOG.tsv` (ledger; not recorded who edits it). Untracked `.meta` files under 02-core-cleanup and other modules: not ours, left alone. Also `GameManagement/Samples/01 Minimal Game/Scenes/Minimal Game.unity` modified (not ours).
- Lab (Abstract_Pixel_Lab), branch `main`, HEAD `542b5d3`. Uncommitted Settings change: `Assets/SaveSystemLab/Settings/LabSettingsRegistry.asset` (Render Scale 10/150). Lab commits are the orchestrator's. Also at session start: `ProjectSettings/ProjectSettings.asset` and `QualitySettings.asset` modified, `Assets/_Recovery/` untracked: not recorded whose they are. Checker C restored Lab QualitySettings by hash.
- Rally (ProjectRallyShift), branch `main`, HEAD `b6b60aba6`. Uncommitted: `SettingsRegistry.asset` Render Scale 10/150 (ours, not committed; Rally commits only the library pointer). Other diffs (owner fonts, MainMenu assets, MainMenuSkyboxMat) are the owner's and were restored by hash after the build walk.

## Decided without you
- Missing package: error on load, not hiding from "Add Setting". The classes must exist so the Registry keeps loading. (BUILD-NOTES)
- 6.7 compile done in a fresh scratch project for URP-only, plus Cinemachine and BroAudio. Not by changing GmStrangerTest's copy. (BUILD-NOTES)
- Gamepad fix (checker B): forces layout before picking the first option. Chosen without the owner. (CHECK-REPORT)
- Checker A's UAL warning fix in `MissingPackageReport` (checker A). (CHECK-REPORT)

## Not done / not verified
- NEEDS BUILD / UNVERIFIED rows: none open.
- OWNER 1: Unity 6.7 Play in GmStrangerTest. Compile is PASS; Play stays with the owner. Exact steps: open GmStrangerTest on Unity 6.7, enter Play, open Settings, check the Display tab and a volume slider, check that no `[Settings]` error appears in the console. (06 CHECK-REPORT, map)
- OWNER 2: FSR on NVIDIA. Listed in the menu but does nothing. Owner choice A or B from 06 CHECK-REPORT. Not decided.
- B1 (older than 07, not fixed): after a restart, the saved master volume does not reach BroAudio. BroAudio's SoundManager does not exist yet, so `BroAudio.SetVolume` is dropped. Players hear BroAudio sounds at full volume until a slider moves. Carried to ticket 07b. Fix needs a design choice (re-apply when the manager appears, or create it first). (BUILD-WALK)
- Planned API rename not done: `ApplySettingLogicInstantly`, `LoadFromDataTransferObject`, `RemoveFromDataTransferObject` (ISettingBackend, 6 files). Lint names over 25 characters. Planned change, not a bug. (BUILD-NOTES)
- Seen, older than 07, not fixed (CHECK-REPORT): FOV row shows "64%" for FOV 70 (display range maps to percent). Gameplay tab "Reset to Defaults" text drawn over Horizontal Sensitivity row (stills/c07_tabs_c07_tab4.png). Rally save log `'Global/Achievements' format version 1, no upgrade step` on every Play (save system, not Settings). Gamepad presses inside an open dropdown did not pick an entry in the rig (not proven with a real pad; needs the owner walk).
- BUG-LIST.md: not present in the session folder. Bug findings are in CHECK-REPORT.md.
- OWNER-SUMMARY.md: not present before this hand-off. Written with this hand-off.

## Traps found
- Lab test run reset the owner's Lab `QualitySettings.asset` antiAliasing 4 to 0. Restored by hash. Trap added to `Modules/GameManagement/AgentContext/Tools/TRAPS.md` in the library (commit `aae825d9`, checker C).
- Rally Play: changing Hardware Anti Aliasing writes into Rally's QualitySettings.asset (see Surprises).
- Rally builds rewrite owner TMP fonts and MainMenuSkyboxMat. Back up and restore after (TRAPS.md).
- Steam must be closed before any Rally run or build. A Rally run with Steam open uploaded test saves to Steam Cloud on 2026-12-02 (memory).
- The test rig's gamepad does not line up inside an open dropdown. Walks used real mouse clicks for those.

## Next session
- Next ticket (map.md route, first open ticket whose "Blocked by" is done): `07b` Upscaler Quality presets that follow the Graphics Preset and the graphics card. Ticket: `LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Wayfinder/tickets/07b-upscaler-quality-presets.md`. Models: builder sonnet low, checker sonnet high, hand-off haiku high.
- What to do first: read ticket 06's hand-off and `Sessions/06-upscaler-fps-reset/CHECK-REPORT.md`, then the Graphics Preset code and the anti-aliasing Setting from ticket 04.
- What not to redo: the Rally build walk, the gamepad fix, the Unity 6.7 compile, the lint pass, and the Render Scale display change. These are done at `aa4480ee`. If 07b changes Settings code, rerun the compile, EditMode/PlayMode, and the Rally settings walk for the rows it touches.
- Carried into 07b: B1 (BroAudio start volume), as the 07b ticket's "From ticket 07" section.
- Half set up: nothing. The Lab's `LabSettingsRegistry.asset` and Rally's `SettingsRegistry.asset` Render Scale edits are uncommitted. Lab and Rally commits are the orchestrator's job; the library pointer in Rally is not moved by this session.
- Do not touch the owner's Rally or Lab files that git shows as modified; they belong to the owner.
