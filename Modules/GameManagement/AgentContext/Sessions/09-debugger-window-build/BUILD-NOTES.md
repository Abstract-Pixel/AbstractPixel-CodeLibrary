# S3 build notes (ticket 09, Game State Debugger window)
## Built
- Window (Editor): `Editor/Debugger/Window/` (`DebuggerWindow` menu **Tools > External Project Tools > Game Management > Game State Debugger**,
  view, row view, footer, toggle hint, UXML/USS) and `Editor/Debugger/Journal/` (rows, filter flags, row details, navigation targets).
- Journal list: index (1 = newest, stable), time, event, state, requester, reason; multi-select outcome filter; Newest/Oldest toggle;
  resizable footer with the selected row's changed-only effects, Requester, Reason, stack before and after; "No transitions yet." when empty.
- Requester object: `Request`/`Leave` take an optional `UnityEngine.Object` (machine, `GameStates`); requester components, `NextStateRule`
  and `StateRequestRules.Perform/Back` have `Component` overloads. `TransitionRecord.RequesterObject` (weak, Editor only),
  `HadRequesterObject`, `RequesterType` (a `Type`, all builds, no allocation).
- Owner feedback 1: shared `RequesterLabel` (Runtime/Debugger/Data) used by window and overlay; requester column 230 px, name first, origin after.
- Owner feedback 2: window bottom line says what toggles the debugger; footer names the requester (with origin) and the reason.
- Tests: 14 new files/cases in `Tests/Debugger/` (rows, details, navigation, requester object, label, toggle hint). README section added.
## Commits
- LIB gmr `ddee154`..`95076b5` (1960039, b45b1b4, 95076b5); main `8ddc27b` (merge) plus the docs commit after it. Rally library on gmr `95076b5`.
## My one check
- Lab, Unity 7 alpha, Sample 01 in Play (code calls and the real Play/Settings buttons' onClick, not keys): window empty then live; filter
  Refused alone (1 of 16); Oldest first; row selection and footers for all 16 rows read from the tree; long requester name cut with "…" and
  full text in the tooltip; destroyed requester greyed after a redraw; stills read (760 and 800 px, overlay and window). Real keys not used.
- Rally: window opened and closed in Edit mode, no errors. No Rally Play run (Start outranks Play in the catalog; Play is dead there).
## Known gaps
- Not checked: dockable behaviour (opened as a normal window, `docked` false), 480/1200 px, a before/after-recompile run, domain reload off,
  gamepad. Footer's "Applied" rows from Rally. A greyed/live link state is only refreshed on redraw, so a requester destroyed after it was
  drawn stays blue until the next journal change or filter change (the click itself re-checks and does nothing).
- Rally module tests were not run (a run was cut off by the chief's stop); Rally compile is clean.
- A requester shows the name of the object that holds the requester component ("Game Management" for the Sample's Play button), not the
  button that was clicked: the UnityEvent hides it. The origin ("State Button") tells them apart.
- Overlay key hint is unchanged (`F8 hide`); the overlay is only visible after its toggle, so a "no action" hint has no place there.
- Pre-existing, not mine: `StateMenuReactor.OnEnable` NullReference after a script reload in Play (Lab); machine statics reset on reload.
## Decisions made without you
- Release builds keep `RequesterType` (a type reference, free) but not the object: the window is Editor-only. Release+opt-in shows names only.
- `StateRequestRules.Perform/Back` got `Component` overloads, not a 4th parameter (max-three rule); string overloads stay.
- Debug input (owner note 2): the debugger input never causes a transition, so the detail view names the requester and says "No requester was
  named." when none; the toggle input is shown in a muted bottom line of the window (UI-STYLE.md updated), not in the footer.
- Requester column: 230 px fixed with the name first (max 170 px) and a dim origin; the row's minimum width grew to 640 px, so narrow
  windows scroll sideways instead of cutting the name.
- Committed on gmr through a temporary worktree (the Lab needs main to compile); merged main; stashes `s3-icons-meta`, `s3-ledger` kept.
## Repo and Editor state
- LAB `learn` d425e7f: `GameManagementPrototypeMenu.cs` modified (S2, prototype deletions), `ProjectSettings.asset` line endings, owner's `Assets/GameManagement/`.
- LIB `main` 8ddc27b: `LEDGER.md` (chief); this session folder and UI-STYLE.md (docs commit). Editor churn on `Modules/InputRebinding/.../Icons/*.png.meta`
  is stashed (`s3-icons-meta`), never staged.
- RALLY `game-management-rework` 7f4ec9804: owner's `MainMenu.unity`, catalog, 4 fonts (restored to the pre-run backup byte for byte after
  the Editor refilled their atlases), library pointer, `slnx`, `BuildOneLevelPlayer.cs` (kept). Rally library `DebuggerOverlayPanel.asset` (Unity 6.3 rewrite, leave).
- Backups: `Logs/mega-07-09/s3-backup/` (fonts, catalog, MainMenu, save folder, hashes). Save folder unchanged. Play stopped in both Editors.
- Temporary: probe in the scratchpad only; 5 untracked docs `.meta` files moved to the scratchpad (they blocked a branch switch).
## Traps found
- No pop-ups this session. Branch switch main/gmr is blocked by Unity-made untracked `.meta` files of docs that only main has: use a
  `git worktree` for gmr commits instead. `script run` during Play reloads code and empties the machine; stills of a live journal need
  the probe compiled before Play. `EditorProbe.Grab` cuts the bottom 26 px (tab strip). The Rally Editor refills the owner fonts and
  rewrites the `GameManagment.prefab` UniqueId and `MainMenuSkyboxMat` tint just by being open: re-check hashes before reporting.
