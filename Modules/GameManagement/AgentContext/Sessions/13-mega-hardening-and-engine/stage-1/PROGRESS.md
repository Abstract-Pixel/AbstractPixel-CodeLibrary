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
