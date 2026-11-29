# 11a workflow scenarios (written before anything runs)

Walked by tickets 11c2 (developer) and 11d (player). Each row: Id, steps, expected result, what would show a bug. A scenario counts only with a result in every step, written in the walker's `CHECKS.md` (`PASS`, `FAIL` or `NOT POSSIBLE UNATTENDED`); "partly" is not a result. Failure ids point to `FAILURE-SCENARIOS.md`: a scenario that walks one must say whether it hit it.

Key bindings used below are Sample 01's: Pause = Esc, gamepad Start, left Share/Select. Back = Backspace, gamepad East. Check the sample's input asset before the walk and write the real ones in the result.

## A. New project to first state (onboarding)

| Id | Steps | Expected | Bug looks like |
|---|---|---|---|
| W01 | New project with the library and no settings. Open Project Settings > Abstract Pixel > Game Management. | Page says "Not set up" and offers the setup window; no exception, no console warning. | Blank page, NRE, or "Create" that silently makes a package asset. |
| W02 | Open the onboarding window. Tick Main Menu, Pause, Game Over, Game Win. Menus: "Copy the library's menu" for all. Settings on, parents Main Menu and Pause. Input source: Project Wide Actions with none set. Run it. | A warning in the window or console says no project-wide actions are set; settings, catalog, 6 states and 5 menu prefabs are made; the result page lists them; one Undo reverts all. | Silent success with input source `None` or null; Undo leaves files. |
| W03 | Same as W02 with Chosen Asset and Sample 01's actions. Press Play. | Main Menu is the first state (or the page says how to make one), Pause key works in Play, the debugger shows the journal. | No first state and no hint; maps never enabled. |
| W04 | Same as W02 but "Use my own" for every menu, pointing at prefabs in `Assets/`. | Each prefab gets a `StateMenuReactor` set to its state; a prefab inside `Packages/` or already holding a reactor is skipped with a message that says what to do. | Prefab changed in a package; reactor set to the wrong state. |
| W05 | Run onboarding twice. | The second run adds nothing that exists; names that clash get a numbered file and a note. | Duplicate states in the catalog (F19 area). |
| W06 | Run onboarding, then force a failure (read-only folder or a file where the folder should be). | Everything made is removed; settings preload restored; message names the folder. | Half-made assets left. |
| W07 | Onboarding with the settings asset deleted but the catalog kept; and with the Lab's second settings asset present (F18). | The window uses the project's settings, or says which two assets clash. | Random asset picked. |
| W08 | Onboarding on a project where Pause was deleted but Settings is still ticked with Pause as parent (F19). | The window refuses or recreates Pause. | Settings with an empty parent. |
| W09 | After W02, press Play and walk: Main Menu > Play > Esc > Settings > Back > Esc. | Each key does one step; time, cursor, HUD, maps follow each state; no warning from the watchdog. | Double step (F11), stuck menu, watchdog warning. |
| W10 | After W02 in a scene with its own Play start (a `SceneStartRequester` for Play) and a Main Menu above it in the catalog (F01). | Entering a level from the menu ends in Play. | Level scene loads with no state, or Play refused until the player acts. |

## B. Adding, renaming, reordering, deleting states

| Id | Steps | Expected | Bug looks like |
|---|---|---|---|
| W11 | Settings page: New state... (main), name it, cancel the dialog, then do it again and accept. | Cancel leaves no folder or asset; accept lists the state and selects nothing unexpected. | Orphan asset or folder after cancel. |
| W12 | Add existing state via the menu for a state in `Assets/` and one in a package. | Listed; the page says where it ranks (check against a Request in Play, F16). | Rank opposite to what the page says. |
| W13 | Drag a state asset onto the list drop box; drag a sub-state; drag the same state twice. | Added once, duplicates refused or warned. | Two copies. |
| W14 | Reorder with the row handles: move Pause above Game Over, run Play, request both. | The page rank number and the Play result agree. | Rank text and runtime disagree. |
| W15 | Rename a state asset in the Project window with the page and inspector open. | Both refresh within a second; the debugger shows the new name. | Old name stays. |
| W16 | Delete a listed state asset. | Page shows an "empty slot" problem with the Remove fix; a sub-state of it shows "empty parent slot". Fix buttons work. Play does not throw. | NRE in page, silent null in catalog. |
| W17 | Click a fix twice quickly, and fix after undoing the reorder (F17). | No exception; the fix applies to the right row. | ArgumentOutOfRange or the wrong row removed. |
| W18 | Undo and Redo every edit above. | Page and inspector follow each step. | View out of step with the asset. |
| W19 | Edit the state inspector: effect sources (Own, Same as parent), execution delay, leave on scene change, input action list (add, remove, drag an action). | Values keep after reselect and after domain reload; Undo works. | Own value lost on switching source; value not saved. |
| W20 | A catalog of 100 states (generated), open the settings page and edit one state. | Page stays responsive (under about 200 ms per rebuild, measured), no growing memory (F21). | Visible stutter. |
| W21 | Settings in a package path (read-only). Try every edit. | Each edit refuses with the "create settings of your own" message; nothing changes. | A write to the package or a silent no-op. |
| W22 | Move the settings asset with the page's Move button, then Play and build. | References hold; asset still preloaded. | Settings not found in a build. |

