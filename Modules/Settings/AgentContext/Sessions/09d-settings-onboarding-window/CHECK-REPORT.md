# 09d check report (checker A, 2026-12-05)

All in GmStrangerTest (Unity 6000.7.0b4), library clone at 35dc93af. The Lab Editor was left alone (its "save
scene?" box is the owner's). Real input: `09b-settings-substate-in-menus/gi-helper.ps1.txt` (refuses unless
GmStrangerTest's Unity is under the point). The main screen is covered by an invisible "Windows Security"
(PickerHost) layer, never touched: every window was moved to the second screen (x 2000+) and clicked there.

| Row | Kind | Result | Evidence |
|---|---|---|---|
| State | - | PASS after fix | Compile error `existing.MENU_PATH` (lint rename) fixed in 35dc93af; 0 errors, old warnings only (UAL0010/13 OwnLookCard, SerializeReference parent). Lint 22 files 0/0. EditMode 152/152 on a clean project (146/152 while a copy exists: B3) |
| 1 Window on the shared base, menu item | LOOK | PASS (B2 open) | `stills/ca-r1-00-welcome.png`, `ca-r1-f01..f07`. Same base (`OnboardingWindowBase`): welcome, steps rail, Back/Next, "Step n of 6". Menu `Tools/External Project Tools/Settings/Set Up Settings`, next to Save System's and Game Management's. Rail text cut off (B2) |
| 2 Pages walk Create Settings | TEST + PLAY | PASS (B1 open) | Real clicks through all 6 pages on a clean project. Made `Assets/Settings`: Registry, Settings Menu, Rows (5 prefabs), Registry in Preloaded Assets, Ultra quality level + `PC_RPAsset Ultra`: same set as ticket 09. Fill Rows: 32 Rows; pressed again: 0 (no duplicates). Last page next steps stale (B1) |
| 3 Settings Page "Open Settings setup" | LOOK | PASS | `stills/ca-r3-settings-page-no-registry.png`: no Registry -> one button "Open Settings setup", card 5 "Your own look" stays. Real click opened the window. With a Registry: Select the Registry, Add Ultra, Run Settings setup again (`ca-r1-f08-settings-page.png`) |
| 4 Both orders, one copy | PLAY | PASS | A (Settings first): game management offered "Use your existing Settings menu ... Nothing new is copied" (`ca-r4a-gm-uses-existing-menu.png`, `ca-r4a-gm-ready.png`); after Set up one Settings Menu + one Registry; game management added BackRequester + StateMenuReactor to that same prefab; Settings window again: "already set up by Settings setup, so nothing new was copied" (`ca-r4a-settings-run-again.png`). Play: Main Menu > Settings (real click) shows Settings over a hidden Main Menu, Graphics tab, Back returns with Settings Button selected (`ca-r4a-play-*`). B (game management first, Settings screen on Main Menu and Pause): Ready line "copied from the Settings module ... Create Settings will find it and not copy it again"; Settings window: "already set up by game management onboarding, so nothing new was copied"; one copy at the end (`Assets/GameManagement/Menus`), Ultra added once |
| 5 Auto-open like the others | TEST | PASS | SettingsOnboardingTests in the suite. Seen: the scene system's setup window also opens by itself in this project |
| 6 README + docs page | LOOK | PASS (README) | README.md and GLOSSARY.md name the window and its menu item. Settings has no in-editor docs page, so none to update (builder's note) |
| 7 Clip | OWNER | DONE | `videos/09d-settings-setup-clean-to-play.mp4` (480p, 150 KB, 35 s, frames from Unity's own capture): clean project, all 6 Settings pages, Settings Page after, game management using the existing menu, Play: Main Menu > Settings > Graphics > Back. Frames checked on a contact sheet |

## Surprises (what a user sees that nobody wrote down)
- Default folder is `Assets/Settings`. In Unity's URP template that folder already holds the render pipeline assets,
  so the Settings files land next to `PC_RPAsset` etc. Ticket 09 asked for a folder each time.
- The Ultra page adds Ultra as soon as it is shown (no button). Written in BUILD-NOTES.
- Fill Rows message on a second press says "Added 0 Row(s). Open the menu prefab to see them."
- Game management's own copy has empty tabs until Fill Rows (order B page 4 added 32). Old behaviour, now fixed by
  the window's page 4.
- First click on an unfocused Unity window only focuses it (Unity, not this ticket).

## Not this ticket
- GmStrangerTest's Graphics tab shows Custom / Low / 50% render scale: saved values from older sessions.
- Game management's Input source dropdown did not change with keys after a real click (left on None).

## Found and fixed
- 35dc93af: compile error in `SettingsOnboardingWindow.cs` (builder's lint rename of `MenuPath`).

## Still open
BUG-LIST.md: B1 (last page stale next steps), B2 (rail text cut off), B3 (tests need a project with no copy).

## Handover for checker B
- GmStrangerTest Editor open, Play stopped, scene `Assets/Scenes/RollABall.unity`. Project is in the order B state:
  `Assets/GameManagement` (game management + Settings copy in `Menus/`), Ultra level, Preloaded Assets entry.
  The order A test scene was deleted.
- Before me: backup in `ActiveProjects/GmStrangerTest-09d-backup` (Assets/GameManagement, Assets/GameSettings,
  Assets/Settings, InputSystem_Actions, ProjectSettings/Project+Quality+Graphics). Restore at close:
  delete `Assets/GameManagement`, `Assets/Settings/PC_RPAsset Ultra.asset`; copy the backup's `Assets/*` and
  `ProjectSettings/*` back (Editor closed first). `Packages/manifest.json` is back to how I found it (I added
  `testables` for the test run only).
- Lab and Rally Editors were minimized, not otherwise touched. Rally not checked (no Rally row in my part).
- B1 and B2 look like SMALL_BUG fixes; B3 needs a decision (skip with a clear message vs. a temp-folder-only finder).

# Checker B (2026-12-05, GmStrangerTest 6000.7.0b4, fix and close)

Brief: fix B1-B3, compile, tests, lint, LOOK stills, readability review, verdict. Rows 1-7 PASSED by checker A and
were not redone. The Lab Editor was blocked (owner) and left alone; all work in GmStrangerTest.

| Check | Result | Evidence |
|---|---|---|
| B1 last page stale next steps | FIXED c77699c8 | Order B project: last page says "already set up, by game management onboarding ... Game management already uses this menu as its Settings screen", no Fill Rows, no Canvas line (`stills/cb-allset-820.png`). Order A (new copy + Fill Rows) covered by test `FilledRowsNotAskedAgain` |
| B2 rail text cut off | FIXED c77699c8 | Rail wraps and shows paths one folder per line at 480, 760, 1200 wide (`stills/cb-rail-folder-*.png`, `cb-made-*.png`, `cb-fillrows-*.png`) |
| B3 tests need an empty project | FIXED c77699c8 | Settings EditMode 154/154 with game management's copy in `Assets/GameManagement/Menus` (same project state where 146/152 failed) |
| Compile | PASS | 0 errors after c77699c8 |
| Lint | PASS | 25 files, 0 errors, 0 warnings (since e09a88d3) |
| Clip | NOT RE-RECORDED | Not quick (needs a clean project to Play). `videos/09d-settings-setup-clean-to-play.mp4` still shows the old rail (cut text) and the old last page text; the flow is the same |

## Readability review (09d diff e09a88d3..c77699c8): PASS
- Names follow the glossary (Registry, Game Copy, Fill Rows, Row, Create Settings). The old `AskForFolderAndMake`
  dialog is gone, not left as dead code. Two stale comments fixed (CreateSettings, CreateSettingsSummaryTests).
- Logic is reused, not copied: the window calls `CreateSettings.Make`, `RowFiller.FillEveryTabOfPrefab`,
  `UltraQualityLevel`; the Settings Page's Fill Rows now uses the same `FillEveryTabOfPrefab`.
- Small duplication (note, not a fail): `Note`, `PreviewLine`, `PreviewPath`, `ButtonRow` exist in both
  `SaveOnboardingPage` and `SettingsOnboardingPage`. They could move to the shared `OnboardingPage` base later; the
  rail styling fix (B2) would then help every module (Save has the same USS-never-reaches-rail setup).
- Null safety: pages 2-6 read `context.Result`, set by the folder step or by a run again. Reaching page 2 without it
  needs Next on the welcome screen, which has no Next button (my still helper did that once by mistake: it ran the
  folder step; I deleted the stray copy and put Preloaded Assets back).
- Events: callbacks sit only on page-owned elements that are rebuilt per page; nothing to unsubscribe.
- Tests: the new summary tests fail without the `rowsFilled` and made-by branches. `SearchFolders` is reset in every
  TearDown, so a failing test cannot leave the finder narrowed.

## Clean-up
- GmStrangerTest restored from `GmStrangerTest-09d-backup` (Assets/GameManagement, Assets/GameSettings,
  Assets/Settings, InputSystem_Actions, ProjectSettings Project+Quality+Graphics); `Packages/manifest.json` back to its
  hash from before (testables removed). Editor closed and reopened by CLI.
- Not checked by me: Rally (no Rally row in checker B's brief; the change is Editor-only).

VERDICT: PASS
