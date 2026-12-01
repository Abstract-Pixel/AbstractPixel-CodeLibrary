# Brief for /feature-run: save system hardening

Written 2026-12-01 by `/feature-plan` after three grilling rounds. Start each mega ticket with
`/feature-run run LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/mega-<A|B|C>.md`.

**Goal:** take the save system from about 60% to 80-90% commercially ready. Harden the back end (write once, safe
migration, small API, Preloaded Assets), dogfood it by moving Rally Shift from save v1 to v2 and fixing what breaks, merge
and delete every rework branch, then give it the same setup, onboarding and in-Editor docs as Game Management and Scenes.

## Paths

| What | Path (from the Lab root) |
|---|---|
| Project facts, commands, rules, owner's files | `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/PIPELINE.md` |
| Owner's decisions (all rounds) | `.../SaveSystem/AgentContext/DECISIONS.md` |
| Tickets list | `.../AgentContext/Wayfinder/TICKETS.md`; files in `.../Wayfinder/tickets/` |
| Mega tickets | `.../Wayfinder/mega-A.md`, `mega-B.md`, `mega-C.md` |
| Architecture report | `.claude/architecture-reviews/architecture-review-2026-12-01-save-system.html` |
| Run log | `.../Wayfinder/RUN-LOG.tsv` (header from feature-run ORCHESTRATOR.md "Run log") |
| Orchestrator state | `.../Wayfinder/ORCH-STATE.md` (the orchestrator creates it) |
| Inbox | `.../AgentContext/WORKFLOW-INBOX.md` |

## Order (most autonomous first, owner-taste work last)

| # | Mega | What | Points | Owner needed |
|---|---|---|---|---|
| 1 | [A](mega-A.md) | Back end: write once, migration chain, API trim, Preloaded Assets, label switches | 17 | no |
| 2 | [B](mega-B.md) | Rally on v2, converter, development build, branches merged and deleted | 16 | no (B4 only runs on a full pass) |
| 3 | [C](mega-C.md) | Look prototypes (gate), onboarding framework, settings page and onboarding, docs, Haiku stranger | 21 | yes: C1 look approval |
| 4 | Extras, in this order: [X1 web saving](tickets/X1-web-saving.md), [X2 one name](tickets/X2-one-file-name.md), [X3 docs extras](tickets/X3-docs-extras.md), [X4 Scenes onboarding](tickets/X4-scenes-onboarding.md) | only what fits | |

Stage estimates include their checkers. Orchestrators, hand-offs and the retro add about 4 points. Planned mandatory
total: about 58 of 60 points. The estimates are planner guesses sized from the Game Management mega tickets; re-size after A1.

## Weekly stop line (owner, 2026-12-01)

- The whole run may spend **at most 60 points of weekly usage**. The week resets on 5 Dec, so the orchestrator counts
  **points spent** (sum of each child's weekly percent after minus before, plus its own), not the meter. It writes the
  running total in ORCH-STATE.md after every child.
- At each stage close the orchestrator forecasts the mandatory work left. If it will not fit under 60: drop extras first.
  If it still will not fit: finish the stage in hand, write exactly what is done and what is left in ORCH-STATE.md and the
  hand-off, and stop. Never go past 60. Never stop mid-stage to ask "continue?".
- Mandatory: mega A, mega B, mega C. Extras run only while the forecast leaves room, in the order above.

## Run rules (all three megas; they override ORCHESTRATOR.md where they differ)

1. **Fresh orchestrator per mega.** Model **Opus medium** (owner). It reads this brief, PIPELINE.md, its mega file and the
   first 20 lines of ORCH-STATE.md.
2. **Models (owner):** builders Sonnet medium; checkers Sonnet high; stages marked Opus medium in their ticket; hand-offs
   and text conversion Haiku. Record in RUN-LOG.tsv the model and effort each child actually ran at.
3. **One checker session per stage**, at most `BATCH_MAX_ROWS` LOOK or PLAY rows per session; cut more sessions if needed.
4. **One fix round per stage.** Open items after it go to `AC/Sessions/OWNER-WALK.md`, and the run goes on.
5. **One Haiku hand-off per mega**, at most 60 lines. **One retro** for the whole run, at the end of mega C. It starts
   from this report (run from the Lab root, so the children's transcripts are found):
   `python "$HOME/.claude/skills/feature-run/run_stats.py" --since 2026-12-02 --run-log LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/RUN-LOG.tsv --checks-root LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions --transcripts "$HOME/.claude/projects/C--Users-avig7-Desktop-AllUnity-ActiveProjects-Abstract-Pixel-Lab"`
6. **Reading in two tiers** (PIPELINE.md "Rules every role follows"). Every builder and checker writes `START-READ`.
7. **Push** library `main` at each stage close once tests pass. Rally pushes only in B4.
8. **Stages run one at a time**: one agent drives an Editor.

## Milestones (the orchestrator tells the owner)

| After | Message |
|---|---|
| A | Back end done: write counts before and after, a migrated file's backup, the label switches still. |
| B | Rally on v2: V1-PARITY.md, the dev-build stills, Steam writes blocked, branches gone. |
| C1 | The look stills and LOOK-SHEET.md: **waits for the owner's answer** (C4 runs meanwhile). |
| C | Setup, onboarding and docs done; the stranger report and what was fixed; OWNER-WALK.md. |

## Owner gates (the orchestrator stops and waits)

- **C1:** the look. C2 and C3 wait for the owner's answer; C4 runs meanwhile.
- Nothing else stops the run except the weekly stop line.

## Auto-approved

The run may start these without asking: bug lists from checkers and their one fix round; small lint script changes
(`lint_gm.sh --module`); splitting a stage into more builder or checker sessions within its estimate.

## Docs ideas (planner's own, rated by the owner 2026-12-01: all "now", so they are C4 rows)

1. A "Quick start in 3 steps" page at the top of the save docs.
2. ~~A "Common problems" page~~: dropped, the existing Problems page (`Documentation/Pages/problems.html`) already does
   this. Instead, the rewritten Problems page covers every message in A3's `MESSAGES.md` (message, cause, fix).
3. A "What is saved where" picture: Global, Game Profile, Scene, with an example file under each.
4. Each API page shows "used in sample X" with a link that opens the sample scene.
5. Search also finds glossary words and shows their meaning in the results.
6. A "Platforms" page: PC and Steam Deck, Web, consoles later, what each needs.

## After the run: the report for the retro

The last orchestrator (end of mega C) runs the `run_stats.py` command in "Run rules" 5. It saves
`Wayfinder/RUN-REPORT-<date>.md` next to the run log. Its final message to the owner names that path. The owner then
starts a fresh session with `/retro` and points it at the report (see the owner's note in the planning session).

## Owner's decisions

All in `AC/DECISIONS.md` (rounds 1 to 3). Summary of the ones that change behaviour: migration with format and data
versions and before-upgrade backups that are never deleted; a newer file is never overwritten; config through Preloaded
Assets with `Resources.Load` removed; label switches in Preferences (on, off); save file format Auto by default; save
docs in the Editor with the HTML deleted; shared onboarding framework with Game Management on it; the floppy disk icon;
Rally's converter runs once on first start and keeps the old folders; branches merged and deleted only after mega B passes.
