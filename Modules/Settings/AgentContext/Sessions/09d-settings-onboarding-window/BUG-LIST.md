# 09d bug list (checker A, 2026-12-05)

## B1 Last page ("All set") gives stale next steps. FIXED c77699c8 (checker B)
- Where: the "All set" page text comes from `CreateSettings` Summary (`Editor/GameCopy/CreateSettings.cs`), used by
  `Editor/Onboarding/Pages/SettingsAllSetPage.cs`.
- Steps: clean project. Order A: Settings window, press "Fill Rows on every tab now" on page 4, go to page 6.
  Order B: game management setup with "Include a Settings screen", then the Settings window to page 6.
- Expected: next steps that are still true.
- Actual: both orders say "Next: put the Settings Menu under your Canvas and press Fill Rows on each tab panel", even
  after page 4 filled the Rows. Order B also says "Game management's setup can use this menu as its Settings
  screen; it will not make a second one", when game management already made and uses it. The window knows both
  facts (Fill Rows result, `CreateSettingsResult` made-by).
- Rows to rerun: 2 (LOOK of page 6 in both orders).

## B2 Steps rail text "What this step changes" is cut off. FIXED c77699c8 (checker B)
- Where: the window's own USS (class prefix `settings-ob-`), rail detail label.
- Steps: open the window at its default size (820 x 640); pages 1, 2 and 4.
- Expected: long paths wrap inside the rail.
- Actual: "Rows/ (4 Rows, descriptio", "Assets/Settings/Settings F" are cut at the rail's right edge. Stills
  `stills/ca-r1-f01-folder.png`, `ca-r1-f02-registry.png`, `ca-r1-f05-filled.png`.
- Rows to rerun: 1 (LOOK at 480, 760 and 1200 px wide).

## B3 Six EditMode tests fail in any project that already has a Settings copy. FIXED c77699c8 (checker B)
- Where: `Tests/EditMode/GameCopy/GameCopyFinderTests.cs` (NothingFoundWhenNoCopy, FindsCopyInAnyFolder,
  HookCopyIsMarked), `GameCopyMakerTests` (CopiesAllIntoFolder, MenuPointsAtCopies),
  `Tests/EditMode/Onboarding/SettingsOnboardingTests.cs` (NotSetUpWithoutGameCopy, new in this ticket).
- Steps: GmStrangerTest with the ticket 09 copy in `Assets/GameSettings`; run the Settings EditMode tests.
- Expected: tests pass, or say plainly that they need a project with no Settings copy.
- Actual: 146/152; the same 152/152 once the copy is removed. The tests assume no copy anywhere in the project
  (`FindAnywhere`). Game projects with Settings set up (Rally later) will see red tests that are not real bugs.
- Rows to rerun: suite only.

## Checker B fixes (c77699c8)
- B1: `CreateSettings.Summary(result, rowsFilled)`. The Fill Rows step sets `RowsFilled` on the window's context; the
  last page drops "press Fill Rows" once it ran, and drops the Canvas / "can use this menu" line when game management
  made the copy ("Game management already uses this menu as its Settings screen"). Second Fill Rows press now says
  "Every tab already has its Rows. Nothing was added." Tests `FilledRowsNotAskedAgain`, `ScreenCopyNeedsNoCanvas`.
- B2: cause: the rail belongs to the window, so the page's USS (white-space, colour) never reached it. `PreviewLine`
  now styles in code; new `PreviewPath` shows a path one folder per line (as the save window does). Dead USS rules gone.
  Stills `stills/cb-rail-folder-{480,760,1200}.png`, `cb-made-{480,760}.png`, `cb-fillrows-{480,760}.png`.
- B3: `GameCopyMaker.SearchFolders` (default `WHOLE_PROJECT`); the three test classes narrow it to their temp folders in
  SetUp and reset it in TearDown. 154/154 in GmStrangerTest with game management's copy present.
