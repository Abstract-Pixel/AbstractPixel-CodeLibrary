# 06 Upscaler, FPS counter and Reset to Defaults

Type: implement      Blocked by: 05
Risk: medium (two Unity version paths)
Models: builder claude-sonnet-5-5, high · checker claude-sonnet-5-5, high · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 250000 ≤ BUILDER_CAP · checker 290000 ≤ CHECKER_CAP (1 session) · orchestrator 40000 ≤ ORCHESTRATOR_CAP · fix reserve 100000
Estimate basis: one Setting with two API paths, one small overlay, one button; checks on two Unity versions.
Usage guide: about 25% of a 5-hour window (3% is the Rally build walk).

## Read first

- `AC/DESIGN.md` section 7, `AC/DECISIONS.md` Q5, Q6, Q17.
- `AC/Research/settings-research.md` section 3 (upscaler APIs per version, ids, requirements) and section 5.
- `Runtime/Implementations/GraphicsSetting/RenderScaleSetting.cs`, `.../AntiAliasingOptions/HardwareAntiAliasingSetting.cs`,
  `Runtime/DependencyRules/`, the plain menu prefab `Runtime/Prefabs/BaseSettingsMenu.prefab`.

## Must-haves

Tests first where logic allows (option list per version, counter maths).

1. **Upscaler** (Graphics) lists only what this Unity and the installed packages support. Unity 6.3 to 6.6:
   Off, FSR 1, STP through `UniversalRenderPipelineAsset.upscalingFilter`. `#if UNITY_6000_7_OR_NEWER`: the 6.7 list from
   `UniversalRenderPipeline.availableUpscalerIds` (DLSS 4, FSR 2/3/4 when their packages are installed), switched
   with `SetUpscaler`. Check in the Editor first whether `upscalingFilter` still exists on 6.7; write what you find in
   BUILD-NOTES. A saved choice that this machine cannot use falls back to Off with one log line.
2. Render scale is unavailable while the Upscaler is Off (a Dependency Rule); MSAA is forced off while a temporal
   upscaler (STP, FSR 2+, DLSS) runs, and restored after.
3. **FPS counter** (Display): Off / FPS / FPS and frame time. The Settings Manager draws it on its own overlay canvas
   (top-right by default), counting real frames over the last 0.5 s of unscaled time. No allocation per frame.
4. **Reset to Defaults** button on each tab of the plain menu prefab, calling `SettingsActions.ResetToDefaults(category)`.
5. All three are in the Template Registry and Rally's Registry; Rally's menu shows them (Rally's own menu prefab gets
   the reset button by hand, since it is Rally's copy).

## Done and verified

- **Rally build walk** (PIPELINE.md) passes, plus: the Upscaler lists and applies Off, FSR 1 and STP (read back from
  the URP asset), render scale is unavailable while it is Off; the FPS counter shows and its number matches a frame
  count over 5 seconds within about 1 FPS; Reset to Defaults on one tab survives a restart.
- Tests pass, lint clean, Lab and Rally compile clean.
- Rally (6.3): Off, FSR 1, STP each change the image (stills at render scale 0.5).
- Lab (Unity 7, RTX 5070 Ti): the list shows what is installed; DLSS 4 works if its package installs, else
  `NOT POSSIBLE UNATTENDED` with the reason. STP works.
- FPS counter: shows in Play mode and a development build; its number at a steady scene is written in CHECKS.md (the
  owner compares it with the NVIDIA overlay in ticket 16).
- Reset to Defaults on the Display tab puts every Display Setting back and saves.

## Stale if

LIB/Modules/Settings/Runtime ProjectRallyShift/Assets/[1]Project/ProjectServices/Settings

## From ticket NN
