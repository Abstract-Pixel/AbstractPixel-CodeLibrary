# Brief for /feature-run: Settings, easier and cleaner

Written 2026-11-29 by `/feature-plan` after four grilling rounds; updated 2026-12-03 after round 6 (ease of use, approved Settings Page look, save v2 only). The map decides the order and holds
every status ([map.md](map.md)); this brief adds models, usage, milestones and the owner's decisions for the run.

Start any of these from the Lab root (`C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab`):

| Mode | Command |
|---|---|
| What can run now | `bash LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Tools/next_ticket.sh` |
| One ticket | `/feature-run run <this file> only <ticket id>` |
| One mega group | `/feature-run run <path to Wayfinder/mega/Mx-*.md>` |
| Everything, in order | `/feature-run run <this file>` (runs until an owner ticket or a usage stop) |
| Resume | `/feature-run resume <path to Wayfinder/ORCH-STATE.md>` (re-reads the map first) |

All four modes run the same tickets the same way, so you can switch between them at any ticket boundary. The
switching rules are in [map.md](map.md), "How to run".

## Paths

| What | Path (from the Lab root) |
|---|---|
| Project facts, commands, close checks, Rally settings walk | `LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/PIPELINE.md` |
| Map (route and status) | `.../Settings/AgentContext/Wayfinder/map.md` |
| Tickets | `.../Settings/AgentContext/Wayfinder/tickets/` |
| Mega groups | `.../Settings/AgentContext/Wayfinder/mega/` |
| Session folders and hand-offs | `.../Settings/AgentContext/Sessions/<ticket file name without .md>/` |
| Owner's decisions | `.../Settings/AgentContext/DECISIONS.md` |
| Design | `.../Settings/AgentContext/DESIGN.md` |
| Inbox | `.../Settings/AgentContext/WORKFLOW-INBOX.md` |
| Orchestrator ledger | `.../Settings/AgentContext/Wayfinder/ORCH-STATE.md` (the orchestrator creates it; ledger only) |

## Order, models and usage

Usage guide = rough share of one 5-hour window, from game management's ledger (a medium ticket was about 20%). Token
budgets are in each ticket header and stay under the LIMITS.md caps.

