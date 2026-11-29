# 11b hand-off (mega ticket 11b, stages A to D)

## Result
Mega ticket 11b is done. Stages A (12 rows), B (9 rows), C (1 row) and D (random tests) each passed their checks. Library `main` is 59efab9 and is pushed. Library `game-management-rework` is 44d1684 and is pushed. Module EditMode tests: 419 of 419 at close, 45 of them random-sequence tests. Lint on the changed files: 0 errors, 0 warnings. Nothing from this hand-off is committed.
- All 22 high and medium rows of the code read are FIXED in fact. The 8 low rows (F22 to F29) are OPEN, as the ticket says.
- The status column of `11a-code-read/FAILURE-SCENARIOS.md` is stale on 10 rows (see Verification). I did not edit that file.

## Verification
- Stage A: PASS (`11b-A-state-machine/VERIFY-1.md`). Verified commit 11724bc (main d43be6a). 329 of 329. The Rally font check failed (see Not done).
- Stage B: PASS (`11b-B-input-settings/VERIFY-1.md`). Verified commit 72825c7 (code 577ca71). 361 of 361. Six passes, including real keys in Sample 01 Play.
- Stage C: PASS (`11b-C-broaudio-package/VERIFY-1.md`). Verified commit 585f00d (code 7ea75e3). 374 of 374. Re-check closed bug B1.
- Stage D: PASS (`11b-D-random-tests/VERIFY-1.md`). Verified commit 59efab9 (code 44d1684). 419 of 419. Four one-line breaks in the real machine were each caught. A hole in rule (d) was found and fixed in the tests.
- FAILURE-SCENARIOS status column, checked against the stage hand-offs: F03 reads PARTLY FIXED (should read FIXED: B1 closed). F06, F10, F11, F16, F17, F18, F19, F20 and F21 read OPEN (should read FIXED: stage B). F01 to F05, F07 to F09, F12 to F15 and F30 read FIXED, correctly. F22 to F29 read OPEN, correctly.

## Checks run
- Stage A: 19 rows. PASS 17, FAIL 1 (c13, Rally fonts), UNVERIFIED 1 (c5, F30 in Rally).
- Stage B: 23 current rows. PASS 20, NOT POSSIBLE UNATTENDED 1 (k7, mouse), UNVERIFIED 2 (r4-copy-menu, r6-F17-editor). Older rows are replaced by newer ones.
- Stage C: 26 rows. PASS 24, NOT POSSIBLE UNATTENDED 1 (c9, volume), FAIL 1 (c14, Esc).
- Stage D: 17 rows (d1 to d17). All PASS at close (d15 rerun after one test nit). d1 to d14 showed STALE only because of that nit.
- Input: real queued keys in Sample 01 Play (A c1, c11; B k1 and b-keys; C c8 and c14). Everything else is code calls, batch compiles, file reads or PlayMode runs.

## What changed
Library code commits by stage (each merged to `main`):
- A: 879443c (F01, F02, F04, F05, F14); 277833c (F07, F08, F09, F12, F13, F15, F30); 8c6dc0e (F09 message); d115631 (step kind in its own file); 988dc5f (F30 ordering fix); 11724bc (three classes made internal).
- B: 75a495f, a7cce95, 887aabb, 81e86a2, 47918af, 7d2b827, 7950a01, 3a73a58 (fixes for F06, F10, F11 and F16 to F21; the stage B hand-off gives the map); 3f5908f (settings page split); 577ca71 (one-line unsubscribe fix, N1).
- C: 811be3c (F03: BroAudio trigger in its own assembly); 2c5b816 (B1 fix: constraint back, one Editor warning).
- D: a165d69 (random tests); 121cde1 (rule (d) hole fixed, `RandomStepKind` split out); 44d1684 (test nit).

What the developer sees differently:
- Throwing handlers and effect steps are logged once and no longer break the stack, queue or other handlers. A handler loop stops at 200 steps with one error.
- A Play request refused by a menu on top is kept and tried again when that menu leaves.
- Refusal messages name where to fix them. A script reload during Play gives one warning. A menu or HUD reactor whose content is its own object logs one warning.
- An input state whose only action references are deleted keeps its maps and logs one warning. An empty list still turns all maps off.
- Escape closes one step per press. "Add to list" appends at the lowest rank. A stale Problems fix logs one message and changes nothing.
- Two project settings assets: the preloaded one wins, and the settings page shows a warning row with a "Show other asset" button.
- The settings page keeps one watcher. Saves no longer add serialized objects at 100 states.
- Without BroAudio, the module and the project's own scripts compile. The trigger is skipped, and one Editor warning on a scene with the trigger names the package.
- Stage D changed tests only. No runtime change.

