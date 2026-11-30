# Stage 1b batch A progress (fix builder, rows 1 to 5)
- [x] 0 preflight, start-up reading (ctx 115k)
- [x] row 1 done ctx 115k->
- [x] row 2 done
- [x] row 3 done
- [x] row 4 done
- [x] row 5 done (not a defect) ctx 173k
- [x] checks, notes, commit c734a71 ctx ~185k

# Stage 1b batch B progress (rows 13, 6, 7, 8, 9-12)
- [x] row 13 done ctx 168k
- [x] rows 6, 7, 8 done
- [x] rows 9-12 text done (README, Setup rank note)
- [x] Setup last page still read
- [x] checks, notes, commit

## Handover (batch B, ctx ~250k)
- Done: rows 13 (code, tests, README, Setup text), 6, 7, 8, 9 to 12. Committed on library main.
- Next: (1) Row 13 real Esc proof (steps in BUILD-NOTES Known gaps). (2) Owner addition: format the Setup last page note card as a list, read stills narrow and normal. (3) Batch C.
- Uncommitted: none of mine. Editor idle, not in Play.

# Batch B2a progress (rows: Esc proof, Setup list, row 14 a+b)
- [x] row 1 Esc proof ctx 199k
- [x] row 2 Setup list, commit d8ba259 ctx 199k
- [ ] row 14 step (a)
- [ ] row 14 step (b)
- [x] row 14 step (a) committed 238c2ef ctx 246k

## Handover (B2a, ctx ~250k)
- Done: row 1 (Esc proof), row 2 (Setup list), row 14 step (a). All on library main.
- Next: row 14 step (b) only: (1) `IWatchdogWorld` new method for rules (each map in `MapsOn` enabled, each in `MapsOff` disabled; implement in `UnityWatchdogWorld` and test fake `FakeWatchdogWorld`), `GameWatchdog.ReadMaps` use it when `wanted.MapsOn/MapsOff` is not null, warning names the state and rule (`wanted.InputRuleText`). (2) `DebuggerSnapshot` line 71 (Input text), `Editor/Debugger/Journal/RowDetails.cs`, `ChangeLine.cs`, `Editor/Debugger/Window/DetailsFooter.cs`: print `InputRuleText` ("Pause: UI on, Player off"), keep the legacy wording for legacy states; add tests next to `RowDetailsTests`. Do NOT build the inspector, Problems row, Setup states or README (B2b).
- Open: none failing. Uncommitted of mine: none. Editor idle, not in Play.

# Batch B2b progress (fix builder; rows 14 b, c, d and 15)
- [x] step 0: ResetWarnings internal + test SetUp reset, commit 7534346 (merged 8dcb3b6)
- [x] row 14 step (b): watchdog + debugger text for map rules, commit b6c7df6 (merged cc37af3). ctx ~205k
- [x] row 14 step (c) code: two separate groups in the state inspector, Convert to map rules (Problems), commit 267ffe2 (merged af4d8aa). ctx 235k
- [ ] row 14 step (c) stills at 480/760/1200 px (Own, Project default, empty list, long map name, 12 maps), read them
- [ ] row 14 step (c) Setup creates states with working defaults
- [ ] row 14 step (d) README, GLOSSARY, NAMING words; one real key check in Play
- [ ] row 15 (several Toggle actions, "Leave with" list)

