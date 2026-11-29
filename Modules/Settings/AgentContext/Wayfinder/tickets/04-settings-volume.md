# 04 Settings Volume: brightness, motion blur and anti-aliasing with no per-level setup

Type: implement      Blocked by: 03
Risk: big (every Rally level scene)
Models: builder claude-sonnet-5-5, high · checker claude-sonnet-5-5, high (2 sessions: A tests and fixes, B reviews and closes) · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 280000 ≤ BUILDER_CAP · checker 340000 ≤ CHECKER_CAP · orchestrator 50000 ≤ ORCHESTRATOR_CAP · fix reserve 100000
Estimate basis: one new runtime class, three deletions, 14 Rally scenes and one prefab edited, visual checks in two levels.
Usage guide: about 32% of a 5-hour window (4% is the Rally build walk with three levels).

## Read first

- `AC/DESIGN.md` section 5, `AC/DECISIONS.md` Q4. `AC/Research/settings-research.md` section 4 (global post-processing).
- `Runtime/SettingAppliers/BrightnessSettingApplier.cs`, `MotionBlurSettingApplier.cs`, `SettingsOverlayVolume.cs`,
  `Runtime/Implementations/DisplaySettings/BrightnessSetting.cs`, `.../GraphicsSetting/MotionBlurSetting.cs`,
  `.../AntiAliasingOptions/SoftwareAntiAliasing*.cs`.
- Call the Skill tool with `urp-postprocessing`.

## Facts already found

- Rally levels design their own exposure: level 5 −1.08, level 6 +0.4, level 4 +0.25, level 9 none.
- Level 10 has a local tunnel volume (exposure −1); level 5 has three global volumes.
- 14 `BrightnessSettingApplier` and 13 `MotionBlurSettingApplier` sit in Rally's level scenes, main menu, boot scene and `FreeLook Camera.prefab`.

## Must-haves

Tests first where logic allows (the offset maths, choosing the level's exposure among several global volumes).

1. The Settings Manager creates one hidden global Settings Volume (DontDestroyOnLoad, highest priority, profile built
   in code). Picture Settings write only there.
2. **Brightness Offset:** after each scene load, the shown exposure is the level's designed exposure plus the player's
   offset, with several global volumes resolved the way Unity blends them. Inside a local volume (level 10's tunnel),
   the offset is added to that volume's own exposure. Changing brightness never edits a scene's profile asset.
3. Motion blur is a plain override in the Settings Volume; "off" is explicit and wins in every scene.
4. Software anti-aliasing applies to every camera when it renders; `SoftwareAntiAliasingApplier` is deleted.
5. Deleted: `BrightnessSettingApplier`, `MotionBlurSettingApplier`, `SettingsOverlayVolume`, all profile lists.
6. Rally: every one of those components is removed from its scenes and prefabs (no missing-script left; grep proves it).
7. **Project assets stay unchanged after Play:** check whether Shadow, MSAA, render scale and lighting Settings leave
   the URP assets changed after Play mode in the Editor (git status of the URP assets). If they do, restore the
   asset values when Play mode ends (Editor only).

## Done and verified

- **Rally build walk** (PIPELINE.md) passes, with levels 5 and 10 added to the build: brightness and motion blur
  changed in the menu show in level 3, level 5 (three global volumes) and level 10's tunnel (local volume); software
  anti-aliasing is on every camera. Stills before and after in each level.
- Tests pass, lint clean, Lab and Rally compile clean.
- Rally stills at brightness −1, 0 and +1 in level 2, level 5 and level 10's tunnel: level 5 stays darker than level 2
  at every value; the tunnel stays darker than the road outside it.
- Motion blur off: no blur in level 9 at speed (still); on: blur visible.
- Rally settings walk passes; Rally scenes show no missing scripts.

## Stale if

LIB/Modules/Settings/Runtime ProjectRallyShift/Assets/[1]Project/GameplaySystems/GameCore ProjectRallyShift/Assets/[1]Project/GameplaySystems/Car/CarCore/CarPrefabs ProjectRallyShift/Assets/[1]Project/ProjectServices/Bootstrapper

## From ticket NN
