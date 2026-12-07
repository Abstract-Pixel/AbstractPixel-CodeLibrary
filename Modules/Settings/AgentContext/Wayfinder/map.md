# Wayfinder map: Settings, easier and cleaner

**This file alone decides what runs next and holds every ticket's status**, in single-ticket mode and in mega mode.
Hand-offs, mega files and `ORCH-STATE.md` never decide the next ticket. If the owner asks for something else, do that
and update this map.

## Destination

The Settings module keeps its shape (Registry, Settings, Settings Manager, uGUI Rows), but:

- the code is small and plain enough that the owner can read any script and know what it does without asking an agent;
- a new game sets up settings in about 9 steps from the Settings Page (approved look), with navigation and scene
  setup added for it, and copies of the menu, Rows or a Setting made from one window, with no per-level components and no Settings
  Manager in any scene (it starts itself, so no race conditions);
- a game without game management can show the menu by itself, and hand it to game management later;
- one small public API reads, changes, resets and listens to any Setting, and says when Settings are Loaded;
- only the Settings players use are added (Upscaler, Reset to Defaults, Camera Shake, UI Scale, FPS counter);
- it works in Rally Shift (Unity 6.3) and the Lab (Unity 7), both on save system v2, and compiles on Unity 6.7;
- a stranger with only the README and the public API sets it up (hardening), and the whole module was read for bugs;
- in-Editor docs pages exist in the library's Documentation module.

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
| 01 | [Look of the Settings Page, Preset table and Create Settings](tickets/01-settings-page-look.md) | prototype, owner | none | none | done |
| 02 | [Core cleanup: one face, defaults in constructors, Save Keys, Rally's Registry moves out](tickets/02-core-cleanup.md) | implement | none | M1 | done |
| 03 | [The manager starts itself; one way to change a Setting; saving; WhenLoaded; save v1 and v2](tickets/03-one-change-path.md) | implement | 02 | M1 | done |
| 04 | [Settings Volume: brightness, motion blur and anti-aliasing with no per-level setup](tickets/04-settings-volume.md) | implement | 03 | M2 | done |
| 05 | [Appliers know their Setting; Camera Shake and UI Scale with zero setup](tickets/05-appliers-shake-ui-scale.md) | implement | 04 | M2 | done |
| 06 | [Upscaler, FPS counter and Reset to Defaults](tickets/06-upscaler-fps-reset.md) | implement | 05 | M3 | done |
| 07 | [Optional packages and Unity 6.7](tickets/07-optional-packages.md) | implement | 06 | M3 | done |
| 07b | [Upscaler Quality presets that follow the Graphics Preset and the graphics card](tickets/07b-upscaler-quality-presets.md) | implement | 07 | M3 | done |
| 08a | [Settings Page: setup card and the Settings list](tickets/08a-settings-page-list.md) | implement | 07b | M4 | done |
| 08b | [The opened Setting, Add Setting and the Preset table](tickets/08b-opened-setting-and-presets.md) | implement | 08a | M4 | done |
| 07c | [Ultra Graphics Preset that every Setting and onboarding knows](tickets/07c-ultra-preset.md) | implement | 08b | M4 | done |
| 09 | [Create Settings, Game Copy, Fill Rows and the game management hook](tickets/09-create-settings.md) | implement | 08b | M7 | done |
| 09b | [Settings as a sub-state of the Main Menu and Pause menu](tickets/09b-settings-substate-in-menus.md) | implement | 09 | M7 | done |
| 09d | [Settings onboarding in its own window, like Save, Scene and game management](tickets/09d-settings-onboarding-window.md) | implement | 09 | M7 | done |
| 09c | [An empty Controls tab, fully set up, ready for rebinding UI](tickets/09c-controls-tab.md) | implement | 09 | M7 | done |
| 17 | [Keyboard and controller navigation that sets itself up](tickets/17-controller-navigation.md) | implement | 09 | M7 | done |
| 19 | [Scene setup: a toolbar button and "set up scenes on save"](tickets/19-scene-setup.md) | implement | 17 | M7 | done |
| 18 | [Make a copy: menu, Row types, Settings and the Registry](tickets/18-copy-window.md) | implement | 19 | M8 | done |
| 10 | [README: the front door the stranger reads](tickets/10-readme.md) | docs | 18 | M8 | done |
| 11 | [Code read: bugs, simpler code, slower code (no fixes)](tickets/11-code-read.md) | task | 10 | M5 | done |
| 12 | [Stranger test: a new developer sets up Settings without game management](tickets/12-stranger-test.md) | implement | 10 | M5 | done |
| 13 | [Hardening fixes: the code read and the stranger report](tickets/13-hardening-fixes.md) | implement | 11, 12 | M5 | done |
| 14 | [Docs pages and the sample](tickets/14-docs-pages-and-sample.md) | docs | 13 | M6 | done |
| 15 | [Docs window hookup](tickets/15-docs-window.md) | implement | 14 | M6 | done |
| 16 | [Owner walk: what only a person can check](tickets/16-owner-walk.md) | task, owner | 14 | M6 | open |
| 20 | [Player builds: Rally dev, GmStrangerTest release](tickets/21-production-ready.md) | task | 15 | M7 | done |
| 21 | [Production-ready pass (single-player)](tickets/21-production-ready.md) | harden | 20 | M7 | done |
| 21b | [Editor ease of use (owner requests)](tickets/21b-editor-ease-of-use.md) | implement | 21 | M7 | building |
| 22 | [API reference pages](tickets/22-api-reference.md) | docs | 15 | M7 | open |
| 22b | [Settings catalog pages](tickets/22b-settings-catalog.md) | docs | 15 | M7 | building |
| 23 | [Final audit: use everything (Opus high), then fix batches](tickets/23-final-audit.md) | audit | 21, 22 | M7 | open |

Mega groups: [M1 core](mega/M1-core.md) (02, 03) · [M2 scenes](mega/M2-scenes.md) (04, 05) ·
[M3 features](mega/M3-features.md) (06, 07) · [M4 page](mega/M4-editor.md) (08a, 08b) · [M7 setup](mega/M7-setup.md) (09, 17, 19) ·
[M8 copies and README](mega/M8-copies-readme.md) (18, 10) ·
[M5 hardening](mega/M5-hardening.md) (11, 12, 13) · [M6 docs](mega/M6-docs.md) (14, 15, 16). Every open ticket is in a group; 11 and 16 are owner gates inside theirs.

The plan is finished when 16 is done.

When a ticket closes: Status `done`, one line under "Decisions so far", hand-off in `../Sessions/<ticket file name>/HANDOFF.md`.
Anything a later ticket needs goes into that ticket's file under `## From ticket NN` (adds checks only).

## Decisions so far

- [Planning grill, round 6 (2026-12-03)](../DECISIONS.md): ease-of-use plan folded in. Ticket 01 approved (style in
  [../SETTINGS-PAGE-STYLE.md](../SETTINGS-PAGE-STYLE.md)); 08 split into 08a and 08b; new tickets 17 (navigation sets
  itself up), 19 (scene setup, toolbar button) and 18 (copy window); save system v2 only, code on library `main`;
  docs in the Documentation module, so 15 no longer waits for game management.

- [Planning grill, rounds 1 and 2 (2026-11-29)](../DECISIONS.md): keep the architecture; Settings Volume; one Applier
  per kind; Settings Page with a Preset table; save v1 and v2 through one adapter; Rally's save v2 move is a separate
  plan; docs pages now, window later.
- [Planning grill, rounds 3 and 4 (2026-11-29)](../DECISIONS.md): no singleton (the manager starts itself, Registry in
  Preloaded Assets); no open/close script for the menu; a standalone path and a hand-over path to game management;
  hardening = Opus code read + Haiku stranger test + one fix ticket; README before hardening, docs pages after;
  16 tickets in 6 mega groups.

- Ticket 06 (2026-12-04): the Upscaler offers STP only when the build has STP's shaders (Unity strips them unless a URP asset in the build picks STP); a saved choice it cannot run falls back to Off with one log line.
- Ticket 08b (2026-12-04): the opened Setting has five boxed foldouts and one range control (min, bar with the Default marker, max); its list fields are drawn with IMGUI because UI Toolkit lists squash inside the page; Add Setting on the All tab lists each type once, then asks for its Category (a type has no home Category); the debug toolbar moved into the row's ⋯ menu. Real-mouse checks were blocked by a Windows Firewall prompt (owner walk).
- Ticket 07b: library template rows of must-haves 7/8 and the GmStrangerTest scroll clip moved to tickets 18 and 09.
- Ticket 07c (2026-12-05): Graphics Preset has a fourth tier, Ultra. Shadow, Lighting and Terrain get an "Ultra" option appended at the end of their lists (old saved numbers keep their meaning); the Settings Page's Add Ultra adds the Unity quality level (with its own URP asset copy), the tier and those options to an older Registry. Onboarding's Ultra step moved to ticket 09 (owner). Rally build walk NEEDS BUILD (ticket 13).
- Ticket 09 (2026-12-05): Create Settings, Game Copy and Fill Rows; the library Settings menu lays out in proportions under any Canvas (fits 1280x800) and tabs scroll with keyboard selection; card 5 on the Settings Page works. Keyboard tab bug B5 moved to ticket 17.
- Ticket 09b (2026-12-05): Settings opens as a sub-state over the Main Menu and Pause menu, in and out by keyboard and controller, selection returns to the button you came from; Settings and game management meet through one Core interface plus Inspector-visible parts (DECISIONS.md).
- Ticket 09d (2026-12-05): Settings setup now runs in its own onboarding window on the shared base (like Save and game management), reusing ticket 09's Create Settings code; the Settings Page opens it and stays the place to edit Settings.
- Ticket 09c (2026-12-05): the Settings menu has an empty Controls tab after Gameplay, with its scroll panel and a named spot for a game's rebinding UI; Fill Rows leaves it empty; keyboard and controller keep the selection on its tab button.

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

- 17 done 2026-12-06 (with 17o owner fixes, 17d duplicate rows). Carried to 13: real OS keys never reached the game (virtual input only); Rally clone holds copied Core/Settings files uncommitted; Rally MainMenu StartSettingsState switched off (uncommitted); no player build of batches 6-8.
- 19 done 2026-12-06. Open toolbar menu items not captured by still (native menu); In scenes foldout not opened; carried to 13. README scene setup line carried to 10.
- 18 done 2026-12-07. Carried to 13: copied-menu navigation proven only against the library menu (virtual input), not a real controller; 6.7 warnings UAL0010/UAL0013 in Editor/GameCopy/GameCopyMaker.cs (add NoAutoStaticsCleanup under the 6.7 guard).
- 10 done 2026-12-07.
- 11 done 2026-12-07. Real findings for 13: C02, C03, C04, C05 (code only), C07, C08, C09, C10, C14, C15 (Sessions/11-code-read/CHECK-REPORT.md); lows from FINDINGS.md as room allows.
- 12 done 2026-12-07. Stranger (pool Haiku medium, owner OK) REPORT in Sessions/12-stranger-test: rules 4-5 BLOCKED (could not add own Setting, D03), rule 2 FAIL (D07 preset does not change quality or persist, D08 master volume not on AudioListener), input never reached UI in harness (D09), Unity 6.7b4 DX12 crash on Registry select (D05, project moved to DX11). All go to 13.
