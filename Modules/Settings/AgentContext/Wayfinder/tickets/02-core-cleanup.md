# 02 Core cleanup: one face, defaults in constructors, Save Keys, Rally's Registry moves out

Type: implement      Blocked by: none
Risk: big (players' saved values, a second project)
Models: builder claude-sonnet-5-5, high · checker claude-opus-5-5, medium (owner starts it from the printed line; the
only Opus check in the plan, because a mistake here silently resets shipped players' settings) · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 300000 ≤ BUILDER_CAP · checker 340000 ≤ CHECKER_CAP (1 session) · orchestrator 60000 ≤ ORCHESTRATOR_CAP · fix reserve 100000
Estimate basis: about 30 Setting classes touched mechanically, a new EditMode test assembly, one data move in Rally.
Usage guide: about 33% of a 5-hour window (3% is the Rally build walk).

## Read first

- `AC/DESIGN.md` sections 2 and 4 (Save Keys only; the save adapter is ticket 03), `AC/ANALYSIS.md` section 1.
- `AC/DECISIONS.md` Q7, Q11, Q19. The Settings `GLOSSARY.md`.
- `Runtime/BackEnd/` (all), `Runtime/Core/`, `Runtime/Data/`, `Runtime/Implementations/` (each Setting), `Runtime/UI/DescriptionPannel/SettingsDescriptionBroadcaster.cs`.
- Rally: `Assets/[1]Project/ProjectServices/Settings/Audio/CarVolumeSetting.cs`, `.../CompetitionSystem/RunTimer/RunTimerSetting.cs`.
- Library rules on saved data: `LIB/CLAUDE.md`, "Saved data survives".

## Must-haves

Tests first, in a new EditMode assembly `AbstractPixel.Settings.Tests` (`Modules/Settings/Tests/EditMode/`).

1. `ISettingBackend` gains `Metadata`, `SaveKey`, `Category`, `IsAvailable`, `BoxedValue`, `TrySetFromBoxed(object)`.
   The type switches in `BaseSetting` (save, load), `GraphicsPresetSetting` (four) and `SettingsDescriptionBroadcaster`
   are replaced by these. No `is BaseSetting<int>` chain remains in the module (grep proves it).
2. `OnInitialize`, `OnApplySettingLogic`, `OnValidateInEditor` stop being abstract. The overridable hooks are
   `Apply()`, `ApplyInstantly()`, `OnLoaded()`, `OnAvailabilityChanged(bool)`, listed in one commented block in `BaseSetting`.
   Every empty override in the module and in Rally is deleted.
3. Defaults and limits are set in constructors. `ValidateInEditor`, `isDefaultValuesPreGenerated`,
   `ConfigureSliderLimits` / `Generate*` re-writes on validate are deleted, except building hardware lists (resolution,
   monitors) at runtime. Brightness keeps its limits once.
4. **Saved values survive.** The Save Key is the class name; `[SettingSaveKey("OldName")]` reads an old name. A test
   loads a settings DTO captured from Rally's current shipped save (copy the real file, see PIPELINE "The owner's
   files" and RALLY-DOGFOOD's save backup) and every value comes back unchanged.
5. Resolution saves "width x height"; an old index save is read once and converted (test).
6. Bugs fixed with a test each: a duplicate no longer stops later Settings from loading; `GetSetting` for a missing
   Setting always logs an error naming the Setting and the Registry.
7. `IsActive` becomes `IsAvailable` (runtime state, not serialized). `IsEnabled` stays.
8. `StringOptionsSetting` is removed; `BaseOptionsSetting` becomes `OptionsSetting` (no serialized class changes:
   concrete Setting classes keep their names, so the Registry's references stay valid).
9. Folder and file typos fixed with `git mv` and `.meta`: `DisplaySettinga` → `DisplaySettings`, `DescriptionPannel` →
   `DescriptionPanel`, `SettingsManager .cs` → `SettingsManager.cs`. Prefab names with "Pannel" keep their GUIDs.
10. **Each game owns its Registry.** Rally's Registry moves to Rally's `Assets/[1]Project/ProjectServices/Settings/`
    with every value and the GUID kept, so `ManagerBootScene` still points at it. `git mv` across repos is not
    possible: delete it from the library and add the same asset and `.meta` to Rally in one step, so two assets never
    share a GUID in one project. The library gets a new Template Registry (new GUID) with only library Settings; the
    Lab's `SettingsTestScene` points at a Lab copy of the template.
11. Rally compiles and the Rally settings walk (PIPELINE.md) passes. Rally's `RunTimerSetting` is about 4 lines.

## Done and verified

- **Rally build walk** (PIPELINE.md) passes, plus: the owner's real shipped settings save (a copy) loads in the player
  with every value kept (Save Keys), and `Player.log` shows no missing Setting type after the Registry moved.
- New EditMode tests pass; the PlayMode save test passes; lint clean on the changed paths.
- Rally: the settings walk passes, and a copy of the real shipped settings save restores every value (listed per
  Setting in `CHECKS.md`, before and after).
- Lab and Rally compile clean.

## Stale if

LIB/Modules/Settings/Runtime LIB/Modules/Settings/Tests ProjectRallyShift/Assets/[1]Project/ProjectServices/Settings

## From ticket NN
