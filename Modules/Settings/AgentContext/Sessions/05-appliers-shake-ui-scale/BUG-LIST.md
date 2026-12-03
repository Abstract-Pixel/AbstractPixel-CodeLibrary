# 05 bug list

## B1 UI Scale skips canvases spawned under an existing object (FIXED, checker B)
- Where: `Runtime/Implementations/DisplaySettings/UIScale/CanvasScalerSizes.cs` `ApplyToSpawned`.
- Steps: UI Scale 130%, then in Play instantiate a prefab with a screen-space Canvas Scaler as a child of any scene object.
- Expected: the new canvas is 130% at once (ticket must-have 6, "canvases spawned later").
- Actual: it keeps its designed size until the next scene load or UI Scale change, because only a change in root object count starts a search.
- Rerun: UI Scale rows (LOOK at 80/130%).
- Checker B (2026-12-04): NOT a small fix. A failing EditMode test was written and it failed as expected (canvas stayed at its designed size). The working fix (each frame, `Object.FindObjectsByType<CanvasScaler>` and size only scalers not seen before) passed every test (50/50 EditMode, 6/6 PlayMode) but breaks lint: `FindObjectsByType` is banned in Runtime code, and the test asmdef would need `UnityEngine.UI`, which the allowlist does not allow. Change reverted. Needs an owner or planner call, one of:
  1. Allow `FindObjectsByType` for this one class (lint allowlist), plus `UnityEngine.UI` in the test asmdef allowlist. Smallest change; costs one array per frame.
  2. Search with `LoadedSceneObjects.CollectAll` a few times a second instead of every frame. No banned API; a spawned canvas may show its designed size for up to that interval, and the search walks every object.
  3. Accept the gap and change the ticket wording: canvases spawned at the top of a scene are covered; under an existing object, add a small component (breaks "zero components" for that case only).
- Fixed (orchestrator chose option 1, throttled): search at most 4 times a second with `FindObjectsByType<CanvasScaler>`, size only scalers not seen before. One-file lint exception in lint_gm.sh (`findAllowed`), UnityEngine.UI allowed for Settings.Tests. Test `SpawnedChildCanvasScales` failed first, passes now.