## C. Sub-states and Back

| Id | Steps | Expected | Bug looks like |
|---|---|---|---|
| W23 | Pause is a sub-state of Play. In Play press Pause, press Pause again. | Pause opens over Play, then closes; Play stays active the whole time. | Play closed. |
| W24 | Settings has parents Main Menu and Pause. Open it from Main Menu, Back; open it from Pause, Back. | Back returns to the parent it came from, once per press. | Back goes to the wrong parent or two steps. |
| W25 | With Settings open over Pause, press the Pause key. | Documented result (Pause closes with Settings, or nothing); the same on every device. | Different results by device (F11). |
| W26 | Settings open, Back with `alsoLeave` = Pause. | Straight back to Play. | Stops at Pause. |
| W27 | Request Settings while Play is the top (no parent on top). | Refused; the journal says "Settings needs Main Menu or Pause on top" and the console message (F14) names the fix. | Silent refusal or opens anyway. |
| W28 | Close a parent while its sub-states are open. | Sub-states close first, one journal line each; menus hide in that order. | Menu stays shown. |
| W29 | Sub-state with "Same as parent" for every effect, opened over two different parents. | Effects follow each parent; the inspector table shows both. | Same values for both. |
| W30 | Sub-state listed as its own parent, parent loop, same parent twice, empty parent slot. | A Problems row for each, with the fix; the first two are errors. | No row. |
| W31 | Menu with `hideWhileCovered` on and off, covered and uncovered. | Hides and shows with the sub-state. | Wrong visibility after Back. |
| W32 | `GameStateAudioTrigger` with a looping sound on Pause, open Settings, Back (F12). | The loop's behaviour matches the doc. | Loop lost. |

## D. The twelve break-on-purpose cases (ticket 11c2)

Pass rule: the first place a developer looks (Problems row, inspector, console, debugger or watchdog) says what is wrong, where, and how to fix it, without reading code.

| Id | Case | Steps | Expected | Bug looks like |
|---|---|---|---|---|
| W33 | State not in the catalog | Request a state asset that is not listed. | Problems row "Not in the state list" with a fix; the refusal text says how to add it (F14). | Silence or a bare "not in catalog". |
| W34 | Sub-state with no parent | Make a state, set it as a sub-state, leave parents empty. | "Only empty parent slots" error. | No error; state can never open. |
| W35 | Parent below its sub-state | Reorder so the parent ranks below. | Not a problem for sub-states (no rank); documented. | A false warning. |
| W36 | Sub-state as its own parent | Add itself to Parents. | Error "lists itself as a parent". | No row. |
| W37 | Requester or reactor with no state | A requester or `StateMenuReactor` with the state empty. | A warning with the object name (requester has one; check reactors). | Silent nothing. |
| W38 | Input toggle with no action | `InputToggleRequester` with no action, and with an action reference whose action was removed (F10). | One warning naming the object. | NRE. |
| W39 | Input maps with no input source | A state lists input actions, settings input source `None`. | Problems row or watchdog message says to pick an input source. | Silent no-op. |
| W40 | Settings not in Preloaded Assets | Remove the asset from Preloaded Assets, build a Development player (or call `Find` without the Editor lookup). | Build step preloads it; a manual removal is re-added. | State requests ignored in a player. |
| W41 | State with time 0 and no way out | Time 0, no requester that can leave it. | A Problems row or a watchdog warning after 3 s saying nothing can leave it. | Soft-lock with no message. |
| W42 | Menu that never opens | Reactor content is its own object (F15), or the reactor is on an inactive object. | A clear message. | Nothing opens. |
| W43 | Wrong catalog order | Game Over below Pause. | Request of Game Over while Pause is open is refused with the "is higher" reason that names the fix. | Refusal with no fix. |
| W44 | Deleted state still referenced | A requester points at a deleted state asset. | Warning naming the requester at Play start. | Silent. |

## E. Sample 01 flows by key, gamepad and mouse

Run each flow three ways. Gamepad is simulated; real hardware goes to 11h.

