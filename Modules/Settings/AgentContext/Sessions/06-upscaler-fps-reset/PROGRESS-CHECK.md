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

## Checker D (2026-12-04)
START-READ ~122k. Passes: B4 fix, rerun STP row in the player, pass 4 (UI Scale clip), pass 6 (review + close). Pass 5 OWNER.
- [x] B4 fix: test `StpIsNotOfferedWhenTheBuildHasNoStpResources` failed first (compile), passes; Lab EditMode 59/59.
  Library 1c1d9162 + 9256226d (6.3 path call missed, caught by the Rally compile). Rally clone fast-forwarded to 9256226d
  (5 untracked Unity metas that blocked it moved to scratchpad `rally-lib-metas`). Lab and Rally compile clean,
  `UrpUpscaler.StpCanRun()` is true in both Editors. ctx ~150k
- [x] STP row rerun in the dev player at 9256226d: PASS (BUILD-WALK.md). Owner save 20/20, owner files 17/17 restored.
- [x] 4 UI Scale clip: videos/level2_ui_scale_100_80_130_100.mp4 (1.1 MB). Banner smaller at 80%, bigger at 130%
  (partly off the bottom: Rally layout), dashboard unchanged. ctx 196k
- [x] 6 Review + close: VERDICT PASS. Map 06 done; leftovers in ticket 07. ctx ~220k
