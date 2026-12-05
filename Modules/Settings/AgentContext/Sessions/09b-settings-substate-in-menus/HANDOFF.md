# 09b handoff: Settings as a sub-state of the Main Menu and Pause menu

## Result
Ticket 09b is done. Checker B gave VERDICT PASS (CHECK-REPORT.md, last part). Settings opens over Main Menu and over
Pause, and closes back to the button you came from, by keyboard, mouse and controller. Game management's "include a
Settings screen" step builds the menu through Settings' own Create Settings hook. "Use my own menu" now gets a Back
Requester too. Map row 09b says done. Keyboard-only selection on entry (F-C) is not changed: it is a ticket 17 decision.

## What you can do now
See OWNER-SUMMARY.md, section "What you can do now".

## Surprises
- Every menu with a State Menu Reactor now remembers its selected button when another menu covers it and selects it again
  when uncovered. This is every covered menu, not only Settings. Before, a keyboard player started with no selection.
- An own Settings prefab gets a Back Requester on its root (state Settings). Its Back button is not wired by the code:
  the to-do line says to point the Back button's On Click at Back Requester > Back.
- Old bug fixed on the way: "Add a Pause action" threw an Input System error when Input source was Project-wide actions.
  `OnboardingPauseAction` now switches the asset off during the edit and back on after (commit ddf808a9).
- Settings opens with the first row selected only for a controller. A keyboard player sees nothing selected, and the
  first arrow selects the Display tab (F-C, same rule as the Settings module).
- Start (pause) while inside Settings over Main Menu is refused with a journal line; over Pause it is ignored.
- Escape inside a made menu relies on the Settings state's Leave = UI/Cancel. BackRequester.backAction is null on the
  made menu (not recorded as a problem; checked working).

## Verification
- Verdict: PASS (checker B, 2026-12-05). Verified code at library commit 6dd942e4 (6.7 compile at 6dd942e4); verdict
  and report recorded in commit 826be217.
- Counts: PASS 6 (rows 1 to 6), UNVERIFIED 0, NEEDS BUILD 0, OWNER 1 (row 7: clip made, owner to watch).
- Tests: GM EditMode 589/589 (checker B, Lab 7000.0.0a16); Core 11/11 and Settings 146/146 (checker A, before its fix).
  Lint: GameManagement 0, Settings 0 (checker B, after the lint fixes).
- Compile: Lab clean; GmStrangerTest 6000.7.0b4 clean at 6dd942e4 (0 errors, 8 old warnings).
- Real input: checker A session 1 and 2 used real clicks and keys through gi-helper.ps1.txt (refuses unless
  GmStrangerTest owned the window). Controller was a virtual Gamepad (not OS input).
- Stills: sessions stills/ca-r1-*, ca2-r2-*, ca2-r3-01, ca2-r4-01, ca2-r5-state-debugger.png.
- Owner clip: videos/09b-settings-in-and-out-keys.mp4 (480p, 85 KB, 29 s), keys only.

## What changed
- Core `Core/Runtime/CommonUtilities/SelectionMemory/SelectionMemory.cs` (new): remembers the selected button of a covered
  menu and restores it once, on uncover. Tests in GM's test assembly.
- Game management `StateMenuReactor`: remembers on Covered, restores after Show on Uncovered (only when hideWhileCovered).
  Its two LogWarning calls now use `Debug.unityLogger.Log`.
- Game management onboarding: `OnboardingBuilder` (MakeStates split into FindOrMakePlay, MakeStates, MakeSettingsState),
  `OnboardingMenuPrefab` (adds a Back Requester to own menus, reuses an existing one), `OnboardingPauseAction` (edit while
  project-wide actions are off).
- Setup-time hook: `ISettingsScreenMaker` (from ticket 09, Core/Editor/ModuleHooks) found by TypeCache. Nothing new added.
- Developer effect: no asmdef reference between Settings and game management; links are Inspector fields and On Click
  entries; the state debugger shows the stack.

