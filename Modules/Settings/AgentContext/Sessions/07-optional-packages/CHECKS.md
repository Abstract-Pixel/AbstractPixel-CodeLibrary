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
| Walk 2: change brightness, motion blur, master volume, FOV, resolution, preset | PLAY | PASS | aa4480ee | Real mouse clicks (gamepad inside an open dropdown list does not line up in the rig): save after = brightness 1.55, motion blur 0.49, master 0.40, FOV 97.8, 1680 x 1050, preset Low then Custom; stills/c07_walk_change_*.png; only errors: old Achievements save, Steam closed | LIB/Modules/Settings/Runtime |
| Walk 3 after a change | PLAY | PASS | aa4480ee | New Play: Display shows 1680 x 1050, FOV 95%, brightness and 30 FPS from the save (stills/c07_pad_opens_on_first_row.png); save unchanged by 3 later Play runs | LIB/Modules/Settings/Runtime |
| Walk 4: levels 2 and 9 | PLAY | PASS | aa4480ee | stills/c07_walk_l2_level.png (+1.55 EV visibly bright), c07_walk_l9_level.png; assert CinemachineImpulseListener.Gain = 1.0 (Camera Shake, Cinemachine part) passed in both. Motion blur not visible in a still | LIB/Modules/Settings/Runtime |
| Walk 5: deleted save, defaults | PLAY | PASS | aa4480ee | `c05_walk_fresh` on a throwaway save (no settings file at all), gamepad: Display shows defaults (1920 x 1080, Exclusive Fullscreen, FOV 64% = 70, brightness 0.0%, UI scale 100%, 90 FPS first launch, VSync Off, FPS Off), first row selected; console only the Steam-closed error, no `[Settings]` line. stills/c07_walk5_fresh_display.png | LIB/Modules/Settings/Runtime |
| Gamepad: Settings opens on the first row, not Reset to Defaults | PLAY | PASS | aa4480ee | Before: selected = "Reset To Defaults" (South reset Display). After fix: selected = "Dropdown" (Screen Resolution), stills/c07_pad_opens_on_first_row.png | LIB/Modules/Settings/Runtime |
| Rally build walk | BUILD | PASS | aa4480ee | BUILD-WALK.md: dev player with Cinemachine and BroAudio, both guards on in the player DLL; resolution, mode, VSync, preset, master volume, FOV and Camera Shake applied and back after a restart; Player.log clean. Older bug B1 (saved volume not sent to BroAudio at start) found, carried to ticket 07b | LIB/Modules/Settings/Runtime |
| Unity 6.7 in GmStrangerTest | BUILD | PASS | aa4480ee | GmStrangerTest clone moved 061f5540 -> aa4480ee, recompile: Settings DLL fresh, 0 error CS; Settings warnings only CanvasScalerSizes CS0618 (ticket 05). Its old local UrpUpscaler.cs draft (already on main as 1b4ab09a) copied to the scratchpad, then reset | LIB/Modules/Settings/Runtime LIB/Modules/Settings/Editor |
| Owner files | TEST | PASS | aa4480ee | Rally status + 31 hashes match (check/); owner save 20/20 restored | |
