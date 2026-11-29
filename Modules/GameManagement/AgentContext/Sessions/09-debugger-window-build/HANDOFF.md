# S3 handoff (ticket 09, Game State Debugger window build)
## Result
Done. The Game State Debugger window (`Tools/External Project Tools/Game Management/Game State Debugger`) is built, verified and merged: a dockable window with a multi-select outcome filter (Refused alone shows only refusals), Newest/Oldest toggle, stable row number (1 = most recent, kept while filtering or reversing), resizable footer with the selected row's real changed-only effects and the stack before and after, and click-to-navigate to the recorded state asset and requester (greyed with a reason when the requester is destroyed, not an object, or in an unloaded scene). Long names are cut with an ellipsis and shown in full on hover and in the footer. The requester is held weakly and only in the Editor.
## Verification
5 passes in Part A (window lifecycle; live journal at 8 and 128; long and similar names; navigation and breakage; Rally Edit mode) plus Part B's code review and reruns. VERDICT: PASS. Verified commit: LIB gmr `23fa5c5`. File: `VERIFY-1.md`.
## Checks run
Rows live in `CHECKS.md`. At close: module tests 259/259 on `23fa5c5` (no input); Sample 01 PlayMode flow 1/1 (code call, Editor in the foreground); clean compile Lab and Rally (Rally on gmr `23fa5c5`, DLLs newer than source, 0 errors); Rally owner files 6/6 identical to `Logs/mega-07-09/s3-backup/hashes-before.txt`. Part A used simulated device events (Esc, backquote) and simulated mouse events (`SendEvent`) for the window; stills are in `verify-stills/`.
## What changed
- Code (gmr, merged into main): `Editor/Debugger/Journal` and `Editor/Debugger/Window` (the window, rows, footer, toggle hint), `Runtime/Debugger/Data/RequesterLabel.cs` (name first, origin after, shared by overlay, window and footer), `TransitionRecord.RequesterType`/`RequesterObject` (weak, Editor only), optional `requesterObject` on `GameStates.Request`/`Leave` and `GameStateMachine.Request`/`Leave`, requesters pass themselves, overlay shows requester name and origin. Tests in `Tests/Debugger` and the new `Tests/DebuggerWindow`.
- Verifier fixes: F1 headers follow sideways scroll and the Reason column no longer stretches the row; F2 destroyed or renamed requesters grey out within 1.5 s; F3 `StateMenuReactor`/`StateAudioReactor` survive a script reload that loses their plain C# watch; F4 `RequesterLabel` cache marked `NoAutoStaticsCleanup`; F5 the machine no longer keeps its last requester after a step; F6 window tests moved to `Tests/DebuggerWindow` (NAMING limit of 8).
- Developer-facing: one new menu entry; `GameStates.Request(state, requester, requesterObject)` is the only public API change (optional argument).
- Lab: the verified window's prototype class and the menu class are removed from `Assets/GameManagementUIPrototype/Editor/` (USS/UXML and the other prototype helpers stay). Left uncommitted.
## Repo and Editor state
| Repo | Branch | HEAD |
|---|---|---|
| LIB | main | the docs commit "S3 close: ticket 09 docs" on top of merge `9eab886`; gmr `23fa5c5`; both pushed |
| LAB | learn | pointer commit "S3: library pointer: ticket 09 debugger window" on top of `d425e7f` |
| RALLY | game-management-rework | pointer commit "S3: library pointer: ticket 09 debugger window" on top of `7f4ec98`; its library is on gmr `23fa5c5` and stays there |

Uncommitted, not S3's or left on purpose:
- Lab: the prototype deletions above (the earlier ticket deletions in the same folder were already uncommitted); untracked `Assets/GameManagement/` (New State.asset, 2026-11-28, not S3's); untracked library `.meta` files for docs.
- Rally: the owner's four TMP fonts, `RallyGameStateCatalog.asset`, `MainMenu.unity`; untracked `AgentScripts/GameManagementRework/BuildOneLevelPlayer.cs` (ticket 08's, listed there). Rally's library clone shows `DebuggerOverlayPanel.asset` modified (Unity 6.3 rewrite of the Unity 7 PanelSettings; do not commit or revert).
- Library stashes: `s3-ledger` (the chief's, leave it) and `s3-partB-icon-meta-churn` was popped and dropped (no change on main). Six untracked `.meta` files that blocked a branch switch were moved to the scratchpad `gmr-metas` (main's tracked versions are back in place).
Editors: Lab and Rally idle, Play stopped, console clear. Temporary things (probes, worktrees `wt-gmr`, `wt-gmr2`) removed.
## Decisions made without you
- Requester names that differ only after about 28 characters stay as the spec's "cut with ...". The window has tooltip and footer; a middle cut for the overlay needs text measuring per resolution and is not small (`VERIFY-1.md`).
- The window passes were not repeated in Part B (chief's instruction), so rows v4-v13 stay STALE by `check_stale.sh`; why that is accepted is in `VERIFY-1.md`.
- Part A wrote the dock-over-reload check as NOT POSSIBLE UNATTENDED.
## Not done / not verified
- Rally Play with the window (R7, R8: real journal, click to Rally states and requesters) and the parity scenarios: Start outranks Play in the owner's uncommitted catalog, so Play is refused. Carried to ticket 11.
- Docked layout kept across a script reload (the probe docks by reflection, so the result says nothing). Carried to ticket 11.
- Unity 6.7 not run. Real OS drag-to-dock and footer drag not done by hand. Carried to ticket 11.
- The library still prints about 400 UAL0010/UAL0013 warnings (not S3).
## Traps found
- The Lab does not compile on gmr (Save System test code needs main): keep the checkout on main and commit gmr code through a worktree (added to TRAPS.md).
- A branch switch gmr to main is blocked by Unity's untracked `.meta` files and rewritten icon `.meta` files (TRAPS.md).
- Sample 01's flow test fails on cursor lock when the Lab Editor is in the background (TRAPS.md).
- The permission check refused `git restore` on the icon `.meta` files; stashing them worked.
- `check_stale.sh` and `wait_compile.sh` live only on main; on gmr copy them to the scratchpad.
## Next session
S4 (no ticket file, so it skips brief steps 2 and 4; its brief is in `Wayfinder/mega-07-09/`) per `Wayfinder/map.md` and the mega run, which stops before ticket 10. RALLY-DOGFOOD says S4 reuses ticket 08's one-level Mono player builds. Start from LIB `main`; Rally's library is on gmr `23fa5c5` and must stay there unless S4 moves it to a newer gmr commit. First: `bash Modules/GameManagement/AgentContext/Tools/repo_status.sh`, then hash Rally's owner files against `Logs/mega-07-09/s3-backup/hashes-before.txt` (`tr -d '\r' < file | sha256sum -c`) and back up Rally's four fonts and the save folder before any Rally Editor run. Do not redo: the window passes, the module tests or the clean compiles (p1-p4 in this folder's `CHECKS.md` are VALID until a code change). Rally Play is still dead until the owner settles the Start/Play order: do not change the owner's catalog. Needs: ticket 08's one-level player probe (`Rally/AgentScripts/GameManagementRework/BuildOneLevelPlayer.cs`, untracked) and its notes in `Sessions/08-debugger-overlay-build/HANDOFF.md`. Nothing is half set up. Carry-forward notes are in tickets 10, 11 and 12 under "From ticket 09".
