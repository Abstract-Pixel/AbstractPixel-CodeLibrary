# 11a Code read and scenario tables (no fixes)

Type: task      Blocked by: 10
Risk: medium
Models: builder claude-sonnet-5-5 medium · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (defaults)
Budgets (tokens): builder 220000 ≤ BUILDER_CAP · checker 100000 ≤ CHECKER_CAP · orchestrator 40000 ≤ ORCHESTRATOR_CAP · fix reserve FIX_RESERVE
Estimate basis: planner guess, no history. Reading about 60 runtime files and 40 editor files and writing two tables.

## Why

The scene system's hardening found 22 bugs by reading code and writing failure scenarios before fixing anything, and its
per-feature checks had found none of them. This ticket does the same for game management. It writes two tables. It
changes no code. Tickets 11b to 11g use the tables.

## Read first

- `../../PIPELINE.md`, `../../DECISIONS.md` ("2026-11-29"), `../../DESIGN.md`, `../../FLOWS.md`.
- Method to copy: Rally `.scratch/scene-coordinator/5b-code-read.md` and `5b-scenarios.md` (`C:\Users\avig7\Desktop\AllUnity\ActiveProjects\ProjectRallyShift\.scratch\scene-coordinator\`).
- Every runtime and editor file of the module. Start from the module README and GLOSSARY, then the asmdefs.

## Must-haves

1. `Sessions/11a-code-read/FAILURE-SCENARIOS.md`: one row per suspected bug. Columns: Id (F01...), area (one of the ten
   below), name, severity (high, medium, low), confidence (high, medium, low), steps to reproduce, location
   (`file:line`), expected, actual (or "suspected"), status (`OPEN`).
   - High: a soft-lock, a wrong state, lost data, an exception, a crash, or a state that never leaves.
   - Medium: a wrong result on a rare path, or a message that does not say what, where and how to fix.
   - Low: polish.
2. Ten areas, each read on purpose, each with at least a "read, nothing found" line when it is clean:
   1. Throwing listeners and reactors: `Changed`, `Applied`, `GameStates.Changed`, `StateWatch` handlers, UnityEvents on
      requesters, reactor code in `OnEnable`.
   2. Spammed or same-frame input: Request, Leave and Back in one frame, queue floods, a Request during a delay or
      during Apply, a `Changed` handler that calls Request.
   3. Destroyed objects: a requester, reactor, menu, the hidden driver or the HUD destroyed mid-delay or mid-ease; a
      deleted state asset; an unloaded scene during a delay.
   4. Domain reload off and script reload: list every static (`Grep "static"` in Runtime and Editor) and show each is
      reset at SubsystemRegistration or marked; a second Play session; the driver after a script reload.
   5. Settings save and load: `GameManagementSettings`, `StateSO`, `GameStateCatalog` fields; old formats
      (`FormerlySerializedAs`, Rally's old `Priority` and `IsSubState`); null or duplicate catalog entries; a moved asset.
   6. Real input: null or unbound `InputActionReference`, a gamepad plugged in mid-game, `EnableOnly` while another script
      enables maps, Back and Pause in one frame.
   7. Release builds and missing packages: every `#if` and `versionDefines`; the debugger build rule; no BroAudio.
   8. Unity versions: Unity 7 guards, the 6.7 warning list in ticket 11e.
   9. Undo and refresh: every Editor write records Undo and marks dirty; every view refreshes after a state rename or
      delete, a scene change, a script reload and a selection change.
   10. Scale and allocation: a catalog of 100 states, a full journal, per-frame allocation in the driver, the overlay and
       the watchdog.
3. First scenario, written before the others, severity high: **F01 a menu state leaves on a scene change and the new
   level's Play must still be entered.** Rally's committed catalog ranks Start above Play. Start leaves at the active
   scene change (`DisableStateOnSceneChange` on). In a Rally player nothing asks for Play again after that, so Play is
   refused ("PlayStateSO refused (PlayState): StartStateSO is higher."). The old system re-requested Play one frame later
   (FLOWS.md row 7). Find which requester fires when, and say why nothing asks again. Hypothesis: Rally's Play request
   runs once while Start is still active. Check `SceneStartRequester`, `NextStateRequester`, `GameStateDriver` and the
   onboarding builder's defaults. The rule is in DECISIONS.md, "Rally's Start and Play order".
4. `Sessions/11a-code-read/WORKFLOW-SCENARIOS.md`: the developer and player workflows that tickets 11c2 and 11d walk,
   written before anything runs. For each: Id (W01...), steps, expected result, and what would show a bug. Groups:
   a. New project to first state through the onboarding window (both menu paths: copy the library menu, use my own).
   b. Adding, renaming, reordering and deleting states through the settings page, inspector and drawer.
   c. Sub-states, including one with two parents, and Back behaviour.
   d. The twelve break-on-purpose cases in ticket 11c2.
   e. Every Sample 01 flow by key, gamepad and mouse.
   f. Edit, Play, stop, edit again, with domain reload off; a script reload during Play.
   g. Window sizes 480, 760 and 1200 px for every editor UI.
   A scenario counts only with a result in every step. "Partly" is not a result.
5. A severity count at the top of FAILURE-SCENARIOS.md, and a short list of what looked clean.

## Done and verified

- Both files exist, every area has a section, every row has a `file:line`.
- The checker reproduces the five highest-severity rows (a failing test sketch or a Play mode run) and reports which
  are real, which are not, and which areas look too thin. It adds missed scenarios.
- Re-size gate: the builder reports the count of high and medium rows. If it is above 18, ticket 11b is restructured before
  it builds (planner, `/feature-plan`). Done 2026-11-29: 11b is one mega ticket with four stages (see `11b-fixes-and-random-tests.md`).
- No code changed. `git status` shows only files under `Sessions/11a-code-read/`.

## Stale if

Modules/GameManagement

## From ticket 04

- Unity 6.7.0b4 compiles the library with 0 errors and 25 warnings, none in GameManagement (see ticket 11e). Area 8 notes
  them but does not fix them here.
