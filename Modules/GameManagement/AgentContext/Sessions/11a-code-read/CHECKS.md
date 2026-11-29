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
| b9 | Rows reproduced in Play | UNVERIFIED | the checker does this (top five rows) |
| b10 | Rally scene order for F01 (does the level's Play request fire before the active scene change) | UNVERIFIED | read from FLOWS row 7 and DECISIONS, not from a run |
| b11 | Lint, tests, compile | NOT RUN | no code changed |
