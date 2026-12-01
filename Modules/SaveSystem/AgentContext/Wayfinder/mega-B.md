# Mega B: Rally Shift on save v2

**Milestone:** when this is done, Rally Shift runs on library `main` (save v2), converts a real v1 save without losing
anything, does everything it did on v1 in a development build, and every rework branch is merged into `main` and deleted.

Estimate: 16 weekly points (stages 4 + 4 + 6 + 2). Run rules: [BRIEF.md](BRIEF.md) "Run rules". Read
`RALLY-DOGFOOD.md` (path in PIPELINE.md) before the first Rally step; its safety rules all apply.

## Stages

| Stage | Ticket | Builder | Checker | Estimate |
|---|---|---|---|---|
| B1 | [Rally's code on the v2 calls](tickets/B1-rally-code-v2.md) | Sonnet medium | Sonnet high, 1 session | 4 |
| B2 | [Rally's v1 to v2 converter](tickets/B2-rally-converter.md) | Opus medium | Sonnet high, 1 session | 4 |
| B3 | [Development build: everything v1 did, v2 does](tickets/B3-rally-dev-build.md) | Sonnet medium (bug fixes Opus medium) | Sonnet high, 1 session | 6 |
| B4 | [Merge and delete the rework branches](tickets/B4-branches.md) | Sonnet medium | the orchestrator's gate only | 2 |

B4 starts only when B3's checker reports every exit row below `PASS`. If one is not `PASS` after the one fix round, B4
does **not** run; the reason goes in the hand-off and the final report.

## Exit rows

| Id | Row | Verify by | Evidence |
|---|---|---|---|
| BX1 | Rally compiles clean in Unity 6.3 on the mega A tip of library `main`; Rally EditMode tests pass | TEST | console excerpt, test summary |
| BX2 | In a Rally development player started on a copy of the owner's real v1 save: level progress, ghosts, local leaderboard, achievements state, settings and input bindings all show exactly as in v1 | BUILD | stills of level select, a ghost race, leaderboard, settings and bindings; V1-PARITY.md table |
| BX3 | In that player: finish a level, quit, relaunch: the new result, ghost and leaderboard entry are there | BUILD | stills, Player.log |
| BX4 | Player.log has no exception; every Steam write is logged as blocked by `SteamWriteGuard`, none as allowed; `SteamWriteGuard.cs` and `SteamWriteGuardMenu.cs` are byte for byte unchanged | BUILD | log excerpt, hashes |
| BX5 | The owner's real save folder is restored and its hashes match the backup | BUILD | hash list |
| BX6 | After B4: library, Rally and Lab `main` contain all the work; the listed branches are gone locally and on GitHub; Rally `main` opens and compiles clean | TEST | `git branch -a` in all three, console excerpt |

One Haiku hand-off for the whole mega, at the end.
