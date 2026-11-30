# Brief for /feature-run: finish game management (tickets 10 to 12h)

Written 2026-11-29 by `/feature-plan`. Start with `/feature-run run <this file>`. The map decides the order
([map.md](map.md)); this brief adds the milestones, the owner gates and what the owner decided for this run.

Goal: a game management module about 90% ready for the Unity Asset Store. First harden it until a developer can go from
the onboarding window to every state made with no unintended bug, with a predictable API and tools that explain a
misconfigured state. Then extract the shared docs engine, then write the Game Management docs and samples.

## Paths

| What | Path (from the Lab root `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab`) |
|---|---|
| Project facts (commands, rules, owner's files) | `LocalPackages/AbstractPixelLibrary/Modules/GameManagement/AgentContext/PIPELINE.md` |
| Map | `.../AgentContext/Wayfinder/map.md` |
| Tickets | `.../AgentContext/Wayfinder/tickets/` (10, 11a to 11h including 11c2, 12a to 12h) |
| Session folders and hand-offs | `.../AgentContext/Sessions/<ticket file name without .md>/` |
| Owner's decisions | `.../AgentContext/DECISIONS.md`, section "2026-11-29: planning grill for the last tickets" |
| Docs checklist | `.../AgentContext/DOCS-QUALITY-BAR.md` |
| Inbox | `.../AgentContext/WORKFLOW-INBOX.md` |
| Orchestrator state | `.../AgentContext/Wayfinder/ORCH-STATE.md` (the orchestrator creates it) |

## Order (replanned 2026-11-30: two mega tickets)

The weekly limit forced a cut. Old tickets 11c to 12h are now two mega tickets, each run by `/feature-run run <file>` with a fresh orchestrator. The old ticket files are detail sources; the mega tickets say which parts to read.

| # | Ticket | Notes |
|---|---|---|
| 1 | 10, 11a, 11b (A to E) | done, 11b-E closing |
| 2 | [13 Mega A](tickets/13-mega-hardening-and-engine.md) | Stranger run, break on purpose, Rally, docs engine, owner walk sheet. About 2.1 million tokens at the caps |
| 3 | [14 Mega B](tickets/14-mega-docs-and-final.md) | Docs wiring, seven guides, API section, versions, code review, final hand-off. About 1.6 million tokens at the caps |

Run rules for cheaper runs (one checker session per stage, no per-stage retro, no cron watch, one fix round, owner steps as files) are written in ticket 13 and apply to 14. The old milestone and gate rules below are replaced: the architecture pass is offered once, at the end of 14; the owner walk and the docs review are files, not stops.

**Special loop for 11c (owner, 2026-11-29).** The builder is a cold-start "stranger": a Sonnet medium session that gets only
`Wayfinder/STRANGER-PROMPT.md` and builds a roll-a-ball game from nothing in a new project outside every repo. Start it with that prompt and
with `cwd` set to the new project folder, not with the builder template, and do not let it read BUILDER.md or PIPELINE.md. Its `REPORT.md` is
the bug list. A fix builder fixes it, and a second stranger (the checker) repeats the test on a fresh project. The ticket has the details.

Planned total with orchestrator caps and the fix reserve per ticket: about 10.3 million tokens at the caps, which is a ceiling, not a
forecast. The estimates are planner guesses with no history. After the first closed ticket, compare real tokens with the header and
re-size the rest (see the inbox).

## Milestones

| After | What the orchestrator tells the owner |
|---|---|
| 10 | Watchdog and Preferences done. Show the Preferences page and one warning message. |
| 11h | Hardening is finished. **An architecture pass is due.** Offer `improve-codebase-architecture` and wait for the owner's yes or no. Never run it per ticket. |
| 12b | The docs engine is shared. Confirm that the Scene docs looked and worked the same (their before and after stills and tests). |
| 12g | The docs are ready for the owner's approval. |
| 12h | The final hand-off, with what is Asset-Store-ready and what is not. |

## Owner gates (the orchestrator stops and waits)

- **11h:** the owner walk. The orchestrator shows ticket 11h and waits until the owner reports each row. Failures become a bug list for a fix builder.
- **12g:** the owner approves the docs stills and reads the first-setup page cold.
- **11a re-size gate (passed by a restructure):** 11a reported 22 high or medium rows (gate 18). On 2026-11-29 the owner asked for
  fewer tickets, so 11b became one mega ticket with four stages, 3.A to 3.D ([map](map.md)). The gate counts rows, not tokens; the
  inbox records the lesson. No owner stop is needed for this.

## What the owner decided for this run

- Order: hardening, then the docs engine extraction, then Game Management docs. No Save System documentation migration. The Scene docs are not reworked.
- "Stable" means the developer journey is clean (DECISIONS.md, "What 'stable' means"). Every hardening scenario must PASS.
- Rally's Start and Play order is settled in DECISIONS.md ("Rally's Start and Play order"): the committed order is right, and the bug is that Play is not
  requested again after Start leaves. Ticket 11f may replace the owner's uncommitted catalog with the committed order after saving a copy.
- The old `gm-finish` budget plan and the "settle with the owner first" lines are retired. Owner questions are settled in the tickets. Nobody asks the owner
  during the run, except at the two gates.
- The orchestrator never edits the owner's uncommitted files (PIPELINE.md, "The owner's files").

## Assumptions for the owner to confirm at "go"

- Push at each ticket close, once its tests pass (DECISIONS.md, 2026-11-28). Say "no push" to change it.
- The 6.7 Editor is installed (ticket 04 compiled on it).
- The Lab Editor can stay in the foreground for PlayMode tests, and the owner does not use the same machine for focus-stealing work while a
  PlayMode test or a screenshot step runs.

## Stops (besides the weekly limit)

A must-have that needs a login, a purchase or hardware; no progress after two rounds; an editor that cannot be made to work. Then the
orchestrator writes the final report with the exact resume command.
