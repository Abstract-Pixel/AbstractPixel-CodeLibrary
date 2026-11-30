# Ticket 13 stage 2 handoff
## Result
Stage 2 (Rally) is built and checked. Rally compiles clean on Unity 6.3. Nine parity scenarios pass in the Rally Editor. The dev player passes P1 to P7 with real queued input. Owner additions 2 and 2b pass in the Rally Editor. Not done: P8, R1 to R8, and dev-player proof of 2 and 2b. The stage builder cap (290000) was passed: three builder sessions ran.
## Verification
- Checker: high effort, rows C2-1 to C2-14 in CHECKS.md. The overall verdict line is not recorded.
- Commits: library main 8573468 (code fix), 5d3f768 (notes), 22977b4 (checker tests). Rally clone branch rally-save-v1 at 6c79128 (local only).
- Files: stage-2 PROGRESS.md, CHECKS.md, BUG-LIST.md, plus the evidence folders named in CHECKS.md.
## Checks run
- 42 rows: 23 PASS, 5 FAIL (S2-3 first run is superseded by a later PASS), 9 UNVERIFIED, 1 BLOCKED (S2-1, Steam check; owner later allowed Steam open), 4 other (notes and found causes).
- Editor runs used the probe's queued gamepad input. Dev player runs used queued virtual gamepad events and simulated keyboard, driven over HTTP.
## What changed
- Library 8573468, StateToggleInput.ResolvePresses: a Leave press that cannot act no longer uses up the press. Start now opens Pause when Start is also a Leave key. Module tests 552 pass, lint 0 errors.
- Rally: no committed Rally change. Rally clone has the save v1 code on rally-save-v1 (6c79128). Cause of the 20 compile errors: Rally's own save v1 code, against save v2 on 4b836e1 and library main.
- Untracked Rally files: BuildOneLevelPlayer.cs (Dev build only, edited) and Scenarios/f30_level_replay.json. F30 needs no Rally change.
- Developer effect (Editor proof): a state's own Toggle key (Esc or Start) opens and closes Pause, with no Input Toggle Requester.
## Repo and editor state
- Library main: 8573468, 5d3f768, 22977b4 committed, not pushed.
- Library game-management-rework: 31011ad, not moved to main. Whether stage 2 moved it is not recorded.
- Rally clone: branch rally-save-v1 at 6c79128, local only, never push. Rally pointer (owner's, f48c739) untouched.
- Rally uncommitted: owner's RallyGameStateCatalog.asset (restored, sha256 89e0195e6071), four TMP fonts (restored), two skybox materials, ProjectRallyShift.slnx (Unity churn), BuildOneLevelPlayer.cs, f30_level_replay.json.
- Real save: 6 of 6 hashes equal the backup. No player running. Steam folder diff empty.
## Decisions made without you
- Parity runs used the committed catalog order, not the owner's reorder (his order made the main menu start in Play). Owner agreed in chat; his file was restored at the end.
- Steam was left open with the owner's permission. SteamWriteGuard.cs was not edited; the guard covers Development builds.
- Nine parity scenarios and owner additions 2 and 2b ran in the Editor. The runner is Editor code, and there was no budget for a rebuild.
- Rally data changes (B1 to B3 in BUG-LIST.md) were not made. Owner decision.
## Not done / not verified
- UNVERIFIED rows (9): S2-6, S2-10 (F30 levels 5 to 13: only Level 3 is in the player), S2-13 and C2-13 (owner additions 2 and 2b with no requester, dev player), S2-14 and S2-25 (P8, R1 to R8), S2-21 (stacked Play key: library tests only), C2-11 (PlayState cause: config only), C2-12 (P1 to P8 by checker: P1 only).
- Rows carry to OWNER-WALK.md (stage 4). Not appended to a hardening list (writer told to write one file only); no inbox lines recorded.
- Open findings: B1 Settings menu drawn twice (two reactors); B2 watchdog warning at the main menu (old behaviour, PlayerInputProvider.Awake); B3 PlayState not in the catalog at level 3 (Addressables copy suspected); B4 HUD toggle on Container.
## Traps found
- Unity churn after every compile or Play: GameManagment.prefab UniqueId, slnx, skybox mats, fonts, MainMenu.unity. Restore from Logs/owner-backup-13-2 and Logs/save-backup-13-2.
- Dev player build: the Pipeline step ignores BuildPlayer options; managed stripping High removes Pipeline commands; the pipeline config was hand-written and then deleted.
- The player's runtime descriptor has no pid or port: use HTTP on port 7900 with the bearer token. Eval has no library references: use reflection.
- Do not set fireOnEverySceneChange on the manager prefab: it requests Play at the main menu.
- Rally clone lacks 8573468. Without it, Start cannot open Pause when it is also a Leave key and no requester is used.
## Next session
Next: stage 3 (shared docs engine). Then stage 4 (OWNER-WALK.md).
First three things for the stage 3 builder:
1. Read the "Stage 3" section of ticket 13 (Wayfinder/tickets/13-mega-hardening-and-engine.md), and old tickets 12a and 12b.
2. Check the Scene docs guard before changing docs code.
3. Start from library main (has 8573468 and 22977b4). Do not start from the Rally clone branch.
Do not redo: step 0 compile, the nine Editor parity runs, P1 to P7, the final restores.
Stage 4 must carry: P8, P2 to P8 re-run in a dev player, R1 to R8, dev-player proof of 2 and 2b, B1 to B3, move the Rally clone to a commit with 8573468, owner decision (port Rally to save v2 or keep a save v1 branch).
End of stage 2 handoff. Next: stage 3 (shared docs engine).
