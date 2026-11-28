# S2 checks

| Id | Check | Result | Commit | Unity | Input | Stale if | Evidence |
|---|---|---|---|---|---|---|---|
| B-claim-1 | (builder) Toggle action opens overlay at time 0, Sample 01 | UNVERIFIED | 4f1cd03 | 7.0 | simulated device | Modules/GameManagement | BUILD-NOTES |
| B-claim-2 | (builder) real OS F8 with Game view focused toggles | UNVERIFIED | 4f1cd03 | 7.0 | real | Modules/GameManagement | BUILD-NOTES |
| B-claim-3 | (builder) Stack, effects, refusal, journal read in Sample 01 | UNVERIFIED | 4f1cd03 | 7.0 | code call | Modules/GameManagement | stills/ |
| B-claim-4 | (builder) 206/206 EditMode tests, Lab and Rally compile | UNVERIFIED | 4f1cd03 | 7.0 | none | Modules/GameManagement | BUILD-NOTES |
| V-compile | Lab clean compile, Debugger DLL newer than source, console: 1 error / 6 warnings present in console (baseline unknown, see P1 notes) | PASS | e77c976 (code = d5cf8fb) | 7000.0.0a16 | none | Modules/GameManagement | wait_compile FRESH |
| V-tests | AbstractPixel.GameManagement.Tests EditMode, whole assembly | PASS | e77c976 | 7000.0.0a16 | none | Modules/GameManagement | 206 passed, 0 failed |
| V-flow | Sample 01 PlayMode MinimalGameFlowTests | PASS | e77c976 | 7000.0.0a16 | code call | Modules/GameManagement | 1/1 |
| V-toggle-time1 | Toggle action (temp `` ` `` binding, queued keyboard event, Lab foregrounded) shows/hides overlay in Sample 01 Main Menu | PASS | 4f1cd03 | 7000.0.0a16 | simulated device | Modules/GameManagement/Runtime Modules/GameManagement/Editor | verify-stills/p2-menu-overlay.png |
| V-toggle-time0 | Same at time 0 (Pause, time=0), twice | PASS | 4f1cd03 | 7000.0.0a16 | simulated device | Modules/GameManagement/Runtime | verify-stills/p2-pause-overlay.png |
| V-pickless | Every overlay element PickingMode.Ignore and not focusable (36 elements, 0 bad) | PASS | 4f1cd03 | 7000.0.0a16 | code call | Modules/GameManagement/Runtime/Debugger | Chk.Picking |
| V-mouse | Mouse click on Play button with overlay shown reaches game (state Play) | PASS | 4f1cd03 | 7000.0.0a16 | simulated device | Modules/GameManagement/Runtime/Debugger | status text |
| V-keys | Esc pauses with overlay shown (Pause, time 0) | PASS | 4f1cd03 | 7000.0.0a16 | simulated device | Modules/GameManagement/Runtime/Debugger | status text |
| V-pad | Gamepad Dpad+South: no effect with overlay shown AND none with it hidden (identical; the sample menu did not react to my simulated pad either way) | NOT CHECKED | 4f1cd03 | 7000.0.0a16 | simulated device | Modules/GameManagement/Runtime | no baseline difference; need a menu that reacts to the pad (Rally P4) |
| V-scene | Scene reload in Play with overlay shown: still 1 overlay, still shown, state reset | PASS | 4f1cd03 | 7000.0.0a16 | code call | Modules/GameManagement/Runtime/Debugger | status text |
| V-two-play | Domain reload off, two Play sessions: 1 overlay, hidden at start, fresh journal (C6) | PASS | 4f1cd03 | 7000.0.0a16 | simulated device | Modules/GameManagement/Runtime/Debugger | status text |
| F1 | Script recompile during Play: overlay left dead (Instance null, UI emptied, toggle silent) | FAIL->fixed a525836 | a525836 | 7000.0.0a16 | none | Modules/GameManagement/Runtime/Debugger | seen once at 16:08 UTC; could not re-trigger a reload afterwards, so the fix is NOT re-verified (see PROGRESS-VERIFY) |
| V-tests2 | EditMode assembly after fix | PASS | 49713d2 | 7000.0.0a16 | none | Modules/GameManagement | 206/206 |
