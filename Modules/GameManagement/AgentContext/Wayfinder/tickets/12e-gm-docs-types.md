# 12e Game Management docs: type pages and decision pages

> **2026-11-30: folded into mega ticket 14.** This file is a detail source only. Read only the parts that ticket names; its trims win over this file.

Type: docs      Blocked by: 12d
Risk: medium
Models: builder claude-sonnet-5-5 medium · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (defaults)
Budgets (tokens): builder 240000 ≤ BUILDER_CAP · checker 150000 ≤ CHECKER_CAP · orchestrator 50000 ≤ ORCHESTRATOR_CAP · fix reserve FIX_RESERVE
Estimate basis: planner guess, no history. About 20 short type pages that read their members from the code, and 8 decision pages.

## Read first

- `../../PIPELINE.md`, `../../DOCS-QUALITY-BAR.md`, `12d-gm-docs-guides` hand-off,
  `../../Sessions/11c2-developer-checks/API-REVIEW.md` (the public API list is the page list).
- The Scene docs: `Pages/types/SceneActions.md` (format reference), `Pages/adr/*`.

## Must-haves

1. **One type page per public type** in `API-REVIEW.md` that game code uses. Page order (decision 2026-11-29): a short
   description, then the members (the engine's `members` directive reads the code's `///`), then "Try it", then "If it goes wrong".
   Small enums and small types sit on their parent's page. Each page has a "Part of" link and a kind, namespace and file block, and
   a "Select the script" chip.
2. The `///` comments on public members are written for the reader first: plain words, what it does, what happens when it is used wrong.
   Fix a comment that is wrong or empty. This is a code change to comments only.
3. **One daily-API page** (`reference/daily-api`): the few calls most games need (`GameStates.Request`, `Leave`, `IsActive`, `Top`,
   `Changed`), each with one real example. Includes the optional requester object: `GameStates.Request(state, requester,
   requesterObject)` and `Leave(...)` take an optional `UnityEngine.Object`. The journal holds it weakly and only in the Editor;
   a player build neither stores nor allocates it. The requester components pass themselves.
4. **Eight decision pages** in `Pages/adr/`, in plain words, from `../../DECISIONS.md`: the ordered catalog (higher wins);
   sub-states with several parents; effects are worked out and never restored; no string configures anything; time with no state
   active; requests are queued and never dropped; Pause is a sub-state of Play; the debugger journal.
5. Each page meets DOCS-QUALITY-BAR rules 1 to 13 and the 12c tests pass on it. Every code block is real code from a sample or a test.

## Done and verified

- Every public type game code uses has a page or a place on a parent's page. The test: every type in `API-REVIEW.md` is covered.
- Members shown on a page match the code (the directive reads them live). A page for a changed type shows the change.
- Quality, link and anchor tests green. A still of one type page, the daily-API page and one decision page, each read at 760 px.
- Cold-reader test (the checker) on `reference/daily-api`: write the five daily calls from the page alone.
- Scene docs untouched.

## Stale if

Modules/GameManagement/Runtime Modules/GameManagement/Editor

## From ticket 09 (S3)

- One small public API change to document: `GameStates.Request(state, requester, requesterObject)` and `Leave(...)` take an optional
  `UnityEngine.Object` (must-have 3).
