# Wayfinder map: Settings, easier and cleaner

**This file alone decides what runs next and holds every ticket's status**, in single-ticket mode and in mega mode.
Hand-offs, mega files and `ORCH-STATE.md` never decide the next ticket. If the owner asks for something else, do that
and update this map.

## Destination

The Settings module keeps its shape (Registry, Settings, Settings Manager, uGUI Rows), but:

- the code is small and plain enough that the owner can read any script and know what it does without asking an agent;
- a new game sets up settings in about 9 steps from the Settings Page, with no per-level components and no Settings
  Manager in any scene (it starts itself, so no race conditions);
- a game without game management can show the menu by itself, and hand it to game management later;
- one small public API reads, changes, resets and listens to any Setting, and says when Settings are Loaded;
- only the Settings players use are added (Upscaler, Reset to Defaults, Camera Shake, UI Scale, FPS counter);
- it works in Rally Shift (Unity 6.3, save v1) and the Lab (Unity 7, save v2), and compiles on Unity 6.7;
- a stranger with only the README and the public API sets it up (hardening), and the whole module was read for bugs;
- in-Editor docs pages exist (their window waits for game management's shared docs engine).

Finished within 1.5 weekly usage windows at most. Why: [../ANALYSIS.md](../ANALYSIS.md). What:
[../DESIGN.md](../DESIGN.md). Owner's answers: [../DECISIONS.md](../DECISIONS.md).

## Notes

- This map carries execution: tickets build things.
- Project facts, commands, close checks, the Rally settings walk: [../PIPELINE.md](../PIPELINE.md). Run order, models and
  usage guide: [BRIEF.md](BRIEF.md). Words: the Settings [GLOSSARY.md](../../GLOSSARY.md).
- Skills: `codebase-design` for code shape; `ui-ugui` for Rows and the menu; `ui-uitk` for the Settings Page;
  `prototype` for ticket 01; `urp-postprocessing` for the Settings Volume; `unity-pipeline` and `unity-cli` for the Editors.
- Never run a Settings session while a game management session is building or checking (PIPELINE.md).

## How to run: single tickets, mega tickets, and switching between them

Both modes run **the same tickets with the same headers and the same close**. A mega ticket is only a named list of
2 or 3 tickets from this map, run one after the other in one go. That is why you can switch at any ticket boundary.

1. **Find what is next.** From the Lab root:
   `bash LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Tools/next_ticket.sh` (add `--all` for every row).
   It lists every ticket that can run now, with the single and the mega command, or says which ticket is half done.
2. **Single ticket.** `/feature-run run <BRIEF.md path> only <ticket id>`. Or by hand, two sessions:
   `/feature-run build <ticket file>`, then a new session `/feature-run check <ticket file>`, then the hand-off.
3. **Mega ticket.** `/feature-run run <mega/Mx-*.md path>`. The orchestrator runs each ticket of the group that is not
   `done` and not blocked, in the group's order, with the normal per-ticket loop.
4. **Switching.** Allowed whenever no row below says `building` or `checking`. If one does, the next session, in either
   mode, finishes that ticket first from its session folder. A mega group whose first ticket was already done in
   single mode starts at its next ticket. Nothing else needs to change.

Rules that keep the switch safe:

- **Status lives only in the Status column below.** Values: `open`, `building`, `checking`, `done`. The session (or
  orchestrator) that starts a role sets `building` or `checking`; the close sets `done`. Nothing else edits a row.
- **"Blocked by" names tickets only, never mega groups.** `GM-12b` means ticket 12b on the game management map; the
  script reads its status there.
- **Owner gates are tickets** (01 and 16), never lines inside a mega file, the brief or a state file. Tickets 02's
  check and 11 run on Opus, which only the owner can start: the orchestrator prints the line and stops.
- **A blocked ticket inside a mega group is skipped, left `open`, and reported.** The group still finishes.
- **`ORCH-STATE.md` is a ledger** (session ids, usage). On resume the orchestrator re-reads this map. If they disagree,
  this map wins. It never holds "run scope" or gate lines.
- **Hand-offs report.** They never say "next session: X" as an order.
- **Stop only at a ticket boundary.** A mega run that hits a usage limit finishes the role in hand, writes its notes,
  leaves the status true, and stops. Any mode resumes from here.

## Route (in-progress tickets first, then the first ticket whose "Blocked by" is done)

| # | Ticket | Type | Blocked by | Mega | Status |
|---|---|---|---|---|---|
| 01 | [Look of the Settings Page, Preset table and Create Settings](tickets/01-settings-page-look.md) | prototype, owner | none | none | open |
| 02 | [Core cleanup: one face, defaults in constructors, Save Keys, Rally's Registry moves out](tickets/02-core-cleanup.md) | implement | none | M1 | open |
| 03 | [The manager starts itself; one way to change a Setting; saving; WhenLoaded; save v1 and v2](tickets/03-one-change-path.md) | implement | 02 | M1 | open |
| 04 | [Settings Volume: brightness, motion blur and anti-aliasing with no per-level setup](tickets/04-settings-volume.md) | implement | 03 | M2 | open |
| 05 | [Appliers know their Setting; Camera Shake and UI Scale with zero setup](tickets/05-appliers-shake-ui-scale.md) | implement | 04 | M2 | open |
| 06 | [Upscaler, FPS counter and Reset to Defaults](tickets/06-upscaler-fps-reset.md) | implement | 05 | M3 | open |
| 07 | [Optional packages and Unity 6.7](tickets/07-optional-packages.md) | implement | 06 | M3 | open |
| 08 | [Settings Page and Preset table](tickets/08-settings-page.md) | implement | 01, 07 | M4 | open |
| 09 | [Create Settings, Game Copy, Fill Rows and the game management hook](tickets/09-create-settings.md) | implement | 08 | M4 | open |
| 10 | [README: the front door the stranger reads](tickets/10-readme.md) | docs | 09 | M4 | open |
| 11 | [Code read: bugs, simpler code, slower code (no fixes)](tickets/11-code-read.md) | task | 10 | none | open |
| 12 | [Stranger test: a new developer sets up Settings without game management](tickets/12-stranger-test.md) | implement | 10 | M5 | open |
| 13 | [Hardening fixes: the code read and the stranger report](tickets/13-hardening-fixes.md) | implement | 11, 12 | M5 | open |
| 14 | [Docs pages and the sample](tickets/14-docs-pages-and-sample.md) | docs | 13 | M6 | open |
| 15 | [Docs window hookup](tickets/15-docs-window.md) | implement | 14, GM-12b | M6 | open |
| 16 | [Owner walk: what only a person can check](tickets/16-owner-walk.md) | task, owner | 14 | none | open |

Mega groups: [M1 core](mega/M1-core.md) (02, 03) · [M2 scenes](mega/M2-scenes.md) (04, 05) ·
[M3 features](mega/M3-features.md) (06, 07) · [M4 editor](mega/M4-editor.md) (08, 09, 10) ·
[M5 hardening](mega/M5-hardening.md) (12, 13) · [M6 docs](mega/M6-docs.md) (14, 15). Ticket 11 runs alone (Opus).

Ticket 01 needs the owner but no Editor run, so it may happen any time before 08, even between mega groups.
The plan is finished when 16 is done. Ticket 15 may close later, whenever game management's 12b is done.

When a ticket closes: Status `done`, one line under "Decisions so far", hand-off in `../Sessions/<ticket file name>/HANDOFF.md`.
Anything a later ticket needs goes into that ticket's file under `## From ticket NN` (adds checks only).

## Decisions so far

- [Planning grill, rounds 1 and 2 (2026-11-29)](../DECISIONS.md): keep the architecture; Settings Volume; one Applier
  per kind; Settings Page with a Preset table; save v1 and v2 through one adapter; Rally's save v2 move is a separate
  plan; docs pages now, window later.
- [Planning grill, rounds 3 and 4 (2026-11-29)](../DECISIONS.md): no singleton (the manager starts itself, Registry in
  Preloaded Assets); no open/close script for the menu; a standalone path and a hand-over path to game management;
  hardening = Opus code read + Haiku stranger test + one fix ticket; README before hardening, docs pages after;
  16 tickets in 6 mega groups.

## Not yet specified

- Game management's own-menu gaps (DESIGN.md 11.4), above all: onboarding adds no Back Requester to "your own"
  Settings menu (smallest fix about 10 lines in game management's onboarding builder). The owner decides after the
  strangers' reports (ticket 16 step 9); it would be a game management ticket, not a Settings one.
- Whether Rally's whole-row controller highlight (`SettingsRowSelectionHighlight`, 227 lines in Rally) becomes a library
  Row feature. Decide after ticket 09, once the library Rows are final.

## Out of scope

- Moving Rally to save system v2 (its own plan: an importer for players' files plus about 50 call sites).
- A UI Toolkit runtime menu (owner: runtime UI stays uGUI).
- The 15-second display-change confirm (owner).
- HDR output, mono audio, separate film grain / bloom / vignette toggles, localization of Setting names.
- Controls rebinding (its own module, InputRebinding).
- A settings debugger window or watchdog.
