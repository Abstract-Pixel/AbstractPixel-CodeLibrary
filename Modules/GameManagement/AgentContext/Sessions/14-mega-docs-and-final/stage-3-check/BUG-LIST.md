# Bug list: ticket 14, stages 1 to 3 (checker)

None of these blocks the stage. Rerun rows 6 and 16 of CHECKS.md after a fix.

## B1: the toolbar texts overlap at 760 px  OPEN
- Where: the docs window toolbar, every page (all four stills).
- Steps: open any page, for example `GameManagementDocs.Open("home")`, size the window to 760 px wide.
- Expected: breadcrumb, history entry and the "On this page" button each have room.
- Actual: the history text ("N earlier", the page names) draws on top of the breadcrumb, so it reads as garbled blue text.
- Note: this is the shared engine toolbar (`EditorModules/Documentation/Window`, DocsTrail), so the Scene docs window probably shows it too. Not fixed: it is more than one file and the Scene docs must not change (decision 2026-11-29). The owner decides.

## B2: Unity 7 static-field warnings already exist in GameManagement  OPEN, for stage 5
- Where: `HelpBoxPreferences.cs`, `OnboardingPauseAction.cs` (3), `OnboardingAutoOpen.cs`, `GameManagementSettingsProvider.cs` (6): UAL0010 and UAL0013. Also `StateInputMapsPanel.cs(24)` CS0108.
- All predate this ticket (no static field was added in these files between 4c5fc9d and HEAD).
- Stage 5 plans to write "GameManagement adds none" for the Unity 7 static-field warnings. That is wrong today: write the count, or fix them first.

## B3: the full module test run was not repeated after the last edits  OPEN (check)
- The Lab Editor stopped on a "Scene(s) Have Been Modified" dialog for scene Minimal Game when the last run started. It is still open. Whoever picks up the Editor must answer it (Save or Don't Save is the owner's choice about that scene), then run the full module tests once.

## Note, not a bug
- The coverage test accepts a type once any api page carries its `members` line. It does not check that the page is the owner page. Left as is (builder's note too).
