# 12d Game Management docs: guide pages with images and marks

> **2026-11-30: folded into mega ticket 14.** This file is a detail source only. Read only the parts that ticket names; its trims win over this file.

Type: docs      Blocked by: 12c
Risk: medium
Models: builder claude-sonnet-5-5 medium · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (defaults)
Budgets (tokens): builder 280000 ≤ BUILDER_CAP · checker 220000 ≤ CHECKER_CAP · orchestrator 60000 ≤ ORCHESTRATOR_CAP · fix reserve FIX_RESERVE
Estimate basis: planner guess, no history. Eleven pages of about 80 lines, seven image sets captured and marked. Split the pages over two builder sessions at `HANDOVER_TOKENS` if needed.

## Read first

- `../../PIPELINE.md`, **`../../DOCS-QUALITY-BAR.md` (the checklist for this ticket)**, `12c-gm-docs-wiring` hand-off.
- The Scene docs as the format reference: `Pages/guide/get-started.md`, `change-scene.md`, `editor-tools.md` (images with numbered marks).
- Sources of fact: the module README and GLOSSARY, `../../UI-STYLE.md`, `../../Sessions/11c2-developer-checks/MESSAGES.md` (also `../../Sessions/11c-stranger-test/MESSAGES.md`) and
  the stranger test report `../../Sessions/11c-stranger-test/REPORT.md` (what the README lacked), `../../DESIGN.md`, the hand-offs of tickets 05 to 10.

## Must-haves

1. Write these pages in `Pages/guide/` in the same visual format as the Scene docs (lede, level pill on the title only, steps,
   code blocks with `source=`, foldouts for "If it goes wrong"). About three screens each (about 80 lines). A longer page splits in two.

   | Page | Reader moment | Must contain |
   |---|---|---|
   | `get-started` | first setup | The four-level table (no code, daily code, choices, full control), a one-script quick start with "Show the result", and the three ways in |
   | `concepts` | first setup | State, catalog, rank (the rank rule with one picture), sub-state, parent, effects, requester, reactor, in the glossary's words |
   | `set-up-a-game` | first setup | The onboarding window page by page; both menu paths; safe to run twice |
   | `settings-page` | adding a state | Each card of Project Settings > Abstract Pixel > Game Management and what it does |
   | `state-inspector` | adding a state | The state asset's fields, the "over each parent" table, the state field drawer |
   | `requesters-and-reactors` | adding a state | Each component and what it is for (the README table, expanded) |
   | `input-source` | adding a state | The three input sources and why a generated input class needs the custom one |
   | `debugger-overlay` | something broke | Show and hide, what each part shows, never takes input, release opt-in |
   | `debugger-window` | something broke | See "Facts to include" |
   | `watchdog` | something broke | The two rules, the 3 second grace, what it warns about, how to turn it off, what each message means |
   | `troubleshooting` | something broke | Symptom to fix, with every Console message word for word (from MESSAGES.md) |

2. **Facts to include on `debugger-window`:** the menu path `Tools/External Project Tools/Game Management/Game State Debugger`;
   the outcome filter (Refused alone shows refusals only); Newest first and Oldest first; the stable row number (1 is the most
   recent record in the full journal, and it does not change when you filter or sort); the changed-only footer with the stacks
   before and after; click to navigate (greyed with a reason when the requester is destroyed, not an object, or in an unloaded
   scene). The long-name rule: one line, cut with "...", the full text on hover and in the footer. The overlay cuts the same way
   but has no hover.
3. **Images with marks** (as in the Scene docs) on: the settings page, state inspector, problems, onboarding window, debugger
   overlay, debugger window and the watchdog warning. Captured fresh in the real Editor at the end with `EditorProbe` `Grab`
   (never `capture editor_window` on the Lab), at one width per image, each read. One image per instruction. Every numbered mark
   is explained in the text next to it.
4. Every page meets DOCS-QUALITY-BAR rules 1 to 13. The 12c tests pass on them.
5. Pages are in simple words. Read each page as someone who has never seen the module.

## Done and verified

- Every page opens in the window by its "?" or Learn more, at 480, 760 and 1200 px, and a still of each page type was read.
- Quality tests green on all pages. Link and anchor tests green.
- **Cold-reader test (the checker):** a fresh agent that reads no source follows `get-started`, `set-up-a-game` and
  `troubleshooting` and lists every place it had to guess. Each guess is a docs bug, fixed in this ticket.
- Images show the final look of each UI, marks are numbered and explained.
- Scene docs untouched (tests green).

## Stale if

Modules/GameManagement/Editor Modules/GameManagement/Runtime

## From ticket 09 (S3)

The debugger window facts are in must-have 2. The "Play ended" decision from ticket 11c2 decides whether the page mentions the hint.
