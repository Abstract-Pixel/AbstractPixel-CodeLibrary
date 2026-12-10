# 34 build progress

Start size: 0k at start; 176k after reading (big reads: AutoSpatialNavigation parts, prefab dumps, Settings menu-check code).

- Row 1 scroll lists in AutoSpatialNavigation: DONE, TEST 11 new tests pass (6.7). ctx 221k
- Row 2 Settings template: prefab switched + TabController done; PLAY NOT RUN (context). ctx 221k
- Row 3 Rally: NOT STARTED
- Row 4 delete old script: NOT STARTED (kept until Rally is switched, as the ticket orders)
- Row 5 compile: 6.7 clean (only old warning Sample08Buttons CS0414). 6.3 not run.

## Handover
Done: library commit f344e209 (pushed nowhere). SettingsStrangerTest library clone fast-forwarded to it and compiled.
Tests on 6.7: Core 40/40, Settings 311/311 (2 tests about the retired `OlderOnly` state removed with it).

Next row: Row 2 PLAY in ../SettingsStrangerTest (6000.7.0f1, Editor open, CLI is the new `unity command <group> <name>`
form: `editor status`, `editor invoke_menu --path "Assets/Refresh"`, `test run --filter <asm> --filter-type Assembly`).
Open the Settings menu, longest tab (Graphics or Display), Input System test gamepad: Down from the tab button walks
every Row to the last (list must scroll each time), Down from the last goes to Back, Up walks back and leaves the top
Row to the SHOWN tab button. Same with keyboard arrows. Watch for focus stuck on a hidden Row.

Then Row 3, Rally (6.3 Editor open, ProjectRallyShift). Rally's library clone is separate: fetch from the Lab clone
(`git fetch <Lab>/LocalPackages/AbstractPixelLibrary main` + `merge --ff-only`); it has unrelated dirty files, leave them.
Per file (old script GUID 2a3f66fc5e1347047b21189488ffa4dd; new AutoSpatialNavigation GUID d212e5dcfdf23af469dfe4e2b979a509):
- `LevelSelectionScene.unity`: old script on Stage1..5Buttons (loop 1), no parent menu script. Replace each with
  AutoSpatialNavigation, navigationAxis VerticalList (1), loop 1, autoSelectOnEnable 0 (old never selected). Check
  level select still picks the right first button; ASN OnEnable clears the selection, which may differ.
- `Game Over Menu .prefab`: Buttons has BOTH scripts (ASN is VerticalList). Just remove the old one.
- `Setting Panel.prefab`: old script on the root. Replace as for level select.
- `SettingsMenu.prefab`: NO menu-wide ASN; Audio and InputRebinding panels already have their own ASN. Display,
  Graphic, Gameplay panels have the old one: replace with ASN VerticalList, loop 1, other fields as Audio's. TabController
  now listens to every ASN in its children, so Up from the top Row still goes to the shown tab button.
  Note: SettingsMenu.prefab was ALREADY modified in Rally before this ticket; diff before and after.
Gamepad check each menu in Play. No Rally commit.

Then Row 4: `git rm` Core/Runtime/CommonUtilities/UiUtilities/Deprecated/AutoVerticalNavigation.cs(+.meta), the
Deprecated folder .meta, Core/Tests/Editor/DeprecatedNavigationTests.cs(+.meta). No other `CS0618` pragma for it is left
(grep shows only that test). Grep library + Rally Assets for name and GUID: zero. Point Rally's clone at that commit too.

Open findings: none failing. Uncommitted: none of mine (library has other sessions' dirty files; untouched).
