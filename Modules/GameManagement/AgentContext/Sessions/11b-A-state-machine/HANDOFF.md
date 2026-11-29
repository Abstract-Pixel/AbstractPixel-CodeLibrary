# 11b-A handoff
## Result
Stage A of the 11b mega ticket is built and checked. All 12 rows are FIXED (F01, F02, F04, F05, F07, F08, F09, F12, F13, F14, F15, F30). Checker verdict PASS (part A and part B). The Rally font check (CHECKS c13) FAILED: three owner TMP font assets in Rally were rewritten by Unity and no byte copy existed. Stage A is not committed here: the orchestrator commits the hand-off. Nothing was pushed by this session.

## Verification
- VERDICT: PASS (`VERIFY-1.md`). Part A (7 passes, then close) and part B (code review, Rally compile, on-screen checks, close).
- Verified commit: library branch `game-management-rework` 11724bc (merged into `main` as d43be6a). Later docs-only commits on `main`: cee8034 (glossary line), 2f35d4d (checker close). Code is identical to 11724bc.
- Full module suite: 329 of 329 (293 before, 36 new). Lint `--since f48c739`: 0 findings. Lab and Rally compile clean (Rally on `game-management-rework`, not `main`).
- Files: `Sessions/11b-A-state-machine/` BUILD-NOTES.md, CHECKS.md, VERIFY-1.md, BUG-LIST.md, PROGRESS.md, PROGRESS-CHECK.md, HANDOFF-FACTS.md, HANDOFF.md (this file). Code under `Modules/GameManagement/Runtime`, `Tests`, plus `GLOSSARY.md`.

## Checks run
`CHECKS.md`: 19 rows (t1 to t6, c1 to c13).

| Result | Count | Rows |
|---|---|---|
| PASS | 17 | t1 to t6, c1, c2, c3, c4, c6, c7, c8, c9, c10, c11, c12 |
| FAIL | 1 | c13 (Rally owner font assets rewritten, see Not done) |
| UNVERIFIED | 1 | c5 (F30 in Rally, carried to 11f) |

- Input: c1 and c11 used real keys (Esc, Backspace, queued through EditorProbe) in Sample 01; Play and Settings were requested by code. c3 is a real script reload (not key input). c2, c6 and c10 were code calls in Play. Everything else is code calls or file checks. Settings opened from Pause by a real click was NOT done.
- Gate notes from the orchestrator: c4 and c7 show STALE only because part B made three classes internal after they ran. Part B reran 329 of 329, the Lab and Rally compiles and a real-key pass (c11) after that edit.

## What changed
- Code (library, branch `game-management-rework`, merged to `main`): 879443c (F01, F02, F04, F05, F14), 277833c (F07, F08, F09, F12, F13, F15, F30), 8c6dc0e (F09 message, from the real reload check), d115631 (step kind in its own file, for lint), 988dc5f (F30 ordering fix, found in Play), 11724bc (part B: three classes made internal, machine remark and glossary say "pending request").
- Developer-facing effects:
  - A throwing `Changed` or `Applied` handler is logged once and no longer breaks the stack, queue or other handlers.
  - A throwing effect step is logged, other steps run, and the next request re-sends every effect.
  - A `Changed` handler that loops is stopped at 200 steps per call (`GameStateMachine.MaxStepsPerCall`), with one error and a cleared queue.
  - A refused Play request (higher main state active) is kept and tried again when that state leaves.
  - `GameStates` makes a new driver when the old one was destroyed, and drives machines given to `Use`.
  - A script reload during Play is noticed; one warning says the stack was lost and how to continue.
  - `UseInputSource` before the machine exists is kept.
  - `SceneStartRequester` has "Fire On Every Scene Change" (off by default).
  - Menu and HUD reactors never switch off their own object; a self-content reactor logs one warning.
  - A loop belongs to the state that started it.
  - Refusal messages name the place to fix them.
- Assets: none.

