# 09 handoff: Create Settings

## Result
Ticket 09 is done. Checker B4 gave VERDICT PASS (CHECK-REPORT.md, last part). Verified code commit 001848b8; verdict
commit a4bc6b8f. Create Settings makes a working Settings menu in a game that has none, or finds the one already there.
Game management's setup reuses it and copies nothing. The menu fits 1280x800 under any Canvas and scrolls on long tabs.
Map row 09 says done. Keyboard tab bug B5 is not fixed here; it is ticket 17's.

## What you can do now
See OWNER-SUMMARY.md, section "What you can do now".

## Surprises
- Create Settings and game management's setup reuse a Game Copy from ANY folder in Assets, not only the picked one.
- Create Settings adds Ultra even when it finds an existing copy. Game management's setup never adds Ultra.
- The library's Settings menu pointed at Rally's own Rows (4 import errors in fresh projects). Repaired: tabs start empty,
  a Gameplay tab and a Back button added, root was saved at scale 0. Four unused prefabs deleted.
- The menu's tabs scroll (ScrollRect, auto-hiding bar, ScrollSelectionIntoView in Core).
- Core change: `AutoSpatialNavigation` keeps a child `AutoVerticalNavigation`'s Row order (new NestedLists.cs). Rally's
  menus are affected if they use that combination.
- Registry template had no names for Upscaler and FPS Counter: those Rows showed "Screen Space Ambient Occlusion" in every
  game made since ticket 06. Fixed (93e78bc3). A Game Copy made before the fix keeps the empty names (Make reuses it).
- Dragging the menu prefab to the scene root and then under a Canvas gives zero size. Drop it onto the Canvas.

## Verification
- Verdict: PASS (checker B4, a4bc6b8f). Verified code commit: 001848b8.
- Counts: no CHECKS.md exists for 09. Checker B4 rows: PASS 4; row 5 (greyed Copy buttons, ticket 18) checked as greyed.
  Bug list: B1, B2, B3, B4 CLOSED; B5 OPEN (ticket 17). At the end: UNVERIFIED 0, NEEDS BUILD 0.
- Tests (last recorded): Settings EditMode 146/146 (builder B4, not rerun by checker B4); GM EditMode 583/583 (batch 3);
  Core EditMode 11/11 (bug round 3). Lint Settings 0 errors.
- Compile: Lab clean; Rally (6.3) clean at 736a6874 (batch 3); GmStrangerTest (6.7.0b4) clean at 001848b8.
- Real input: checker B3 real OS keys (Graphics and Display walked, scroll followed); checkers B3 and B4 real mouse clicks
  through a helper that refused unless GmStrangerTest owned the window under the point. Checker A's int slider and
  hand-over path used Input System device events (OS input did not reach the 6.7 Editor in Play).

## What changed
- Runtime `Modules/Settings/Runtime/Prefabs/`: BaseSettingsMenu (proportional layout, scroll viewport), Row prefabs,
  BaseDescriptionPanel, int slider and toggle Row prefabs. Registry template names for Upscaler and FPS Counter.
- Editor `Modules/Settings/Editor/`: Create Settings (`SettingsPage/`; card 5 in `OwnLookCard.cs`), `RowFiller`
  (Fill Rows, FillEveryTab), `GameCopyMaker`, `GameCopyFinder`, hook `ISettingsScreenMaker` with `SettingsScreenMaker`,
  `SettingsListCard.MissingScriptRow`.
- Game management `Modules/GameManagement/Editor/`: Settings card ("Use your existing Settings menu" / "Use my own");
  `OnboardingBuilder.MakeMenus` split.
- Core `Core/Runtime/CommonUtilities/UiUtilities/`: AutoVerticalNavigation (SetUpExit, ordered BuildNavigation, null-list
  fix), AutoSpatialNavigation.NestedLists.cs (new), ScrollSelectionIntoView.
- Tests added: RowFillerTests, GameCopyMakerTests, GameCopyFinderTests, OnboardingPlanTests, SettingsListOrderTests
  (RemoveMissingScriptUndoes), Core NestedListNavigationTests (3).
- Developer effect: Fill Rows puts a Setting's Row on its tab; nested lists keep their order under AutoSpatialNavigation.

## Repo and editor state
- Library: branch main, HEAD a4bc6b8f before this hand-off commit. Uncommitted, not 09's: Minimal Game.unity (GameManagement
  sample), 06 PROMPT-checker.md, many untracked metas and files from SaveSystem C2/C3/C4 and 09 (PROMPT-*, stills, some
  .meta). Not committed here.
- This hand-off commit: HANDOFF.md, OWNER-SUMMARY.md, Wayfinder/map.md (row 09 done), Wayfinder/RUN-LOG.tsv, and
  Wayfinder/tickets/17-controller-navigation.md (B5 carry). Hash in the report.
- Lab: branch main, HEAD 542b5d3. Modified: LabSettingsRegistry.asset, ProjectSettings.asset, library pointer. Untracked
  Assets/_Recovery/. Reason not recorded.
