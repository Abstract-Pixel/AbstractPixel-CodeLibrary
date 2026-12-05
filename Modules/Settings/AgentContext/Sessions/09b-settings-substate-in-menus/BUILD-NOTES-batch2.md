# 09b batch 2 notes

## Built
- StateMenuReactor.cs: the 2 Debug.LogWarning calls now go through `Debug.unityLogger.Log(LogType.Warning, ..., this)`.

## Commits
- see `git log` "09b batch 2"

## Checked
- Lint: GameManagement 0 errors, Settings 0 errors (since 39d5e8a6).
- Compile (Lab, recompile 2026-12-05 07:00 UTC): 0 errors; 7 warnings, all old UAC0009 in GameStateDriver/GameWatchdog/UnityWatchdogWorld.
- Row 5 asmdef part: PASS. No GameManagement asmdef names Settings; no Settings asmdef names GameManagement (grep).
- Row 6: PASS by review. The 09b diff (39d5e8a6..HEAD) touches no save file. Rally's library pointer is still at 736a6874 (ticket 09), so Rally has none of this; its compile is unaffected. Rally clone not moved (no-repeat-verification rule).

## Not checked
- Row 5 debugger still: UNVERIFIED. Steps: Lab, GmStrangerTest, Play, open the state debugger, Main Menu -> Settings; still shows Settings over Main Menu.
- Row 3 self-check: skipped, left for the checker with rows 1, 2, 3, 4, 7.

## Surprises
- No `SuperLogger` warning API exists: Core's `GameLogger` only has an opt-in `Log`. Other GM runtime code still uses Debug.LogWarning (old, lint flags only changed files).

## Decided without you
- Used Unity's logger directly (same way as SettingsLog and SaveLog) instead of adding a logger, per "don't add a new logger".

## Repo state
- Uncommitted paths not mine (other sessions): Minimal Game.unity, 06 PROMPT-checker.md, RUN-LOG.tsv, ticket 13, stray .meta files.
- Rally: `LocalPackages/AbstractPixelLibrary` shows modified in Rally's status; it was so before me.
