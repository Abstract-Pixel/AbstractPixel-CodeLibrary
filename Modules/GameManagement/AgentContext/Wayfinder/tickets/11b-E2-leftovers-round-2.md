# 11b-E2 Leftovers of stage E (one short round)

Type: implement (stage 6 of mega ticket 11b)      Blocked by: 11b-E-leftovers (closed, PASS on main 84f1206)
Risk: small to medium (docs, one test file, one editor window, one other module's sample folder, Rally clone move)
Models: builder claude-sonnet-5-5 high · no checker (owner's order, 2026-11-30: the ticket counts as done when the builder is done) · hand-off update by the builder itself
Budgets (tokens): builder 1 session of at most 250000
Batches: 1 (8 rows, one session; it stops at the wrap point and writes a handover if it has to)

Written by the orchestrator on 2026-11-30 from the "Not done / not verified" table in `../../Sessions/11b-E-leftovers/HANDOFF.md`, on the owner's strict rule: the mega ticket ends with no pending work. Only what a person must do stays open (the hand-off table rows that say mouse, gamepad, ear, device, owner decision, Rally save v2).

## Read first
- `../../Sessions/11b-E-leftovers/HANDOFF.md` (the table gives the source of every row) and `PIPELINE.md`.
- Key runs need Unity focused: see `../../Tools/TRAPS.md`.
- Before any Rally clone move: back up the owner files byte for byte (`ActiveProjects/_gm-backups/rally-11bE2`).

## Rows
1. `Sessions/11a-code-read/FAILURE-SCENARIOS.md`: set the status cells F22 to F29 to FIXED with the commit that fixed each (F22 62aa6f1, F23 634ac67, F24 ab642c4, F25 and F28 29c4414, F26 104daae, F27 1fefd8c, F29 3c2cd08; verify each in `git log`).
2. e11: F23 throwing handler on a REAL reactor component in a Lab scene (Play, Lab in front): the error is logged once, the other handlers run, `OnEnable` does not fail. Record the real result.
3. e10: run the Settings PlayMode tests in the Lab (BroAudio present) and record the result (compile check alone was not enough).
4. Rally clone: move it to the `game-management-rework` tip (it has B1, 1741864), forced recompile, 0 errors in the library, owner files back as before (hashes equal to the backup, `GameManagment.prefab` and `ProjectRallyShift.slnx` restored after the compile). Clone ends on that tested commit.
5. Lint `--all` on GameManagement: fix the 2 old errors (a `var` in a test, a 425-line test file: split it by responsibility) and the 2 old warnings. Lint `--all` shows 0.
6. Lint `Modules/SaveSystem/Samples/Tests` has 10 scripts (limit 8): split into subfolders named for their part (`git mv` with `.meta`, asmdef rules from the library CLAUDE.md, GUIDs kept). Smallest correct change. If the asmdef rule makes it a bigger change than that, record the reason in CHECKS.md and stop that row; the SaveSystem tests still pass.
7. Debugger window at 480 px: the Reason column is off-screen (side scroll). Make it fit (still at 480, 760, 1200). Also the line "Opens over  nothing" (double space) for a main state's sub-state line: fix the text.
8. Update `../../Sessions/11b-E-leftovers/HANDOFF.md` table: every row you closed leaves the table, every row still open says why. Add one line "Round 2 (11b-E2)" in "Result".

## Stays open (a person must do it)
Mouse, gamepad, ear, Steam Deck, cancelled-build click, F8 in a running player, Rally on main (save v2, ticket 11f), owner font loss, Lab owner files, N4 wording, `ProjectSettings.asset` line A.

## Checks
Test first when code changes, module EditMode tests, Lab compile, lint `--since 84f1206`, owner hashes before and after, one CHECKS.md row per row.

## Done and verified
Every row is FIXED or UNVERIFIED with a reason, none FAIL; the builder's own checks are in CHECKS.md; the hand-off table is current; the builder pushed the library branches it changed (no checker follows).

## Stale if
Any change under `Modules/GameManagement` after the checked commit.
