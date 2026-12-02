# Mega B handoff (Rally Shift on save v2)

## Result
Mega B is not finished. Done: B1 (Rally's game code moved to the new save calls) and B2 (Rally's converter from the old
save format). Blocked: B3 (development build check). Not run: B4 (merge and delete the rework branches), because B4 runs
only when every exit row passes.

Exit rows, in plain words:
- BX1 (Rally compiles and its tests pass): PASS, with 10 old tests failing for a known reason.
- BX2 (the converted real save looks the same in the player): PASS for settings, key rebind, gamepad and achievements (each kept after a relaunch). Ghost race: ghost data PASS, the visible race NOT POSSIBLE UNATTENDED (the dev build has Level1 only; the v1 ghost is for Level 7).
- BX3 (finish a level, quit, relaunch, the result is still there): PASS, builder evidence only.
- BX4 (no Steam write is allowed, the Steam guard files are unchanged): NOT POSSIBLE UNATTENDED.
- BX5 (the owner's real save is restored and its hashes match): PASS.
- BX6 (after B4, everything merged, branches deleted): not run.

### Owner's actions (do these first)
1. Steam Cloud holds test files from the Steam incident (about 09:40 on 2026-12-02). A test player was started from the
   wrong folder. Steam then started the store release build, and Steam's auto-cloud uploaded the test converted save files
   to your Steam account. Extra cloud files: GameProfiles/f75afa/ (GameProfile, GameProfileManifest, Ghosts), Global/
   Settings.json, Global/SaveSystemMetaData.json, and the Backups folder (including Backups/v1-original/). Cloud
   Global/Achievements.json was replaced by the converted version (818 bytes to 870 bytes, same data in the new format).
   Your local real save was restored and its hashes match. No agent touched the cloud. Steam is still open.
   Your choice: remove the extra files in Steam (Rally Shift > Properties), or launch once with the restored local v1 save
   and pick "local" in the conflict dialog. Neither has been done.
2. The Steamworks auto-cloud setting for Rally includes the Backups folder, so every player would upload backups and old
   copies. Decide whether to exclude it.
3. Decide how test player runs work while Steam is open. A dev player started outside its own folder restarts into the
   store build. Either run test players with Steam closed, or turn Steam Cloud off for Rally during tests. The run rules
   need changing either way. No more player runs until you decide.
4. Real save data is in the library git history. A copy of your real v1 save (Sessions/B1/save-backup-b2-20261201-223351/)
   was pushed with library main 81e4108d. If the library repo is public, its history needs rewriting. Not done.
5. Confirm or reverse: the Input and Achievements v1 files are overwritten in place after a full copy is taken
   (copies in Backups/v1-original).
6. Rally has 10 failing tests (RunTimeRulesTests). They expect old rank times from before your 2026-11-09 balancing.
   Update the tests or the times.
7. Lab: Assets/_Recovery/ is an untracked Unity scene backup from a stuck dialog. Delete it or keep it.
8. Compact save file format needs a release build, which agents never make. Steps are in Not done.
9. Play Level 8 once in a build with Level 7 to see the converted ghost race (the only BX2 part left).

## What you can do now
- Rally reads and writes the new save format (B1). Level finish, runs and ghosts save. Settings and input use the new
  save calls. Level finish progress was written in Play but not read back in Play.
- Rally converts an old v1 save on first start (B2). It copies all the old files to Backups/v1-original, writes the new
  files into one new game profile, and writes a marker file v1-converted.txt. Only the one old profile Rally had is
  converted. Run again, it does nothing.
- On the converted real save, the player shows Stage 2 open, Level 8 best 00:35.1 with S rank, same as v1 (B2 and B3).
- A finished level and its result survive quit and relaunch in a dev build (B3, builder evidence).
- Library: one new event, SaveEventBus.OnSaveSystemStarted. It fires after the save system starts, before any profile opens.

## Surprises
- No deferred save: a level finish writes the profile right away. A possible hitch was not measured.
- "Clear My Local Runs" works only in Play mode now.
- The dev build refuses to run unless "Use Debug Path" is on in the save config.
- Dev builds write indented JSON (Auto setting). Compact JSON happens only in release builds.
- The old shipped store build throws a NullReferenceException when it loads the new files. Matters only if cloud files reach
  a player still on the old build.
- The new file names differ from v1 (GameProfile.json, not Profile.json; Settings, not SettingsProfile).
- Every Play run rewrites three Exo2 font assets and a main menu skybox tint in owner files (same churn as before).
- Steam Cloud incident: see Owner's actions 1 to 3.

## Verification
- B1 (6 rows): PASS 6. Row 4 (Play) PASS with weaker angles: settings, rebind and achievement set by code, not clicks;
  gamepad only. Row 5 (tests): PASS with 10 known failures.
- B2 (6 rows): PASS 6. Row 6 (Play) run twice, by the builder and again by the checker.
- B3 checker: BX1 PASS, BX5 PASS, BX2 UNVERIFIED, BX4 NOT POSSIBLE UNATTENDED, parity check PARTLY, compact format NEEDS BUILD.
- B3 builder said BX2 PASS (weak), BX3 PASS, BX4 PASS. The checker overrules BX2 and BX4: no guard line appears in any log.
  The checker stopped before re-running BX3, so BX3 rests on the builder's evidence only.
- Exit rows: PASS 3 (BX1, BX3, BX5), PASS except the visible ghost race 1 (BX2, second checker, library 10725166), NOT POSSIBLE UNATTENDED 1 (BX4), not run 1 (BX6).
- Library save tests: 471 of 471 pass (B2). Rally EditMode: 192 of 202 pass; the 10 failures are the known rank tests.
  Converter tests: 10 of 10.
- Real save hashes matched the backup after each Play run (B1, B2, B3).

## What changed
- Library: SaveEventBus.OnSaveSystemStarted, two tests, one API doc entry, run notes.
- Rally, B1: save calls moved to the new format. Ghosts save file classes regenerated by the editor. Edit-mode file editing
  removed. ManagerBootScene lost its old missing-script component; the prefab and scene got the new bridge fields.
- Rally, B2: new folder Assets/[1]Project/ProjectServices/SaveSystem/V1Converter/ (three scripts, ten tests), plus a
  23-line fix in one file (correct profile file name and profile ID; no second conversion).
- Rally, B3: a dev-build helper script (AgentScripts/GameManagementRework/BuildOneLevelPlayer.cs) was fixed. It is not committed.
- Developer effect: a probe build needs "Use Debug Path" on.

## Repo and editor state
- Library (main): pushed up to 81e4108d. Later local commits are not pushed: the B2 report and the B3 notes. The B3 checker
  recorded HEAD 0c9efd0e.
- Rally (game-management-rework): HEAD 1daf52f1b, not pushed. Commits from this run: ab51ec2d3 and 788824fb4 (B1),
  f69e8140d and 1daf52f1b (B2). Clean worktree ProjectRallyShift-megaB was deleted.
- Rally uncommitted (owner's files, left alone): MainMenu.unity, TMP fonts, skyboxes, ProjectRallyShift.slnx (Unity-written),
  two untracked owner scripts, a dirty submodule (DebugDataBase.asset). RallyGameStateCatalog.asset was reset to HEAD;
  the owner's version is backed up. The Steam guard files are unchanged.
- Rally untracked from this run: BuildOneLevelPlayer.cs and probe scenario files in AgentScripts/ (not committed).
- Lab: pointer committed 6f3d3dd. Untracked Assets/_Recovery/ (see Owner's action 7).
- Steam: open, with the cloud incident. Current real save is the restored original, hashes matched.

## Decided without you
- B1: kept the old "reload input after one frame" setting. "Clear My Local Runs" works in Play only.
- B1: the dev build refuses to run without "Use Debug Path".
- B2: one library event instead of a bigger importer. A marker file, v1-converted.txt. Only one old profile converted.
  Unreadable files are skipped and named in the message. Rerun guard: skip if a game profile file already exists
  (a marker-only guard failed in Play). Did not reuse the A2 upgrade chain, because old files live at other paths.
  Input test file written by hand.
- B3: the dev player ran on the real save folder (the player has no path option), with a backup and restore around each run.
- B3: Steam left open after the incident (closing it could also close Rally).
- Model choices per child session are in ORCH-STATE.md, not repeated here.

## Not done / not verified
- BX2 UNVERIFIED: not checked in the player: settings menu clicks, rebinds through the real UI, a visible ghost race,
  an achievement unlock, a keyboard run of the menu, a real pad. Where: Sessions/B3/CHECKS.md, V1-PARITY.md.
  Steps: with Steam closed (or the cloud decision made), open a copy of the real v1 save in the dev player, do each
  item by hand, save stills.
- BX4 NOT POSSIBLE UNATTENDED: needs a dev player run with Steam open. Steps: after Owner's action 3, run the dev player
  from its own folder, search Player.log for SteamWriteGuard lines (every write blocked, none allowed), and check the
  hashes of SteamWriteGuard.cs and SteamWriteGuardMenu.cs.
- B3 row 3 NEEDS BUILD (compact JSON): owner builds a release player, runs it once on a copy of the v1 save with Steam
  closed, and opens GameProfiles/<id>/GameProfile.json. The first line must be compact JSON with FormatVersion 2.
- Parity, not checked: leaderboard duplicate repair on load; settings menu; editor tools.
- Parity, not possible unattended: input rebinds (needs a real pad) and a visible ghost race.
- B1 row 4 weaker angles (see Verification). Level-finish progress read back in Play: not done.
- BX6: not run (after B4). B4: not run.
- Hardening list and WORKFLOW-INBOX.md were not updated: the instruction for this hand-off was not to edit other files.
  The UNVERIFIED and NEEDS BUILD rows are listed above for that later step.

## Traps found
- A dev player started outside its own folder restarts into the store build while Steam is open. Cloud gets test files.
- An unfiltered test run (2400+ tests) hung the Rally Editor for 45 minutes. Always filter to Assembly-CSharp-Editor.
- The owner's uncommitted RallyGameStateCatalog.asset hid the main menu in Play (Play above Start). Keep it at HEAD for tests.
- A git worktree of Rally showed "missing script" on every library component in Play. Do not use worktrees for Play tests.
- A scenario that finishes a level gets a throwaway save from the run script. Check which save you are on.
- Settings only save when the settings UI calls the save (SetValue alone does not save).
- Rebinding the composite Navigate part gave 20 console errors. Rebind single bindings instead.
- Real save: back up and hash first; restore and compare after each run.

## Next session
- Next ticket per TICKETS.md: B3 (blocked, still approved). Start with Owner's actions 1 to 3, since the Steam decision
  controls whether any player run is safe.
- Then, under the chosen rule: re-run BX2 (the in-game checks) and BX4 (the Steam guard log). Re-run BX3 if the build changes.
  Keep the BX1 and BX5 evidence.
- Do not redo B1 or B2. Their evidence stands (tests and Play, above).
- Do not start B4 until every BX row is PASS. Then check BX6.
- C tickets are not approved (approved: no in TICKETS.md). Do not start them.
- Half set up: Steam is open. No worktree exists. Real save restored and hashed (backup save-backup-b3chk-20261202-094001 with
  its .hashes file). Owner's catalog reset to HEAD (its backup kept).

## Update 2026-12-02 11:20 (after the format change)
- Save format: Editor and Build settings replace Auto (library 606d3c00, Rally c4652e33b). Checker 3 review PASS. Compact files in the dev build: PASS (library 855944b0).
- BX4 with Steam open: the player launch was refused by the permission check, so it needs the owner's OK in checker 3's session. Starting Steam alone already synced the cloud: it set cloud Achievements.json back to the v1 file and downloaded the 13 incident test files into the local save folder (kept aside; the local save is the real v1 save, hashes match).
- B4: still not run (BX4 not passed).

## Update 2026-12-02 (BX4 done, library c88221a9)
- BX4 Steam guard with Steam open: PASS for forced writes (achievement unlock, stat write, StoreStats each logged "[SteamWriteGuard] blocked"). Startup sync sent 0 (Steam already has all 16), so it never reached the guard: not a leak, not tested. Cloud Achievements.json still v1 (818 bytes, 237ffcb0...); no content upload. Real save restored, hashes match.
- Exit rows now: BX1, BX3, BX4, BX5 PASS. BX2 PASS except the visible ghost race (needs a build with Level 7). V1-parity PARTLY.
- B4 NOT run (orchestrator decision): the owner's rule is "B4 only if every B3 exit row is PASS"; the ghost race row is not.

## Final update 2026-12-02: mega B closed
- B4 done (Sessions/B4/BUILD-NOTES.md has every deleted branch tip). Library and Rally `main` pushed; Lab merged into `main` (no remote). All rework branches deleted, including Rally `backup/pre-5a-sample-cleanup` (owner asked; tip 5b4a76f591eb44accf921c68c4ac4d584eacc764). Archive tags kept.
- BX6 PASS: only `main` in library and Lab; Rally compiles clean on `main`; owner's 19 Rally files unchanged.
- Open for the owner: Steam Cloud's 13 incident test files; real v1 save copy in pushed library history; 10 old RunTimeRulesTests; ghost race not watched in a build with Level 7; Assets/_Recovery in the Lab.
