# 05 bug list

## B1 UI Scale skips canvases spawned under an existing object (OPEN)
- Where: `Runtime/Implementations/DisplaySettings/UIScale/CanvasScalerSizes.cs` `ApplyToSpawned`.
- Steps: UI Scale 130%, then in Play instantiate a prefab with a screen-space Canvas Scaler as a child of any scene object.
- Expected: the new canvas is 130% at once (ticket must-have 6, "canvases spawned later").
- Actual: it keeps its designed size until the next scene load or UI Scale change, because only a change in root object count starts a search.
- Rerun: UI Scale rows (LOOK at 80/130%).
