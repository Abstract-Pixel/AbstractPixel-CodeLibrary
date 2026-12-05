# 09b check report (checker A, session 1, 2026-12-05)

Library main at start cf14a5c5. My commit: ddf808a9 (fix below). No verdict (part A, CONTINUE).

## Passes

| Row | Kind | Result | Evidence |
|---|---|---|---|
| State: Lab tests | TEST | PASS | GM EditMode 588/588, Core 11/11, Settings 146/146 (before my fix); after the fix OnboardingPauseActionTests 11/11 |
| Lint (--since 39d5e8a6, GM + Settings + Core) | - | GM 0, Settings 0 | 4 ERRORs only for Core asmdefs missing from `asmdef-allowlist.txt` (asmdefs not changed by 09b; the allow-list never listed Core) |
| 5 (asmdef part) + 6 | TEST | builder PASS, re-run: still valid | no GM asmdef names Settings and back (builder grep); Rally pointer not moved |
| 6.7 compile (GmStrangerTest 6000.7.0b4, clone cf14a5c5) | - | PASS | 0 console errors; 15 warnings, all old (UAC0009, UAL0010/13 OwnLookCard, CS0618 CanvasScalerSizes, SerializeReference parent) |
| 1 Fresh onboarding builds Settings through Create Settings | TEST + PLAY | PASS (setup part) | stills/ca-r1-01..04. Fresh project (old Assets/GameManagement and Assets/GameSettings removed, backup in `ActiveProjects/GmStrangerTest-09b-backup`). Real clicks through all 7 steps, "Include a Settings screen" on Main Menu and Pause, Project-wide actions, Add a Pause action. Ready line 4: "Settings menu, copied from the Settings module, opening over Main Menu and Pause. Create Settings will find it and not copy it again". Result read back: same files as Create Settings makes (Settings Menu, Settings Registry, Rows/5); Registry in Preloaded Assets; label MadeByGameManagementOnboarding; Settings state Parents = [Main Menu, Pause], Leave = [UI/Cancel]; Settings Menu root has StateMenuReactor (Settings, Content) + BackRequester (Settings), Back Button -> BackRequester.Back; StartMenu and Pause Menu Settings Button -> StateButtonRequester.Enter(Settings); Pause Toggle = [GameManagement/Pause] |

## Found and fixed

- F-P (fixed, ddf808a9; old game management bug, on row 1's path): with Input source = Project-wide actions, the setup
  window's "Add a Pause action" button threw `InvalidOperationException: Cannot add, remove, or change elements of
  InputActionAsset ... while one or more of its actions are enabled` (the Input System switches project-wide actions on
  in the Editor). Nothing was added, so a stranger got no Pause key. `OnboardingPauseAction.AddTo` now switches the
  asset off while editing and back on after. Test `AddsWhileActionsAreOn` failed first, then 11/11 pass; real click in
  GmStrangerTest then added the action with no error.

## Found, not fixed

- F-A (small, "All set" page): it still lists "Pause key: On your Pause state, add your Pause action to Toggle input
  actions" although setup already put GameManagement/Pause in Pause's Toggle list (still ca-r1-04). `OnboardingPlan.ToDoItems`.
- F-B (same as ticket 09 F1, still open): "All set" says "no menu needs work" while the Settings menu's tabs are empty
  until Fill Rows.
- Lint (old, in files I touched): OnboardingPauseAction.cs consts ActionName, MapName; OnboardingPauseActionTests.cs
  consts, no [Serializable], 6 long test names. Not from 09b; checker B decides.

## Not checked (next checker A)

Rows 2, 3, 4 (Play), the DECISIONS.md coupling review row, the state debugger still, the owner clip.

## Handover for the next checker A

GmStrangerTest Editor OPEN (pid 19188), Play stopped, scene `Assets/Checker09b/Menus09b.unity` open and saved: Main
Camera, Light, StartMenu, Pause Menu, Game Over Menu, Settings Menu (Fill Rows done: 32 Rows), Scene Start (Scene Start
Requester -> Main Menu, no gate), EventSystem (InputSystemUIInputModule). Library clone at cf14a5c5 plus my fix copied
in (same as ddf808a9; move the clone to library main to make it clean). Lab and Rally Editor windows are minimized.

Real input: `gi-helper.ps1.txt` here (save as .ps1 in your scratchpad). It refuses unless the window in front (keys) or
under the point (clicks) belongs to the GmStrangerTest Unity process; keys carry scan codes (the Input System needs
them). Two Windows Security (PickerHost) windows are open on the desktop: never touch them. Never use Windows screen
capture: stills only with `unity command capture editor_window` (Game view).

Still to do, in order:
1. Row 2: Play; Main Menu shows; Settings Button -> Settings over Main Menu (Main Menu hidden), Back Button and Esc back.
   Then Play button -> Play, Esc -> Pause, Settings Button -> Settings over Pause, back to Pause.
2. Rows 3 + 4: keyboard and a virtual gamepad (InputSystem.AddDevice<Gamepad> + queued states): Settings opens with
   the first Row selected; Esc / pad East closes it and selection returns to the Settings Button; Esc (pause) while in
   Settings does not break the stack. Known, not ours: B5 keyboard tab bug (ticket 17). Note: BackRequester.backAction
   is null on the made menu; Esc relies on the Settings state's Leave = UI/Cancel.
3. Coupling row (DECISIONS.md shape: setup-time ISettingsScreenMaker via TypeCache, run time only Inspector parts) and
   a state debugger still with Settings over Main Menu (Tools/External Project Tools/Game Management/Game State Debugger).
4. Owner clip (480p, under 2 MB, inside Unity): Main Menu > Settings > back, then Pause > Settings > back, with keys.
5. Restore GmStrangerTest after: delete Assets/Checker09b and the new Assets/GameManagement,
   `git checkout -- Assets/GameManagement Assets/InputSystem_Actions.inputactions ProjectSettings/ProjectSettings.asset`,
   put back `Assets/GameSettings` and the Preloaded Assets entry from the backup folder if wanted.

VERDICT: pending (checker A, CONTINUE)