| # | Ticket | Mega | Risk | Builder | Checker | Guide |
|---|---|---|---|---|---|---|
| 01 | Settings Page look | none | small | done in planning (2026-12-03) | owner approved | 0% |
| 02 | Core cleanup | M1 | big | Sonnet high | **Opus medium** (owner starts it) | 33% |
| 03 | Manager starts itself, one change path, saving, save v1 and v2 | M1 | big | Sonnet high | Sonnet high | 31% |
| 04 | Settings Volume | M2 | big | Sonnet high | Sonnet high, 2 sessions | 32% |
| 05 | Appliers, Camera Shake, UI Scale | M2 | medium | Sonnet medium | Sonnet high | 20% |
| 06 | Upscaler, FPS counter, Reset | M3 | medium | Sonnet high | Sonnet high | 25% |
| 07 | Optional packages and 6.7 | M3 | medium | Sonnet medium | Sonnet medium | 13% |
| 08a | Settings Page: setup card and list | M4 | big | Sonnet high | Sonnet high, 2 sessions | 24% |
| 08b | Opened Setting, Add Setting, Preset table | M4 | big | Sonnet high | Sonnet high, 2 sessions | 26% |
| 09 | Create Settings, Game Copy, hook | M7 | big | Sonnet high | Sonnet high | 24% |
| 17 | Navigation that sets itself up | M7 | medium | Sonnet high | Sonnet high | 20% |
| 19 | Scene setup, toolbar button | M7 | medium | Sonnet high | Sonnet high | 18% |
| 18 | Copy window | M8 | medium | Sonnet high | Sonnet high | 20% |
| 10 | README (the stranger's front door) | M8 | small | Sonnet medium | Haiku high | 6% |
| 11 | Code read, no fixes | none | medium | **Opus medium** (owner starts it) | Sonnet high | 22% |
| 12 | Stranger test, no game management | M5 | medium | Haiku high (the stranger) | none (gate by report) | 12% |
| 13 | Hardening fixes | M5 | big | Sonnet high | second Haiku high stranger + Sonnet high | 33% |
| 14 | Docs pages and the sample | M6 | small | Sonnet medium | Haiku high | 12% |
| 15 | Docs window hookup (Documentation module) | M6 | small | Sonnet medium | none | 6% |
| 16 | Owner walk | none | small | owner | owner | 3% |

Hand-off sessions: Haiku high. Orchestrator: Sonnet high (it must be at or above every child it starts).

**Total:** about 385% of a 5-hour window (was 305%; round 6 adds about 80 points for 08b, 17, 19 and 18), roughly 80% of a week by game management's ratio, about 95% with
bug-fix rounds. About 20 points of that are the Rally build walks. That is inside the owner's limit of 1.5 weekly windows even if the ratio is off by two. After mega
group M1, compare real usage with these guides and re-size the rest (inbox line).

**Model rules (owner, Q2 and Q22):** the cheapest model that does the job well. Haiku high for docs checks, compile
runs, one-file fixes and the strangers; Sonnet medium or high for what matters; Opus medium only for ticket 02's check
(players' saved values in a shipped game) and ticket 11's code read (the last full look). No Opus high. The orchestrator may move a role one step down for clearly mechanical
work, or one step up for risk, and writes the reason in the ledger; it never starts Opus (model ceiling): it prints a
one-line prompt for the owner instead.

## Milestones

| After | The orchestrator tells the owner |
|---|---|
| M1 | Core is clean and saving works on both branches. Show the new `RunTimerSetting` and the daily API. Usage so far vs the guide. |
| M2 | No per-level components remain in Rally. Show brightness stills from the development build in levels 3, 5 and 10. |
| M3 | New Settings work. Show the Upscaler list on 6.3 and on 7. |
| M4 | The Settings Page works on Rally's Registry. Show stills next to the approved ones, and the Preset table (never prototyped). |
| M7 | A new game gets a menu that works with keyboard and controller, and scenes set up, from buttons only. Show the toolbar button and the virtual gamepad walk. |
| M8 | Copies and the README work. **An architecture pass is due:** offer `improve-codebase-architecture` and wait for yes or no. Then print the line for ticket 11 (Opus code read). |
| 11 | The code read's findings by severity. |
| M5 | Both strangers' results side by side, including how much menu code a game without game management wrote. |
| M6 | Docs written. Ticket 16 (owner walk) is next. |

## Owner gates (the orchestrator stops and waits)

- **Ticket 01** (the look) is done: `../SETTINGS-PAGE-STYLE.md` is the approved style for every page ticket.
- **Ticket 02's Opus check** and **ticket 11, the Opus code read:** the orchestrator prints the prompt and stops; the
  owner starts it and says "continue".
- **Ticket 12's re-size gate:** too many findings from 11 and 12 together; the owner decides before ticket 13.
- **Ticket 16**, the owner walk.

## What the owner decided for this run

- Keep the architecture; improve it in place. Runtime UI stays uGUI; editor tools use UI Toolkit.
- Rally Shift is the dogfood project: each runtime ticket migrates Rally, runs the Rally settings walk and loads a copy
  of the real shipped settings save; the checker of every runtime ticket also runs the **Rally build walk** in a
  development build (PIPELINE.md), because many Settings do nothing in the Editor.
- Save system migration is done (owner, 2026-12-03): Rally and the Lab both run save v2. Settings builds the v2 path only, on library `main`.
- The Settings Manager starts itself in code, with no scene object (no singleton, Q27).
- The library adds no open/close script for the menu. A game without game management opens and closes it itself;
  game management's menu states do it when that module is used (Q37).
- The README is written before hardening; the docs pages after it, in the Documentation editor module with its default
  styling (no extra styling).
- Never run a Settings session while a game management session is building or checking.
- Round 6 (2026-12-03): the approved Settings Page look (game management's style, subtle violet accent, rules in
  `../SETTINGS-PAGE-STYLE.md`); search on the page only; navigation added by setup plus a Fix button, then
  `AutoVerticalNavigation` deprecated; "Set up scenes on save" off by default with a toolbar button next to Play; copies
  not variants, two choices in the copy window; test with keyboard and a virtual gamepad.
- **Code quality, every ticket:** names a beginner understands from the names alone; easy to use; stable. The checker
  grades it as its own pass/fail row.

Auto-approved: bug lists from checkers; splitting a file over 400 lines; new lint scripts. Nothing else starts without asking.

Orchestrator: Sonnet high (at or above every child it starts). It never starts Opus.

## Assumptions for the owner to confirm at "go"

- Push the library branches a ticket changed when it closes and its tests pass (same as game management).
