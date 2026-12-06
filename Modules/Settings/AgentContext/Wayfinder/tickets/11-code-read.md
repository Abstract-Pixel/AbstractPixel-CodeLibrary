# 11 Code read: bugs, simpler code, slower code (no fixes)

Type: task      Blocked by: 10
Risk: medium
Models: builder (the reader) claude-opus-5-5, medium (Q34; the orchestrator sends it to the pool's Opus medium session, no owner gate: owner 2026-12-07) · checker claude-sonnet-5-5, high (each high finding is real) · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 250000 ≤ BUILDER_CAP · checker 120000 ≤ CHECKER_CAP · orchestrator 30000 ≤ ORCHESTRATOR_CAP · fix reserve 0 (nothing is fixed here)
Estimate basis: game management's code read (11a), for a smaller module after ten tickets of change.
Usage guide: about 22% of a 5-hour window.

## Why (owner)

Every ticket so far was checked on its own. Nothing yet reads the whole module as one, looking for what a single
ticket could not see. The scene system's code read found 22 bugs its per-ticket checks had missed. This ticket only
writes findings; ticket 13 fixes them.

## Read first

- `AC/DESIGN.md` (all), `AC/DECISIONS.md` Q34, the Settings `GLOSSARY.md`, `AC/PIPELINE.md` "Edge-case table".
- Game management's code read as an example of the table: `GMAC/Wayfinder/tickets/11a-code-read.md`.
- Every file under `Modules/Settings/` except `AgentContext/`, and Rally's Settings folder
  (`ProjectRallyShift/Assets/[1]Project/ProjectServices/Settings`).

## Must-haves

1. **Change nothing** in any repo. The only output is `AC/Sessions/11-code-read/FINDINGS.md`.
2. One table, one row per finding: Id (C01...), file and line, kind (bug, simpler, faster), severity (high: a player or
   developer sees it; medium: a real case breaks or costs time; low: tidier only), the scenario (this input or state →
   this wrong result, concrete enough for a failing test), and the smallest fix in one line.
3. Work through every row of PIPELINE's edge-case table and say per row: finding Id, or "no problem found, because ...".
4. Look for what DESIGN.md said would go and did not (type switches, scene-object lists, forced overrides, a second
   change path, any `SettingsManager.Instance`), files near or over 400 lines, and names that disagree with the glossary.
5. Simpler and faster findings name the lines that go or the call that is too costly (per frame, per scene load).

## Done and verified

- The checker reproduces each high finding (a failing test or a Play-mode step) or marks it `NOT REPRODUCED` with why.
- `git status` of the library and Rally is unchanged by this ticket.

## Stale if

LIB/Modules/Settings/Runtime LIB/Modules/Settings/Editor

## From ticket NN

## Owner focus (2026-12-07, no gate: start it without asking)
Priority order: 1) stability (does it work in every case: bugs, null cases, saved data, edge cases), 2) ease of use (a novice understands it), 3) architecture (least coupling, complexity only when required). Rank findings in that order.
- First question for every file: would a novice who reads it understand exactly what happens? Plain names, short methods, one idea per line, comments that say why.
- Least coupling possible. Not everything through events: use composition, plain references and simple, well-known patterns where they fit.
- No complexity that isn't needed. Flag abstractions, layers, interfaces or events that add steps without a real need, and say what simpler shape would work.
- Report each finding with the simpler version in a few lines, ranked by how much it would help a newcomer.