- Rally: library clone moved to 736a6874 in batch 3 (uncommitted pointer, compile check only).
- GmStrangerTest (6.7.0b4): Editor open at last check, Play stopped. Still in place from checker B2: Assets/CheckerB2,
  Builds/CheckerB2, the Ultra quality level, its Preloaded Assets entry, ProjectSettings changes.
- Windows Security (PickerHost) window: open on the desktop since checker A session 1. Not 09's; owner to look.

## Decided without you
- Library menu rebuilt by a one-time script (`LibraryMenuBuilder.cs.txt`), not a menu-building tool.
- Game Copy layout: `<folder>/Settings Registry.asset`, `Settings Menu.prefab`, `Rows/<5 prefabs>`.
- Settings.Editor may reference Core.Editor (hook and PreloadedAssetsList); asmdef allowlist updated.
- Copy's maker recorded by asset label "MadeByGameManagementOnboarding", not a new field.
- GM question on the Settings card, not a pop-up. Scaler: Scale With Screen Size, 1920x1080, match 0.5.
- Reset to Defaults stays the last Row of each tab; Back is the exit. Scroll bar auto-hides when a tab fits.
- Card 5's field remembers a hand-picked menu for the Editor session only (static).
- Create Settings is enabled when a Registry and a Game Copy exist.

## Not done / not verified
- OPEN, ticket 17: B5. Keyboard can't stay in any tab but Display (Core AutoSelectUIOnEnable clears the selection for
  non-gamepad; SelectOnKeyboardNavigation picks the Display tab button). Keyboard arrows never start a selection, so a
  keyboard-only player can't enter the list. Repro: GmStrangerTest `Assets/CheckerB2/UnderGameCanvasRealRows.unity`,
  Play 1280x800, click Graphics, press Down.
- OPEN findings, not fixed (no UNVERIFIED label):
  - F1: GM "All set" page says no menu needs work; the copied menu's tabs are empty until Fill Rows. Where: GM Onboarding
    Window "All set" page, `OnboardingPlan.StillYoursSteps`.
  - F2: Create Settings' "already set up" dialog does not name Fill Rows.
  - F3: 6.7 logs 6 SerializeReference warnings on Registry import. Not compared with WARNINGS.md; may be older.
  - F5: "Set up the scene system" window opens by itself in GmStrangerTest. Not 09's code.
  - F8: Add Setting gives Default 0 while Min is 1 (label shows 0, slider at 1). Add picker offers "into Controls".
  - H1: "Use my own" still shows "Nothing new is copied" under the radio buttons. `OnboardingPathsPage.cs` near line 98.
  - Escape does nothing in a "Use my own" menu until the Back Requester's Back Action is set by hand (DESIGN 11.3 step 6).
  - Checker B asked for an EditMode test of AutoVerticalNavigation.BuildNavigation (two Buttons, no throw, Up/Down linked).
    Not recorded as added.
  - RemoveMissingScriptUndoes tests the old remove path, not the new row. Nit: null entry under the previous group's title.
  - Undo after Fill Rows on a prefab not tried.
- Owner items: OWNER-SUMMARY.md. Moved: copy buttons (ticket 18).
- Earlier UNVERIFIED rows closed by later checks (real mouse on card 5, default field, missing-script row, real keys, Rally compile).
- Hardening list: no UNVERIFIED or NEEDS BUILD rows remain; none appended to 13-hardening-fixes.md. WORKFLOW-INBOX.md:
  no inbox lines recorded in this session; none added.

## Traps found
- The Windows Security (PickerHost) window blocked real clicks and may have taken a stray Enter (checker A session 1). Do
  not focus or type into it. Check the window in front and under the point before sending input.
- A Game Copy made before a fix keeps its old names and layout; Make reuses an existing copy.
- In the 6.7 Editor, OS-injected input did not reach Play mode in checker A session 3; checker B3 got keys through after
  its helper was fixed. Check before trusting a walk.
- Do not run `unity command editor quit` from inside the library folder (it closed the Lab Editor once).
- Do not call SaveAssets in still scripts. Do not launch a Rally player with Steam open.
- Stage library files by path only: many unrelated changes.

## Next session
- Per Wayfinder/map.md, 09 is done. 09b (Settings sub-state in Main Menu and Pause; risk big) and 17 (keyboard and
  controller navigation; blocked by 09) are both unblocked on the map. `next_ticket.sh` printed "Nothing can run: every
  ticket is done, or the next one waits for the owner (status 'owner') or a blocker." Its reason was not checked here.
  Run `bash LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Tools/next_ticket.sh --all` from the Lab root.
- Ticket 17 starts with B5. Its carried notes are already in tickets/17-controller-navigation.md.
- Do not redo: Create Settings, Game Copy, Fill Rows, card 5, menu layout, missing-script row, scroll view, Ultra add.
- Before 09b: restore GmStrangerTest (ProjectSettings, remove Assets/CheckerB2 and Builds/CheckerB2) or use a fresh project.
- F1 and H1 are small game management fixes not scheduled on the map. Decide with the owner.
