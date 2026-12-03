# 05 check report (part A, unfinished)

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
None.

## Still open
- B1 (above).
- Rally settings walk, Unity 6.7 compile, Rally build walk with the ticket's rows: not done (see PROGRESS-CHECK.md Handover).
