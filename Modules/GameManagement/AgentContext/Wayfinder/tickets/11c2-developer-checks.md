# 11c2 Developer checks: break on purpose, API check, carried UI walks

> **2026-11-30: folded into mega ticket 13.** This file is a detail source only. Read only the parts that ticket names; its trims win over this file.

Type: implement      Blocked by: 11c
Risk: medium
Models: builder claude-sonnet-5-5 medium · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (defaults)
Budgets (tokens): builder 220000 ≤ BUILDER_CAP · checker 200000 ≤ CHECKER_CAP · orchestrator 50000 ≤ ORCHESTRATOR_CAP · fix reserve FIX_RESERVE
Estimate basis: planner guess, no history. Twelve break cases, an API list, and the editor walks that earlier tickets never verified, with stills.

This ticket is what remains of the old "developer walk" after the owner replaced its dogfood part with the stranger test (ticket 11c).
Break-on-purpose and the API check were accepted on 2026-11-29 and stay. Say "drop" at go to remove them.

## What "stable" means here (DECISIONS.md, 2026-11-29)

A misconfigured state is easy to debug: the tools we built tell the developer what is wrong, where, and how to fix it. We learn whether
the tools are good only by using them. Every scenario must PASS. A scenario that fails is fixed and run again.

## Read first

- `../../PIPELINE.md`, `../../Sessions/11a-code-read/WORKFLOW-SCENARIOS.md` (groups b, c, d and g),
  `../../Sessions/11c-stranger-test/HANDOFF.md` and `REPORT-2.md`, `../../Sessions/11b-fixes-and-random-tests/HANDOFF.md`, `../../UI-STYLE.md`.

## Where to work

In a copy of the second stranger project: copy `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\GmStrangerTest2` to `...\GmBreakTest`. It already has
settings, the six states and menus, so there is something to break. Never break things in the Lab or in Rally. Delete `GmBreakTest` at the end.
Editor stills of the carried walks (must-have 3) use the Lab or Rally as noted.

## Must-haves

1. **Break it on purpose,** one at a time in `GmBreakTest`, then fix it from what the tools say. Each is a case:

   | # | Break | First place a developer looks |
   |---|---|---|
   | 1 | A state that is not in the catalog | Console, state field drawer, Problems |
   | 2 | A sub-state with no parent | Problems, inspector |
   | 3 | A sub-state whose parent ranks below it | Problems |
   | 4 | A sub-state that is its own parent | Problems (error) |
   | 5 | A requester or reactor with no state set | Inspector, Console |
   | 6 | An input toggle with no action | Inspector, Console |
   | 7 | Input maps set, but no input source chosen | Problems, Console |
   | 8 | Settings asset not in Preloaded Assets | Problems with Fix now |
   | 9 | A state with time 0 and no way to leave it | Problems, then the watchdog in Play |
   | 10 | A menu that never opens | Debugger window, Problems |
   | 11 | A wrong catalog order, such as Pause above Play | Problems, debugger refusal text |
   | 12 | A deleted state asset still referenced | Problems, Console |

   A case passes when the first place a developer looks says what is wrong, where, and how to fix it, with no code reading. If the cause can be
   found only by reading code, that is a bug: add a Problems row or write a clearer message. Record the exact Console, Problems and inspector text
   for each case in `MESSAGES.md` in this ticket's session folder (the docs tickets test their Troubleshooting page against it, together with the
   `MESSAGES.md` from ticket 11c).
2. **API check.** `API-REVIEW.md` lists every public type and member of the runtime assemblies. For each: the name against the glossary and
   NAMING.md; whether game code needs it (if not, make it `internal`); what wrong use prints and whether it names the right way. The stranger's
   "wrong guesses about the API" (ticket 11c, REPORT.md section 3) are inputs. A test guards the public surface (a list of public types that fails
   when one appears or goes).
3. **Carried walks (from earlier tickets).** All of these pass, by real buttons, with stills at 480, 760 and 1200 px that you read:
   - Settings page: the + menu (both entries; cancel on the save dialog), the - button, hover + on a sub-state, New state through the real + menu and the
     hover +; each problem kind's fix button with Undo and Redo; the no-asset view and Create settings; Fix now; Move...; input source warnings; the
     'no listed parent' group and its indent; long names (over 28 characters); 12 states; a read-only package asset (the Set up button must not pick a
     package asset); drops on an empty list, the Sub-states tab and a sub-state group; reorder of two sub-states in one group; the empty-row rank wording.
   - The pre-build check in a real build (a state problem stops or warns the build as designed), and a flicker sweep of every editor UI (no page flashes
     or rebuilds twice on open, resize or selection change).
   - The Scene System settings page still looks right after the shared editor look moved.
   - Inspector and drawer: the table after renaming a state and an input map in the Project window (rename the real asset); narrow-table wrapping
     ("Locked Hidden") at 275 px and 375 px; drawer stills in the Lab and Rally.
   - Onboarding: a copied menu in a real scene with real input actions; an own-prefab combination beyond the mix; the Settings menu in the Lab's own
     Preloaded flow; batch-mode auto-open (run a batch Editor once).
   - Debugger window: the "Play ended" hint. After Play stops the window keeps the last journal. Decide now whether a hint is wanted. If yes, build it.
   - Scripted UI checks need `set_auto_tick` on first, or delayed page rebuilds never run.

## Done and verified

- Every case in must-have 1 PASSES. `MESSAGES.md` has the text of each. `API-REVIEW.md` has no open row. Internal-only members are `internal`.
- Every carried walk has a result and PASSES, with stills read.
- A bug found gets a failing test first, then the fix, then the case reruns.
- `GmBreakTest` is deleted. In the Lab, `ProjectSettings` preload list is back to what it was (TRAPS: a test run can add a dead preload line) and `git status`
  shows only the library pointer.
- Module tests pass; clean compile in the Lab and Rally.

## Stale if

Modules/GameManagement/Runtime Modules/GameManagement/Editor Modules/GameManagement/Tests Core/Editor/UI

## From tickets 05, 06, 07 (not verified then; the owner dropped them)

The lists are in must-have 3. Detail: `../../Sessions/05-settings-page-build/HANDOFF.md`, `06-state-inspector-build/HANDOFF.md`,
`07-onboarding-build/HANDOFF.md`. The 11 `SceneManagement*` test failures were judged pre-existing by cause only: ticket 11e runs the baseline.

## From ticket 09 (S3)

- Requester names that differ only after about 28 characters look alike in the window and the overlay. The window shows the full text in the tooltip and
  the footer. Accepted as the spec's "cut with ...", not a defect.
