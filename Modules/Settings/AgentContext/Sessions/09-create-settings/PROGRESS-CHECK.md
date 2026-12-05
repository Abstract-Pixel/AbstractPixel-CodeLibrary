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
