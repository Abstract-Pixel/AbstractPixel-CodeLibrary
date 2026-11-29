# 11b-E Leftovers of stages A to D (stage E)

Type: implement (stage 5 of mega ticket 11b)      Blocked by: 11b-D-random-tests
Risk: big (touches runtime code, editor tools, a second module's test assembly and Rally)
Models: builder claude-sonnet-5-5 high · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (owner's rule, 2026-11-29: Sonnet on high)
Budgets (tokens): builder 4 sessions of at most 250000 · checker 300000 ≤ CHECKER_CAP (2 sessions, CHECKER_MAX_SESSIONS) · orchestrator 100000 · fix reserve 100000 (FIX_RESERVE)
Batches: 4 (BATCH_MAX_ROWS is 5). Batch 1 = rows 1 to 5. Batch 2 = rows 6 to 10. Batch 3 = rows 11 to 15. Batch 4 = rows 16 to 20. Each batch continues the last one's handover.
Estimate basis: planner guess from the 11b stages: about 30000 tokens per row.

Written by the orchestrator on 2026-11-29 night from the "For stage E" table in `../../Sessions/11b-D-random-tests/HANDOFF.md`, on the owner's strict rule: the mega ticket ends with no pending work. Only what a person must do stays open (see "Stays open").

## Read first

- `../../PIPELINE.md` ("Lint", "Commands", "The owner's files"; Rally font and prefab churn: back up first).
- `../../Sessions/11b-D-random-tests/HANDOFF.md` (the "For stage E" table gives the source of every row; "Traps found").
- `../../Sessions/11a-code-read/FAILURE-SCENARIOS.md` for the F rows, and the BUG-LIST.md of stages A, B and C for the notes.
- Before any Rally clone move: byte copy of the owner's four Rally font assets (`ActiveProjects/_gm-backups/rally-11bE`).

## Rows and must-haves

Each row: test first when code changes, lint, the row's own check, one CHECKS.md row. Where a row says "decide", the orchestrator has decided; do not stop to ask.

Batch 1 (cleanup, no Play):
1. `Editor/Inspector` has 14 scripts (lint limit 8): split into subfolders named for their part (`git mv` with the `.meta` files; asmdef rules from the library CLAUDE.md). Lint shows no folder error.
2. Rally warning CS0108: `StateInputActionList.panel` hides `VisualElement.panel`. Rename the field (check it is not serialized), recompile Lab and Rally (Rally on the branch, clone on the tested commit).
3. `Editor/Problems/StateProblem.cs` holds an enum and a class: move the enum to its own file. Lint 0 warnings.
4. `FAILURE-SCENARIOS.md` status column: set F03, F06, F10, F11, F16 to F21 to FIXED with the commit that fixed each (read the stage hand-offs). Leave F22 to F29 as the rows below set them.
5. F27 editor hook statics lack the marker (`DebuggerOverlay.cs`, `GameManagementSettingsSource.cs`): add `[NoAutoStaticsCleanup]` behind `#if UNITY_7000_0_OR_NEWER`, or a SubsystemRegistration reset, per the lint rule. Test or Play twice with domain reload off.

Batch 2 (machine, editor):
6. F22 `whenLeaves == goTo` re-enters the state. Decision: add a Problems row that names the state and says to pick another target; behaviour at runtime stays the same. Test `F22_...`.
7. F29 turning "Sub-state" off clears parents silently. Add one short visible note in the inspector; Undo stays. Check with a still at 760 px.
8. `PendingRequests.SameRequester`: nameless refusals share one slot. Key nameless requests by their requester object, or log one warning that names the fix. Test `PendingRequests_...` fails first.
9. Debugger window Reason column is cut with "...": wrap or widen it (`JournalRowView.cs`, `DetailsFooter.cs`). Still at 480, 760 and 1200 px.
10. Settings PlayMode tests fail to compile without BroAudio (`Modules/Settings/Tests/PlayMode/SettingsSaveTests.cs`, lines 75 and 124): give that test assembly the same define constraint as the Settings runtime. Decision: yes, this is the smallest fix, other module is touched on purpose. The scratch project `GmNoBroAudioTest` shows no error from it afterwards. Settings EditMode tests still pass.

Batch 3 (Play checks, the Lab in front):
11. F23 reactor `OnEnable` runs handler code: defer `Sync` or catch. Test `F23_...`; Lab Play check.
12. F26 cursor reset happens at BeforeSceneLoad: reset at SubsystemRegistration. Play twice with domain reload off; cursor right both times.
13. F30 ordering fix has no PlayMode test: add one in its own PlayMode test assembly (coroutines do not run in EditMode), run with the Lab in front.
14. Esc third press did nothing (stage C note N1, stage B note N5): in Sample 01 Play, Game view focused, run 6 Esc cycles with queued keys and log each press. If it repeats, find the cause (`BackPressLedger`, deferred toggle) and fix with a test; if it never repeats in 3 runs, record the runs as PASS with the key script attached.
15. `r4-copy-menu` rerun: arrow keys in the copied Start menu (stage B row 4) after the last runtime commits.

Batch 4 (debugger, audio, build, Rally):
16. F28 overlay built every Play session: build on first show. The Steam Deck cost cannot be measured here: record it `UNVERIFIED` with the reason, not PASS.
17. F24 failed build leaves debugger assets: clean on any exit; test a failed batch build and a cancelled one.
18. F25 overlay reads settings once: re-read on show, or warn when settings load late; check with a batch player build for the Lab.
19. F12 BroAudio trigger: PlayMode check in the Lab (it has BroAudio) that the loop handle stops when a sub-state opens and returns when it closes. Sound by ear stays open.
20. `main` does not compile in Rally (SaveSystem sample test CS1503): fix the compile in the SaveSystem sample test only, so Rally can stay on `main`. Back up the owner files first; Rally clone ends on the tested commit.

## Stays open (a person must do it, listed in the final report with the reason)

- Mouse, eyes, gamepad and ear: Problems fix buttons and Undo by mouse, the F19 refusal box by eye, dragging on the 100-state page, Settings opened from Pause by a click, the BroAudio volume/sound check (c9; the ticket step was wrong: the trigger sets no volume), all to ticket 11h.
- Owner decisions: the lost Rally font content, the Lab library pointer and `Assets/GameManagement/`, `Assets/GameManagementUIPrototype` deletions, N4 wording.
- F30 in Rally (stage A c5): belongs to ticket 11f.

## Checks (builder once; the checker repeats them thoroughly)

Full module EditMode tests, Lab compile, Rally compile (on the branch), lint `--since` the last stage commit, `check_known_failures.sh` for any failure, the scratch project without BroAudio, owner-file hashes before and after, one real-key Play pass in Sample 01.

## Done and verified

Every row above is `FIXED` or `UNVERIFIED` with a reason in CHECKS.md, none is `FAIL`; the "Stays open" list is the only open work; the checker's VERDICT is PASS; the hand-off says in one table what remains and why.

## Stale if

Any change under `Modules/GameManagement` after the checked commit.
