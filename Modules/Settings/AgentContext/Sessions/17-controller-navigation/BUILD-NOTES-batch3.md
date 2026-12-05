# 17 batch 3 build notes (rows 7 and 8, code only)

Start commit 35541f17.

## Built
- Row 7: `AutoVerticalNavigation` moved with `git mv` to `Core/Runtime/CommonUtilities/UiUtilities/Deprecated/` (GUID 2a3f66fc... unchanged). `[Obsolete("Use AutoSpatialNavigation. ...")]`, warning only (not error), so scenes and prefabs keep working.
- Library code that still reads it on purpose (`AutoSpatialNavigation.NestedLists.cs`, `RowFiller.cs`, `TabController.cs`, `NestedListNavigationTests.cs`) has `#pragma warning disable CS0618` with a reason line: zero new warnings.
- Test: `Core/Tests/Editor/DeprecatedNavigationTests.cs` (obsolete, not an error, message names AutoSpatialNavigation).
- Row 8: `AutoSpatialNavigation.cs` (1229 lines) split into partial files in a new folder `UiUtilities/SpatialNavigation/`: main 340 (fields, lifecycle, state tracking), Selection 367, Links 231, Search 333, plus the old Keyboard and NestedLists. Main file moved with `git mv` (GUID kept). No field or method renamed; code moved as is.
- Row 6: not started (no room, weekly usage).

## Checked
- Compile (GmStrangerTest, Unity 6.7, files copied into its library clone): 0 errors, no warning from the changed files.
- Lint `--module Settings` 0 errors; `--module GameManagement` no scripts changed.

## Not checked
- UNVERIFIED: EditMode tests did not run. A "Scene(s) Have Been Modified: MenuUnderCanvas" dialog in GmStrangerTest blocks the test runner; discarding it was refused by the permission check, I pressed Cancel. Steps: owner or checker saves or discards MenuUnderCanvas, then run `unity command test run --mode editor --filter AbstractPixel.Core.Tests.Editor --filter-type Assembly` and the Settings tests.
- Lint on Core (not part of the gate) shows old errors in the moved code (long method names like `SelectClosestButtonToLastPointerPosition`, two long methods, nesting 4) and the Core tests asmdef missing from the allowlist. Left as is: renaming public methods breaks callers; fix as its own task.
- PLAY of navigation after the split: not done (real input blocked). Code was moved unchanged, so behaviour should match.

## Surprises
- New folder `SpatialNavigation/` (UiUtilities already over 8 scripts).
- Rally or Lab scripts that reference `AutoVerticalNavigation` in code will now get a CS0618 warning (not checked there).

## Decided without you
- Obsolete as a warning, not an error, so saved scenes and prefabs keep loading.
- Internal library uses silenced with a pragma, because spatial navigation still relies on vertical lists inside it.
