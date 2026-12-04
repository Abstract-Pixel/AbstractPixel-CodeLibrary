# 09 Create Settings: check report (checker A, part 1)

Library main at start d3c2c277. Checker commit: 4f089ba9 (lint fixes). No verdict (part A).

## Passes

| Row | Kind | Result | Evidence |
|---|---|---|---|
| State: Lab compile | - | PASS | wait_compile FRESH, 0 errors |
| Settings EditMode | TEST | PASS 143/143 | run after 4f089ba9 |
| GM EditMode | TEST | PASS 583/583 | includes renamed ReadyLines_SettingsCopy / ReadyLines_ExistingMenu |
| Lint Settings (--since 8b6aff25) | - | 0 errors | |
| Lint fixes (orchestrator list) | - | FIXED 4f089ba9 | MakeCard body split (WatchPrefabField); two test names shortened. MakeCard still has 6 parameters: older than this ticket (the method was not changed by 09), left |
| 6.7 compile (GmStrangerTest, library d3c2c277) | - | PASS | console 0 errors after open |
| 8 Order: GM onboarding first, then Create Settings | PLAY | PASS | stills/c-o8-01..08. Real clicks through all 7 GM steps (Settings ticked on Main Menu and Pause). Ready line 4: "Settings menu, copied from the Settings module, opening over Main Menu and Pause. Create Settings will find it and not copy it again". Result: Settings Menu + Registry + Rows/5 in Assets/GameManagement/Menus, label MadeByGameManagementOnboarding, Registry in Preloaded Assets, Quality still Mobile,PC (GM did NOT add Ultra: correct). Then Settings Page real click Create Settings -> dialog "Settings is already set up, by game management onboarding: Assets/GameManagement/Menus/Settings Menu.prefab / Nothing new was copied. / Added Ultra to the project's quality levels and to the Graphics Preset." [Select, Close]; real Enter = Select -> the menu prefab selected; Quality = Mobile,PC,Ultra; still 1 menu, 1 Registry |
| Ultra (GM must not add it) | PLAY | PASS | as row 8 |

## Found (not fixed yet)

- F1 (must-have 9, partial): GM's last page ("All set") says "Every menu you picked is copied from the library, so no menu needs work" while the copied Settings menu's tabs are empty until Fill Rows is pressed on each tab. It also does not say what Settings onboarding will still do (Fill Rows, Ultra). The Ready page (step 6) does carry the one plain line. Likely small: one "Still yours to do" item when the Settings module made the menu. File: GM Onboarding Window, the "All set" page / OnboardingPlan.StillYoursSteps.
- F2: Create Settings' "already set up" dialog does not name the next step (Fill Rows on each tab), unlike its own last page.
- F3 (6.7 warnings, probably older than 09): on Registry import 6.7 logs "MouseXSensitivitySetting / HorizontalCameraInversionSetting / UpscalerSetting is being serialized by [SerializeReference], but its parent type BaseSetting`1 is missing [Serializable]" (x2, also from the import worker). Check against GmStrangerTest WARNINGS.md before calling it new.
- F4 (pipeline): the Settings Page still from `capture editor_window` crops the window's tab strip (about 17-26 px), so click points read from the still miss by that much. Use the button's worldBound + window position instead.
- F5: a "Set up the scene system" onboarding window opens by itself in GmStrangerTest after the GM onboarding run (not this ticket's code; noted).

## Stopped: Windows Security window (checker A, part 1)

During order 7 (Create Settings first), after a real click on Create Settings the Editor blocked on the folder picker. The
picker never showed up in UI Automation. A **Windows Security** window (process PickerHost) was open on the desktop.
My next real Enter key was sent WITHOUT a focus call first, so it may have gone to that window. Owner rule: never touch
Windows Security. I stopped all real input at once, force-closed the GmStrangerTest Editor (`unity close --force`),
and restored the project (git checkout of Assets/GameManagement and both ProjectSettings files; nothing new was left).
The owner should look at that Windows Security window.

## Handover for the next checker A

Repo state: library main 4f089ba9 + this report commit. GmStrangerTest: Editor CLOSED, project at its commit (plus the
old untracked BroAudio, manifest and MultiplayerManager changes from before). Its library clone is detached at d3c2c277
(move it to library main first: `git fetch <Lab library> main; git checkout --detach FETCH_HEAD`).
Reopen: `unity projects open . --args "-force-d3d11" --until-ready` from GmStrangerTest. On open, two setup windows
(game management, scene system) open by themselves: close them by eval before starting.

Still to do (in order):
1. Order 7 PLAY: Create Settings first. The folder picker is a native window the CLI cannot read; the Editor CLI hangs
   while it is open. Always `focus` GmStrangerTest right before any key. Check first that no Windows Security / other
   non-Unity window is in front. Then GM onboarding (reopen its window AFTER Create Settings: it reads the existing menu
   when it opens): step 4 Settings card should offer "Use your existing Settings menu" with the question; Ready line names
   the path; after Set up still 1 menu.
2. Must-have 6 hand-over path (GM onboarding "Use my own" = the menu copy; record each manual step).
3. Int slider Row PLAY (Add Setting an IntSliderSetting, Fill Rows, drag in Play: whole numbers).
4. Owner clip (both orders, ends with the menu open and its scroll bar working; 480p, under 2 MB, inside Unity).
5. F1 and F2 above (small fixes, then recheck the two pages).
6. "From ticket 08b": missing-script row with Remove on the Settings Page (`SettingsListCard.AddRowsOfGroup` skips null).

Click tips: window positions from eval (`EditorWindow.position`); move a floating window to x 2000, y 120 (the 6.7
Editor is on the second screen). For a button, use its `worldBound` (eval) plus the window position: the
`capture editor_window` still crops the tab strip. The GM setup window's still matched its position exactly.
`unity command editor status` prints the text of an open DisplayDialog (useful), but hangs on a native folder picker.
