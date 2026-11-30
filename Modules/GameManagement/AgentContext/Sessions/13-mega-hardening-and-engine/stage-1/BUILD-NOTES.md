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
