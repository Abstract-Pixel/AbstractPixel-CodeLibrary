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

# 09b check report (checker A, session 2, 2026-12-05)

Library main unchanged by me (no code fixes this session). All in GmStrangerTest (6000.7.0b4), scene
`Assets/Checker09b/Menus09b.unity`, Play mode, real mouse and keys through the guarded helper; controller = a virtual
Gamepad ("CheckerPad") pressed for 6 frames then released.

## Passes

| Row | Kind | Result | Evidence |
|---|---|---|---|
| 2 Settings is a sub-state of Main Menu and Pause | PLAY | PASS | Real click on Settings: Top = Settings, Main Menu hidden (stills/ca2-r2-01). Back click and Esc both return to Main Menu. Start > Esc > Pause > Settings click: Settings over Pause (ca2-r2-02); Back click and Esc both return to Pause, Pause still active underneath (ca2-r2-03). Esc in Settings over Pause leaves only Settings, not Pause. |
| 3 Keyboard and controller in and out | PLAY | PASS (see note) | Controller, both paths: A on Settings opens it with the first row selected (`[ResolutionSetting]/Dropdown`, ca2-r3-01); D-pad moves row to row; B returns with the Settings Button selected. Start (pause) while in Settings over Pause: ignored, stack Play > Pause > Settings stays; over Main Menu: refused with a journal line, no change. Keyboard, both paths: Enter opens Settings, Esc returns with the Settings Button selected. |
| 4 Own menu gets its Back Requester | TEST (builder) + PLAY | PASS | Made a stranger-style own menu (canvas > Content > Close, nothing from game management), ran onboarding's own-menu step (`OnboardingMenuMaker.AddReactorToOwn(prefab, Settings, true)`): it added StateMenuReactor + BackRequester and the to-do line "Point your Back button's On Click at Back Requester > Back". Wired Close as told, Play: Settings click opens the own menu (ca2-r4-01); Close click, Esc and pad B each return to Main Menu with the Settings Button selected. |
| 5 Coupling (DECISIONS.md shape) | REVIEW | PASS | `ISettingsScreenMaker` in `Core/Editor/ModuleHooks`, found with `TypeCache` in `SettingsScreenHook`; none of the 16 GM and Settings asmdefs name the other module; no `AbstractPixel.Settings` in GM code and no `AbstractPixel.GameManagement` in Settings code. Runtime links are Inspector parts. State debugger still (ca2-r5): requesters show by name ("StartMenu State Button" opens Settings, "Leave State input actions" closes it). |
| 7 Owner clip | OWNER | DONE | `videos/09b-settings-in-and-out-keys.mp4` (480p, 85 KB, 29 s, frames taken inside Unity): Main Menu > Settings > down, down > Esc; Start > Esc (Pause) > Settings > down, down > Esc back to Pause. Frames checked on a contact sheet. Keys only (owner's ask this session); the ticket row also names controller: controller proof is the row 3 log above. |

## Found, not fixed (for checker B to judge)

- F-C (design note, not a bug in my view): by keyboard, Settings opens with nothing selected; the first arrow press
  selects the Display tab, the next the first row. This is the Settings module's own rule (`TabPanel.SetFirstElementSelected`
  selects only for a controller, so a mouse player sees no stale highlight). Row 3's "opens with the first row
  selected" is met for the controller only. Owner may want the keyboard to select too.
- F-D (old, not 09b): Main Menu and Pause open with nothing selected; the first arrow selects. Same rule as above.
- Tool note (not the game): in the Editor, real clicks reach the game only after the Game view *gains* focus while in
  Play (click another Editor panel, then the Game view). Pad presses sent from separate commands stay held about 1 s and
  make the menu repeat; release them inside the game loop.

## Left in GmStrangerTest (cleanup is checker B's, at close)

- `Assets/Checker09b/My Own Settings.prefab` (row 4 own menu). Scene reopened clean (Settings Menu on, not dirty).
- Session 1's handover step 5 (restore GmStrangerTest) still applies: delete `Assets/Checker09b` and the new
  `Assets/GameManagement`, `git checkout -- Assets/GameManagement Assets/InputSystem_Actions.inputactions
  ProjectSettings/ProjectSettings.asset`, put back `Assets/GameSettings` and its Preloaded Assets entry from
  `ActiveProjects/GmStrangerTest-09b-backup` if wanted. Editor open, Play stopped.

VERDICT: pending (checker A done: rows 1 to 5 and 7 checked, all PASS; F-A, F-B, F-C, F-D open for checker B to judge; STATUS TESTED)

# 09b check report (checker B, 2026-12-05)

Library main at start d59e29a5. Trusted checker A's PASS rows (2, 3, 4, 5, 7 Play/clip, row 1 setup); none redone.

## Passes

