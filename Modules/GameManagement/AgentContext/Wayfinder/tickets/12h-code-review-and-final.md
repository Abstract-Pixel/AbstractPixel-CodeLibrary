# 12h Code review and the final hand-off

> **2026-11-30: folded into mega ticket 14.** This file is a detail source only. Read only the parts that ticket names; its trims win over this file.

Type: task      Blocked by: 12g
Risk: medium
Models: builder claude-sonnet-5-5 medium · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (defaults)
Budgets (tokens): builder 200000 ≤ BUILDER_CAP · checker 150000 ≤ CHECKER_CAP · orchestrator 40000 ≤ ORCHESTRATOR_CAP · fix reserve FIX_RESERVE
Estimate basis: planner guess, no history. One `/code-review high` run, fixes for what it finds, and a readiness table.

## Read first

- `../../PIPELINE.md`, `../../PLAN-OVERVIEW.md` ("Must-haves, in order"), `../map.md` ("Destination", "Out of scope"), all hand-offs from
  ticket 10 to 12g, the library `CHANGELOG.md`.

## Must-haves

1. **Code review.** Run `/code-review high` on the module's changes from the first commit of ticket 10 to HEAD (the base commit is in
   ticket 10's hand-off) across `Modules/GameManagement`, `EditorModules/Documentation` and the Scene docs. Do not use `max` or `ultra`.
2. Fix each finding test first when it is logic. A big one goes in the hand-off as open, with the reason.
3. **Housekeeping:** the module README (daily use, docs, watchdog, Preferences), `GLOSSARY.md` (watchdog, grace period and any new
   word, in the glossary's format), `CHANGELOG.md`, `DOCUMENTATION-PLAN.md`, and the map.
4. **The final hand-off** `Sessions/12h-code-review-and-final/HANDOFF.md`: a table of what is Asset-Store-ready and what is not, against
   the destination "about 90% ready for the Unity Asset Store" and PLAN-OVERVIEW must-haves 1 to 5:
   1. time can no longer soft-lock; 2. every Rally flow matches; 3. setup problems show with fixes; 4. a new game can be set up from the
   onboarding window; 5. stable in Unity 6.3, 6.7 and 7. For each: ready, ready with a named gap, or not ready, with the evidence.
5. The nice-to-haves that were not built (full side-by-side effect compare, journal export, release opt-in polish, moving
   `StateAudioVolumeController` into the library, doc images beyond the seven pages), and the out-of-scope list (Asset Store
   packaging, demo art, translations, old Input Manager, non-BroAudio audio, the Settings menu), listed plainly.
6. Every `UNVERIFIED` and `NOT POSSIBLE UNATTENDED` row from every `CHECKS.md` of tickets 10 to 12g, with its final status.

## Done and verified

- The review's findings are fixed or listed, and the tests are green in the Lab, with a clean compile in the Lab and Rally.
- The hand-off exists with the table, and the map shows every ticket `done`.
- The owner's files are unchanged. Branches are merged as the rules say. Pushes follow DECISIONS.md (2026-11-28).

## Stale if

Modules/GameManagement EditorModules/Documentation Modules/SceneManagement/Editor/Documentation
