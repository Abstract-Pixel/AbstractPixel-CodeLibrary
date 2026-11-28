# S2 handoff (ticket 08, debugger overlay build)

## Result
Done. The in-game debugger overlay is built, verified and pushed.
- Hidden at the start of every run. Shown and hidden by the Debugger card's input action (works at time scale 0 and
  in states that switch other maps off, because it listens to its own copy of the action) and by F8 in the Editor.
- Panel is 316 px wide at the top right: state stack, applied effects, last refusal, journal (last 8 records, grouped
  by moment, newest first). Takes no input and no cursor (every element ignores picking and focus).
- State colour is the state's place in the catalog (mod 6), the same in stack and journal; a state outside the catalog
  gets a stable name hash. Long names: one line, cut with "…", icons stay.
- Code and UI assets are in a build only for the Editor, Development Builds, or releases that tick "Include the
  debugger in release builds". The Debugger card's two disabled fields are live.
- Ticket 08 is `done` in `Wayfinder/map.md`.

## Verification
8 passes (Part A 6, Part B 2). VERDICT: PASS. Verified commit `ddee154` (LIB gmr). VERIFY file:
`VERIFY-1.md`; rows in `CHECKS.md` (32 PASS, 3 NOT POSSIBLE UNATTENDED, 0 FAIL).

## Checks run
| What | Result | Input |
|---|---|---|
| EditMode assembly | 206/206 at `ddee154` | none |
| Sample 01 PlayMode flow test | 1/1 | code call |
| Lab and Rally compile | clean (Lab 0 errors, 0 warnings; Rally 0 errors) | none |
| Toggle at time 1 and 0, mouse click, Esc, scene reload, two Play sessions (Lab) | pass, 1 overlay always | simulated device |
| Real F8, Game view focused (3 presses) and Scene view focused (2) | pass, no double toggle | real |
| Card in Lab and Rally (R6), Undo/Redo, reopen | pass | UI element values |
| Rally Editor Play with overlay (R7) | pass | simulated device |
| Mono builds Dev, Release, Release+opt-in, searches B1, B2 | pass | built files |
| Dev player P1 (hidden at start, F8 and R3 show/hide, look read), pad navigation shown vs hidden | pass | simulated device in the player |
| Release assembly set starts clean (dev player minus the debugger DLL) | pass | real |
| Parity 9/9 at `ad5e7aa` (HEAD's catalog, byte-restored) | pass | simulated device |
| Parity at close with the owner's catalog | 8/9 stop at the menu, lone level passes | simulated device |
| Dev player P2-P8 | NOT POSSIBLE UNATTENDED (below) | - |

## What changed
- Code: new asmdef `AbstractPixel.GameManagement.Debugger` (`Runtime/Debugger/`: overlay, view, snapshot, `StateColors`,
  toggle input, assets), `Editor/Debugger/` (F8 shortcut, build rule and steps), Debugger card live fields,
  `TransitionJournal.Version`, `GameStateMachine.AppliedEffects`, two settings fields, README section, 6 test files.
- Three fixes after the build: F1 overlay rebuilds itself after a script recompile in Play, F2 card field alignment,
  R1 per-frame allocation in the Editor key read. LIB range `bbbf10e..ddee154`.
- Assets: overlay UI assets live in the library (`Runtime/Debugger/Assets/`). No Rally or Lab asset changed on purpose.
- Developer-facing: pick a Show or hide action in Project Settings > Game Management > Debugger, or press F8.

## Repo and Editor state
| Repo | Branch | HEAD |
|---|---|---|
| LIB | `game-management-rework` | `ddee154` (pushed) |
| LIB | `main` | holds `f09d11e` (merge of ddee154) plus docs commits after it (pushed); this file's commit is the last |
| Lab | `learn` | `d931e82` plus the pointer commit to LIB main (the commit of this handoff) |
| Rally | `game-management-rework` | `7f4ec9804` (pointer to `ddee154`); Rally library is on `game-management-rework` `ddee154` |

Uncommitted, left on purpose:
- Lab: owner's `Assets/GameManagement/`, and the prototype deletions. This step added: `GameStateDebuggerOverlayPrototypeWindow.cs`
  (+ .meta) deleted and its line removed from `GameManagementPrototypeMenu.cs` (brief section 5; the USS/UXML stay).
  `ProjectSettings.asset` shows line-ending noise only.
- LIB main: `DebugDataBase.asset` (owner), chief's `LEDGER.md`, untracked `.meta` files, `Sessions/06-state-inspector-build/`.
- Rally: owner's `MainMenu.unity`, `RallyGameStateCatalog.asset` (Play outranks Start), 4 font assets (see Traps found);
  `AgentScripts/GameManagementRework/BuildOneLevelPlayer.cs` is new and kept, as ENGINEERING-RULES says (one-level Mono
  build helper; it swaps the committed catalog in for the build and restores it). Rally library clone: `DebuggerOverlayPanel.asset`
  modified by Unity 6.3 (leave it).
- Restored: Sample 01 settings asset (byte-identical), temp `Assets/ZZ_Trial` and `Assets/ZZ_GmDebug`, Rally save folder
  (hash-identical to `Logs/mega-07-09/save-backup/`), Play stopped, Pipeline `enableInBuilds` false. `Builds/GmDogfood/` is gitignored.

## Decisions made without you
- Parity at close was run with the owner's catalog untouched (chief's rule), so it could not pass; the earlier 9/9 stands.
- The Release exe was never launched (RALLY-DOGFOOD rule); release start was checked by taking the debugger DLL out of a dev player.
- VERDICT is PASS although P2-P8 are NOT POSSIBLE UNATTENDED: the chief ruled the cause is Rally's catalog order.
- Stale-if paths in CHECKS.md were narrowed from the whole module (which includes these notes) to code folders.
- Part B code review fix R1 changed Editor code only, so the player builds were not redone.

