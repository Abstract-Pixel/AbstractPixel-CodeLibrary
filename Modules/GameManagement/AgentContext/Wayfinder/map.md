# Wayfinder map: game management, commercial-ready

**This file alone decides what runs next and in what order** (owner, 2026-11-27). Handoffs report what happened and may
suggest changes; they never pick the next session. If the owner asks for something else, do that and update this map.

## Destination

A game management module about 90% ready for the Unity Asset Store: deep state machine, validated setup, onboarding,
runtime debugger, in-Editor docs, Rally migrated with every flow matching today's behaviour, code stable in Unity 6.3,
6.7 and 7.

## Notes

- This map carries execution: tickets 04-12 build things, not only decide them.
- Domain: Unity runtime and editor tooling in AbstractPixelLibrary. Rally Shift is the dogfood project.
- Skills: prototype for looks; ui-uitk for editor UI; ui-ugui for menus; grilling + domain-modeling for owner
  questions; codebase-design for code shape; unity-pipeline and unity-cli for the Editor.
- Rules for single-ticket sessions: [../PLAN-OVERVIEW.md](../PLAN-OVERVIEW.md), [../ENGINEERING-RULES.md](../ENGINEERING-RULES.md)
  and [../DEFINITION-OF-DONE.md](../DEFINITION-OF-DONE.md). Mega run sessions follow their role brief.
- Tickets 10 onward run with `/feature-run` (orchestrator, builder, checker, hand-off). Its project facts are in
  [../PIPELINE.md](../PIPELINE.md), the run order is in [BRIEF.md](BRIEF.md), and token caps come from
  `~/.claude/skills/feature-run/LIMITS.md`. The old `gm-finish` budget plan is retired: nobody calls `budget start`.
- **Mega run (06 close-out, then 07-09):** finished. Its folder [mega-07-09/](mega-07-09/MEGA-TICKET.md) is history, except
  [mega-07-09/RALLY-DOGFOOD.md](mega-07-09/RALLY-DOGFOOD.md) (the Rally dev player recipe), which ticket 11f still uses.
- Hardening and docs follow the owner's answers in DECISIONS.md, "2026-11-29: planning grill for the last tickets".

## Route (work top to bottom; take the first open, unblocked ticket)

| # | Ticket | Type | Blocked by | Status |
|---|---|---|---|---|
| 01 | [Onboarding window look (7A-look)](tickets/01-onboarding-look.md) | prototype, HITL | none | done |
| 02 | [Debugger overlay look (8A-look)](tickets/02-debugger-overlay-look.md) | prototype, HITL | 01 | done |
| 03 | [Game State Debugger window look (8B-look)](tickets/03-debugger-window-look.md) | prototype, HITL | 02 | done |
| 04 | [Stability gate before any build](tickets/04-stability-gate.md) | task | none (before 05) | done |
| 05 | [Project Settings page build (6A-build)](tickets/05-settings-page-build.md) | implement | 01-04 | done |
| 06 | [State inspector and drawer build (6B-build)](tickets/06-state-inspector-build.md) | implement | 05 | done |
| 07 | [Onboarding window build (7A-build)](tickets/07-onboarding-build.md) | implement | 06 | done |
| 08 | [Debugger overlay build (8A-build)](tickets/08-debugger-overlay-build.md) | implement | 07 | done |
| 09 | [Game State Debugger window build (8B-build)](tickets/09-debugger-window-build.md) | implement | 08 | done |
| 10 | [Play-mode watchdog and the setup-toggle move to Preferences](tickets/10-watchdog.md) | implement | 09 | done |
| 11a | [Code read and scenario tables (no fixes)](tickets/11a-code-read.md) | task | 10 | done |
| 11b | [Fixes from the code read: mega ticket with four stages, A to D](tickets/11b-fixes-and-random-tests.md) | orchestration | 11a | done |
| 11b-A | [Stage A: state machine, scene start, destroyed objects, reload (12 rows)](tickets/11b-A-state-machine.md) | implement | 11a | done |
| 11b-B | [Stage B: input, settings, undo, speed (9 rows)](tickets/11b-B-input-settings.md) | implement | 11b-A | done |
| 11b-C | [Stage C: BroAudio package, the module works without it (1 row)](tickets/11b-C-broaudio-package.md) | implement | 11b-B | done |
| 11b-D | [Stage D: random-sequence tests and the 11b hand-off](tickets/11b-D-random-tests.md) | implement | 11b-C | done |
| 11b-E | [Stage E: leftovers of stages A to D, 20 rows (PASS, main 84f1206)](tickets/11b-E-leftovers.md) | implement | 11b-D | done |
| 11b-E2 | [Stage E2: last doable leftovers, 8 rows (builder checked, no checker by owner order)](tickets/11b-E2-leftovers-round-2.md) | implement | 11b-E | done |
| 13 | [Mega ticket A: stranger run, break on purpose, Rally, shared docs engine, owner walk sheet](tickets/13-mega-hardening-and-engine.md) (folds 11c, 11c2, 11f, 11g, 11h, 12a, 12b; 11d cut) | orchestration | 11b-E | open |
| 14 | [Mega ticket B: Game Management docs, API section, versions, code review, final hand-off](tickets/14-mega-docs-and-final.md) (folds 12c, 12d, 12e reshaped, 11e, 12g small, 12h; 12f cut) | orchestration | 13 | open |

