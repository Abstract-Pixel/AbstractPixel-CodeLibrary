# 07 checks
START-READ: ~110k (tools and system prompt ~60k; CHECKER, VERIFY, ticket, BUILD-NOTES, PIPELINE, TRAPS)

| Id | Kind | Result | Commit | Evidence | Stale if |
|---|---|---|---|---|---|
| Lab compile | TEST | PASS | 48ebc754 | 0 errors; only ticket 05's 2 CS0618 in CanvasScalerSizes. Builder's MissingPackageReport added UAL0010/UAL0013, fixed 48ebc754 | LIB/Modules/Settings/Runtime |
| Rally compile | TEST | PASS | 48ebc754 | Rally clone on 48ebc754, recompile FRESH, 0 errors | LIB/Modules/Settings/Runtime |
| Lint | TEST | PASS | 9180d1bd | `lint_gm.sh --since 19d0aa12`: 20 files, 0 errors, 0 warnings | LIB/Modules/Settings/Runtime LIB/Modules/Settings/Editor |
| EditMode suite | TEST | PASS | 48ebc754 | 61/61 (incl. RenderScaleDisplayTests) | LIB/Modules/Settings/Runtime LIB/Modules/Settings/Tests |
| PlayMode suite | TEST | PASS | 48ebc754 | 6/6 (`test status`) | LIB/Modules/Settings/Runtime LIB/Modules/Settings/Tests |
| Scratch URP only / +Cinemachine / +BroAudio | BUILD | PASS (builder) | 9180d1bd | BUILD-NOTES "Checked"; not repeated | LIB/Modules/Settings/Runtime LIB/Modules/Settings/Editor |
| Walk 1: every tab opens, rows show name + value, Registry no missing type | PLAY | PASS | 48ebc754 | stills/c07_tabs_c07_tab1-5.png; Temp/ProbeRuns: no `[Settings]` line, only Steam init error (Steam closed) | LIB/Modules/Settings/Runtime |
| Walk 3: saved values come back on entering Play (real save) | PLAY | PASS (load only) | 48ebc754 | stills/c07_walk_reenter_display.png: brightness 1.0, 1920x1080, Exclusive Fullscreen, 90 FPS = owner's Settings.json | LIB/Modules/Settings/Runtime |
| Walk 2: change brightness, motion blur, master volume, FOV, resolution, preset | PLAY | UNVERIFIED | | c07_walk_change ran out of step (dropdowns stayed open, see handover); preset Medium and its dependents did save | LIB/Modules/Settings/Runtime |
| Walk 3 after a change, walk 4 levels 2 and 9, walk 5 deleted save | PLAY | UNVERIFIED | | not run | LIB/Modules/Settings/Runtime |
| Rally build walk | BUILD | UNVERIFIED | | not run | LIB/Modules/Settings/Runtime |
| Unity 6.7 in GmStrangerTest | BUILD | UNVERIFIED | | not run | LIB/Modules/Settings/Runtime LIB/Modules/Settings/Editor |
| Owner files | TEST | PASS | | Rally status + 31 hashes match (check/); owner save 20/20 restored | |
