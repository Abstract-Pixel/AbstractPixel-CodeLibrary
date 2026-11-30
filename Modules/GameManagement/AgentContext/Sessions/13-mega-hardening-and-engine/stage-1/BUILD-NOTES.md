START-READ: 94515 (batch B2a builder)
START-READ: 114905
# Stage 1b batch A build notes (rows 1 to 5)

## Built (one answer per row)
- Row 1 D01, tool gap + README: `LaunchSceneReleaseReceiverHelpEditor` is now inside `#if ABSTRACTPIXEL_TIMELINE`; the SceneManagement Documentation editor asmdef got the same `com.unity.timeline` versionDefine as SceneScreens. Root `README.md` has a new "Packages your project needs" table (Input System, UGUI + TMP, Timeline, BroAudio, Addressables/Steam).
- Row 2 D10/D11, README + message: new "The pause key" section in the GameManagement README (make the action, find its sub-asset, add Input Toggle Requester, fill Action). The "no input action" warning now says how to fix it. No inspector change (a Problems box for it is not built: known gap).
- Row 3 D06, tool gap + README: `TextMeshProEssentials.AreMissing()` (Resources.Load of "TMP Settings"), `OnboardingPlan.TextMeshProWarning`; shown on the last Setup page when menus were made. README line in both READMEs.
- Row 4 D05, tool gap: last Setup page now always shows a "Still yours to do" card (`OnboardingPlan.StillYoursLines`: pause key, menus in scene, Scene Start Requester); "Nothing left" wording removed.
- Row 5 D22, NOT A DEFECT (inferred, not replayed): the stranger's `LevelController` resets the level (ball to start, all coins active) whenever Top leaves Win or Game Over. 8th coin -> Win; Win left -> Top = Play -> reset. So "ball at start, coins 8/8 active, Top = Play, no Game Over" is a win then restart, and a ball that wins never falls. The stranger logged no journal, so this is the only explanation the code allows; it cannot be proven from the logs.

## Commits (library)
- e369bbb on game-management-rework (code, tests); 1dd7293 on main (READMEs); c734a71 merge into main. Not pushed.

## My one check
Module EditMode tests in the Lab (Unity 7): 449/449 pass (two new: StillYoursLines, TextMeshProWarning). Lab compile clean before and after the merge. Lint: my files clean; one old error: `SceneManagement/Editor/Documentation/HelpEditors` has 9 scripts (I added none).

## Known gaps
- Setup last page and the TMP warning were not looked at in the window (no still taken) : UNVERIFIED by eye.
- The `#if ABSTRACTPIXEL_TIMELINE` guard was not tested by removing Timeline from a project (only compile with it present).
- Rally (Unity 6.3) not recompiled: Rally stays on 4b836e1 and does not yet have these commits.
- No Problems/inspector box for an empty Action field on Input Toggle Requester (only README + message).
- 9-script HelpEditors folder is an old lint error.

## Decisions made without you
- Timeline: guard code, not a package.json dependency (library keeps working without it; Timeline versions differ in Unity 6.3 and 7).
- README text goes on main only; code on gmr then merged.
- Tests were written together with the code (tiny string helpers), compile failure was the red step.

## Repo and editor state
Library main c734a71, clean except owner/orchestrator file `AgentContext/Wayfinder/ORCH-STATE.md` (modified before me, not mine) and untracked `.meta` files Unity wrote. Lab on `learn` with the owner's prototype files untouched. Editor idle, not in Play.

## Traps found
- `git worktree remove` needs `--force` here because of Unity metas; none new beyond TRAPS.md.

---
# Batch B (rows 13, 6, 7, 8, 9 to 12)
START-READ: 115k (same session start-up as batch A; row 13 started at ctx 126k)

## Built (one answer per row)
- Row 13 OWNER, API (owner decision 2026-11-30 replaced my first answer, a note): new `StateSO.ToggleAction` ("Toggle with this action", off by default, new field so no saved data moves). `StateToggleInput` (Runtime/Requesters/Shared) is started by `GameStateDriver.Drive` for every state of the catalog: a press waits for the end of the input update (so a Back requester can use it first), then sends the same Toggle request an Input Toggle Requester sends (`StateRequestRules.Perform`: same refusals, rank rules, journal, watchdog). `StateTogglePressLedger` makes one press one request when an Input Toggle Requester sits on the same key. `StateEffectResolver.MapsOf` adds the toggle actions' maps to every map list, so the key works in states that switch maps off (watchdog, debugger and sink all see the same list). A deleted action logs one warning naming the state. Inspector: field in the Input actions panel with the info note. README "The pause key" and the Setup last page now say the simple way.
- Row 6 D21, NOT A DEFECT: the text "NO ACTIVE BUTTON NAMED ..." is not in the library (Grep over all .cs and .md finds it only in the stranger report), it comes from the stranger's own click tool; the menu had not shown its button yet on the first frame in Play.
- Row 7 D18-20, message: Scene system "no settings asset" and SaveSystem "no config" are now one line of information (Debug.Log), not an error, with "if your game uses ..." wording. A save call without a config still logs its own error (GameProfileList). BroAudio line comes from the BroAudio package: README says remove the package if unused.
- Row 8 D04, one help sentence on the Setup Input page and in the Settings Input card (what None, Project-wide actions, Chosen asset mean).
- Rows 9 to 12 (text): 9 and 11 were already answered in batch A (root README 6.7 beta note and the `.meta` note). 10 not a defect: key events drop while the Editor has no focus; TRAPS.md already has the focus lesson (lines 36 to 47). 12: GM README spells out the rank and the Setup order; Setup last page has a rank card (`OnboardingPlan.RankNote`).

