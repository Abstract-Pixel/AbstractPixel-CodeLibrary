# 10 README: the front door the stranger reads

Type: docs      Blocked by: 18
Risk: small
Models: builder claude-sonnet-5-5, medium (the stranger and the owner read it, so not Haiku) · checker claude-haiku-5-5, high (every code block compiles, every step names a real menu or button) · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 120000 ≤ BUILDER_CAP · checker 80000 ≤ CHECKER_CAP · orchestrator 20000 ≤ ORCHESTRATOR_CAP · fix reserve 40000
Estimate basis: one README and XML comments on the public API, no pages.
Usage guide: about 6% of a 5-hour window.

## Why

The stranger test (ticket 12) may read only this README and the public API scripts (Q32). Docs pages come after the
fixes (Q38). So everything a new developer needs to get from nothing to a working menu must be here, short.

## Read first

- `AC/DESIGN.md` sections 3, 4, 6, 10, 11 and 12, `AC/DECISIONS.md` Q32, Q37, Q38, Q39. The Settings `GLOSSARY.md`.
- Game management's README as a shape to copy (`LIB/Modules/GameManagement/README.md`), and the save system's README
  (the stranger sets up saving from it).

## Must-haves

1. `Modules/Settings/README.md`, in this order:
   1. What to install (URP; Input System; Cinemachine and BroAudio optional, and what you lose without them) and the
      save system set-up it needs (a link to the save system README section, not a copy).
   2. The nine setup steps (DESIGN.md section 10), naming real menus and buttons.
   3. Showing the menu **without game management** (DESIGN.md 11.1 and 11.2): the Game Copy (Create Settings, or by
      hand as copies or Prefab Variants), the Content shape rule, On Click with `GameObject.SetActive`, and the
      smallest script for Escape / gamepad B and focus (the game's own code; the library adds no open/close script).
   4. Moving that menu to game management later (DESIGN.md 11.3), in numbered steps.
   5. The daily-API ladder: the five calls first (`Get`, `Set`, `Changed`, `ResetToDefaults`, `WhenLoaded`), advanced after.
   6. Make your own Setting (the four-line example) and your own Applier (`SettingApplier<TSetting>`).
   7. When something is wrong: the three most likely messages and what to do.
2. XML doc comments on every public member of `SettingsActions`, the Setting base classes and `SettingApplier<TSetting>`,
   because the stranger reads those scripts.
3. Every code block compiles: copied into an EditMode test file or a compile check.

## Done and verified

- Lint clean; the README's code compiles; every menu path in it exists in the Lab (checker opens each one).
- The README never names internal types or files outside the public API.

## Stale if

LIB/Modules/Settings/README.md LIB/Modules/Settings/Runtime/Public\ API

## From ticket NN

## From planning 2026-12-03

The README also covers, in the same plain steps: the Settings Page (search, tabs, opening a Setting, the range control),
"Set up scenes on save" and the toolbar button, Fix navigation, and the "Make a copy" window with its two choices.
