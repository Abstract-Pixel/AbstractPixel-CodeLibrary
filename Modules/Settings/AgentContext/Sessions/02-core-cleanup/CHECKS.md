# 02 Core cleanup: checks
| Id | Kind | Result | Commit | Evidence | Stale if |
|---|---|---|---|---|---|
| R1 face, no type switches | TEST | PASS | a37d21ce | SettingFaceTests; grep "is BaseSetting<" = 0 | LIB/Modules/Settings/Runtime |
| R2 optional hooks | TEST | PASS | a37d21ce | grep "abstract void OnInitialize/OnApplySettingLogic" = 0 | LIB/Modules/Settings/Runtime |
| R3 constructor defaults | TEST | PASS | a37d21ce | DefaultsComeFromTheConstructor; grep ValidateInEditor/isDefaultValuesPreGenerated = 0; ConfigureSliderLimits only called from constructors (FOV, MotionBlur, RenderScale) | LIB/Modules/Settings/Runtime |
| R4 Save Keys, shipped save | TEST+PLAY | PASS | a37d21ce | ShippedSaveTests (2); Rally Play: all values from the owner's save shown in menu, stills/s02_tabs_* match pre-ticket stills of 11-22 | LIB/Modules/Settings/Runtime |
| R5 resolution "w x h" | TEST+PLAY | PASS | a37d21ce | ResolutionSaveTests (4); Rally Play saved "1600 x 1024" and it came back (stills/s02_walk_reenter_r_display.png) | LIB/Modules/Settings/Runtime |
| R6 duplicate + missing Setting | TEST | PASS | a37d21ce | SettingsCatalogTests (4) | LIB/Modules/Settings/Runtime |
| R7 IsAvailable | TEST | PASS | a37d21ce | ApplyDoesNotRunWhileUnavailable; grep IsActive (Settings types) = 0 | LIB/Modules/Settings/Runtime |
| R8 OptionsSetting | TEST | PASS | a37d21ce | grep StringOptionsSetting/BaseOptionsSetting = 0; Rally Registry loads every row | LIB/Modules/Settings/Runtime |
| R9 typo folders | TEST | PASS | a37d21ce | no "Pannel"/"Settinga" folder, no "SettingsManager .cs" | LIB/Modules/Settings/Runtime |
| R10 Registry in Rally | PLAY | PASS | 045ea3011 | Rally boots from ManagerBootScene, every tab filled | ProjectRallyShift/Assets/[1]Project/ProjectServices/Settings |
| R11 Rally settings walk | PLAY | PASS (see BUG-01) | 045ea3011 | steps 1-5, stills/; levels 2 and 9 Volume read-back below | ProjectRallyShift/Assets/[1]Project/ProjectServices/Settings |
| PlayMode save test | TEST | PASS | a37d21ce | SettingsSaveTests 1/1 (async: results come from `test status`) | LIB/Modules/Settings/Tests |
| Lint | TEST | PASS (1 old error) | a37d21ce | only CameraSensitivity folder 9 scripts (pre-existing) + 2 type-per-file warnings | LIB/Modules/Settings |
| Rally build walk | BUILD | PASS | 045ea3011 / lib ad74ddce | BUILD-WALK.md, build-walk/ | LIB/Modules/Settings/Runtime |

## Shipped save, per Setting (before = owner's file, after = shown in Rally Play menu)
All 31 values in the owner's SettingsProfile.json were converted to Settings.json unchanged (same numbers, same keys),
and the menu shows them: resolution 1920x1080 (index 0), Exclusive Fullscreen, Display 0, FOV 70, brightness 0,
90 FPS (index 4), VSync Off, preset High (2), render scale 1.1, lighting/shadow/terrain High, texture Full, AA 4x /
Disabled, motion blur 0, six volumes 1.0, sensitivities as before, inversions off, RunTimer on, AdaptiveTriggers on.

## Walk read-back
- Step 2 saved: FOV 102, brightness 1.6, master 0.85, resolution "1600 x 1024", preset Low then Custom, motion blur 0.4.
- Step 4: level 2 overlay Volume exposure 1.6, blur 0.4. Level 9 overlay exposure 1.6; level 9's own Volume has no
  Motion Blur, so the library skips blur there by design (SettingsOverlayVolume, unchanged by this ticket).
- Step 5: settings file and its backup removed: defaults shown, no Settings error or warning.
