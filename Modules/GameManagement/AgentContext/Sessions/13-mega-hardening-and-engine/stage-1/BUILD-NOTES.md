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
- Row 13 OWNER, message + README (no code behaviour change): the Input actions list of a state only picks which action maps are ON while the state is active (`UnityEffectSink.ApplyInputMaps` -> `EnableOnly`); it never sends a request. So a key in the list cannot open or toggle the state, and a disabled PauseKey object means nothing can enter Pause. Now: `StateInputActionList.Note` shows as an info box in the list and in its tooltip, the `InputMaps` field tooltip says it, README "The pause key" step 4 says the Pause action must be in the Input actions of Play and Pause, GM README Setup bullet, Setup last page line. Wrong way not made impossible (an unused-action Problems row needs a scene scan: known gap).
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
- Row 13 not proven with a real key press in a roll-a-ball Play session (UNVERIFIED): the inspector note was not looked at by eye either; only the Setup page was. Esc toggle itself was proven earlier (11b-E 18 of 18).
- No Problems row for "action listed on a state but used by no requester".
- SaveSystem change exists on main only: gmr keeps save v1 for Rally, which has no such code path.
- Rally not recompiled with batch B (scene `StartUpRule` message changed only).

## Decisions made without you
- Row 13: explain loudly instead of making the list open the state. Reason: the list is "which maps are on", a state-by-state setting; making it also request the state would double what InputToggleRequester does and break the rank rules (the request could be refused).
- Row 7: information, not silence, so a developer who does use the module still sees the hint.
- SaveSystem tests changed to expect the Log line (they asserted the old Error).

## Traps found
- `git checkout` of a scene file that the Lab has open raises a "modified externally" dialog that blocks `unity command`; dismiss it before running tests.
- Counting "Failed  " in test output also matches test names ending in "Failed".
