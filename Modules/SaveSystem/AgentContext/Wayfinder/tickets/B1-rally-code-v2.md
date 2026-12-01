# Ticket B1: Rally's code on the v2 calls

Tier: big. Models: builder Sonnet medium; checker Sonnet high. Batches: rows 1-3, then rows 4-6.
Estimate: 4 weekly points.

## Why
Rally runs on a local-only library branch frozen at save v1 and has 18 compile errors against v2. Moving it to v2 is the
dogfood that finds the bugs a stranger would hit, and it lets every rework branch be merged and deleted.

## What you will see
Rally opens in Unity 6.3 on the library `main` commit that closed mega A, compiles clean, and in Play mode saves and
restores level progress, ghosts, the local leaderboard, achievements, settings and input bindings through the v2 calls.
Its save config lives outside `Resources` and is in Preloaded Assets.

## Defaults and side effects
- Rally's library clone moves from the local `rally-save-v1` branch to the mega A tip of library `main`. confirmed by owner
- Rally's saved classes map to v2 save files: `RallyLevelManager` and `RunLeaderboardManager` to the game profile file, `LevelGhostSaveLibrary` to its own ghosts file in the game profile, `InputSettingsSavable` to `SaveFiles.Input`, `AchievementSaveOrchestrator` to `SaveFiles.Achievements`, the Settings module to `SaveFiles.Settings`. assumed (B2's converter must follow the same map)
- Autosave behaviour stays as v1 had it (`StartupPolicy` and the ignored boot scenes); write down every v1 behaviour in `V1-FEATURES.md` first. assumed
- Rally's v1 config `SaveSystemConfigurationSO.asset` is replaced by a v2 config; the old asset is deleted with its `.meta` once nothing references it. assumed

## Preconditions
- Mega A closed and pushed. Rally Editor closed before the clone moves; owner's Rally files hashed (PIPELINE.md).
- Owner's real save backed up with hashes before the first Play.

## Reuse
- `LIB/Modules/SaveSystem/Documentation/Project/v1-to-v2.html` (the existing v1 to v2 guide: read it first, it maps the calls).
- The v2 samples "Save a Field", "MonoBehaviour", "Game Profiles" for each call's shape.
- Rally call sites (about 25): `SaveActions.SaveDataOf` x6, `SaveDataOfDeferred` x2, `LoadDataOf` x1, `SaveManager.Instance` x1, `SaveEventBus` x10, plus `LevelFinishTrigger.cs`, `RallylevelUIManager.cs`, `AchievementManager.cs`, `LeaderboardClearTools.cs`, `DevBuildFinishEvent.cs` and 6 AgentScripts probes.

## Read first
- `RALLY-DOGFOOD.md` "Rules" and "Owner's files"; Rally `CLAUDE.md`; `T/TRAPS.md`.

## Rules that bite
- PIPELINE.md "Save rules" all, and "The owner's files" (fonts, catalog, SteamWriteGuard files, real save).
- A bug found in the library is fixed in the Lab library, committed, then fetched in Rally's clone. Never copy files into Rally.
- Rally commits go on Rally `game-management-rework`, by path, task id first.
- Rally-only code stays in Rally (library CLAUDE.md rule 2).

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | `V1-FEATURES.md`: every save behaviour Rally had on v1 (what is saved, when, deferred saves, autosave, backups, profiles, editor tools like `LeaderboardClearTools`) | TEST | the file, each line with its v1 code location |
| 2 | Rally compiles clean in Unity 6.3 on the mega A library tip | TEST | console excerpt |
| 3 | Every call site uses the v2 calls; no v1 type name left (grep `SaveDataOf`, `SaveManager`, `Savable(`) | TEST | grep output |
| 4 | Play mode, fresh save (real save moved aside): finish a level, change a setting, rebind a key, unlock an achievement locally, then stop and re-enter Play: all restored | PLAY | stills, log lines |
| 5 | Rally EditMode tests pass; Rally Console save warnings: before and after counts | TEST | summary, counts |
| 6 | `SteamWriteGuard.cs`, `SteamWriteGuardMenu.cs` and the owner's files unchanged; real save restored and hashes match | TEST | hash list |

Angles for PLAY rows: keyboard and simulated gamepad; enter Play twice.

## Stale if
Rally `Assets/[1]Project/**` save call sites, library `Modules/SaveSystem/Runtime/**`
