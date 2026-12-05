# 09b progress (batch 1, start 2fab8175)
start ctx 134k (over START_MAX 80k: big reads were AutoSpatialNavigation parts, OnboardingMenuPrefab, OnboardingBuilderTests)
- [x] DECISIONS.md written
- [x] row 1 hook path: already done by ticket 09 (OnboardingBuilder.MakeSettingsMenu uses SettingsScreenHook); no change. PLAY not run.
- [~] row 2 sub-state: parents already Main Menu + Pause (existing test Pause_OpensOverPlay_AndSettingsOverTheMenusThatAskedForIt). MakeStates split (lint). PLAY not run.
- [~] row 3 selection back: SelectionMemory (Core) + StateMenuReactor Covered/Uncovered. Tests written; compile + run BLOCKED. PLAY not run.
- [~] row 4 own menu Back Requester: code + test written; test seen failing before the code (1/1 fail, "no Back Requester"); pass not yet seen.
- [ ] row 5, 6, 7 not started
ctx ~200k

## Handover
- Blocker: Lab Editor (Unity 7) was not answering, I force-closed and reopened it. It now waits on the "Scene Backup Detected" pop-up
  (pid 72532). AcceptUnityDialog.ps1 says it pressed "Keep Backups" but the pop-up stays. Click Keep Backups by hand or with computer use.
- Next: wait_compile lab AbstractPixel.GameManagement.Tests; run SelectionMemoryTests + OnboardingOwnSettingsTests, then the whole GM EditMode suite
  (AddMainMenuButton and MakeStates were refactored for lint; covered by OnboardingBuilderTests).
- Lint: GameManagement 2 ERRORs left, both old lines in StateMenuReactor.cs (Debug.LogWarning at 25 and 30, flagged because the file was touched).
  The library has no lint-clean warning logger (GameLogger only logs info when a script is switched on, so it would hide setup warnings).
  Orchestrator: allow these two or name the logger to use.
- Then rows 3 PLAY, 5 asmdef check + debugger still, 6 Rally compile, 7 owner clip.
