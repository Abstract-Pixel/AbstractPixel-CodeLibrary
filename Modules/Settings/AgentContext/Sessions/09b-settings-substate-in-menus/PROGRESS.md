# 09b progress (batch 1, start 2fab8175)
start ctx 134k (over START_MAX 80k: big reads were AutoSpatialNavigation parts, OnboardingMenuPrefab, OnboardingBuilderTests)
- [x] DECISIONS.md written
- [x] row 1 hook path: already done by ticket 09 (OnboardingBuilder.MakeSettingsMenu uses SettingsScreenHook); no change. PLAY not run.
- [~] row 2 sub-state: parents already Main Menu + Pause (existing test Pause_OpensOverPlay_AndSettingsOverTheMenusThatAskedForIt). MakeStates split (lint). PLAY not run.
- [~] row 3 selection back: SelectionMemory + StateMenuReactor. TEST 4/4 pass. PLAY not run.
- [~] row 4 own menu Back Requester: TEST pass (in GM suite 588/588). PLAY not run.
- [ ] row 5, 6, 7 not started
ctx ~200k

## Handover
- Editor unblocked: moved Temp/__Backupscenes/0.backup to Assets/_Recovery/backup-2026-12-05-1.unity (what Keep Backups does), removed the empty folder, reopened. Lab compiles; GM EditMode 588/588 pass.
- Lint: GameManagement 2 old ERRORs in StateMenuReactor.cs (Debug.LogWarning 25, 30; no lint-clean warning logger exists). Orchestrator decides.
- Next rows: 3 PLAY (keys + pad in GmStrangerTest), 2 PLAY both paths, 1 PLAY fresh onboarding, 5 asmdef check + debugger still, 6 Rally compile, 7 owner clip.

## Handover (batch 2)
- Lint ERRORs fixed (unityLogger). Lint 0/0, Lab compile clean.
- Row 5 asmdef PASS, debugger still left. Row 6 PASS by review.
- Next (checker): PLAY rows 1, 2, 3, 4, 7 and the row 5 debugger still.
