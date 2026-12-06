# 12 Stranger test: a new developer sets up Settings without game management

Type: implement (special loop)      Blocked by: 10
Risk: medium
Models: builder (the stranger) claude-haiku-5-5, high (Q32, owner's choice) · checker none here (ticket 13's second stranger checks the fixes) · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 250000 ≤ BUILDER_CAP · checker 0 · orchestrator 40000 ≤ ORCHESTRATOR_CAP · fix reserve 0 (ticket 13 fixes)
Estimate basis: game management's stranger test (11c), smaller game, a cheaper model.
Usage guide: about 12% of a 5-hour window.

## Why (owner, Q32, Q33, Q37, Q39)

A lesser agent with nothing but the README and the public API scripts sets up Settings in a game that does **not**
use game management, with a working menu. If it cannot, a real developer will struggle too. Its report is the bug list
for ticket 13. It also measures how much code a game without game management writes by hand for its menu: that number
shows how raw the standalone path is.

## Read first (orchestrator only; the stranger reads only `../STRANGER-PROMPT.md`)

- `../../PIPELINE.md`, `../STRANGER-PROMPT.md`, `AC/Sessions/10-readme/HANDOFF.md`.
- Game management's ticket `GMAC/Wayfinder/tickets/11c-stranger-test.md`: same loop, proven.

## Loop for this ticket (differs from the usual loop)

1. **Prepare** (orchestrator): library `main` has tickets 01 to 10 committed and the Settings module is clean in git.
   Make `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\SettingsStrangerTest`: an empty URP project on Unity 6.7
   (`unity-cli`), `git init`, the library as a git submodule at `LocalPackages/AbstractPixelLibrary` at library `main`'s
   HEAD, the `file:` line in `Packages/manifest.json`, and BroAudio copied from the Lab into `Assets/` (as if the
   developer had imported it from the Asset Store; it cannot be downloaded by an agent). Nothing else: no save config,
   no Settings, no game management set-up. Note the commit.
2. **Builder = the stranger.** Start it with `Read <path to STRANGER-PROMPT.md> and follow it. PROJECT_FOLDER: ...
   LIBRARY_COMMIT: ...` and `cwd` set to the project folder, so it loads no Lab instructions or memory. Not the builder
   template. If the app refuses the `cwd`, print the prompt for the owner to start.
3. **Gate by files:** `REPORT.md` exists in the project folder with all eight sections. Copy it and `Stills/` into
   `AC/Sessions/12-stranger-test/`.
4. Close: hand-off lists the difficulties by severity and the hand-written menu code (files, lines). Status `done`.

## Must-haves

1. The stranger finishes with a report whose Outcome table rates the six rules of the prompt.
2. The orchestrator checks the "files I opened" list against the allowed list. A file outside it is a finding.
3. Re-size gate: more than 12 difficulties of severity blocked or slowed, plus the code read's high and medium
   findings, over 15 together: stop and tell the owner before ticket 13 (Q35).

## Done and verified

- `AC/Sessions/12-stranger-test/` holds REPORT.md and the stills. The project stays where it is, outside every repo.
- Library and Lab git status unchanged by this ticket.

## Stale if

LIB/Modules/Settings/README.md LIB/Modules/Settings/Runtime

## From ticket NN

## Owner additions (2026-12-06)
- Before the stranger starts, the orchestrator (or a builder) makes the test project ready: clean compile, no Console errors, no pop-ups, Editor open. The stranger only sets up and uses the Settings system.
- The stranger also reports readability: is each window, header, label and message easy to read and understand? Each unclear spot becomes a fix in ticket 13.
- Every step must be attempted. "Not tested" is not allowed. If a step cannot be done, the stranger writes BLOCKED with what it tried and what stopped it.
- What the stranger may read: the public API (public types and members only), the README, the docs pages and the onboarding window. It may not open Runtime/Editor internals, internal or private code, tests, AgentContext or samples' source. Give it no file paths beyond those. If it needs something only internals would answer, that is a docs or API gap to report, not a reason to look.
- Model: the pool's Haiku medium session (owner, 2026-12-06: a novice who wants it running, not a fixer). Haiku high is the spare if medium stalls on tool use rather than on the Settings system.
