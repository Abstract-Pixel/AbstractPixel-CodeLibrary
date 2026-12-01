# Ticket C2: shared onboarding framework, Game Management moved onto it

Tier: big. Models: builder Opus medium; checker Sonnet high. Batches: framework and rows 1-3, then Game Management move and rows 4-5.
Estimate: 5 weekly points. Why not the default models: a refactor of a working, owner-approved editor UI where a quiet break is likely.

## Why
Game Management's onboarding is about 40 files; the save onboarding would copy most of them. One shared framework means
each new module's onboarding is a few step classes, which saves cost on every future module.

## What you will see
A new editor module `EditorModules/Onboarding` holds the window shell, the step list, "step N of M" progress, the run-again
mode (finished steps ticked and locked), "open once on first import" and the finish action. Game Management's onboarding
window looks and works exactly as before, but its code is now its own steps on top of the framework.

## Defaults and side effects
- Game Management's onboarding look, steps, menu path and auto-open rule are unchanged. confirmed by owner (Q7)
- Scenes onboarding is not moved (an extra, ranked last). confirmed by owner
- The framework is editor-only, its own asmdef `AbstractPixel.EditorModules.Onboarding`, depending only on Core editor code. assumed
- Per-module accent colour and icon are framework settings (the docs engine uses the same idea in C4). assumed

## Preconditions
- C1 approved by the owner (DECISIONS line exists).

## Reuse
- `GameManagement/Editor/Onboarding/` (`Window/OnboardingWindow.cs`, `OnboardingBuilder`, `OnboardingAutoOpen`, the pages, UXML and USS): move the generic parts with `git mv` (GUIDs kept), leave the Game Management steps.
- `EditorModules/Documentation` as the example of a shared editor module (asmdef, folder layout).

## Read first
- `GameManagement/Editor/Onboarding/` file list and the window, builder and auto-open classes.
- `UI-STYLE.md` sections the onboarding uses.

## Rules that bite
- PIPELINE.md "Save rules" 1 to 4 (the framework must make Game Management's code smaller, not just moved).
- Before and after stills of every Game Management onboarding step at 760 px, same Editor theme.
- Game Management onboarding tests pass unchanged (no test weakened).

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | Framework module exists with its asmdef; it references only Core editor code | TEST | asmdef diff |
| 2 | Framework logic (step order, run-again ticks, open-once flag) | TEST | test names |
| 3 | A two-step test onboarding built on the framework in under 60 lines of module code | TEST | line count, test |
| 4 | Game Management onboarding: before and after stills match for every step and the run-again view | LOOK | paired stills |
| 5 | Game Management onboarding tests pass; its folder's line count before and after (must drop) | TEST | summary, counts |

## Stale if
`EditorModules/Onboarding/**`, `Modules/GameManagement/Editor/Onboarding/**`