| Id | Steps | Expected | Bug looks like |
|---|---|---|---|
| W45 | Open the sample scene. Play. | The first state is active; HUD, cursor, time, maps match the state; no warning. | Different from the README. |
| W46 | Pause by Esc, Start, Share. Resume by the same key and by the Resume button (mouse). | Pause menu shows after the delay if any; time 0; resume restores Play. | One device fails (the old Esc bug). |
| W47 | Settings from Pause (mouse and keys), Back by Backspace, East and the Back button. | Menu hides while covered and returns. | Pause menu stays under Settings. |
| W48 | Game Over by the sample's trigger; skip delay; wait the delay out. | Menu after the delay; Pause refused during it. | Pause accepted. |
| W49 | Game Win; Retry; Next. | Scene change leaves the state; Play returns on the new scene (F01). | No state after the change. |
| W50 | Spam Pause, Back and Retry for 5 s on each device. | Journal shows ordered refusals; no exception; time ends consistent. | Stuck at 0 or a hang (F04). |
| W51 | Press Pause during the loading of a scene and during a Game Over delay. | Refused or gated, per the sample's rules. | State opened while loading. |
| W52 | Switch between mouse and gamepad while paused and playing. | Cursor follows the rule; no watchdog warning. | Cursor wrong after switch. |
| W53 | Open the debugger overlay (key and gamepad action) in every state. | Overlay toggles even when maps are switched off; shows the stack and last refusal. | Cannot open when Player map is off. |
| W54 | Open the Debugger window from the menu; select rows; click a requester. | Rows, details and selection work; no NRE after a scene change or stop. | Stale rows after Stop. |

## F. Edit, Play, stop, edit; reload

| Id | Steps | Expected | Bug looks like |
|---|---|---|---|
| W55 | Domain reload off: Play, pause the game (time 0), Stop, Play again twice. | Each session starts clean: time 1, cursor and HUD from the first state, no leftover subscriptions (watch the journal for double entries). | Time 0 or old handlers at the start (F26). |
| W56 | Play, edit a state asset (effect, order), Stop, Play. | The new values are used. | Old values. |
| W57 | Script reload during Play (touch a script) while paused. | The overlay comes back; the machine either survives or the Editor tells the developer (F09). | Frozen game with no message. |
| W58 | Destroy the hidden driver in Play, request a delayed state (F07). | A message names the cause. | Soft-lock. |
| W59 | `GameStates.Use(customMachine)` with a delayed state (F08). | Works or says it needs a driver. | Delay never ends. |
| W60 | A `Changed` handler that throws; a `StateWatch` handler that throws (F02, F05). | Logged once; later requests still work; stack and effects agree. | Half-closed stack. |
| W61 | Remove BroAudio (F03). | One clear error naming the package; everything else compiles. | Missing-type errors across the project. |
| W62 | Development build and Release build of a test scene (no launch of release builds on the owner's machine: compile and check only the assembly list). | Dev has the debugger and watchdog, Release has neither unless opted in. | Debugger assembly in a release build. |

## G. Window sizes 480, 760 and 1200 px for every editor UI

Run each at all three widths with the largest realistic content (12 states, 40-character names).

| Id | UI | Steps | Expected | Bug looks like |
|---|---|---|---|---|
| W63 | Project Settings page | Open at each width; scroll; add and drag rows. | No clipped buttons, no overlap, no horizontal scroll. | Clipping or overlap. |
| W64 | Preferences pages (Game Management, Scenes) | Open at each width. | Text wraps; toggle visible. | Cut-off text. |
| W65 | State inspector (main state, sub-state with 2 parents) | Dock at each width. | Parent table fits columns. | Column overflow. |
| W66 | Onboarding window, every page | Resize live while on each page. | Layout reflows. | Wrong alignment after resize. |
| W67 | Debugger window | Each width, long state and requester names. | Names ellipsize; details footer readable. | Overlap. |
| W68 | Debugger overlay in Game view | Game view at 480, 760 and 1200 px wide. | Fits, stays readable, ignores clicks. | Off-screen content. |
| W69 | State field drawer, Problems rows | Each width. | Message wraps, fix button visible. | Button hidden. |

## Added by the 11a checker

| Id | Steps | Expected | Bug looks like |
|---|---|---|---|
| W70 | Rally shape (11f): boot, Start state from the menu scene, pick a level that has no `SceneStartRequester` (Rally levels 5 to 13) and one that has (2 to 4). Watch the journal and `GameStates.Top` for 3 s after the load screen. | Both end in Play (F01, F30). | No state after the load, or Play refused once and never retried. |
| W71 | Ticket 11c2 case 3 says a sub-state whose parent ranks below shows a Problems row; W35 says it must not. Run it and write which one the product does. | One agreed answer, written into `MESSAGES.md`. | The ticket and the table disagree and nobody decides. |
