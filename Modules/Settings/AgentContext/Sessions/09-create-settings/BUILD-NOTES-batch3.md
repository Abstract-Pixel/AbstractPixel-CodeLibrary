# 09 builder notes (batch 3)

Built: both onboardings find one Settings Game Copy anywhere in Assets (must-haves 7-9, logic and words).
Commit: 88140705 (library main).

Checked:
- TEST: GameCopyFinderTests 5/5 (find anywhere, no 2nd copy in another folder, hook marks its copy, hook finds a Create Settings copy).
  OnboardingPlanTests 2 new Ready-page lines. Settings 143/143, GM 583/583. Red step was the compile failure (new API missing).
- Rally compile (6.3): clean, library clone at 736a6874 (runtime unchanged since).
- Lint: Settings 0 errors; GM 7 old errors in touched files, none new.

Not checked (UNVERIFIED): 7-9 PLAY both orders; must-have 6 hand-over; int slider PLAY; owner clip. Steps in PROGRESS.md Handover (batch 3).

Surprises:
- Create Settings and game management's onboarding now reuse a Game Copy from ANY folder, not only the picked one.
- The Create Settings button is enabled when a Registry exists IF a Game Copy exists (to say who made it). Before: off whenever a Registry existed.
- Game management's copy gets the asset label "MadeByGameManagementOnboarding".
- Create Settings adds Ultra even when it finds an existing copy.

Decided without you:
- Who made the copy is told by an asset label, not a new field or asset.
- The GM question is shown on the Settings card (radio first choice + hint), not a pop-up during the build.

Repo state: library main 88140705 + this notes commit. Rally: library pointer moved to 736a6874 (uncommitted, compile check only);
21 untracked .meta files moved to scratchpad rally-lib-untracked/. GmStrangerTest untouched this batch.