**Replan 2026-11-30 (owner, weekly usage):** the open tickets 11c to 12h were cut and merged into the two mega tickets 13 and 14. Their old files stay in `tickets/` as detail sources only. Cut: 11d player walk (covered by earlier tests and the owner sheet), 12f new samples and tick-along pages, the eight decision pages of 12e, the page-by-page pass of 12g. Added by the owner: separate Requesters and Reactors pages and a docs section for every public API. The owner walk is a sheet the run writes, not a stop.

Tickets 11 and 12 were each split into the rows above (2026-11-29) so every ticket fits the executor's token caps. The old
single files `11-hardening-walk.md` and `12-docs-and-final-review.md` are gone, and every "From ticket NN" note in them was
carried into the ticket that does that work. Scope: no Save System documentation migration (owner); the Scene docs are not
reworked.

Ticket 04 runs no UI and needs Unity, so it may run beside the look tickets in its own session.
When a ticket closes: set its status here to `done`, add one line to "Decisions so far", and save its handoff in
`../Sessions/<ticket id>/HANDOFF.md`. Anything a later ticket needs goes into that ticket's file under
`## From ticket NN` (see PLAN-OVERVIEW, "Carry forward"). Those notes add must-haves or checks only; changing a
ticket's goal or the order here is the owner's call. In the mega run every handoff also has a **Next session**
section saying what to do next; it follows this map's order and never changes it.

## Decisions so far

- [Planning grill, rounds 1-3](../DECISIONS.md): architecture, edge cases, branches, asset locations; see DESIGN.md.
- [Session 1 flow inventory and helper audit](../FLOWS.md): parity baseline in [../Parity/](../Parity/README.md).
- [Session 2 core state machine](../Sessions/Session2/HANDOFF.html): plain C# `GameStateMachine`, 33 tests.
- [Session 3 adapters and sink](../Sessions/Session3/HANDOFF.html): Unity sink and driver, input source, requesters, reactors; 74 tests.
- [Session 4 Rally migration](../Sessions/Session4/HANDOFF.html): Rally on the new system, parity gate 18/18, old system deleted.
- [Session 4B names and folders](../Sessions/Session4B/HANDOFF.html): 15 renames per [../NAMING.md](../NAMING.md). Its Rally checks and Lab flow-test rerun were never run; now ticket 04.
- [Session 5 UI grill](../Sessions/Session5/HANDOFF.md): spec in GRILL-RESULTS.md; one UI piece per session, look first.
- [Session 6A settings page look](../Sessions/Session6A/HANDOFF.md): approved; style rules in [../UI-STYLE.md](../UI-STYLE.md).
- [Session 6B state inspector look](../Sessions/Session6B/HANDOFF.md): approved; long names and real Input comparison required in the build.
- Replan (2026-11-27, owner): every look first (01-03), then a stability gate, then every build in order, then the
  watchdog, a hardening walk and docs. This map is the only source of the route. Old `gm-commercial` budget plan
  closed (127% spent of 77%); `gm-finish` covers the rest.
