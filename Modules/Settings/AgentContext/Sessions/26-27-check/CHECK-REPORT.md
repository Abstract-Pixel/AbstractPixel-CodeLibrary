# Check report: tickets 26 + 27 (Sonnet checker, 2026-12-10)

## State
- Library HEAD 4894e002 = builder's last commit. SettingsStrangerTest and GmStrangerTest library clones on the same hash.
- Both test projects open on 6000.7.0f1, ready, not compiling.

## Passes (my own runs, SettingsStrangerTest / GmStrangerTest on 6.7 LTS)
- Settings EditMode 313/313, Onboarding 13/13, Save System 503/503.
- Game Management 601/606: the same 5 known failures the builder listed (project GM fixtures). Not new.
- LOOK: `27-stills/gm-page4-small-after.png` (title wraps, nothing cut), `27-stills/sheet-menu-1280x720.png` (5 tabs, header, list, Back clear of each other). OK.

## Found
- Frame Rate not applied while VSync is on: BY DESIGN, not a bug. `SettingsRegistryTemplate.asset` gives Frame Rate a
  `DependencyRule_IntComparison` on VSync, so Frame Rate is unavailable (Apply is not called) while VSync is on. Its
  description says so ("locked if V-Sync is enabled"). Unity also ignores targetFrameRate while vSyncCount > 0.
- Fixed: 0. Bug list: none.

## Still open (owner or later tickets, already in ticket 27)
- Beta Editor uninstall needs an administrator terminal.
- NEEDS BUILD: Screen Resolution, Screen Mode, Monitor Display Output; UAC0009 Development Build proof.
- Follow-ups: Save System sample URP components (11 guard tests), GM onboarding fixtures (4-5 tests).
- Not rechecked by me: PLAY rows (upscalers, sample 01) - builder evidence stills/tests accepted.

VERDICT: PASS
