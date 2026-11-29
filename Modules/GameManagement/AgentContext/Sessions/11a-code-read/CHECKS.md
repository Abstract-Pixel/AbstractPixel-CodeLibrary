# 11a checks (builder, one pass)

| Id | Check | Result | Evidence |
|---|---|---|---|
| b1 | Both files exist | PASS | `FAILURE-SCENARIOS.md`, `WORKFLOW-SCENARIOS.md` in this folder |
| b2 | Every area 1-10 has a section | PASS | table "By area: what was read" |
| b3 | Every failure row has a `file:line` | PASS | F01 to F29 |
| b4 | F01 written first, high, names the requester that fires when and why nothing asks again | PASS | F01; read `SceneStartRequester`, `NextStateRequester`/`NextStateRule`, `GameStateDriver`, onboarding builder (no use of either) |
| b5 | Cited lines match source | PASS | 14 citations sampled with `sed -n` |
| b6 | Severity count at the top; clean list present | PASS | |
| b7 | Workflow groups a to g covered, each with steps, expected, bug sign | PASS | W01 to W69 |
| b8 | No code changed | PASS | `git status` of library: only this folder, one pre-existing `ORCH-STATE.md` edit (not mine), one `.meta` of the ticket |
| b9 | Top five rows reproduced | PASS (checker) | see VERIFY-1.md: F01 to F05, scratch EditMode tests (deleted), F03 by reading the asmdef |
| b10 | Rally scene order for F01 (does the level's Play request fire before the active scene change) | UNVERIFIED | read from FLOWS row 7 and DECISIONS, not from a run |
| b11 | Lint, tests, compile | PASS (checker) | no code changed; full module EditMode suite 293 of 293 passed in the Lab; clean compile |
| c1 | Repo state: library `main` at `0b8f87a`, only this folder committed, no code changed | PASS | `git status` after deleting the scratch test: only the orchestrator's `ORCH-STATE.md` edit and `.meta` files |
| c2 | Eight more citations checked against source (F06, F10, F11, F16 and F07, F08, F10, F13 sites) | PASS | lines match; F10 `BackRequester.cs:43`, `InputToggleRequester.cs:25` read as claimed |
| c3 | Ticket 11c2 twelve cases all appear in W33 to W44 | PASS | case 3 disagrees with W35, added as W71 |
| c4 | Rally scene order for F01 | UNVERIFIED | needs a Rally run (ticket 11f). Data read: only `MainMenu`, `level 2`, `level 3`, `level 4` and the boot prefab hold a `SceneStartRequester`; levels 5 to 13 have none (F30) |
| c5 | Owner's files unchanged | PASS | `DebugDataBase.asset` and `Assets/GameManagement/` hashes equal before and after. `ProjectSettings.asset` gained the known dead preload line during the test run; removed again (diff against HEAD is empty) |