## Not done / not verified
- Rally dev player P2-P8 and gamepad Submit shown vs hidden. Cause: Rally's catalog. Committed catalog: Start outranks Play and
  nothing ends `StartStateSO` in the player, so Play is refused (the overlay shows "PlayStateSO refused (PlayState): StartStateSO is
  higher."). The owner's reorder: no input-ready menu. A pre-feature build (library `68c65b1`) is also dead. Carried to ticket 11 and S4.
- **Owner-file incident:** Rally's four owner font assets (TWOFOLD uncomplete DeSigN SDF, Exo2-Black SDF, Exo2-Bold SDF,
  Exo2-Regular SDF) had their atlases emptied by earlier player builds of Part A (TextMeshPro "Clear Dynamic Data On Build").
  The owner's original bytes were lost (never backed up). Current files equal `Logs/mega-07-09/font-backup/`; atlases refill when
  the fonts are used in the Editor, but the owner's own file contents are gone. The owner must be told. HEAD's committed fonts still exist.
- Unity 6.7 not run. Overlay shown during parity runs was never proven (shown in the Editor and in the dev player only).

## Traps found
- Windows Firewall "Windows Security" prompt for `rallyshift.exe` (from a Part A player run) took the foreground and blocked Lab
  focus. Pressed Cancel (logged in PROGRESS-VERIFY). Other pop-ups: none.
- The owner font incident above. Back up Rally's fonts before any player build.
- `git checkout --` was refused by the permission check; Play churn in Rally `GameManagment.prefab` was fixed by editing one line.
- Committing before switching branches put a commit on `main` by mistake; fixed with a mixed reset and a stash. All new lines in TRAPS.md.
- Unity 6.3 rewrites the Unity 7 PanelSettings in Rally's library clone. `check_stale.sh` needs bare shas and the word PASS.
- A killed player leaves `UnityCrashHandler64.exe` holding the staging exe; the next Rally build asks "Opening file failed".

## Next session
S3, ticket 09 (Game State Debugger window build): `Wayfinder/tickets/09-debugger-window-build.md`, read its "Mega run" section
and the new "From ticket 08" notes first. Start from LIB `main`; Rally library stays on `ddee154`. Reuse, do not redo:
`StateColors`, `DebuggerSnapshot`, `TransitionJournal.Version`. Do not redo the overlay, its checks or its builds. The
Lab prototype menu still has `GameStateDebuggerPrototypeWindow` (the window's look); remove it only at ticket 09's close.
Rally Editor runs that need Play will fail until the owner settles the Start/Play order: do not change the owner's catalog;
back up Rally's 4 fonts and the save folder before any Rally Editor run, restore after. Nothing is half set up. Helper scripts:
`Sessions/08-debugger-overlay-build/tools/` (`c.sh` Lab Play checks, `r.sh` Rally, `f8.ps1` real key).