## Repo and editor state
- Library (LocalPackages/AbstractPixelLibrary): branch main. Hand-off commit is the one that adds HANDOFF.md, OWNER-SUMMARY.md,
  Wayfinder/map.md, Wayfinder/RUN-LOG.tsv and Wayfinder/tickets/13-hardening-fixes.md. Hash in the report.
  Uncommitted, not 09b's: GameManagement Samples `Minimal Game.unity`, `06-upscaler-fps-reset/PROMPT-checker.md`, and
  untracked metas and files from SaveSystem C2 to C4 and 09.
- Lab (Abstract_Pixel_Lab): branch main, HEAD 542b5d3. Modified: `Assets/SaveSystemLab/Settings/LabSettingsRegistry.asset`,
  `ProjectSettings/ProjectSettings.asset`, library pointer. Untracked `Assets/_Recovery/` (made by 09 batch 1 to keep a backup
  scene). Not recorded whether the Lab pointer and ProjectSettings changes are 09b's.
- Rally (ProjectRallyShift): branch main, HEAD b6b60aba6. Library pointer not moved by 09b (checker B: still valid).
- GmStrangerTest: restored by checker B (Assets/Checker09b removed, GameManagement/InputSystem_Actions/ProjectSettings and
  GameSettings put back from ActiveProjects/GmStrangerTest-09b-backup). Editor closed.
- Windows Security (PickerHost) window: left on the desktop since checker A session 1. Not 09b's. Owner to look.

## Decided without you
- No runtime interface. Settings is a plain game management sub-state; links are inspector parts (DECISIONS.md).
- `SelectionMemory` lives in Core (a UI concern), not in Settings or game management.
- `AutoSpatialNavigation.cs` (1187 lines) not edited: lint limit and keyboard restore.
- Logger calls use `Debug.unityLogger.Log` (no lint-clean warning logger exists in Core).

## Not done / not verified
- F-A (small): "All set" page still lists "Pause key: add your Pause action to Toggle input actions" after setup filled it.
  Carried to ticket 13. Steps: GM Onboarding Window, "All set", `OnboardingPlan.ToDoItems`/`StillYoursSteps`.
- F-B: "All set" says no menu needs work while the copied Settings tabs are empty until Fill Rows (same as ticket 09 F1).
  Carried to ticket 13; decide with 09d's last page.
- F-C (keyboard opens Settings with nothing selected) and F-D (Main Menu and Pause open with nothing selected): carried to
  ticket 17. Row 3 is PASS on the controller path; keyboard in and out works.
- Not checked (builder and checker notes): Ctrl+Z of "Add a Pause action" while project-wide actions are on; Rally compile
  (not needed: Rally pointer not moved, no-repeat-verification rule).
- Owner item (row 7): watch the clip. It shows keys only; controller proof is the checker A log.

## Traps found
- A Play-mode click reaches the game only after the Game view gains focus (click another Editor panel first). Pad presses
  sent from separate commands stay held about 1 s and make menus repeat; release them inside the game loop.
- The Windows Security (PickerHost) window blocked real clicks; do not focus or type into it.
- Never use Windows screen capture; stills only through the Unity Editor command for the Game view.
- Stage library files by path only: many unrelated changes are in the repo.

## Next session
- Next per Wayfinder/map.md: 09d (Settings onboarding in its own window; blocked by 09, done). Then 09c and 17 (17 starts
  with B5 keyboard tab bug, carried in tickets/17-controller-navigation.md). 19 is blocked by 17.
- Run `bash LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Tools/next_ticket.sh --all` from the Lab root.
- Do not redo: the sub-state wiring, SelectionMemory, the Back Requester for own menus, the OnboardingPauseAction fix.
- Carry into 09d: F-B (empty tabs until Fill Rows) belongs with its last page.
- Nothing half set up: GmStrangerTest is clean, and no scratch scene is left in any project.
