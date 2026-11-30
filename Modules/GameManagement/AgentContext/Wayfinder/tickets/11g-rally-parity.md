# 11g Rally: the nine break scenarios and parity

> **2026-11-30: folded into mega ticket 13.** This file is a detail source only. Read only the parts that ticket names; its trims win over this file.

Type: implement      Blocked by: 11f
Risk: medium
Models: builder claude-sonnet-5-5 medium · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (defaults)
Budgets (tokens): builder 150000 ≤ BUILDER_CAP · checker 200000 ≤ CHECKER_CAP · orchestrator 50000 ≤ ORCHESTRATOR_CAP · fix reserve FIX_RESERVE
Estimate basis: planner guess, no history. Nine scripted scenarios with frame sampling, run twice (two no-state settings).

## Read first

- `../../PIPELINE.md`, `../../PLAN-OVERVIEW.md` "Transition break scenarios", `../../Parity/README.md` and `../../Parity/baseline/`,
  `../../DECISIONS.md` round 3 item 7, `../../Sessions/11f-rally-start-to-play/HANDOFF.md`.
- `../mega-07-09/RALLY-DOGFOOD.md` "Owner's files" and "Editor UI in Rally".

## Must-haves

1. Run all nine scenarios in Rally with `bash AgentScripts/Probes/run_scenario.sh <name>`, sampling every frame of the scene
   change: `Time.timeScale`, the bomb timer value, the car position and the top state.
   1. Game Over, then Retry. 2. Game Win, then Next Level and Retry. 3. Pause, then Quit to Main Menu. 4. Main Menu to a
   level through the loading screen. 5. A scene change during Game Over's 1.4 s delay and its ease. 6. Pause pressed many
   times during loading. 7. Retry spammed during a scene change. 8. Play from a lone level in the Editor. 9. Level select back
   to Main Menu, then Settings, during and right after the change.
   The baseline files are `parity_gameover`, `parity_gameover_early_reload`, `parity_loading_pause_spam`, `parity_lone_level`,
   `parity_menu`, `parity_menu_spam`, `parity_pause`, `parity_pause_quit` and `parity_win`. Map each scenario to its file in
   the hand-off.
2. Pass means the bomb does not tick and the car does not move before the level screen is visible (`CarRelease` and
   `BombInitializer` frame), and nothing soft-locks.
3. Run every scenario with `NoStateTimeScale.KeepLast` (the default) and with `SetToOne`, and record both (DECISIONS round 3
   item 7). Do not change the default.
4. Compare with `Parity/baseline/`. A difference is frame-rate noise, or intended (listed in the Session 4 hand-off), or a bug.
   A bug gets a failing test first and a fix, then the scenario reruns.
5. The watchdog stays silent in all nine (it must not warn during a scene change).
6. Rally normal flows with the owner's real settings and preferences: no warning, no exception.

## Done and verified

- A results table: scenario, baseline file, `KeepLast` result, `SetToOne` result, differences and verdict. All PASS.
- Rally's catalog and the owner's files are as ticket 11f left them (hashes).

## Stale if

Modules/GameManagement/Runtime Modules/SceneManagement/Runtime Modules/SceneTransitionSystem

## From ticket 08 (S2)

- The parity scenarios with the owner's own catalog could not run. HEAD's catalog passed 9/9 at `ad5e7aa`.

## From ticket 10 (watchdog)

- Rally Play with the watchdog on was not run (Start outranks Play in the owner's uncommitted catalog). Run the parity
  scenarios with the watchdog on; any `[Game management]` warning in a passing scenario is a failure to fix or to report.

## From ticket 11b-A (stage A)

- Before moving Rally's library clone, take a byte copy of the owner's TMP font assets (`TWOFOLD uncomplete DeSigN SDF.asset`,
  `Exo2-Bold SDF.asset`, `Exo2-Regular SDF.asset`). Unity rewrote three of them on 11b-A's clone move (CHECKS c13 FAIL).
- The F30 Rally change (`fireOnEverySceneChange: 1`) is carried in 11f; check it is in place before the parity runs.
