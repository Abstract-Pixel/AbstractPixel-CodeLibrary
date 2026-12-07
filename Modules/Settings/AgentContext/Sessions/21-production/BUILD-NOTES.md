# 21 Production-ready: build notes (pass 1, stability)

## Built
- Template Registry: Music, SFX, Ambience, UI volumes now use mixer parameters Music, SFX, Ambience, UI (Master stays Master). New volume Settings get the same names from their constructors.
- Lighting Quality: High 6 lights, Ultra 8 (was 8 and 8). Template High also 6.
- Screen Mode: default is Borderless Window (was Exclusive Fullscreen, which fails on some Windows setups). Template default too.
- `Editor/PreloadedRegistryRepair.cs` (runs before each build): no Registry in Preloaded Assets and exactly one in Assets -> adds it back with a warning; several -> clear error naming them.

## Commits
- None. The commit was refused by the permission check, so the changes are left staged (see Repo state).

## Checked
- TEST: Settings EditMode 250/250 passed in the Lab Editor (Unity 7), 9 new (ShipDefaultsTests, UltraLightingAboveHigh).
- Compile clean in the Lab; lint 0 errors, 0 warnings.

## Not checked
- UNVERIFIED: the new tests were not seen failing first (fixes came before the tests in this pass).
- NEEDS BUILD: Borderless default on first launch; Registry repair in a real build after taking it out of Preloaded Assets.
- Unity 6.3 and 6.7 b11 compile of these files (no new API used; low risk).
- Not started: save-safety rows beyond the existing tests (missing/corrupt save, renamed Settings, clamping); section 7 upscalers on 6.7 b11; runtime cost; input rows; Rally menu.

## Surprises
- Games that already copied the template keep their old asset values; only new copies get the fixes.
- Renamed private `ScreenModeSetting.GenerateScreenModeTypesData` to `GenerateOptions` (lint name limit).

## Decided without you
- Kept Exclusive Fullscreen as an option; only the default changed.
- Lights 2/4/6/8 (only High changed) so Low and Medium games look the same as before.

## Repo state
- Staged: the 4 volume scripts, ScreenModeSetting.cs, LightingQualitySetting.cs, SettingsRegistryTemplate.asset, UltraOptionTests.cs, PreloadedRegistryRepair.cs(+meta), ShipDefaultsTests.cs(+meta), this file. Reason: commit refused.
- Other modified files in the library were already dirty before this session (not mine).
