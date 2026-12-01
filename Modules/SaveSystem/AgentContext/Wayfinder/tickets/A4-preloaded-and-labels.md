# Ticket A4: config through Preloaded Assets, hierarchy label switches

Tier: medium. Models: builder Sonnet medium; checker Sonnet high.
Estimate: 3 weekly points.

## Why
The save config is found with `Resources.Load`, unlike Game Management and Scenes, which keep their settings in Player
Settings > Preloaded Assets. The hierarchy labels cannot be turned off, which clutters big scenes.

## What you will see
The save config asset can live in any folder; the library keeps it in Preloaded Assets. A config still in `Resources`
can be moved with one call (the button comes in C3's settings page). In Preferences > Abstract Pixel > Save System two
switches appear: "Show save labels in the Hierarchy" (on) and "Only show problems" (off). Turning the first off removes
every save label at once; the second leaves only the red "Setup wrong" labels.

## Defaults and side effects
- `Resources.Load` is removed with no fallback. A project with its config only in `Resources` gets one clear error naming the move call, until moved. confirmed by owner
- The Lab's config moves from `Assets/Resources/SaveSystemConfig.asset` to `Assets/Settings/SaveSystem/` with `git mv` style move (GUID kept). assumed
- The editor keeps exactly one save config in Preloaded Assets (adds it, removes stale or duplicate entries), the same way `SceneSystemSettingsAssets.EnsurePreloaded` does. assumed
- Label switches are per person (EditorPrefs), defaults on and off. confirmed by owner
- The `Tools > External Project Tools > Save System > Create Config` menu is removed. confirmed by owner

## Preconditions
- A3 closed.

## Reuse
- `Modules/SceneManagement/Runtime/StartUp/SceneSystemSettingsSource.cs` and `Modules/GameManagement/Runtime/Machine/Settings/GameManagementSettingsSource.cs` (find pattern: editor lookup, then `Resources.FindObjectsOfTypeAll`).
- `Modules/SceneManagement/Editor/Settings/SceneSystemSettingsAssets.cs` (`EnsurePreloaded`) and `GameManagement/Editor/GameManagementSettingsAssets.cs`. If the two are the same logic, put one shared helper in Core editor code and use it from all three (no third copy).
- `Editor/HierarchyBadge/HierarchySavedBadge.cs`, `Preferences/Abstract Pixel/Game Management` page code for the Preferences page shape.

## Read first
- `Runtime/Core/SaveStartup.cs:28-40`, `Runtime/Storage/SaveFileAccess.cs:50`, `Editor/Config/SaveSystemConfigFinder.cs`, `SaveSystemConfigCreator.cs`.

## Rules that bite
- PIPELINE.md "Save rules" 1, 4, 5. Library CLAUDE.md rule "Check that it doesn't exist already": the preload helper exists twice.
- Rally is not touched (it moves in B1).
- Preloaded Assets only load in a player; the Editor needs the lookup delegate. Test both.

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | No `Resources.Load` left in the save module; the runtime finds the config through the settings source pattern | TEST | grep, test name |
| 2 | The editor keeps exactly one save config in Preloaded Assets (adds, removes duplicates and missing entries) | TEST | test name |
| 3 | The move call moves a config out of `Resources` keeping its GUID, and adds it to Preloaded Assets | TEST | test name |
| 4 | Lab Play mode: samples save and load with the config in `Assets/Settings/SaveSystem/` | PLAY | stills |
| 5 | Preferences page with the two switches; the Hierarchy obeys both at once, no Play needed | LOOK | stills at 480 and 1200 px with each switch state |
| 6 | Lab development player finds the config (mega A exit row AX4 runs the build) | BUILD | Player.log line |

## Stale if
`Modules/SaveSystem/Runtime/Config/**`, `Runtime/Core/SaveStartup.cs`, `Editor/Config/**`, `Editor/HierarchyBadge/**`
