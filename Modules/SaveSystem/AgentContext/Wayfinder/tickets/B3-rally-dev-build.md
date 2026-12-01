# Ticket B3: development build, everything v1 did, v2 does

Tier: big. Models: builder Sonnet medium (bug fixes in the library or the converter: Opus medium); checker Sonnet high. Batches: build and BX rows, then the bug round.
Estimate: 6 weekly points.

## Why
Only a player build proves Preloaded Assets, compact files and the converter on the owner's real save together. The game
is public, so no change may let a development build write to the Steam leaderboard.

## What you will see
A Mono development player of Rally, started on a copy of the owner's real v1 save, converts it and shows the same level
progress, ghosts, leaderboard, achievements, settings and bindings as the shipped v1 game. A finished level is still there
after a relaunch. The log shows every Steam write blocked. The real save is back exactly as it was.

## Defaults and side effects
- Development build only, Mono, IL2CPP restored in a `finally` (RALLY-DOGFOOD.md). Never a release build, Steam closed, no `-allowSteamWrites`. confirmed by owner
- `EditorBuildSettings.asset` is not edited; the scene list goes to `BuildPipeline.BuildPlayer` from the existing `AgentScripts` build probe. assumed
- Bugs found: library bugs fixed in the Lab library (test first), Rally bugs fixed in Rally; one fix round, then the exit rows run again. assumed

## Preconditions
- B2 closed. Real save backed up with hashes. Steam closed. Rally Editor compiled clean.

## Reuse
- `AgentScripts/Tools/BuildDevPlayer.cs`, `AgentScripts/GameManagementRework/BuildOneLevelPlayer.cs` (build with a given scene list).
- `V1-FEATURES.md` from B1 (the checklist for V1-PARITY.md).
- Parity scenarios `bash AgentScripts/Probes/run_scenario.sh <name>` (run the ones that touch saving: level finish, replay).

## Read first
- `RALLY-DOGFOOD.md` "One-level Mono player builds" and "Rules"; mega B exit rows.

## Rules that bite
- PIPELINE.md "The owner's files", "Real save", "Rally safety". Restore the real save even if a run fails.
- Write `V1-PARITY.md`: one line per `V1-FEATURES.md` line, with PASS, FAIL or `NOT POSSIBLE UNATTENDED` and its evidence.

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | Mega B exit rows BX2, BX3, BX4, BX5 | BUILD | as in mega-B.md |
| 2 | Every line of `V1-FEATURES.md` has a V1-PARITY.md result; none FAIL after the fix round | BUILD | V1-PARITY.md |
| 3 | Save files written by the player are compact, have the current format version and the converted marker | BUILD | first line of each file, folder listing |
| 4 | Save-related parity scenarios pass in the Editor | PLAY | scenario output |
| 5 | Player.log save warnings: count, each one fixed or explained | BUILD | log excerpt, notes |

Angles: keyboard and simulated gamepad (queued events); a real pad goes to the owner walk sheet.

## Stale if
Any Rally save call site, the converter, library `Modules/SaveSystem/Runtime/**`
