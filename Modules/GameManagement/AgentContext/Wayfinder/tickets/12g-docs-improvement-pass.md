# 12g Game Management docs: page-by-page improvement pass

> **2026-11-30: folded into mega ticket 14.** This file is a detail source only. Read only the parts that ticket names; its trims win over this file.

Type: docs (ends at an owner gate)      Blocked by: 12f
Risk: medium
Models: builder claude-sonnet-5-5 medium · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (defaults)
Budgets (tokens): builder 220000 ≤ BUILDER_CAP · checker 200000 ≤ CHECKER_CAP · orchestrator 50000 ≤ ORCHESTRATOR_CAP · fix reserve FIX_RESERVE
Estimate basis: planner guess, no history. About 30 pages read once each, stills at three widths, plus an ideas list.

## Why

12d to 12f built the pages in the Scene docs' format. The owner's rule (DECISIONS.md, 2026-11-29): after Game Management is complete,
go through its pages one by one and improve them. They must not feel overwhelming, must be well formatted, and must feel native to
Unity (about 80%), not garbage to look at. The Scene docs are not changed. Ideas for them are listed only.

## Read first

- `../../PIPELINE.md`, **`../../DOCS-QUALITY-BAR.md`**, the hand-offs of 12c to 12f.
- A Unity Manual page and a Scripting API page for comparison (open `docs.unity3d.com` in the browser pane): short pages, a plain
  breadcrumb, plain headings, Description then Properties then Methods, little colour.

## Must-haves

1. **One page at a time**, in the order of the tree. For each page the builder records in `PAGE-PASS.md`: the reader moment, what
   the reader needs at that moment and whether the page gives it, wording changes (sentences split, jargon removed), formatting
   changes (what folded, what moved, what was cut), and whether anything the reader needs is missing. Apply the change.
2. **Overwhelm check per page:** at most two emphasis colours, level pill on the title only, foldouts for the advanced and the
   "If it goes wrong" parts, no more than about three screens, no table that could be a sentence, no image that is not needed.
3. **Native-to-Unity check per page:** plain Unity-style headings and spacing, breadcrumb and tree as simple as Unity's, the first
   screen shows the answer. Differences from Unity's own pages are written down and kept only on purpose.
4. **The full quality bar** (DOCS-QUALITY-BAR) holds again after the pass. Tests stay green.
5. **A cold-reader round on the changed pages** by a fresh agent, listing every guess.
6. **`SCENE-DOCS-IDEAS.md`:** what the pass learned that would improve the Scene docs (each idea: what, where, why, size). These are
   suggestions. Nothing in the Scene docs changes, and the owner decides which become tickets.
7. Stills of the Game Management docs window at 480, 760 and 1200 px for the home page, one guide page, one type page, one sample page
   and the troubleshooting page, read by the builder and by the checker.

## Done and verified (the owner's gate)

- The owner reads the stills and the first-setup page cold, and says approved, or lists changes. The orchestrator stops here for
  that answer. Changes go to a fix builder as a bug list, and this ticket is closed only when the owner approves.
- `PAGE-PASS.md` has a row for every page. Quality tests green. Scene docs untouched (tests green).

## Stale if

Modules/GameManagement/Editor Modules/GameManagement/Samples EditorModules/Documentation
