# 05 Appliers know their Setting; Camera Shake and UI Scale with zero setup

Type: implement      Blocked by: 04
Risk: medium
Models: builder claude-sonnet-5-5, medium · checker claude-sonnet-5-5, high · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 200000 ≤ BUILDER_CAP · checker 240000 ≤ CHECKER_CAP (1 session) · orchestrator 40000 ≤ ORCHESTRATOR_CAP · fix reserve 100000
Estimate basis: one generic base, three small Applier rewrites, two new Settings with scene-wide handlers.
Usage guide: about 20% of a 5-hour window (3% is the Rally build walk).

## Read first

- `AC/DESIGN.md` section 6, `AC/DECISIONS.md` Q3, Q13, Q25, Q26.
- `AC/Research/docs-shake-ui-facts.md` (Rally's three Impulse Listeners, 21 Canvas Scalers).
- `Runtime/SettingAppliers/` (what is left after ticket 04), `Runtime/Implementations/GameplaySettings/CameraSensitivity/`,
  `.../DisplaySettings/FOVSetting.cs`, `.../TerrainQuality/`.

## Must-haves

Tests first where logic allows (the gain and reference-resolution maths, bind and unbind).

1. `SettingApplier<TSetting>` (MonoBehaviour base) binds on enable, unbinds on disable, waits for Loaded with
   `WhenLoaded`, re-applies on `Changed`. A kind writes only `Apply(TSetting)`. No inspector dropdown.
2. Kinds: `FOVSettingApplier` (Camera or Cinemachine camera, `RequireComponent` where possible), the camera
   sensitivity and inversion Applier (Cinemachine axis), `TerrainSettingApplier`. Each is under about 60 lines.
3. The Settings keep no lists of scene objects (FOV, terrain, sensitivity lists deleted).
4. Rally's existing Appliers (FreeLook Camera prefab, 5 terrains) keep working with the same class names and GUIDs;
   the old `targetSetting` field is dropped without errors.
5. **Camera Shake** (Gameplay, 0 to 100%): the Settings Manager multiplies each Cinemachine Impulse Listener's
   designed Gain, on scene load, on change, and when a Cinemachine camera turns on (covers the spawned car camera).
   A listener designed at 0.5 stays half as strong as one at 1. Zero components.
6. **UI Scale** (Display, 80 to 130%): the Settings Manager divides every screen-space Canvas Scaler's designed
   reference resolution by the scale, on scene load, on change, and for canvases spawned later. World Space canvases
   and canvases with an `IgnoreUIScale` component are skipped. Zero components otherwise.
7. Both new Settings are in the Template Registry and in Rally's Registry; Rally's menu shows Rows for them.

## Done and verified

- **Rally build walk** (PIPELINE.md) passes, plus: FOV and camera sensitivity change the car camera; Camera Shake at
  0% and 100% at the finish gate; UI Scale at 80% and 130% in a 1280x800 window (stills).
- Tests pass, lint clean, Lab and Rally compile clean.
- Rally: Camera Shake at 0% (finish gate impact in level 2 does not move the camera), 50%, 100% (stills or the camera
  position log). UI Scale at 80% and 130%: stills of the main menu, settings menu and a level HUD at 1280x800 and 1920x1080.
- Rally settings walk passes.

## Stale if

LIB/Modules/Settings/Runtime ProjectRallyShift/Assets/[1]Project/GameplaySystems/Car/CarCore/CarPrefabs ProjectRallyShift/Assets/[1]Project/ProjectServices/Settings

## From ticket NN

## From planning 2026-12-03

Keep the zero-setup aim (owner: "have both"). For each Applier that still needs a scene part, record what it needs in
one place on the Setting or the Applier, so ticket 19's scene setup and the Settings Page can read it.
