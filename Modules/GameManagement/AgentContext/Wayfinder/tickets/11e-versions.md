# 11e Unity versions: 6.3, 6.7 and 7

> **2026-11-30: folded into mega ticket 14.** This file is a detail source only. Read only the parts that ticket names; its trims win over this file.

Type: implement      Blocked by: 11d
Risk: medium
Models: builder claude-sonnet-5-5 medium · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (defaults)
Budgets (tokens): builder 180000 ≤ BUILDER_CAP · checker 150000 ≤ CHECKER_CAP · orchestrator 50000 ≤ ORCHESTRATOR_CAP · fix reserve FIX_RESERVE
Estimate basis: planner guess, no history. Three Editors, warning fixes, and an asmdef change for a missing package.

## Read first

- `../../PIPELINE.md`, `../../Sessions/04-stability-gate/HANDOFF.md` (how Unity 6.7 was run), `../../Tools/TRAPS.md`.
- The library `CLAUDE.md` (version guards, optional packages), the asmdefs of GameManagement and Settings.

## Must-haves

1. **Full EditMode tests on all three Editors** (decision 2026-11-29): Rally on 6.3, a 6.7 Editor, and the Lab on 7. Each
   run is recorded in `CHECKS.md` with its Unity version. A pass in one version says nothing about another. Rally's older
   Pipeline package uses other command names: list `unity command` there first. Rally's library clone stays on the tested
   commit.
2. **Unity 6.7 warnings** (25 at ticket 04, none in GameManagement). Policy (owner and planner, 2026-11-29):
   - CS0618 x8 (deprecated Find calls): fix them, and keep 6.3 compiling.
   - CS0414 x1: fix.
   - UAC1002 x10 and UAC1009 x2: review each. Fix or write one line saying why not.
   - UAC1015 x4 (serialization rules): do not change Settings types before checking saved data. Leave them and record why.
   - About 400 UAL0010 and UAL0013 static-field warnings on Unity 7: GameManagement adds none. Leave the rest, and say so.
3. **Without BroAudio.** The GameManagement and Settings assemblies are skipped whole, and their samples and tests then fail
   with CS0246. The library `CLAUDE.md` asks for a clean compile plus one error naming the missing package. Make samples and
   tests skip the same way (asmdef `versionDefines`), and make the one error name BroAudio. Check by removing the package in a
   scratch copy, never in the Lab or Rally themselves.
4. **Baseline of the 11 `SceneManagement*` test failures.** They were judged pre-existing by cause only. Run the full library
   tests on the commit before the game management work started and compare. Write the result. A failure that is not
   pre-existing is a bug to fix or hand to the owner.
5. **6.7 look.** Open the settings page, onboarding window, inspector, debugger window and overlay on 6.7 and read a still of
   each (the overlay and Debugger card were never run there).
6. Any code fix gets a failing test first where it is logic.

## Done and verified

- Test counts and results for each Editor are written in the hand-off, with the Unity build number.
- 6.7 compile: 0 errors, and every warning listed is fixed or explained. 6.3 and 7 still compile clean.
- The no-BroAudio check gives one error naming BroAudio and nothing else.
- Scratch copies are deleted. `git status` shows only intended files.

## Stale if

Modules/GameManagement Modules/Settings Core

## From ticket 04

- Unity 6.7.0b4 compiles the library with 0 errors but 25 warnings: UAC1002 x10, UAC1009 x2, UAC1015 x4, CS0618 x8,
  CS0414 x1. Detail: `../../Sessions/04-stability-gate/HANDOFF.md`.

## From ticket 09 (S3)

- The library prints about 400 UAL0010 and UAL0013 static-field warnings (not game management's). S3 added none.
