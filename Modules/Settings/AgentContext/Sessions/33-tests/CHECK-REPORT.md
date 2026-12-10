# 33: Game Management onboarding EditMode tests — check report

Checker only, 2026-12-10. `../GmStrangerTest`, Unity 6000.7.0f1, library clone at `b3b722f5` plus this change copied in.
Suite: EditMode, assembly `AbstractPixel.GameManagement.Tests`, run with
`unity command --project-path <GmStrangerTest> test run --mode editor --filter AbstractPixel.GameManagement.Tests --filter-type Assembly`.

## Counts
| Run | Passed | Failed | Skipped |
|---|---|---|---|
| Before | 600 | 5 | 1 |
| After | 605 | 0 | 1 |

Settings EditMode (`AbstractPixel.Settings.Tests`, touched by the hook change): 313 passed, 0 failed.
Compile: 0 errors, 0 warnings (`unity recompile`). No `Assets/ZZ_*` test folder left behind.

## Causes (all five: the tests read what happens to be in the project's Assets; no code bug)
GmStrangerTest already has its own setup from earlier walks: `Assets/GameManagement/GameManagementSettings.asset`,
`Assets/GameManagement/Menus/Settings Menu.prefab` and `Assets/GameSettings/Settings Menu.prefab` (a Settings module copy
with a State Menu Reactor already on it).

1. **Four tests: the Settings screen hook reuses the project's Settings menu.**
   `OnboardingBuilder.MakeSettingsMenu` asks the Settings module (`ISettingsScreenMaker.MakeSettingsScreen`) for the
   Settings screen. By design it "makes the screen in the folder, or finds the one already made" anywhere in Assets
   (`GameCopyMaker.FindAnywhere`), so a project never gets a second copy. In GmStrangerTest it found the project's copy, so:
   - `CopiedMenus_KeepTheLibraryNamesAndPointAtTheirState`: no `Settings Menu.prefab` in the test folder ("was not copied").
   - `SettingsMenu_BackLeavesSettings`: same, so `Instantiate(null)`.
   - `UseMyOwn_WithAnInactiveRoot_SaysTheReactorCannotRun` and `UseMyOwn_WithAPrefabThatAlreadyHasAReactor_LeavesItAsItIs`:
     a second Skipped note, "'Settings Menu' already has a State Menu Reactor, so the Settings menu was left as it is"
     (expected 1, was 2).
   Also a hazard: if that project copy had no reactor, the test would have saved a State Menu Reactor into the game's real
   prefab, and TearDown would not undo it.
2. **`Find_PrefersTheProjectsSettingsOverAPackageSample`.** It cleared Preloaded Assets and expected the settings it made in
   `Assets/ZZ_OnboardingTest/Find/`. With nothing preloaded, `Find` picks the first project asset by path, and
   `Assets/GameManagement/...` sorts before `Assets/ZZ_...`, so the project's own settings won (correct behaviour).

## Fixes
- Tests now set up their own world. `SettingsScreenHook.SearchFolders` (GM Editor, internal; whole project by default)
  says where the setup looks for a Settings screen already made. `OnboardingBuilderTests` and `OnboardingMenuButtonTests`
  narrow it to their temporary folder in SetUp and put it back in TearDown, the same way the Settings tests already narrow
  `GameCopyMaker.SearchFolders`.
- To carry that through without any new assembly reference (the GM asmdef allowlist needs the owner's OK for one), the
  shared hook `ISettingsScreenMaker.MakeSettingsScreen(folder)` became `MakeSettingsScreen(folder, searchFolders)`, and
  `GameCopyMaker` got `Make(folder, searchFolders)` and `FindAnywhere(searchFolders)` overloads (the old ones call them
  with `SearchFolders`). The two Settings tests that call the hook pass `GameCopyMaker.SearchFolders`.
  Real use is unchanged: the builder passes `{ "Assets" }`, as before.
- `Find_PrefersTheProjectsSettingsOverAPackageSample` now preloads the package sample's settings first and the made ones
  second, and checks the made ones win (the rule its name states, with no dependence on other project assets). It then
  clears Preloaded Assets and checks a project asset still wins; which project asset wins is already tested in
  `SettingsAssetChoiceTests` (pure `Pick`).
- No test was deleted or loosened: every assertion of the four hook tests is unchanged.

## Decisions logged
- Interface change over an asmdef reference from GM tests to `AbstractPixel.Settings.Editor`: the allowlist says a new
  reference needs the owner's OK first; the interface change needs none and keeps GM and Settings apart.
- Lint (`lint_gm.sh`): my lines add nothing; the file stays at 400 lines. The 26 errors it still lists in these files are
  older (long test names, `TestFolder` const name, public test classes without `[Serializable]`).

## Bug list
B31-1: FIXED here. None open.
