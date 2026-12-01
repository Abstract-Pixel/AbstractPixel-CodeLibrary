# Ticket X4 (extra): Scenes onboarding on the shared framework

Tier: big. Models: builder Opus medium; checker Sonnet high. Run only if the forecast leaves room (ranked last).
Estimate: 5 weekly points.

## Why
After C2 two onboardings use the framework; the Scenes one (`SceneSystemOnboardingWindow.cs` 138 lines,
`SceneSystemSetup.cs` 743, `SceneSystemSetupView.cs` 769) still has its own copy.

## What you will see
The Scenes onboarding looks and works exactly as before, on the shared framework, with less code.

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | Paired before and after stills of every Scenes onboarding step match | LOOK | paired stills |
| 2 | Scene module tests pass; its onboarding line count drops | TEST | summary, counts |
| 3 | Lint 0 on the Scenes files touched | TEST | lint output |
