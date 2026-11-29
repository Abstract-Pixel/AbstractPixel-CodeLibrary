# 10-watchdog handoff
## Result
Done, verified, PASS (checker, 0 bugs). Play-mode watchdog is built: warn only, never writes. It compares the real
world (time scale, cursor, HUD, enabled maps) with what the top state wants (`StateEffectResolver.Resolve` of the stack).
Rules: A = effects differ for 3 s realtime; B = no state and time 0 for 3 s. One warning per episode, re-arms after a
match. Silent during ease, execution delay and scene change. Runs in Editor and Development Builds only.
Also done: Preferences page "Game Management" (show setup window in a new project), Scenes page gets its own toggle,
Project Settings Debugger card has "Warn when effects differ" (default on; old assets read on).
Not done: 2 checks needing real Esc and real gamepad (see below); Rally Play with the watchdog (11f, 11g).
## Verification
VERDICT: PASS (checker, `VERIFY-1.md`, 5 passes, code review: nothing to fix). Verified at library HEAD `fa52d4a` (builder).
Library main now `7468446` (checker's close commit; docs and checks only, no code change).
Files: `VERIFY-1.md`, `CHECKS.md`, `PROGRESS-CHECK.md`, `BUILD-NOTES.md`.
## Checks run
Rows in `CHECKS.md`: 26 (b1-b14, c1-c12). By result:

| Result | Count | Rows |
|---|---|---|
| PASS | 19 | b2, b3, b5, b6, b8, b9, b13, b14, c1-c11 |
| SUPERSEDED | 5 | b1, b7, b10, b11, b12 (replaced by live c-rows or reruns) |
| NOT POSSIBLE UNATTENDED | 2 | b4 (real pad Start), c12 (real Esc in Game view) |

Input: keys were queued through `EditorProbe` (not hardware). Gamepad was simulated. Problems were caused with probe
calls. One real script reload (c8, codeLoadCount 12 to 13, 0 errors). Clean compile: Lab Unity 7 alpha (`fa52d4a`),
Rally Unity 6000.3 (`f48c739`). Unity 6.7 not run.
Module suite: 292/293. The one failure, `OnboardingBuilderTests.Find_PrefersTheProjectsSettingsOverAPackageSample`,
is caused by the owner's untracked Lab asset `Assets/GameManagement/GameManagementSettings.asset` (a second project
settings asset). The test passes with that file moved aside (checker proved it, file restored byte for byte).
## What changed
- Library code (gmr, merged into main as `2343161` and `2a2b3d9`): `Runtime/Watchdog/` (8 scripts: `WatchdogRule`,
  `WatchdogFrame`, `WatchdogReading`, `WatchdogWarning`, `WatchdogMessage`, `IWatchdogWorld`, `UnityWatchdogWorld`,
  `GameWatchdog`). `GameStateDriver.Drive(machine, sink, settings = null)` calls the watchdog in `Step`.
  `GameManagementSettings.WarnWhenEffectsDiffer`. `GameCursorController.GetExpectedCursor`, `UnityEffectSink.IsEasing`.
  Preferences pages `Preferences/Abstract Pixel/Game Management` and Scenes. `OnboardingAutoOpen.TurnedOffChanged` and
  `SceneSystemOnboardingWindow.TurnedOffChanged` keep the welcome page and the pages in step.
- Developer-facing: messages start with `[Game management]`, name the state, the observed value against the wanted one,
  and the fix. The Project Settings card keeps only "Set up states..." and the new warning toggle. Public API change:
  `GameStateDriver.Drive` gained an optional `settings` argument.
- Lab: pointer `abb7d6e` only (points to `7468446`).
## Repo and editor state
| Repo | Branch | HEAD | State |
|---|---|---|---|
| LIB | main | `7468446` (pushed; `origin/main` = `7468446`) | clean except the untracked and modified files below |
| LAB | learn | `abb7d6e` (library pointer `7468446`) | pointer clean; library shows modified only from its untracked files |
| RALLY | game-management-rework | `de6ce5477` | library checkout detached at `f48c739`; the library pointer is modified and not committed by this ticket (not recorded whether the owner wants it moved to `7468446`) |

