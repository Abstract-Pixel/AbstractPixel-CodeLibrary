# 02 Core cleanup handoff

## Result
Verdict PASS (CHECK-REPORT.md). The Settings module has one face (`ISettingBackend`), optional hooks, defaults set in
constructors, Save Keys, resolution saved as "w x h", two catalog bugs fixed, `IsAvailable`, `OptionsSetting`, and the
typo folders renamed. Rally's Settings Registry now lives in Rally with its GUID kept. Rally's shipped save loads with
all 31 values unchanged. Library commits up to d7acaf0e are pushed (library main is at cc40c583, which adds only the
orchestrator's run log). Nothing is committed by this handoff.

## What you can do now
Not recorded: OWNER-SUMMARY.md is not in the session folder. From BUILD-NOTES.md and CHECKS.md:
- Rally boots with its Settings Registry from `Assets/[1]Project/ProjectServices/Settings/`. Every tab is filled.
- Rally's shipped settings save (a copy) loads and every value comes back (Save Keys).
- Resolution saves as "1280 x 720" style text, and an old index save is converted once.
- A Settings Lab scene (`Settings Lab.unity`) uses its own Lab Registry copy of the library template.

## Surprises
- A Registry's saved values win over the constructor defaults. Changing a default in code does not change a Setting
  already in a Registry.
- Settings start the first time anything asks the Manager, not in Awake (two load bugs were found in Rally Play and fixed).
- The save system loads `Backups/Global/Settings.json` when the settings file is missing. A "delete the save" test must
  remove both files.
- Graphics preset "Custom" is a pickable item. Moving motion blur also flips the preset to Custom (old behaviour).
- Template audio Settings have empty mixer group lists (Rally's mixers are not in the library).
- Lab's `SettingsTestScene` has no Settings Manager.
- Resolution still saves as index 0 in Settings.json until the value changes (only written on change).
- Rally Play left two Unity-made untracked `.meta` files (`Assets/BroAudio/Documentation/Images/Logo*.png.meta`).
- The Rally build walk exposed that the player build rewrote four owner-modified Rally font and material files. See
  Traps found.

## Verification
- Verdict: PASS (CHECK-REPORT.md part B).
- Counts: PASS 14 (CHECKS.md: R1 to R11, PlayMode save test, lint with 1 old error, Rally build walk).
  UNVERIFIED 2. NEEDS BUILD 0. OWNER 0 (none recorded).
- BUG-01 (gamepad skipped rows after "Custom") was checked and closed as not a bug (edc8a1ff, dfe75729).
- Verified code: library ad74ddce, Rally 045ea3011 (BUILD-WALK.md). EditMode 18/18 in the Lab, PlayMode save test 1/1.

## What changed
Library (Modules/Settings, not pushed by this handoff; all pushed per owner note):
- 7d607eb6 one face, optional hooks, constructor defaults, Save Keys, resolution text save, catalog bugs, IsAvailable,
  OptionsSetting, typo folders (`DisplaySettings`, `DescriptionPanel`, `SettingsManager.cs`).
- d4a8ca82 Rally's Registry removed from the library; library ships `SettingsRegistryTemplate.asset` (new GUID, library
  Settings only).
- 46f3cd96 Manager builds its Setting list on first use. ad74ddce stores the list before starting Settings.
- dfe75729 comment fix on `ISettingBackend.SaveKey` (it adds an old key to read, it does not rename).
Rally (main 045ea3011): Registry moved to `Assets/[1]Project/ProjectServices/Settings/SettingsRegistry.asset`
(GUID bb1fb79c, bytes identical); `RunTimerSetting` is a constructor.
Lab (acf881f): `Assets/SaveSystemLab/Settings/LabSettingsRegistry.asset` used by `Settings Lab.unity`.
Developer effect: a Setting implements the small `ISettingBackend` face and uses the hooks `Apply()`, `ApplyInstantly()`,
`OnLoaded()`, `OnAvailabilityChanged(bool)`. The type-switch chains are gone (grep proves it). `GetSetting` for a missing
Setting logs an error naming the Setting and the Registry.

## Repo and editor state
- Library `Modules/Settings`: branch main, HEAD cc40c583, nothing unpushed (`origin/main` matches HEAD).
  Untracked, not from this ticket's code: session files under `Modules/Settings/AgentContext/Sessions/02-core-cleanup/`
  (prompts, `.meta`), `Wayfinder/ORCH-STATE.md` and `.meta`, `Modules/Settings/WORKFLOW-INBOX.md` and `.meta`, and
  `Sessions/02-core-cleanup.meta`. Untracked SaveSystem session files (C2, C3, C4) belong to other tickets.
- Rally: branch main, HEAD 045ea3011. The submodule pointer `LocalPackages/AbstractPixelLibrary` is modified and left
  uncommitted (owner's file, per BUILD-NOTES). Its library clone is at ad74ddce, not at the pushed main HEAD.
- Rally, modified and not explained in the session notes (cause not recorded): `Exo2-Bold SDF.asset`,
  `MainMenu.unity`, `MainMenuAssets/TWOFOLD uncomplete DeSigN SDF.asset`, `GameManagment.prefab`,
  `RallyGameManagementSettings.asset`, `level3SkyBox.mat`, `ProjectRallyShift.slnx`, `ProjectSettings/ProjectSettings.asset`,
  `BroAudio/Documentation/Images/Logo*.png.meta`, and untracked `Assets/Settings/`, `Assets/Settings.meta`,
  `AgentScripts/` probe and build files. Owner files `Exo2-Black SDF.asset` and `MainMenuSkyboxMat.mat` were overwritten
  by the build and cannot be restored (see Traps found).

## Decided without you
- Template Registry keeps only `AbstractPixel.Settings` types (Rumble's two Settings left out; Rumble is its own module).
- Lab files committed in the Lab repo, not as library files.
- Rally's submodule pointer left uncommitted (owner's file).
- Rally Editor restarted twice with `unity close --force`. "Recovering Scene Backups" answered No (Play-mode only).
- Checker B's BUG-01 call: not a bug, no code change (Software AA is unavailable while Hardware AA is on).
- Resolution save format: "width x height" text, with one-time conversion of old index saves.

## Not done / not verified
- UNVERIFIED (BUILD-NOTES.md): no red run for the two load-bug fixes (Rally console NullReference on early Manager
  calls, and the Graphics Preset rebuild freeze). Reason: the red state was seen in Play, not re-run as a test. Where it
  is carried: not in a hardening list (see below). Steps: reproduce the two early-call paths in Rally Play with the
  fixed commit and confirm no NullReference and no freeze.
- UNVERIFIED (BUILD-NOTES.md): no EditMode test for the rebuild loop (a Setting that looks up another while starting).
  Only `ManagerFindsASettingBeforeItsAwakeRuns` exists. Reason: not written. Steps: add a failing test for a Setting whose
  `OnLoaded` asks the Manager for another Setting, then confirm it passes with ad74ddce.
- Rally settings walk by keyboard/gamepad: BUILD-NOTES listed it UNVERIFIED, but CHECKS.md R11 records PASS (steps 1 to 5,
  real gamepad input). Not counted here.
- Rally build walk: BUILD-NOTES listed NEEDS BUILD; BUILD-WALK.md records PASS. Not counted here.
- Hardening list: no project hardening list file exists (searched Settings AgentContext, Wayfinder, map.md, BRIEF.md).
  The closest is ticket 13 (`Wayfinder/tickets/13-hardening-fixes.md`). The two UNVERIFIED rows above were NOT appended
  anywhere. Owner or orchestrator to say where they go.
- WORKFLOW-INBOX.md: no inbox lines were recorded in the session folder. Nothing appended.

## Traps found
- Build overwrote owner-modified Rally files. `Exo2-Black SDF.asset` (atlas emptied; TMP refills at runtime) and
  `MainMenuSkyboxMat.mat` (`_Tint` moved in the 6th decimal) have no backup of the owner's version. Copies of the
  post-build fonts are in the checker scratchpad. `TWOFOLD SDF` and `Exo2-Regular SDF` were restored from a backup with
  matching hashes. Back up Rally fonts before any build (already in TRAPS.md).
- A Rally player build stuck for 50 minutes on "Opening file failed" (crash handler lock). "Try Again" fixed it.
- Saved Screen Mode 0 is "Exclusive Fullscreen" but the player runs Borderless (DirectX 12 falls back). Not a Settings bug;
  the menu still says "Exclusive Fullscreen".
- An unavailable dropdown (Software AA) does not look greyed out, so a player cannot see why it is skipped. UI follow-up
  for ticket 17 (controller navigation / Settings Page style).
- Rally console shows a save-system error: Achievements v1 to v2 has no upgrade step. Not Settings; already there.
- The async PlayMode run returns at once. Read results with `unity command test status`.
- Check Rally's `LocalPackages/AbstractPixelLibrary` pointer before any Rally commit. It is at ad74ddce, not the pushed main.

## Next session
- Next ticket per map.md: 03 "The Settings Manager starts itself; one way to change a Setting; the manager saves;
  WhenLoaded; save v2" (`Wayfinder/tickets/03-one-change-path.md`). Blocked by 02 (now done). Save v2 only (owner, 2026-12-03).
- Start by reading that ticket's "Read first" list. Do not redo rows 1 to 11 of 02, the BUG-01 recheck, or the Rally build
  walk.
- Half set up: Rally's Registry move is committed (045ea3011) but the Rally submodule pointer is not. Rally's library clone
  is at ad74ddce. Settle the pointer and the Rally owner-modified files with the owner before 03 touches Rally.
- Before any Rally build: back up the Rally font and material files first.
- Open items from Not done / not verified go to whatever list the owner names.
