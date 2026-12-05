# 09d checker A progress (GmStrangerTest, Unity 6000.7.0b4)

Passes:
1. State: clone to HEAD, compile, lint, Settings EditMode tests
2. Rows 1-3 LOOK: window pages, menu item, Settings Page "Open Settings setup"
3. Row 4 PLAY, order A: Settings window first, then game management onboarding (real clicks)
4. Row 4 PLAY, order B: game management first, then Settings window (real clicks)
5. Row 7 clip: clean project -> window -> finished menu in Play (low-res, inside Unity)
6. Rows 5-6 quick TEST/LOOK; surprises

Log:
- pass 1 done: compile error found and fixed (35dc93af, `existing.MENU_PATH` -> `MenuPath`); 0 errors, old warnings
  only; lint 22 files 0/0; tests 152/152 on a clean project (6 fail while the project already holds a Settings copy:
  see CHECK-REPORT). ctx 120k
- passes 2, 3, 5 done (rows 1, 2 LOOK + order A PLAY + clip): real clicks on the second screen (main screen is covered by
  a Windows Security layer, not touched). Stills ca-r1-*, ca-r4a-*; clip videos/09d-settings-setup-clean-to-play.mp4.
  Found: rail text cut off; last page says "press Fill Rows" after Fill Rows was done. ctx 221k
- pass 4 (order B) and 6 done; report, bug list B1-B3, CHECKS.md written. ctx ~250k: stopped at WRAP_AT, handover in CHECK-REPORT.

## Checker B
- B1-B3 fixed (c77699c8), compile 0 errors, tests 154/154 with a copy present, lint 0/0, LOOK stills cb-*, review
  PASS, project restored, VERDICT PASS.