## Repo and editor state
| Repo | Branch | HEAD | State |
|---|---|---|---|
| Library | main | 59efab9 (= origin) | Untracked `.meta` files and session folders from earlier stages, and the orchestrator's `ORCH-STATE.md` (M). Not ours, left alone. |
| Library | game-management-rework | 44d1684 (= origin) | Same code as main. |
| Lab | learn | 185a033 | Library pointer modified (owner has not said whether to move it). Owner's prototype deletions in `Assets/GameManagementUIPrototype/Editor/`, and untracked `Assets/GameManagement/`. Left alone. |
| Rally | game-management-rework | de6ce5477 (Rally's own) | Library clone detached at 121cde1, so the pointer shows modified. Owner files equal their backup at `ActiveProjects/_gm-backups/rally-11bD` (checked in stage D). Keep Rally on this branch: `main` does not compile there. |

## Decisions made without you
- A: F01 by option one (the machine keeps a refused request per requester and retries it). F09: the stack is not restored after a script reload; one warning instead. F02: one log per throwing handler per call. F04: bound 200 steps. F05: log and keep going.
- B: F06 empty list = all maps off. F11 by a press ledger (`BackPressLedger`). F16 appends at the lowest rank. F18 ties by path order, warning only. F19 builder refuses. Row 4 (copied menu) decided not a bug.
- C: B1 fixed by option one (constraint back, silent skip), plus an Editor warning that was not in the ticket. The volume check was not run as written: the trigger sets no volume.
- D: rule (d) strengthened in the tests. Fixed seed 11042. Catalog of 10 states. No new machine bug, so no `RAND_` regression test and no new OPEN row.

## Not done / not verified
| Row | Reason | Carried to |
|---|---|---|
| A c5: F30 in Rally | Rally change belongs to ticket 11f | 11f |
| A c13 FAIL: Rally fonts `TWOFOLD uncomplete DeSigN SDF`, `Exo2-Bold SDF`, `Exo2-Regular SDF` | Unity rewrote them when the clone moved; no byte copy existed | Stage E, owner decides |
| B r4-copy-menu (UNVERIFIED) | Label stale after N1; the Play run passed; not rerun | Stage E, rerun |
| B r6-F17-editor (UNVERIFIED) | Needs real mouse presses in the Editor | Stage E, owner walk |
| B k7 (NOT POSSIBLE) | Mouse presses | Stage E, owner walk |
| C c9 (NOT POSSIBLE) | Needs a BroAudio sound and ears; ticket step is wrong | Stage E |
| C c14 (FAIL) | Third and fourth Esc did nothing in 3 runs; 4 of 4 in re-check with focus | Stage E |

UNVERIFIED APPENDED: 0. No hardening list for this module exists (searched `AgentContext`). The 3 UNVERIFIED rows are in the table above and in "For stage E".

## Traps found
- Rally's Editor rewrites `GameManagment.prefab` on every compile. Restore it from a copy after each compile.
- Rally's Editor rewrites TMP font assets when the clone moves. Back up owner files first.
- Keys need the Game view focused and held 40+ frames. Start each key run from a focused window.
- A `test run` started before the compile ends leaves `status` at running.
- Unity does not run `OnEnable`, coroutines or key `performed` events in EditMode.
- A merge with identical content changes file times. Wait for a compile before a Play check.
- Lint allows 8 scripts per folder. `Editor/Inspector` has 14 (stage E).

## Next session
- Next: stage E. The orchestrator writes its ticket from the table below.
- Do not redo: the 419 of 419 suite, the Lab compile at 59efab9, the Rally compile at 121cde1, the Sample 01 key runs, the owner-file hash checks. They hold until the next code change.
- Before any Rally clone move, back up the owner files in `_gm-backups/rally-11bD`.
- Owner decisions still open: Rally font loss, Lab library pointer, `Assets/GameManagement/`, `Assets/GameManagementUIPrototype` deletions, N4 wording ("Add to list" at lowest rank), the Settings test assembly change.

## For stage E
| Item | Source | What to do | Unattended? | Files likely touched |
|---|---|---|---|---|
| `Editor/Inspector` has 14 scripts (lint error, limit 8) | B hand-off; lint | Split into subfolders with `git mv` (keeps GUIDs) | Yes: moves and lint only | `Editor/Inspector/*.cs` and `.meta` |
| Rally warning CS0108, `StateInputActionList.panel` hides `VisualElement.panel` | B BUG-LIST N3 | Rename the field; check it is not serialized; recompile Rally | Yes | `Editor/Inspector/StateInputActionList.cs` |
| `StateProblem.cs` holds an enum and a class (lint warning) | B hand-off | Move the enum to its own file, or accept | Yes | `Editor/Problems/StateProblem.cs` |
| F22 `whenLeaves == goTo` re-enters the state | FAILURE-SCENARIOS | Owner picks: Problems row or no-op; add test | Partly: owner picks behaviour | `Runtime/Requesters/Shared/NextStateRule.cs`, `Editor/Problems` |
| F23 reactor `OnEnable` runs handler code | FAILURE-SCENARIOS | Defer `Sync` or catch; check in Lab Play | Yes (Play) | `Runtime/Reactors/StateWatch.cs` |
| F26 cursor reset at BeforeSceneLoad | FAILURE-SCENARIOS | Reset at SubsystemRegistration; Play twice, domain reload off | Yes (Lab Play) | `Runtime/State/GameCursorController.cs` |
| F28 overlay built every Play session | FAILURE-SCENARIOS | Build on first show | Partly: cost on Steam Deck not measurable here | `Runtime/Debugger/DebuggerOverlay.cs` |
| F29 turning "Sub-state" off clears parents silently | FAILURE-SCENARIOS | Add a short note; Undo stays | Yes | `Editor/Inspector/StateInspectorView.cs` |
| F24 failed build leaves debugger assets | FAILURE-SCENARIOS; C item 4 | Clean on any exit; test a failed and a cancelled build (ticket 11e) | Yes (batch build); cancel needs check | `Editor/Debugger/DebuggerBuildSteps.cs` |
| F25 overlay reads settings once | FAILURE-SCENARIOS; C item 5 | Re-read or warn; player build with late settings (11d or 11e) | Yes (batch player build) | `Runtime/Debugger/DebuggerOverlay.cs` |
| Esc third press did nothing (one-off or repeat) | C N1 (c14); B N5 | Play, Game view focused, 5+ Esc cycles, log each; if it repeats, check `BackPressLedger` and the deferred toggle (11d) | Yes if focus holds; a fix is a person's call | `BackPressLedger`, `InputToggleRequester` (find by grep) |
| `PendingRequests.SameRequester`: nameless refusals share one slot | A BUG-LIST | Key nameless requests uniquely, or warn; EditMode test | Yes | `Runtime/Machine/Steps/PendingRequests.cs` |
| Debugger window Reason column cut with "..." | A BUG-LIST; B c10 | Wrap or widen; check with stills (11e, eye check in 11h) | Yes for code; eye check no | `Editor/Debugger/Window/JournalRowView.cs`, `DetailsFooter.cs` |
| F30 ordering fix has no PlayMode test | A BUG-LIST | PlayMode test in its own test assembly (coroutines do not run in EditMode) | Yes (Lab Play, Lab in front) | new PlayMode test folder and asmdef |
| Settings PlayMode test errors without BroAudio (`SettingsSaveTests.cs` lines 75, 124) | C N2 | Give the Settings PlayMode test assembly the BroAudio constraint | Partly: other module, owner must confirm | `Modules/Settings/Tests/PlayMode/` |
| F12 BroAudio trigger wiring: loop stops when a sub-state opens, returns on close | A hand-off | PlayMode check of the loop handle (Lab has BroAudio); sound by ear stays with a person | Partly: handle yes, ear no | `Runtime/Audio/BroAudio/GameStateAudioTrigger.cs`, `Tests/Audio` |
| Volume check c9 (ticket step wrong: trigger sets no volume) | C item 1 | Owner rewrites step to "sound plays on open, stops on close"; listen with a BroAudio sound | No: ear, and no sound in the Lab | `tickets/11b-C-broaudio-package.md`, one BroAudio sound |
| r4-copy-menu rerun after N1 | B hand-off | Keyboard Play check of the copied Start menu | Yes (keys) | none |
| r6-F17-editor, k7 (mouse), F19 refusal box by eye, dragging a state on the 100-state page, gamepad, Settings opened from Pause by click, N4 wording | B and A hand-offs | Owner walk | No: real mouse, eyes, gamepad | 11h |
| A c5: F30 in Rally | A hand-off | Rally boot requester option | Partly: belongs to 11f | Rally `GameManagment.prefab` |
| Rally owner fonts rewritten (A c13) | A hand-off | Owner accepts loss or restores from elsewhere | No: owner decision | Rally font assets |
| `main` does not compile in Rally (SaveSystem sample test CS1503) | D build notes | Fix in SaveSystem, or keep Rally on the branch | No: owner decision, other module | SaveSystem sample test |
| FAILURE-SCENARIOS status column (F03, F06, F10, F11, F16 to F21) | This hand-off, Verification | Change 10 cells to FIXED | Yes (docs) | `11a-code-read/FAILURE-SCENARIOS.md` |
| F27 editor hook statics lack the marker | FAILURE-SCENARIOS | Ticket 11e decides | Yes | `Runtime/Debugger/DebuggerOverlay.cs`, `Runtime/Machine/Settings/GameManagementSettingsSource.cs` |
| Lab library pointer and owner files | A, B, C hand-offs | Owner decides | No: owner decision | Lab |
