START-READ: not measured (get_usage not used; no budget given)
# B3 build notes
Built: Mono dev player of Rally (BuildOneLevelPlayer Dev, IL2CPP restored, verified "IL2CPP" after). One bug fixed in Rally's untracked AgentScripts/GameManagementRework/BuildOneLevelPlayer.cs: `hadConfig` was hard-coded true so the Pipeline runtime config was never created and the player could not be driven; it now checks the file.
Commits: library: B3 session notes only. No library or Rally code changed. Rally BuildOneLevelPlayer.cs stays uncommitted (it was untracked).
Checked:
- BX2 BUILD PASS (progress, boards; ghosts and settings weaker, see V1-PARITY.md) shots/04,05,06
- BX3 BUILD PASS finish Level1, quit, relaunch: best 41.5, S rank, 2 leaderboard runs shots/12,13
- BX4 BUILD PASS with a note: no exception from the save; Steam was closed so SteamAPI_Init failed and no Steam write was attempted: Player-run*.log have no "SteamWriteGuard" line at all (no allowed, no blocked). Guard files hashes unchanged: steamguard-hashes-before.txt
- BX5 BUILD PASS save-restored-hashes.txt == save-backup-hashes.txt
- Row 3 PARTLY: FormatVersion 2 and v1-converted.txt marker PASS. COMPACT: files are indented because the config format is Auto = indented in dev builds, compact only in release. Needs a release build (never allowed here): NEEDS BUILD, owner.
- Row 4 PASS: f30_level_replay 53/53; b1_save_finish 13/14, last step "no new console errors" fails only on the Steam init error (Steam closed).
- Row 5: Player.log exceptions: "Invalid target player" x1 per run at quit (Pipeline runtime stopping) and one NullReference in TerrainTreeStripper.Restore at quit (terrain, not save). No save warnings seen.
Surprises: player's first level finish with a teleported car saved time 0 because the run timer had not started (my test shortcut, not a game bug); redone with the run timer set, saved 41.5.
Decided without you: DECISIONS-FOR-OWNER.md (run on the real folder, restored from the backup, instead of a separate folder: the player has no way to pick another save path).
Not checked: settings menu and rebind by clicking; achievement unlock; visible ghost race; real gamepad (owner walk sheet).
Repo state: Rally status 14 lines, all owner files or my untracked probe files (rally-status-before.txt for the start). Reverted my churn: ProjectSettings.asset, RallyGameManagementSettings.asset, Assets/Settings/.
