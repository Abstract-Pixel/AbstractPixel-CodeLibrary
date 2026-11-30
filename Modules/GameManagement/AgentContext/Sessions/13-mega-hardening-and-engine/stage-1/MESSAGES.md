# MESSAGES: the 12 break cases (stage 1, batch C)

Scratch project: `GmBreakTest` (outside every repo, Unity 6000.7.0b4, library by `file:` path to the Lab's library).
Texts were read from the real library code running in that Editor (validator by reflection, requesters in Play mode).
Marks: PASS = a stranger can fix it from the text. FIXED = text or place was missing; fixed in the commit shown.
OPEN = found, not fixed yet (see PROGRESS.md Handover). NOT CHECKED = not run yet.

| # | Break | Place | Exact text | Mark |
|---|---|---|---|---|
| 1 | State not in the catalog | Inspector, Problems | `Not in the state list, so every request for it is refused.` [Add to list] | PASS |
| 1 | same, at run time | Console | `[Game management] 'Start Button' asked for Stranger, but Stranger is not in the state catalog. Add it to the state list in Project Settings > Abstract Pixel > Game Management.` Before the fix nothing reached the Console (only the debugger journal). | FIXED 13-1bC (BreakCaseConsoleTests.Case1) |
| 2 | Sub-state with an empty parent slot (a state with no parent at all is a main state, not a mistake) | Inspector, Problems | `Sub has only empty parent slots, so it can never open.` [Remove slot] | PASS |
| 3 | Sub-state whose parent ranks below it | none | Sub-states have no rank (GLOSSARY), so list order cannot be wrong. No message is needed. | PASS by design, not run in Play |
| 4 | Sub-state is its own parent | Inspector, Problems (error) | `Selfy lists itself as a parent, so it can never open.` [Remove parent] | PASS |
| 5 | Requester with no state (sent) | Console | before: `'X' has no state assigned, so its request was ignored. Assign a state in its inspector.` After: `[Game management] 'X' has no state assigned, so its request was ignored. Assign a state in its State field. For a State Button Requester, the state is the argument of the On Click event that calls it.` The old text was wrong for State Button Requester (it has no State field). | FIXED 13-1bC (Case5 tests) |
| 5 | Reactor (State Menu, State Audio) with no state | Console | before: nothing. After: `[Game management] 'Pause Menu' (StateMenuReactor) has no state assigned, so it never reacts. Assign a state in its State field.` | FIXED 13-1bC (Case5 menu test) |
| 5 | Request with `null` state straight to the machine | Console | `[Game management] 'Start Button' asked for no state, but no state was given. Pass a state to Request, or assign one in the requester's Inspector.` | FIXED 13-1bC (Case5) |
| 6 | Input Toggle Requester with no action | Console on enable | `[Game management] 'PauseKey' has no input action, so it never sends a request. Assign one in its Action field: drag an action (for example Pause) from your Input Actions asset in the Project window. See the README, "The pause key".` | PASS (seen in Play) |
| 7 | Input map rules set, no input source | Problems | no Problems row. Console at run time says `The state 'X' has input map rules, but no input asset to find the maps in. Set its input asset to Own and drag one in, or choose a project input asset in Setup.` Settings card has a warning only for Chosen asset with no asset. | OPEN (add a Problems row) |
| 8 | Settings not in Preloaded Assets | Settings page | `Builds can't read these settings yet: they aren't in Player Settings > Preloaded Assets.` [Fix now] | PASS |
| 8 | same, in a build | Console | before: `No GameManagementSettings asset found; state requests are ignored.` After: `[Game management] No Game Management settings were found, so every state request is ignored. In a build this usually means the settings asset is not in Player Settings > Preloaded Assets: open Project Settings > Abstract Pixel > Game Management and press Fix now, or press Create settings if the project has none.` | FIXED 13-1bC (Case8) |
| 9 | State with time 0 and no way to leave | Problems, watchdog | not checked | NOT CHECKED |
| 10 | Menu that never opens | Debugger, Problems | not checked (a State Menu with no state is silent, see case 5) | NOT CHECKED |
| 11 | Wrong catalog order (Play above Pause) | debugger | `Play is higher. Leave Play first, or move Pause above it in the state list in Project Settings > Abstract Pixel > Game Management.` Journal only on purpose: a rank refusal is normal play (test Case11). No Problems row for the order. | PASS (text) |
| 12 | Deleted state asset still referenced | Problems, Console | catalog slot: `Rank N in the state list is empty. It does nothing.` [Remove slot]; a requester then logs the case 5 text. Neither says the asset was deleted. | OPEN (check wording) |