## Handover (B2b, ctx ~240k, stopped at the limit on a clean commit)
- **Commit method (important):** the orchestrator left docs dirty on main, so `git checkout game-management-rework` is refused. Use `scratchpad/codecommit.sh`-style: `git worktree add <tmp> game-management-rework`, copy the changed files in, commit there, remove the worktree, `git checkout -- <those paths>` (or `rm` for new files) in the main tree, then `git merge game-management-rework` on main. The script is the 25-line file `codecommit.sh` in the previous builder's scratchpad; rewrite it if gone. Revert `Samples/01 Minimal Game/States/Pause.asset` before every commit (Unity reserialises it during test runs; never commit it).
- **Done and green** (481 module EditMode tests pass, lint `--since 2f51582` 0 errors, Lab compile clean after step c):
  - Step b: `IWatchdogWorld.DescribeBrokenMapRules(on, off)` (null = kept), `GameWatchdog.ReadMapRules`, `DebuggerSnapshot.InputTextOf`, `RowDetails.ReadMapRules`, `ChangeLine.RuleText`, `DetailsFooter` rule line. Tests in `GameWatchdogTests`, `UnityWatchdogWorldTests`, `RowDetailsTests`.
  - Step c code: `Editor/Inspector/InputRules/` has `StateOpenCloseGroup` (group 1, section "Open or close this state with an input", holds Toggle with this action), `StateInputMapsPanel` (group 2 inside the Input effect: Project default / Own choice, asset line or Own field, notice when no asset, per-map Leave / On / Off rows, "not in this asset" rows with Remove), `StateInputMapRuleEditing` (SetSwitch with Undo, SwitchOf, IsLegacy, Convert). `StateInputActionList` is now only the legacy list, shown only for legacy states. `StateProblemsSection` has the "Convert to map rules" box (counts in Problems (n)). Switching Input to Own with an empty legacy list sets `UseInputMapRules = true` (else Own would switch every map off). Tests: `Tests/Editor/Inspector/StateInputMapRuleEditingTests.cs` (6).
- **Owner message mid-run (kept):** two separate boxes. One for anything that triggers the state (Toggle, Leave with); one for the input maps. Never one combined table. Row 15 goes into the first box only.
- **Next, in this order:**
  1. Stills (rule in FIX-LIST "UI rule"): open a state asset in the Inspector in the Lab, use `EditorProbe.cs` (`Open`, `Resize`, `Grab`; never `capture editor_window`); 480, 760, 1200 px; Own and Project default; an asset with no maps; a 40+ character map name; a 12-map asset. Read each still, fix clipping. Not yet looked at at all: the layout of `.si-map-rule` (name + 150 px choice, wraps) is unverified by eye.
  2. Setup: `Editor/Onboarding/Build` creates states; give them working defaults (Pause: Toggle with the pause action; Input effect Own with no rules is NOT wanted: use Project default asset and rules, Play: Player On / UI Off, menus the reverse, only where the asset has those maps). Setup page text for the input asset (`OnboardingInputPage`): "This is the input asset every state uses unless it picks its own." Last-page line about it.
  3. README (iron rule: Game Management never changes an input map the state did not list; the two groups), GLOSSARY and NAMING.md (Project default, Own, Leave/On/Off, "Open or close this state with an input"), then one real key check in Play (focus the Editor: `focus_unity_project.ps1 -Project Abstract_Pixel_Lab`, TRAPS.md).
  4. Known gap in step c: the over-each-parent table cell shows rule text ("UI on, Player off") through `StateEffectValues.RuleText`; not looked at on screen.
  5. Row 15: `StateSO.ToggleAction` (one `InputActionReference`) becomes a list (keep the old field with `FormerlySerializedAs`/migration so saved states keep it) plus a close-only "Leave with" list; both in `StateOpenCloseGroup`; request path `StateToggleInput`/`StateTogglePressLedger` (same refusals, one press ledger, no double fire); Setup: Pause Toggle (Esc, Start) + Leave with (Back), Settings Leave with (Back). Tests first, then a real key and a queued gamepad event in Play. README two lines: why the state, not three components.
- Open findings: none failing. Uncommitted of mine: none except this PROGRESS.md (committed next). Editor idle, not in Play.