- [Session 7A-look onboarding window look](../Sessions/7A-look/HANDOFF.md): approved, all 7 pages (not just 06-08);
  adds a per-menu "Settings screen" choice on step 4; style rules added to UI-STYLE.md. Q21 resolved: base menu
  prefabs exist, a Settings menu prefab does not yet.
- [Session 8A-look debugger overlay look](../Sessions/8A-look/HANDOFF.md): approved; journal grouped into numbered,
  indexed transitions with event icons, plus a per-state colour dot shared with the stack row; style rules added to
  UI-STYLE.md. Ticket 08 (build) still needs a real deterministic state-colour assignment and a decision on long
  state names on the overlay.
- [Session 8B-look debugger window look](../Sessions/8B-look/HANDOFF.md): approved; also a working proof of concept
  (resizable footer, multi-select outcome filter, sort toggle, click-to-navigate to the GameManagement sample's own
  assets) built at the owner's request, beyond the ticket's look-only scope; style rules added to UI-STYLE.md. Ticket
  09 (build) still needs real journal data, real click-to-navigate targets and a real per-row changed-fields model
  for the footer.
- [Ticket 04 stability gate](../Sessions/04-stability-gate/HANDOFF.md): green in Rally and the Lab, 0 errors on Unity
  6.7 (25 warnings outside GameManagement, carried to ticket 11). Code on `game-management-rework` merged into `main`,
  docs on `main`; push per ticket.
- [Ticket 05 settings page build](../Sessions/05-settings-page-build/HANDOFF.md): page live in the Lab and Rally (6.3);
  shared editor look moved to `AbstractPixel.Core.Editor.UI`; sub-state boxes start at the rank badge (owner). Drop,
  reorder and Rally data checked; the owner dropped the other hand checks (ticket 11). Open: sample settings inside a
  package are editable. Notes carried to tickets 06, 07, 11 and 12.
- [Ticket 06 state inspector build](../Sessions/06-state-inspector-build/HANDOFF.md): inspector and state field drawer
  committed and merged (`96ebe07`), pushed; Rally on it (R1-R4 pass, 6.3). No verifier verdict: the owner skipped it as
  already verified. Mouse checks and a few re-checks go to ticket 11. Notes carried to tickets 07 and 11.
- [Ticket 07 onboarding window build](../Sessions/07-onboarding-build/HANDOFF.md): window, builder, Settings Menu prefab,
  package settings read-only, SystemPill committed and merged (`68c65b1` on gmr), pushed; Rally on it (R1, R4, R5 pass, 6.3).
  No verifier, skipped by the owner. Unchecked items go to ticket 11. Notes carried to tickets 08, 09 and 11.
- [Ticket 08 debugger overlay build](../Sessions/08-debugger-overlay-build/HANDOFF.md): overlay, state colours, build
  rule (code and UI assets only in the Editor, Development Builds and opted-in releases) and the live Debugger card
  committed and merged (`ddee154` on gmr), pushed. Verified: 8 passes, 3 bugs fixed, real builds B1/B2. Rally dev player
  P2-P8 and parity with the owner's catalog are NOT POSSIBLE UNATTENDED (Rally's Start/Play order, owner's reorder in
  progress); carried to tickets 09, 11 and S4.
- [Ticket 09 debugger window build](../Sessions/09-debugger-window-build/HANDOFF.md): window (multi-select outcome filter,
  Newest/Oldest, stable row number, changed-only footer, click-to-navigate with greyed reasons) committed and merged
  (`23fa5c5` on gmr), pushed. Verified: 5 passes, 5 bugs fixed (headers, destroyed link, reactors after script reload,
  static cache warning, machine held its last requester), 259 tests. Rally Play (R7, R8, parity) and docked layout over a
  reload are NOT POSSIBLE UNATTENDED; carried to ticket 11. Names that differ only after about 28 characters are accepted.
- [Planning grill for the last tickets (2026-11-29)](../DECISIONS.md): stable means a clean developer journey; the hardening method
  copies the scene system's; one shared docs engine, no Save System migration, Scene docs unchanged; Game Management docs built in the
  Scene format, then improved page by page; Rally's order is correct and Play must be requested again after Start leaves; the
  Preferences move is part of ticket 10. Tickets 10 to 12 became 17 tickets, run by `/feature-run` ([BRIEF.md](BRIEF.md)).