Uncommitted, not this ticket's, left on purpose:
- Lab: prototype deletions in `Assets/GameManagementUIPrototype/Editor/` (from tickets 08 and 09); `ProjectSettings.asset` (line endings only; checker removed a dead preload line); untracked `Assets/GameManagement/` and `Assets/GameManagement.meta` (owner's settings asset, see Traps).
- Rally: owner's TMP fonts and `RallyGameStateCatalog.asset`, `MainMenu.unity`, `ProjectRallyShift.slnx`, untracked `AgentScripts/GameManagementRework/BuildOneLevelPlayer.cs` (ticket 08).
- Library (untracked, written by the run): `.meta` files for the AgentContext docs and session folders, `Sessions/10-watchdog/` (this file and its notes), and edits to `Wayfinder/tickets/11f`, `11g`, `11h` (carry notes below). Not committed by this hand-off.
Editors: Lab idle, not compiling, codeLoadCount 14, Play stopped.
## Decisions made without you
- Compare the real world with `StateEffectResolver.Resolve` of the current stack (cached per machine step), not with `AppliedEffects`.
- Maps are watched only when the sink's input source is `InputActionAssetSource`. A custom source is not readable, so it is not watched.
- Scene change window also ends 3 s after its last event, so an additive load cannot silence the watchdog for good.
- Scenes Preferences toggle added: that value was only in the setup window and the Project Settings "turn back on" box.
- No hardening-list file exists in the project. Carried UNVERIFIED rows as "## From ticket 10" notes in tickets 11f, 11g, 11h (the pattern used by tickets 09 and 10).
- No inbox lines: the session recorded none in its files.
## Not done / not verified
| Item | Why | Carried |
|---|---|---|
| b4: Pad Start and real gamepad | simulated pad events do not reach Sample 01 actions | 11h |
| c12: real Esc unlocks the cursor in Game view during Play | queued keys are not the Editor's own Esc; if it warns, the cursor rule must skip that case | 11h |
| Rally Play with the watchdog (Start outranks Play in the owner's catalog) | not runnable unattended | 11f, 11g |
| Unity 6.7 | not in this ticket's checks | 11h |
| Maps in Play | Sample 01 has no input source; covered by unit tests and probe c6 (c) | not carried |
| Preferences page via the real Edit menu (b11) | opened through SettingsService, not clicked; the stored value and both-way sync were checked | not carried |
| Scene setup window's own checkbox | Lab has a Scene settings asset, so it is not shown; covered by `SetupWindowPreferenceTests` 2/2 | not carried |
| Rule A map wording nit | "input maps is none but the state wants Menus" | 11h |
## Traps found
- Heredocs with quotes failed again. Write files with the Write tool.
- Rally's library clone cannot check out main (untracked doc `.meta`). Check out `f48c739` instead.
- `Toggle.value =` on an element in no panel raises no change event. Tests must put the page in a shown `EditorWindow`.
- Owner's untracked Lab asset `Assets/GameManagement/GameManagementSettings.asset` (made 15:30 on 2026-11-29) makes one test fail. The checker moved it aside twice and restored it byte for byte.
- Simulated pad: East does not Back out of Settings. Backspace does.
## Next session
Next ticket per `Wayfinder/map.md`: 11a (code read and scenario tables, no fixes), blocked by 10 (now done). The run stops after ticket 10, so the owner starts 11a.
First: from the Lab root, `bash LocalPackages/AbstractPixelLibrary/Modules/GameManagement/AgentContext/Tools/repo_status.sh`.
Do not redo: module suite, clean compiles, checks c1-c11 (valid until a code change). Do not change the watchdog without a new ticket.
Owner decisions before or during 11a:
1. Lab `Assets/GameManagement/GameManagementSettings.asset`: keep (test fails) or move it out of the Lab.
2. Rally library pointer: move from `f48c739` to `7468446`, or leave.
3. Commit this ticket's hand-off files (untracked `.meta` and `Sessions/10-watchdog/`, plus the 11f/11g/11h notes) by path, with the ticket ID first.
Files needed: `Sessions/10-watchdog/CHECKS.md` and `VERIFY-1.md` for the evidence. Nothing is half set up.

## From ticket 10
- Real Esc unlock and real gamepad: ticket 11h (rows c12, b4).
- Rally Play with the watchdog on, and the parity scenarios: tickets 11f and 11g.
- Module suite 292/293: the owner's untracked Lab asset, owner decision (see Traps).
- Hand-off token cap 20000; this file is the hand-off.