# Batch B2c progress (fix builder; owner requests 1 to 4 and the stray test folder)
- [x] stray tests: they lived in `Tests/Editor/Inspector/Inspector/` (nested) and a copy in `Tests/Editor/Inspector/`; moved to `Tests/Inspector/` with their metas, one copy only. Commit 29a4ff6.
- [x] 1 group names "Open and close" / "Input maps" (README, GLOSSARY, NAMING, `StateOpenCloseGroup.GroupTitle`, `StateInputMapsPanel.GroupTitle`, test). 29a4ff6.
- [x] 2 closable help boxes: `Editor/Help/` (`HelpBoxPreferences`, `ClosableHelpBox`, `ShowHelpToggle`), tests in `Tests/Help/`. Used for the two input groups, the legacy list note, the "over each parent" note, two settings-page hints and the Setup Input page text. "Show help" switch: state inspector header row, settings page card 1, Setup Input page, and (owner asked, 2026-11-30) **Edit > Preferences > Abstract Pixel > Game Management** with a "Show closed help boxes again" button. b435d01, 3c49db5.
- [x] 3 row 15: `StateSO.ToggleActions` + `LeaveActions` lists; old `ToggleAction` kept hidden and moved into the list by `StateOpenCloseGroup.MoveOldAction` (Undo) and read by `StateInputActions.TogglesOf` at runtime. UI: `StateActionRowsList` (Add action, one row per action with Remove, empty list and empty row say so and name the fix). `StateToggleInput` handles both lists (moved with the ledgers to `Runtime/Requesters/KeyPresses/` for the 8-file lint rule).
- [x] 4 Toggle only leaves a state on top: `StateRequestRules.JudgeToggle`/`SendToggle`, `ToggleOutcome`. Shared by State Button (Toggle), Input Toggle Requester and the state's own list, so all three changed. A covered press logs one Console line (no journal row). One press is judged on the stack at the start (`StateToggleInput.ResolvePresses`). 13 new tests in `Tests/Requesters/StackedToggleKeyTests.cs`, README section "Which key does what when states are stacked". Commit 0968682.
- Checks: 508 module EditMode tests pass, lint `--since aede460` 0 errors, Lab compile clean (last run before the final handover commit).