## Repo and editor state
| Repo | Branch | HEAD | State |
|---|---|---|---|
| Library | main | 2f35d4d | Ahead of `origin/main`, not pushed (push was denied earlier by the classifier). Working tree has the orchestrator's docs (`WORKFLOW-INBOX.md`, `BRIEF.md`, `ORCH-STATE.md`, `map.md`, tickets 11a and 11b, plus the 11f and 11g carries from this hand-off). Untracked `.meta` files for session folders: not mine, left. |
| Lab | learn | abb7d6e (as read by repo_status) | Library pointer modified (owner decision: not recorded whether to move it to the library's current HEAD). `ProjectSettings.asset` shows M (CRLF only). Owner's prototype deletions in `Assets/GameManagementUIPrototype/Editor/` and untracked `Assets/GameManagement/` and `Assets/GameManagement.meta` (owner's settings asset): left alone. |
| Rally | game-management-rework | de6ce5477 | Library clone is on 11724bc (detached), so the pointer shows modified. Owner files modified: `MainMenu.unity`, `RallyGameStateCatalog.asset`, `ProjectRallyShift.slnx`, `TWOFOLD uncomplete DeSigN SDF.asset`, `Exo2-Bold SDF.asset`, `Exo2-Regular SDF.asset`, `Exo2-Black SDF.asset`. Untracked `AgentScripts/GameManagementRework/BuildOneLevelPlayer.cs`. Whether the three fonts were already modified before this stage is not recorded. |

Editors: Lab Play stopped, compiled. Rally Editor open on level 2, Play not used. `GameManagment.prefab` was restored to its committed text after each Rally compile (see Traps).

## Decisions made without you
- F01 mechanism (option one): the machine keeps a refused request in `PendingRequests`, one per requester (a newer one replaces the older), and retries it when its blocking main state is gone. Only refusals caused by a higher main state are kept; sub-state, delay and catalog refusals are not. Why in the machine: any requester gets the fix, and it works whatever the order of scene change and `Start()`.
- F09: the stack is NOT restored after a script reload. `GameStateReloadRecovery` sets the world to what an empty stack wants and logs one warning. A full restore is a new ticket if the owner wants it.
- F02: one log per throwing handler per call.
- F04: bound 200 steps per call.
- F05: the machine logs one error and still records Applied and raises `Applied`, so menus open.
- F08: a machine given to `Use` with a custom sink is driven (tick, scene leave), but its time ease is not stepped.
- F30 ordering fix (found in Play, not by the builder): with the option on, the requester asks one frame after the scene change, so the driver's scene-change leave has run first.
- Two debugger tests now compare the new text through `RefusalText.NeedsParentOnTop`.
- Low rows F22 (spam, for the owner), F23 (area 1), F26 (area 4, note for 11e) stay OPEN as the ticket says.

## Not done / not verified
| Item | Reason | Where carried |
|---|---|---|
| c5: F30 in Rally (set the option on Rally's boot-prefab requester) | Rally change belongs to 11f; this stage did not make it | 11f, "From ticket 11b-A" (exact change and check written there) |
| c13 FAIL: Rally fonts `TWOFOLD uncomplete DeSigN SDF.asset`, `Exo2-Bold SDF.asset`, `Exo2-Regular SDF.asset` rewritten by Unity on the clone move to 11724bc | No byte copy existed before the move; cannot be restored from this session. Owner decides whether the old content matters | `BUG-LIST.md` (owner note); 11f and 11g "From ticket 11b-A" (back up before moving the clone again) |
| F12 trigger wiring (`GameStateAudioTrigger` playing a loop with BroAudio) | Needs BroAudio playing; EditMode cannot. Loop rules are tested through `StateLoopBook` only | Not recorded in a ticket. 11b-C (BroAudio stage) is the natural home |
| Settings opened from Pause by a real click | Not done in c1 or c11 (keys only) | Not recorded in a ticket; 11h (owner walk) or 11d (player walk) |
| Debugger overlay shows long refusal text cut with "..." | Seen in c10, not fixed | 11e and 11h (`BUG-LIST.md`) |
| F30 ordering fix has no automatic test (coroutines do not run in EditMode) | Proven in Play only (c6) | `BUG-LIST.md`; for 11d or 11g to pick up as a PlayMode test |
| Library push | Not done; push was denied earlier | Owner or orchestrator |

## Traps found
- Rally's Editor rewrites `GameManagment.prefab` on every compile: it adds `fireOnEverySceneChange: 0` and a new `UniqueId`. The builder restored the committed text each time. The owner's old UniqueId is gone (hash e494da55 before the first compile); churn only as far as known.
- Rally's Editor rewrites TMP font assets when the library clone moves. Back them up first (see Not done).
- The first full-suite run after the stubs hung the Lab Editor for 10 minutes (F04 endless loop). With F04's bound removed, the F04 test never ends. Run F04 tests with `unity command test cancel` ready.
- `unity command test run` must start after the compile ends, or `status` stays `running`.
- Queued keys need the Editor focused right before them; chain focus and key in one loop, or keys hit the Claude window.
- `git stash push` needs `-u` for new files before merging the same files from a branch.
- Rally must stay on `game-management-rework`: `main` (cee8034) does not compile in Rally (Save System types missing).
- F09 with No State Time Scale = Keep Last: time stays at 0 after a reload and the watchdog warns. The message says so.
- Owner's untracked Lab asset `Assets/GameManagement/GameManagementSettings.asset` is still present (ticket 10 trap).

## Next session
- Next ticket per `Wayfinder/map.md`: 11b-B (`tickets/11b-B-input-settings.md`, 9 rows, blocked by 11b-A, now done). Stage B has its own builder and verifier, run in order. Read its file first.
- Read first for 11b-B: `Sessions/11b-A-state-machine/BUILD-NOTES.md` (known gaps and decisions), `VERIFY-1.md` (open items), `HANDOFF-FACTS.md` (F01 mechanism, F09 decision, the Rally F30 change).
- Do not redo: the F01, F02, F04, F05, F07, F08, F13 failing-first checks; the 329 of 329 suite; the Lab and Rally compiles; the Sample 01 key pass. All hold until the next code change.
- Before any Rally clone move: back up the owner's three fonts (see Not done).
- Owner or orchestrator decisions still open: push the library `main` (ahead, not pushed); move the Lab library pointer to the library HEAD or leave it; keep or move the Lab's `Assets/GameManagement/GameManagementSettings.asset`; the Rally font loss (keep the loss or restore from another source).
- Nothing is committed from this hand-off. The orchestrator commits it.
