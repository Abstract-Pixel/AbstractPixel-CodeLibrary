# 32: Project Auditor on Settings — check report

Checker only, 2026-12-10. Unity 6000.7.0f1 in `../SettingsStrangerTest`, library clone at library main `e424fce8`.

## How the scan was run
1. The Editor's built-in Project Auditor had no rules. I added `com.unity.project-auditor-rules` 3.2.0 to the
   SettingsStrangerTest project (test project only, not the library).
2. The Pipeline command `diagnostics run_audit` scans player code only (`CodeAnalysisFlags = Player`) and skips
   packages, so it found 0 issues in the library (220 issues, all in BroAudio and Unity packages).
3. So I ran the auditor through its own API with `PaRun.cs.txt` (this folder): flags `Player, Editor, Tests, Packages`,
   assemblies `AbstractPixel.Settings*` (Runtime, Editor, Editor.Documentation, Samples.SettingsMenu, Tests,
   PlayModeTests). Result: 2220 issues, 2077 in `Modules/Settings`.

## What it found (counts in `issue-counts-by-rule.txt`)
- 1,939 are "allocation" or "boxing" info notes (PAC2000-2005, PAC1001-1002): every `new`, string join or boxed int in
  the code, with no idea whether the line runs every frame. Read as data; none are in a per-frame path (see below).
- 138 API-use notes (PAC0xxx, PAC1000), every row in `api-rule-issues.tsv`.
- Deprecated / obsolete: **2 rows only**, both PAC0194, both the library's own `AutoVerticalNavigation`.
  No Unity API used by Settings is deprecated on 6.7.

## Table
| Issue id | Message | File:line | Verdict | Fix |
|---|---|---|---|---|
| PAC0194 | 'AutoVerticalNavigation' is obsolete: 'Use AutoSpatialNavigation. …' | Editor/Menu/RowFiller.cs:273 | keep | Reads the component the shipped `BaseSettingsMenu.prefab` still uses on its 5 scrolling Row lists. Bug list B32-1. |
| PAC0194 | same | Runtime/UI/Navigation/TabController.cs:223 | keep | Same reason: sets the Up exit of a Row list. B32-1. |
| PAC0225 (2) | AddComponent<AutoVerticalNavigation> usage | Tests/EditMode/SettingsPage/Menus/MenuNavigationCheckTests.cs:67 | keep | Test builds an old-style menu on purpose. |
| PAC0157 | 'UnityEngine.Screen.resolutions' usage | Runtime/Implementations/DisplaySettings/ResolutionSetting.cs:28 | keep | Called once in `OnInitialize`. |
| PAC0185 | 'UnityEngine.Terrain.activeTerrains' usage | Runtime/.../TerrainQualitySetting.cs:27 | keep | Only in `Apply`, when the value changes. |
| PAC0004 | 'Resources.FindObjectsOfTypeAll<SettingsRegistry>' usage | Runtime/Core/SettingsRegistrySource.cs:32 | keep | One-time registry lookup at start. |
| PAC2006 | 'Object' array allocation | Runtime/BackEnd/DataTypes/OptionsSetting.cs:67 | keep | Inside the out-of-range warning only. |
| PAC0225 (2) | AddComponent<FpsCounterOverlay / TextMeshProUGUI> | Runtime/.../FpsCounterOverlay.cs:72,81 | keep | Builds the overlay once. |
| PAC0225 | AddComponent<SettingsRunner> | Runtime/Core/SettingsRunner.cs:17 | keep | Made once at start. |
| PAC0026/0028 (8 runtime) | GetComponentsInChildren usage | SettingsMenuOpener.cs:63,168, SettingsRowRepeater.cs:219, TabController.cs:206 | keep | Menu open / build time, not per frame. |
| PAC0192/0193 (30) | Use of Debug.Log / LogWarning | Editor tools, `SettingsSaveAdapter.cs:62`, doc examples in Tests | keep | Editor messages to the developer and doc examples that show logging; runtime one is a real warning. |
| PAC0231/0232/0224/0225/0026/0028/1000 (rest) | Object.name, FindAssets, Instantiate, AddComponent, Linq | Editor/ and Tests/ | keep | Editor tools and tests: speed rules aimed at game frames do not apply. |

## Changes
None to code: no Unity API is deprecated, and no runtime note sits on a per-frame path. Issue count before 2077, after
2077 (no rerun needed with no code change).

## Tests
Settings EditMode tests on 6.7: 313 passed, 0 failed.

## Bug list
- **B32-1 OPEN** — `AutoVerticalNavigation` is marked `[Obsolete]` (Core, ticket 17), but the library's own
  `BaseSettingsMenu.prefab` uses it on 5 scrolling Row lists, and `AutoSpatialNavigation.NestedLists` needs it there
  because a spatial search cannot walk Rows hidden by a scroll mask. Every new menu made from the library template
  therefore ships a "retired" script, and three Settings files plus Core hide CS0618 with `#pragma warning disable`.
  Expected: either a non-obsolete scrolling-list part of spatial navigation (and the prefab moved to it), or the
  `[Obsolete]` narrowed to "do not use as the menu root". Core design change; needs Play-mode gamepad checks of the
  menu. Rows to rerun: menu navigation PLAY rows.

VERDICT: PASS
