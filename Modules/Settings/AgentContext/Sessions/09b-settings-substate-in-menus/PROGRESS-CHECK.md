# 09b checker A, session 1 (2026-12-05)
Start: library main cf14a5c5. Passes:
- [x] State: Lab GM 588/588, Core 11/11, Settings 146/146; lint GM + Settings 0 (Core asmdefs not in allow-list, old); 6.7 compile clean in GmStrangerTest (clone cf14a5c5) ctx ~130k
- [x] Row 1 fresh onboarding (real clicks) PASS for the setup part; F-P fixed on the way (ddf808a9) ctx ~228k
- [x] Row 2 Play, both paths PASS (session 2)
- [x] Rows 3 + 4 keyboard and virtual pad PASS (F-C keyboard selects on first arrow, by design)
- [x] Coupling review + state debugger still PASS
- [x] Owner clip videos/09b-settings-in-and-out-keys.mp4 ctx ~200k (session 2)
## Handover: CHECK-REPORT.md "Handover for the next checker A". CONTINUE (context 228k, near WRAP_AT).

Session 2 done: TESTED, hand to checker B (CHECK-REPORT.md session 2).

## Checker B (2026-12-05)
- Lint once: 11 old-name errors fixed, rerun 0.
- Review pass: PASS, 2 small readability fixes. GM suite 589/589.
- Notes F-A, F-B -> ticket 13; F-C, F-D -> ticket 17.
- GmStrangerTest restored.