- [Ticket 10 watchdog](../Sessions/10-watchdog/HANDOFF.md): warn-only watchdog (rules A and B, 3 s grace, one warning per episode, Editor and Development Builds only, off with "Warn when effects differ") and the setup-window toggle on Preferences pages (Game Management, Scenes). Verified live in Sample 01: no warning in the normal flows, one correct warning for each of the four problems, domain reload off and a real script reload. A real Esc unlock of the cursor, real gamepad and Rally Play are NOT POSSIBLE UNATTENDED; carried to 11h and 11f/11g.
- [Ticket 11a code read](../Sessions/11a-code-read/FAILURE-SCENARIOS.md): 30 failure rows (11 high, 11 medium, 8 low; F01 to F05 reproduced by the checker), 71 workflow scenarios; Rally levels 5 to 13 have no Play requester (F30); high plus medium is 22, so the gate fired; 11b is now a four-stage mega ticket.
- [Ticket 11b mega ticket (2026-11-29, /feature-plan)](tickets/11b-fixes-and-random-tests.md): four stages run in order, A (12 rows), B (9 rows), C (1 row), D (random tests and the hand-off); each stage has a verifier, A and B with two sessions. It replaces the ten-part split of the same day, at the owner's request (fewer tickets). Area 8 has no high or medium row, so no stage.
- [Ticket 11b-B (2026-11-30)](../Sessions/11b-B-input-settings/VERIFY-1.md): input, settings, undo and speed rows F06, F10, F11, F16 to F21 fixed and checked (361 of 361, F11/F16/F17/F20 tests fail on the old code, Rally 6.3 clean); one review fix (toggle unsubscribe); notes N4 and N5 for the owner walk (11h); mouse, gamepad and by-eye checks NOT POSSIBLE UNATTENDED go to 11h.
- [Ticket 11b-D (2026-11-30)](../Sessions/11b-D-random-tests/VERIFY-1.md): seeded random-sequence tests (2000 sequences of 30 steps, 10 states, five rules (a) to (e)), 20 builder seeds plus 3 checker seeds pass; one rule hole found and fixed in the tests (a refusal that also closed a state); no machine bug found; all four breaks caught. 419 of 419 module tests. This closes the mega ticket 11b.
- [Ticket 11b-E and E2 (2026-11-30)](../Sessions/11b-E-leftovers/HANDOFF.md): leftovers stage: 20 rows built in 4 batches, checker PASS on main 84f1206 (bug B1 fixed), then round E2 (8 rows, lint --all 0, narrow debugger layout, Rally clone on gmr tip). Still open (a person must do it): mouse, gamepad, ear, Steam Deck, cancelled-build click, Rally save v2 (11f), Rally font loss, Lab owner files, N4 wording.

## Decisions 2026-11-30

- Weekly budget left is about 47%. Plan: mega A about 21%, mega B about 15%, stage E about 4% (estimates, rough).
- Owner gates 11h and 12g no longer stop the run. They are files the owner reads and answers later: `OWNER-WALK.md` (ticket 13) and `DOCS-REVIEW.md` (ticket 14).

- Ticket 14 stage 5 part 1 (2026-12-01): warnings cleaned on Unity 7 and 6.7 (statics attributes, CS0108, CS0618 in the sample test), docs files updated; row 14 stays `open` until the code review (stage 5 item 2) and the final hand-off are done. Unity 7 no longer defines `DEVELOPMENT_BUILD`: the watchdog guard needs a follow-up.

## Not yet specified

- Whether Rally's own folder `Assets/[1]Project/ProjectServices/GameManagment` is renamed (owner decides).
- Which Scene docs improvements become tickets (ticket 12g lists ideas; the owner decides).
- Whether a "Play ended" hint is wanted in the debugger window (decided in ticket 11c2).

Settled since the last revision: the ease curve exists (`TimeScaleEaseCurve`); the docs topic list is in tickets 12c to 12e;
Rally's Start and Play order is in DECISIONS.md ("Rally's Start and Play order").

## Out of scope

- Settings menu commercial readiness (needs its own plan).
- Asset Store packaging, demo art, translations, old Input Manager, audio backends other than BroAudio.
- Full side-by-side effect compare in the debugger (nice-to-have only if ticket 09 has budget left).