| Row | Kind | Result | Evidence |
|---|---|---|---|
| Lint (once, --since 2fab8175, GM Runtime/Editor/Tests + Core SelectionMemory; Settings module) | - | PASS after fix | 11 errors found, all old names in the two files checker A touched; fixed (below); rerun 0 errors, 0 warnings. Settings: no scripts changed |
| Code review: readability and stability of the 09b diff | REVIEW | PASS | see "Review" below |
| GM EditMode suite after my changes (Lab, 7000.0.0a16) | TEST | PASS | 589/589 (588 + checker A's new test), 0 failed; compile clean (0 console errors) |
| 6 Rally untouched | TEST | PASS (still valid) | Rally pointer not moved by 09b; checker B touched only GM editor/test names and one comment |
| GmStrangerTest scratch cleanup | - | DONE | see "Cleanup" |

## Review (what I judged; lint covers the rest)

- `SelectionMemory` (Core): generic, no game names, null and destroyed objects handled (Unity `== null`, `activeInHierarchy`, `IsInteractable`), forgets after one use so a later open starts fresh. No existing helper does the same (`AutoSelectUIOnEnable`, `SelectOnKeyboardNavigation`, `CanvasGroupModifier` select first/hovered, none remember a covered menu). Its tests would fail without the code (4 cases). Its tests sit in GM's test assembly, not Core's: fine, Core's test asmdef has no UGUI reference and the tests describe the reactor's use.
- `StateMenuReactor`: remembers before Hide and restores after Show, only when `hideWhileCovered`; no new events, nothing to unsubscribe. The `(object)` casts on `Debug.unityLogger.Log` were unexplained; they are needed (they pick the message+context overload, not tag+message). Added a why comment.
- `OnboardingPauseAction`: switches the asset off for the edit and back on in `finally`, so a failed edit never leaves project-wide actions off. Test `AddsWhileActionsAreOn` fails without it.
- `OnboardingBuilder`: `MakeStates` split into `FindOrMakePlay`, `MakeStates`, `MakeSettingsState`; same results, no `out` parameters. The call `AddReactorToOwn(..., true)` read as a bare flag; now `_addBack: true`.
- `OnboardingMenuPrefab`: `AddBackRequester` reuses an existing Back Requester, so running onboarding twice on an own menu does not add a second. `AddMainMenuButton` now finds the requester with `GetComponentInParent` instead of a parameter (to stay at 4 parameters); it is added to the menu root just before, so it is always found.
- Names match GLOSSARY words (state, sub-state, Back Requester, Settings state). Coupling: no new cross-module reference (checker A's row 5 still valid).
- Not checked: Ctrl+Z of "Add a Pause action" while project-wide actions are on (the undo test runs on a switched-off asset). No sign of a problem; noted, not a finding.

## Found and fixed (checker B)

- Lint: `OnboardingPauseAction` consts `ActionName`, `MapName` -> `ACTION_NAME`, `MAP_NAME` (and the one use in `OnboardingPauseButton`); `OnboardingPauseActionTests` consts -> `FOLDER`, `ASSET_PATH`, `[System.Serializable]` added, 6 test names shortened (for example `TheSkippedNoteForPauseSaysWhatToDoInOneLine` -> `PauseNoteIsOneLine`).
- Readability: why comment on the logger casts in `StateMenuReactor`; named argument `_addBack: true` in `OnboardingBuilder`.

## Checker A's open notes, judged

- F-A ("All set" still lists the Pause key step): real, moved to ticket 13. Fix spans 3 files that carry 19 old lint errors, past SMALL_BUG.
- F-B ("All set" says no menu needs work while Settings tabs are empty until Fill Rows): real (ticket 09 F1), moved to ticket 13 with a pointer to 09d's last page.
- F-C (keyboard opens Settings with nothing selected): moved to ticket 17 (owns keyboard selection and B5); row 3 stays PASS because the controller part is what the Settings module's rule promises, and the keyboard path in and out works.
- F-D (Main Menu and Pause open with nothing selected by keyboard): old, same rule, moved to ticket 17 next to F-C.

## Cleanup (GmStrangerTest)

Editor closed (was pid 19188). Deleted `Assets/Checker09b` (scene and own-menu prefab), the onboarding's `Menus/Rows` and `Menus/Settings Registry.asset`; `git checkout` of `Assets/GameManagement` and `Assets/InputSystem_Actions.inputactions`; `Assets/GameSettings`, `ProjectSettings.asset` and `QualitySettings.asset` put back from `ActiveProjects/GmStrangerTest-09b-backup` (Preloaded Assets back to the 09 state). Older changes from other sessions (BroAudio, URP assets, manifest) left alone. Library clone moved to the checker B commit, Editor reopened for a 6.7 compile check: GmStrangerTest 6000.7.0b4 at library 6dd942e4, 0 errors, 8 warnings, all old (UAC0009, SerializeReference parent, one video import note); `ProjectSettings.asset` still matches the backup after the reopen.

VERDICT: PASS
