# 06 progress (checker)
START-READ: ~120k (tools and system prompt ~70k; brief, CHECKER, VERIFY, ticket, PROGRESS, BUILD-NOTES, PIPELINE, TRAPS)
Tier: medium (sections 1 to 6 in one session). Builder commits a0544b28..512445d5.

## Passes
- [x] 1 State: repo status, Rally hashes before, lint, Lab compile, Lab EditMode + PlayMode tests, Rally compile. ctx 163k
- [~] 2 (part: FPS counter PASS, row labels fixed; Upscaler/Reset not reached) ctx 215k, then WRAP_AT: handover in CHECK-REPORT.md
- [x] 2 Rally PLAY (checker B): B1 fixed; Upscaler list, Off/FSR 1/STP read back from the URP asset, STP forces MSAA off and Off restores it, Render Scale unavailable while Off (fixed B3), stills at about 0.5, Reset on Display. ctx 250k: WRAP_AT, handover in CHECK-REPORT.md
- [x] 3 Rally build walk (checker C): BUILD-WALK.md. All rows PASS except STP in a build: B4 OPEN (errors every frame, STP shaders stripped). Owner save and files restored, hashes match. ctx ~230k: WRAP_AT, handover in CHECK-REPORT.md
- [ ] 4 Owner clip: UI Scale on on-screen runtime UI (OWNER-REQUESTS item 2)
- [ ] 5 FSR 2/3/4 on NVIDIA in GmStrangerTest (6.7)
- [ ] 6 Review + report + close

## Notes
- Fixed: FpsCounterOverlay static gave Unity 6.7+/7 warning UAL0010/UAL0013 (new Settings warning). Added the guarded
  NoAutoStaticsCleanup attribute like the other Settings statics. 94847f8a. Lab recompile: only ticket 05's 2 CS0618 left.
- Not from 06: BaseSettingsMenu.prefab import error (4 missing nested prefab guids) was already there at a1568240.
- Builder's s06_walk.json pointed at `Levels/Level2/level2.unity` (wrong path); my copy is scenarios/c06_walk.json.
