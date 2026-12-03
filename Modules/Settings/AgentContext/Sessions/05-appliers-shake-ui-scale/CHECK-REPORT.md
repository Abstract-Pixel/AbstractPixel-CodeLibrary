# 05 check report

## Passes
- State: tests 49/49 + 6/6, lint clean, Lab and Rally compile clean, code in Rally = tested commit.
- Builder evidence accepted (real input in Rally Play, not repeated): Appliers in level 2 and FOV on the car camera; Camera Shake 0/50/100% with finish-gate clips; UI Scale 80/130% stills at both sizes; rows in Rally's menu.

## Surprises (code read; compare with the ticket)
1. UI Scale misses a canvas spawned as a child of an existing object until the next scene load or value change (only a change in root object count triggers a search). Ticket says "for canvases spawned later". BUG-LIST B1.
2. At 130% Rally's Settings menu and main-menu logo run off the left edge (builder's stills). Owner call: lower max or fix Rally's layouts. OWNER.
3. Rally's driving HUD is World Space, so UI Scale never changes it. Matches the ticket's rule, but a player will expect the HUD to grow. OWNER.
4. Camera inversion is now player switch XOR device default (before, Invert did nothing on a gamepad). Behaviour change nobody asked for; probably a fix. OWNER.
5. FOVSetting does nothing without a FOV Setting Applier in the scene (targetType field gone). Matches DESIGN; the NeedsApplier attribute records it.
6. Camera Shake and UI Scale need Cinemachine and uGUI through the module's hard asmdef constraint (old, not this ticket).

## Found and fixed
- B1 (checker B, 828e11dd): UI Scale now sizes canvases spawned under an existing object (search at most 4 times a second).

## Checker C passes
- Rally clone on 62395b93 (code 828e11dd), Rally compile clean.
- UI Scale rerun after B1: PASS in Play and in the build.
- Rally settings walk: PASS (every tab, gamepad changes saved, values back in level 2 and 9, Impulse Gain 0.8 at 80%, defaults after deleting the save).
- Rally build walk: PASS (BUILD-WALK.md). Camera Shake movement at the gate in a build: OWNER.
- Lint: 31 files, 0 errors, 0 warnings.

## Review (section 5)
- Names match the glossary (Setting, Applier, Registry). No duplicate of existing code found.
- `SettingBinding` unbinds on disable and ignores a late Loaded callback after unbind: no leaked event.
- `ImpulseListenerGains` and `CanvasScalerSizes` drop destroyed objects before re-applying; `ApplyToSpawned` keeps destroyed
  keys until the next full apply (harmless, cleared on scene load or value change).
- Nit: a kind that overrides `OnEnable` without calling base would throw in `OnDisable` (binding null). Not hit today.
- Tests: `SpawnedChildCanvasScales` failed before the B1 fix, so it tests the code.

## Owner items (not blockers)
- 130% UI Scale runs Rally's menus off the left edge at 1280x800 (lower the max or fix Rally layouts).
- Rally's driving HUD is World Space, so UI Scale never changes it.
- Camera inversion is now player switch XOR device default.
- Camera Shake movement at the finish gate in a build (BUILD-WALK.md steps).
- Seen, older code: Render Scale row shows "1%" for 1.1; changing VSync moves the preset to Custom and the quality level Low -> Medium.

## Still open
None.

VERDICT: PASS
