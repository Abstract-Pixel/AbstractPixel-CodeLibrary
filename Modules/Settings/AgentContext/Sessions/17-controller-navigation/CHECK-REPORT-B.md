# 17 / 17o / 17d: checker B (code review)

Diff read: `git diff 0a538115..HEAD -- Core Modules/Settings Modules/GameManagement ':!*/AgentContext/*'` (library HEAD 8944b1ac).
No Editor opened, no code changed. Lint: `lint_gm.sh --since 0a538115 --module Settings` → 21 files, 0 errors, 0 warnings.

## Findings, most severe first

1. **Kept old selection can stop a new screen from selecting its first button** (likely, needs a Play check).
   `Core/Runtime/CommonUtilities/UiUtilities/AutoSelectUIOnEnable.cs:136` (and :90). The end-of-frame select now skips when
   `HasUsableSelection()` is true. That is right for "player clicked a tab", but it is also true when the button that
   opened this screen is still active and interactable behind it.
   Failure case: Pause menu stays enabled under the Settings menu; keyboard player presses Enter on "Settings"; that button
   stays selected and usable, so the Settings menu never selects its first Row and the next arrow moves around the Pause
   menu behind it. Fix idea: only keep the selection when it is inside this component's own screen
   (`currentSelectedGameObject.transform.IsChildOf(transform)`), else select as before.

2. **Fix navigation on a prefab asset may fail or skip Undo** (plausible).
   `Modules/Settings/Editor/SettingsPage/Menus/MenuNavigationCheck.cs:33` calls `Undo.AddComponent` straight on a prefab
   asset found by "Look in prefabs" (`MenusCard.cs:95`). Unity does not like adding components to a persistent prefab
   asset outside the Prefab Stage; it can log an error or add without a working Undo. Failure case: press Fix navigation
   on a prefab line → no component, or one that Undo cannot remove. Fix idea: for assets use
   `PrefabUtility.LoadPrefabContents` → add → `SaveAsPrefabAsset` → `UnloadPrefabContents`, and tell the user Undo does
   not cover prefab files (or open the prefab in Prefab Mode and fix there). Needs one real click to confirm.

3. **Stale prefab list after a prefab is deleted** (minor, Editor only).
   `MenusCard.cs:13` keeps `prefabMenus` in a static list until the next click. If a listed prefab is deleted or
   reimported, the entry becomes a destroyed object and `MenuName(menu)` (`menu.name`, `menu.gameObject`) throws
   `MissingReferenceException` while the page builds, so card 3 and the cards after it vanish. Fix idea: skip entries
   where `menu == null` when building lines.

4. **A row hidden for a missing Setting never comes back** (minor).
   `Modules/Settings/Runtime/UI/UIImplementations/AbstractSettingUI.cs:54` turns the row off when binding fails. If the
   Registry is fixed or swapped at runtime (or bind fails once from load order), the row stays off for the session.
   Also the bind-failure log moved to `SettingsCatalog` and is now once per Setting per catalog (17d must-have met), but a
   failure from any cause other than "not in Registry" now hides the row silently. Fine for 17d; worth one line in the README.

5. **Back is swallowed for the whole time any dropdown list is open** (intended, note only).
   `Modules/GameManagement/Runtime/Requesters/KeyPresses/BackPressLedger.cs:33` returns "handled" whenever
   `OpenDropdownCheck.IsListOpen()`, not only for the press that closed it. Correct for Cancel; just confirm no game uses
   Back for something else while a list is open (none found).

6. **Per-row `Update` in `SettingRowBackground`** (performance, small).
   `Modules/Settings/Runtime/UI/RowBackground/SettingRowBackground.cs:41` runs every frame on every visible row, no
   allocation and an early return on unchanged colour, so cost is small even on Steam Deck. Acceptable; an event-driven
   version (select/deselect handlers) is a later tidy-up, not needed now.

## Checked and fine

- Statics: `TabController.OpenMenus` reset with `SubsystemRegistration`; `BackPressLedger` already reset; `MenusCard.prefabMenus` is Editor-only (see 3).
- GUIDs: `AutoVerticalNavigation.cs.meta` moved unchanged into `Deprecated/`; `AutoSpatialNavigation.cs.meta` and `NestedLists.cs.meta` moved unchanged into `SpatialNavigation/`.
- Obsolete warnings are silenced with a reason comment only where old menus must still be read (`RowFiller`, `TabController`, `MenuNavigationCheck`).
- Version guard: `FindObjectsByType` 6.7 overload behind `#if UNITY_6000_7_OR_NEWER` with a working 6.3 branch.
- `TabController` reopen keeps the last tab, with a clamp on `startTabIndex`.
- `SettingsCatalog` warns once per missing Setting (17d).

## Readability

| Row | Result | Notes |
|---|---|---|
| Plain names, comments say why | PASS | `IsMenuNavigationDevice`, `OpenDropdownCheck`, `StayInLineOnLeftRight`, `MenuNavigation.OlderOnly` all read well. |
| One type per file | PASS | New types each in their own file; partial class split by part. |
| About 400 lines max | PASS | Split navigation files 41–368 lines. |
| No dead code | PASS | Old card 3 placeholder removed from `LaterCards`. |
| Zero lint warnings | PASS | lint_gm 0/0. |
| **Overall readability** | **PASS** | |
