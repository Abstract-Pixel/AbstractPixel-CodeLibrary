# C2 build notes
START-READ: 100k (above START_MAX 80k; the session began at 100k before my own reads)

## Built
- New editor module `EditorModules/Onboarding` (asmdef `AbstractPixel.EditorModules.Onboarding`, refs Core.Editor + Core.Editor.UI only): `OnboardingWindowBase<TContext>` (window shell, footer, Finish closes), `OnboardingSteps` (order, "Step N of M", Back, run-again skip + ticks/locks), `OnboardingPage` / `OnboardingPage<TContext>`, `OnboardingContextBase`, `OnboardingPageLoader`, `OnboardingOpenOnce` (open once per session, per-project "Don't show again").
- Game Management onboarding now sits on it: window is ~60 lines of module code, auto-open is a thin wrapper, pages say `ShownOnRunAgain`/`LargeHeader`. Its own `OnboardingPage.cs` and `OnboardingPageLoader.cs` are deleted.
- New asmdef reference: GameManagement.Editor -> EditorModules.Onboarding (reason: the shared shell).

## Commits
- 76e9a13c framework + tests; next commit: Game Management moved.

## Checked
- Row 1 TEST: asmdef has only Core editor refs (EditorModules/Onboarding/AbstractPixel.EditorModules.Onboarding.asmdef). PASS
- Row 2 TEST: OnboardingStepsTests (5), OnboardingOpenOnceTests (2): PASS
- Row 3 TEST: TwoStepOnboardingTests: PASS; two-step onboarding is 48 lines (Tests/TwoStep).
- Row 4 LOOK: 7 full-run pages + 4 run-again pages at 760x480, 2x, before/after identical: stills/sheet-full-a.png, sheet-full-b.png, sheet-again.png (pairs in stills/pair-*.png). PASS
- Row 5 TEST: GameManagement EditMode 581/581 pass (test files unchanged); onboarding folder 2647 -> 2503 lines. PASS
- Compile clean (0 errors); no new warnings in touched files. Lint 0 on both folders.

## Not checked
- UNVERIFIED: real first-import auto-open in a fresh project (rule is tested; the timing hook was moved as-is).
- UNVERIFIED: Unity 6.3/6.7 compile (no new APIs used; the 6.7 guard on OnboardingAutoOpen kept).
- PlayMode tests not run (editor-only change).

## Surprises
- `OnboardingContext` (Game Management) is now `public` (its fields stay internal), because the public window type names it.
- Per-module accent colour and icon were not added as settings: the pill already takes the module name and the page USS holds the colours (least code).

## Decided without you
- Framework files were written new rather than `git mv`'d: no asset references these scripts by GUID (windows are found by type name), and moving first would have broken the batch-1 commit.
- `OnboardingAutoOpen.ShouldOpen` kept as a pass-through so the GM tests stay unchanged.
- Flag keys kept ("AbstractPixel.GameManagement.OnboardingShown/TurnedOff"), so a project's "Don't show again" survives.

## Repo state
- Uncommitted, not mine: DocsWindowTests.cs, ORCH-STATE.md, RUN-LOG.tsv, Sessions/C4 stills, SceneDocsChangeStepsTests.cs.meta (other sessions).