## Commits (library)
- b828afd on game-management-rework (code, tests, Setup text), merged into main; README and SaveSystem on main only (see git log). Not pushed.

## My one check
Module EditMode tests in the Lab (Unity 7): 453/453. SaveSystem tests 396 pass, 1 old failure (`SaveSystemDocsTests.GlossaryData_MatchesGlossaryMd`, stale glossary-data.js, not touched by me: NEW to KNOWN-FAILURES, listed). Scene StartUpRule tests pass. Lint on changed files: clean except old folder-size errors (SaveSystem/Runtime/Core 18, SceneManagement/Tests/Editor 34).
Setup last page looked at by eye (setup-last-page.png in this folder): all cards read well, TMP warning shows (the Lab really lacks TMP essentials).

## Known gaps
- Owner addition NOT DONE: format the Setup last page "Still yours to do" and TMP card as a short list (heading, one line per step, bold names, spacing) and read stills at narrow and normal width. Read UI-STYLE.md cards and text parts only. No logic needed.
- Row 13 NOT PROVEN with a real Esc key in Play (UNVERIFIED): both attempts had `appFocused=False` (Editor without keyboard focus), so no key reached the game. Proven by EditMode tests (6) and a Play diagnostic: Pause has the action, the action is enabled, the driver exists, one always-on map. NEXT: focus the Lab (see TRAPS focus lesson), set Pause `Toggle with this action` to Menus/Pause in Sample 01, disable the PauseKey object, press Esc twice, read Top and timeScale; then once with the PauseKey object on (must stay one toggle per press). Inspector field not looked at by eye.
- No Problems row for "action listed on a state but used by no requester".
- SaveSystem change exists on main only: gmr keeps save v1 for Rally, which has no such code path.
- Rally not recompiled with batch B (scene `StartUpRule` message changed only).

## Decisions made without you
- Row 13: owner chose a state-level setting. A separate field next to the list (not the list itself), because the list means "maps on while active"; same request path as the requester.
- Row 7: information, not silence, so a developer who does use the module still sees the hint.
- SaveSystem tests changed to expect the Log line (they asserted the old Error).

## Traps found
- `git checkout` of a scene file that the Lab has open raises a "modified externally" dialog that blocks `unity command`; dismiss it before running tests.
- Counting "Failed  " in test output also matches test names ending in "Failed".

---
# Batch B2a (Esc proof, Setup list, row 14 step a)
START-READ: 94515

## Built
- Row 1: REAL Esc in Play proven (CHECKS B2a-1, B2a-2): state setting only, and with the PauseKey object on, one press = one toggle. Needs a refocus before each press (TRAPS entry, `Tools/EscProof.cs.txt`).
- Row 2: Setup last page: numbered steps (`OnboardingStep`), 10 px between boxes, yellow circle "!" icon on every warning (`OnboardingWarningRow`, also the Ready page), TMP card as two numbered steps. Stills `setup-b2a-700.png`, `setup-b2a-400.png`.
- Row 14 step (a): `InputMapRule/InputMapSwitch/InputAssetChoice/InputMapRuleResolver` in `Runtime/Machine/InputRules/`; `StateEffectSettings` got `UseInputMapRules`, `InputAssetChoice`, `OwnInputAsset`, `InputMapRules`; `GameEffects` got `MapsOn`, `MapsOff`, `InputRuleText`; the sink enables/disables the maps itself (no `IInputSource` change, custom sources compile as before); `InputSourceFactory.ProjectAssetOf`. 10 new tests, 468/468 pass. GLOSSARY and NAMING written first.

## Commits (library, not pushed)
b89490b + d8ba259 (row 2), 49c6478 (docs), f114d20 + 238c2ef (row 14 a) on main.

## Known gaps
- Row 14 step (b) NOT DONE (watchdog check and text, debugger overlay/window/journal text). Next builder, see PROGRESS.md Handover.
- Not looked at: nothing visible changed in step (a). Rally state copy test not run (B2b step d).

## Decisions made without you
- A state uses the new rules only when `UseInputMapRules` is on (or it already has rules). Everything else, including "Own with an empty legacy list" (all maps off), keeps the old behaviour so Rally's assets read the same. The inspector (B2b) sets the switch when the developer uses the new group.
- The sink needs no input source for rules: it acts on the maps directly. The project-wide source stays only for the legacy list.
- Toggle-key maps (`StateToggleInput.AlwaysOnMaps`) are added to MapsOn and removed from MapsOff.
- Row 2: reused the Ready page warning style by making one shared `OnboardingWarningRow`.

## Repo and editor state
Library main 238c2ef + docs commit pending below; uncommitted: ORCH-STATE.md, DECISIONS.md, ticket 13 file (others', not mine), untracked Unity `.meta`. Editor idle, not in Play. Lab files untouched.

## Traps found
- Esc proof needs a refocus loop (TRAPS). A Play test that sets a state field in memory can leak onto the asset on disk (`Pause.asset`): I reverted it with git checkout.
