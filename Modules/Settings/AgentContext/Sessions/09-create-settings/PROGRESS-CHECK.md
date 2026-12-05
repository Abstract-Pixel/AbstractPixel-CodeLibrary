# 09 checker A: passes

Start: library HEAD d3c2c277, ctx 125k at start (system prompt, tools, memory, reading).

- [x] 1 State (PASS; lint fixes 4f089ba9) ctx 150k: Lab compile, Settings + GM EditMode, lint once; fix 3 small lint findings
- [x] 2 Order 8 PASS ctx 189k ; PLAY (GM onboarding first, then Create Settings) in fresh GmStrangerTest
- [ ] 3 Order 7 STOPPED (Windows Security window, see CHECK-REPORT) ctx 215k ; PLAY (Create Settings first, then GM onboarding)
- [ ] 4 Must-have 6 hand-over path ("use my own menu")
- [ ] 5 Int slider Row PLAY
- [ ] 6 Owner clip
- [ ] 7 08b leftovers (missing-script row), orchestrator notes, CHECK-REPORT.md

## Checker A, session 2 (2026-12-05)
Start ctx ~125k. GmStrangerTest Editor had crashed (Bug Reporter 1:26 AM, left open); reopened via unity CLI. Its library clone moved to 427671a1.
Real input only through scratchpad helpers that refuse unless the window under the mouse / in front belongs to the GmStrangerTest Unity process (pid 70432). Windows Security (PickerHost) never touched.
- [x] Order 7 PASS ctx 184k (stills c2-o7-01..11)
- [ ] Hand-over path (must-have 6) NOT STARTED
- [~] Int slider Row PLAY partial (F7 fixed on the way) ctx 215k
- [ ] Create Settings clip NOT STARTED
## Handover: see CHECK-REPORT.md "Checker A, session 2". CONTINUE.

## Checker A, session 3 (2026-12-05)
Start ctx 111k. GmStrangerTest Editor open (pid 70432), Play stopped.
- [x] Int slider Row PLAY ctx ~150k: PASS through Input System device events (stills c3-int-01..04). OS-injected keys and mouse moves never reach the 6.7 Editor's Input System (keyboard never updates; mouse buttons do, position never moves), so the drag was queued as Input System mouse states.
- [x] Hand-over path (must-have 6) PASS (stills c3-hand-01..06), manual steps listed in CHECK-REPORT
- [ ] Create Settings clip
- [ ] 08b missing-script row, VERDICT line
- [-] Create Settings clip: not recorded (menu not finished: B2)
- [-] 08b missing-script row: bug list B3
## Handover: CHECK-REPORT.md "Checker A, session 3". ctx 225k.

## Checker B2 (re-check after bug round 2, 2026-12-05)
Start ctx ~60k. GmStrangerTest (6.7.0b4) library clone moved 1b0bd50c -> d11564e0. Lint since a5367c54: 0/0. Fresh Game Copy in Assets/CheckerB2 (GameCopyMaker.Make + Ultra), Fill Rows all tabs (+9 +11 +5 +7), Graphics +6 copied Rows in the scenes.
- [x] B2 PASS ctx 195k: under a default game Canvas and as its own Canvas, 1280x800 and 1920x1080, Display + Graphics (stills cb2-b2-*)
- [~] B4: Editor Play gets no OS input (Keyboard.lastUpdateTime stays 0.17 s); building a dev player of OwnCanvas.unity + B2Probe for real keys. ctx 202k
- [x] B4 FAIL ctx ~240k (scroll follows; Down jumps to the Display tab button). Clip not recorded. Handover in CHECK-REPORT.md "Checker B2".

## Checker B3 (re-check after bug round 3, 2026-12-05)
Start ctx ~60k. GmStrangerTest clone d11564e0 -> ff3144a9, compile clean.
- [x] B4 real keys: PASS for the walk (Graphics + Display), entry by script (B5 new) ctx ~200k
- [x] F1 found and fixed on the way (template names for Upscaler, FPS Counter) 93e78bc3
- [x] Create Settings clip recorded (Display tab, real keys + wheel) ctx ~235k
- [x] B4 CLOSED, B5 added, CHECK-REPORT VERDICT line ctx 240k
