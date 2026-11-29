# 11b-A build notes

## Built
Twelve rows of the 11a failure table, each with a test named by its row Id (36 new tests, `Tests/Machine`, `Tests/Unity`, `Tests/Audio`, `Tests/Reactors`, `Tests/Requesters`).
- Machine: one throwing `Changed` or `Applied` handler no longer breaks the stack, queue or other handlers (F02). A throwing effect step logs, the other steps run, `lastApplied` is cleared (F05). 200 steps per call, then one error and a cleared queue (F04). Refusals say where and how to fix (F14). A request refused by a higher main state is kept, one per requester, and tried again when that state is gone (F01).
- Driver: `GameStates` makes the driver again when it was destroyed and drives machines given to `Use` (F07, F08). A script reload is noticed and reset with one message (F09). `UseInputSource` before the machine exists is kept (F13).
- Others: `SceneStartRequester` option "Fire On Every Scene Change", off by default (F30). Menu and HUD reactors never switch off their own object (F15). A loop belongs to the state that started it (F12).

## Commits
Library branch `game-management-rework`: 879443c (F01 F02 F04 F05 F14), 277833c (F07 F08 F09 F12 F13 F15 F30), 8c6dc0e (F09 message fix from the real reload check), d115631 (enum file for lint). Merged into `main` as 34d262a, 6c2c8ec, 625073f. Nothing pushed. Rally's library clone is detached on d115631.

## My one check
`CHECKS.md`: tests 329 of 329, Lab and Rally compile clean, lint 0 findings, Sample 01 keys, driver destroyed in Play, real script reload in Play.

## Known gaps
- F04 failing-first was seen as an Editor hang, not as a failed assertion (CHECKS t2).
- F12: the audio trigger itself needs BroAudio playing, which EditMode cannot do. The loop rules are tested through `StateLoopBook`; the trigger wiring is read, not played.
- F09 with No State Time Scale = Keep Last: time stays at its old value after a reload (the message says so). A stuck Pause reload needs a new request.
- Debugger overlay shows the longer refusal text on one line; not looked at on screen (11e/11h).
- F30 in Rally is not done here (11f), see HANDOFF-FACTS.md.

## Decisions made without you
- F02: one log per throwing handler per call (not per record), so a handler that throws on every Left logs once.
- F04: bound 200 steps (`GameStateMachine.MaxStepsPerCall`).
- F01: kept requests are only those refused because a higher main state is active; sub-state, delay and catalog refusals are not kept. Key = requester object, else requester name.
- F05: the machine logs one error and still records Applied and raises `Applied`, so menus open.
- F08: a machine given to `Use` with a custom sink is driven (tick, scene leave) but its time ease is not stepped.
- Two debugger tests compared the old refusal text; they now compare with `RefusalText.NeedsParentOnTop` (same format check, new text).

## Repo and editor state
Output of `repo_status.sh` after the last commit:
- LAB `learn` abb7d6e: ` M LocalPackages/AbstractPixelLibrary` (pointer, owner decision), ` M ProjectSettings/ProjectSettings.asset` (CRLF only), `?? Assets/GameManagement/` and the prototype deletions (owner's).
- LIB `main` 625073f: modified docs of the orchestrator (`BRIEF.md`, `ORCH-STATE.md`, `map.md`, tickets 11a/11b), untracked ticket files 11b-A to D, `Modules/Settings/AgentContext/`: not mine, left. `FAILURE-SCENARIOS.md` is mine (rows marked FIXED), committed with these notes.
- RALLY `game-management-rework` de6ce5477: the owner's files, as before. Library clone detached on d115631 and `DebuggerOverlayPanel.asset` dirty (known).
- Lab Editor ready, Play stopped. Rally Editor open on level 2, Play not used.
- Scratchpad worktree of `game-management-rework` removed.

## Traps found
- Rally's Editor rewrites `GameManagment.prefab` on every compile: it adds `fireOnEverySceneChange: 0` and a new `UniqueId`. I put it back to the committed content each time. Its content before my compile was not HEAD (unknown UniqueId, hash e494da55), so the owner's old UniqueId is gone; it was churn only as far as I can tell.
- The first full-suite run after the stubs hung the Lab Editor for 10 minutes (F04 endless loop); the Editor restarted.
- `unity command test run` needs the run started after the compile ends, or `status` stays `running`.
- The Editor must be focused right before queued keys; chain focus and key in the same loop, as keys sent a few seconds later hit the Claude window.
- `git stash push` needs `-u` for new files before merging the same files from the branch.