## Handover (B2c, ctx ~245k)
**Not done (do first, owner request sent while I worked, 2026-11-30):**
1. **Indexing and foldouts in "Open and close".** Each of the two lists ("Toggle with these actions", "Leave with") needs: a **foldout arrow** so it can be closed (use `StateListPanel`, the same component-style panel as Parents, with the count field on the right and `viewDataKey`), and **numbered rows** (index pill joined to the field, like the Parents rows and UI-STYLE "Rows"; grey pill on a main state). Keep the per-row Remove button and Add action. Owner also said: "maybe I want only one of them to be editable": read it as each list opens and closes on its own, so one can stay open while the other is closed; ask nothing, do that.
2. **Sub-state styling.** When the state is a sub-state, the new lists and their number pills must use the teal sub-state colours (as `StateParentList` rows and `.si-substate` rules do in `StateInspector.uss`: pill `rgba(70,140,150,0.55)`, selected colours teal). Check the existing `.si-substate` selectors reach `.si-action-row`.
3. **Stills not taken yet** (`EditorProbe.cs` never `capture editor_window`): the "Open and close" group with several actions, a closed and an open help box, at 480, 760, 1200 px. A scratch probe is in the B2c session scratchpad (`GmStill.cs`: it makes `Assets/GmStillTemp/PauseStill.asset`, floats a second Inspector; the docked Inspector is 440 px and cannot be resized, so open a floating one by `ScriptableObject.CreateInstance(UnityEditor.InspectorWindow)`; find it by `position.width`; delete the temp asset after). Read every still, check narrow wrap of `.si-action-row` (field flex-basis 120 + Remove) and the amber empty-row line.
4. Duplicate action in a list, or the same action in Toggle and Leave: a Problems-style hint with a fix is not built (tests show runtime is safe: one press acts once).
5. For B2d (as the owner's task said): Setup defaults (Pause Toggle Esc + gamepad Start, Leave with Back + gamepad B/East), stills for Own/Project default, empty list, long map name, 12 maps, Setup state defaults, README for maps, real key check in Play (Esc, Start, Back, and the stacked case: Play key while Pause is open).
**Commit method notes:** `codecommit.sh` (copy in B2c scratchpad: `branch -f game-management-rework main`, worktree, copy paths, commit, merge). For a **folder**, pass the folder path (the script replaces it whole; deleted files vanish). Do not pass a path twice or a nested copy appears (this happened to `Editor/Help`, fixed in 0968682). Revert `Samples/01 Minimal Game/States/Pause.asset` before every commit. Editor idle, not in Play, no temp assets left in the Lab.

# Batch B2d progress (fix builder)
- [x] 1 foldout panels with count and numbered rows for both lists (`StateActionRowsList` is now a `StateListPanel`; `viewDataKey` `gm-state-<field>`); + and − footer above rows; per row Action line, Map line, Remove. Commits eb47bdd, a6bdd4c.
- [x] 2 sub-state teal pills: `.si-substate .si-action-row .si-rank`.
- [x] 3 duplicate hint with fix: `StateOpenCloseDuplicates` (Find, Fix with Undo) shown in the group as Problems-style boxes.
- [x] 4 stills read at 480 (several, empty, dup, help closed), 760 (one list closed), 1200 (sub-state teal, help closed). Fixed: USS has no `+` sibling selector (it broke the whole sheet), remove button alignment, per-row warning box with icon under the empty row, map shown under each action.
- [x] 5 Setup defaults: `OnboardingInputDefaults` (Pause Toggle with action named "Pause" and Leave with "Back"; Settings Leave with "Back"; Play Player On/UI Off; menus reverse; Project default; only maps/actions the asset has; a missing action adds a Skipped note on the last page). Setup input page line and last-page `OnboardingPlan.InputNote`. Commit 616b837.
- [x] owner requests mid-run: one help box per list; lists renamed **Toggle input actions** and **Leave State input actions** (UI, README, log texts, tests). Commit 7c5773d.
- Checks at the last commit: 525 module EditMode tests pass, lint `--since eee63f6` 0 errors, Lab compile clean.

## Handover (B2d, ctx ~257k)
**Not done:**
1. **Real key check in Play (step 6 end)** with the Editor focused (`focus_unity_project.ps1 -Project Abstract_Pixel_Lab`, TRAPS.md, `Tools/EscProof.cs.txt`): Esc opens and closes Pause, a queued gamepad Start does the same, Back leaves Settings, and the stacked case (a Play key while Pause is open leaves Play alone). Record it in CHECKS.md with evidence. Not run at all.
2. README: the iron rule line, the two groups and "Which key does what when states are stacked" already exist; check that the stacked example reads "Play key while Pause is open does nothing". GLOSSARY and NAMING carry the old word "Leave with" for the list: rename to "Leave State input actions" if wanted (UI title already changed).
3. Setup defaults assume the asset has actions named "Pause" and "Back". The Lab's `InputSystem_Actions` has neither (it has UI/Cancel), so Setup in the Lab adds two Skipped notes and no keys. Decide: add Pause/Back actions to the sample input asset, or accept the notes. Stills of Setup pages not taken.
4. Known gap: the "over each parent" cell shows rule text, never looked at on screen.
**Method notes:** commit with `/tmp/commit.sh`-style: revert `Samples/01 Minimal Game/States/Pause.asset`, `git add`/`git commit -- <paths>` on main, then `git branch -f game-management-rework main`. Unity only recompiles new test files while the Lab is in front (`wait_compile.sh` reports STALE otherwise): run the focus script and wait. Stills probe `GmStill2.cs` is in the B2d scratchpad only; temp assets are deleted. Editor idle, not in Play.

# Batch B2e progress (fix builder)
- [x] 1 Setup gap: Back falls back to UI/Cancel; button "Add a Pause action (Esc and gamepad Start) to <asset>" on the Input page and the last page (adds action in map GameManagement with Undo, fills the Pause state's Toggle on the last page); Skipped note one line. Commit c46eb34. ctx ~218k
- [x] 2 GLOSSARY / NAMING / README / code strings renamed to "Leave State input actions", "Toggle input actions"; README stacked example reads "a Play key while Pause is open does nothing". c46eb34
- [x] 3 "over each parent" cell looked at (480, 1200): fine
- [x] 4 Real key check in Play: all 4 PASS (CHECKS B2e-4 to B2e-7)
- Checks at c46eb34: 535 module EditMode tests pass, lint `--since 31011ad` 0 errors, Lab compile clean.

## Handover (B2e, ctx ~220k)
- BUILT. Done: everything in the task. Nothing left of the four steps.
- Not done / for the orchestrator: (1) `git branch -f game-management-rework main` was blocked by the permission classifier, so that branch is NOT moved; run it yourself if wanted. (2) `AgentContext/DECISIONS.md` has my rename of "Leave with" / "Toggle with this action" mixed into your own uncommitted edits, so I did not commit it; commit it with yours. (3) Lab `InputSystem_Actions` still has no Pause action by design; a real Setup run in the Lab shows the button. (4) The Setup Input page only appears when the project has no settings, so in the Lab the button is seen on the last page only through the stills probe.
- Commit method used: `git add -- <paths>`, `git commit` on library main. Pause.asset was never dirty.

# Batch C progress (fix builder, 13-1bC)
- [x] GmBreakTest made (copy of GmStrangerTest without Library/LocalPackages; manifest points `file:` at the Lab library; Unity 6000.7.0b4). Needs a manifest WITHOUT a BOM (PowerShell Set-Content -Encoding utf8 breaks it).
- [x] Cases 1, 2, 4, 5, 6, 8, 11 read; texts in MESSAGES.md. Fixes: Console warning for setup-mistake refusals (`SetupMistakeWarnings`), `RefusalText.NoSettings/RequesterHasNoState/ReactorHasNoState`, `StateWatch(owner)`. Tests: `Tests/GmBreakTest/BreakCaseConsoleTests.cs`.
- [ ] Cases 7, 9, 10, 12 not finished; API check not started; the 12 cases as tests only partly (see Handover).

## Handover (batch C, ctx ~230k)
- **Tool tricks:** `unity command script eval --file x.cs` runs C# in the open Editor (works in Play too). Internal types: use reflection (`--internals true` did not help). In GmBreakTest `AssetDatabase.FindAssets("t:GameManagementSettings")` also finds the package sample's settings first: use `GameManagementSettingsSource.Find()`. Focus the Lab with `ProjectRallyShift/AgentScripts/Tools/focus_unity_project.ps1 -Project Abstract_Pixel_Lab` (the copy under the Lab does not exist), wait ~45 s, or new test files are not compiled.
- **Next, in order:** (1) case 7: add a Problems row (`StateProblemKind`, `StateInputProblems`) for a state with input map rules whose asset is null (Project default with settings source None, or Own with no asset); fix button opens the Game Management settings page (no automatic fix); tests in `Tests/GmBreakTest`. (2) case 12: delete a state asset still in the catalog and referenced by a requester: make the "Rank N ... is empty" text say a deleted asset also looks like this; check Console text. (3) case 9: state with time 0 and no way to leave: look at `GameWatchdog` and decide (a Problems warning when a state has time scale 0 and neither Toggle nor Leave actions, or a watchdog line after N real seconds); case 10: menu that never opens (State Menu with no content assigned is silent: warn in `StateMenuReactor.Awake`). (4) API check from 11c2 must-have 1+2: from README only, write the smallest flow in GmBreakTest (Request, Leave, Top, Changed) and write `API-CHECK.md`. (5) Finish MESSAGES.md (rows 7, 9, 10, 12), add a PASS/FIXED test per remaining case, README line about what Console warnings mean.
- **Done and green:** see the commit line below (tests and lint run before commit). Open findings: none failing.
- **Uncommitted of mine:** none after the commit. GmBreakTest Editor may still be open (6.7): close it at the end and delete the folder only when the ticket says (11c2: delete at the end; the stranger project stays).
- **Commit:** 4a88ded (library main). 541 module EditMode tests pass, lint --since f1bc950 0 errors, Lab compile clean. After a new test file, run `unity command script recompile` (the focus trick alone left the test dll stale).

## Handover (batch C2, ctx ~150k)
- BUILT. Cases 7, 9, 10, 12 done (commit 2c572b9: Problems rows `NoInputAsset` and `TimeStopsForever` in `Editor/Problems/Finders/`, State Menu with no content warns, empty-slot text says a deleted asset looks like this). MESSAGES.md rows finished, tests in `Tests/GmBreakTest/BreakCaseProblemTests.cs`, README line on the Console lines.
- API check done: `API-CHECK.md`; README now has the namespace, a 20-line flow sample and the Entered/Applied/Left meaning. Big items left for the orchestrator: `Request`/`Leave` return void (no way to see a refusal), no "leave top".
- Checks: 547 module EditMode tests pass, lint `--since 710f890` 0 errors, Lab compile clean.
- GmBreakTest left in place (has `Assets/ApiCheck/ApiCheckFlow.cs`, Editor still open, Play stopped). Not deleted.
- Not done: Problems row for case 9 is a warning only (a menu button can leave the state; the watchdog cannot see intent). Unity asked to reload Minimal Game.unity once after I reverted it; I pressed Enter on that dialog.
