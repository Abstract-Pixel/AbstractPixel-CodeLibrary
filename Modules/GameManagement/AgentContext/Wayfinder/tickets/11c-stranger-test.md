# 11c Stranger test: a cold-start agent makes a roll-a-ball game

> **2026-11-30: folded into mega ticket 13.** This file is a detail source only. Read only the parts that ticket names; its trims win over this file.

Type: implement (special loop)      Blocked by: 11b
Risk: medium
Models: builder (the stranger) claude-sonnet-5-5 medium (owner's choice) · fix builder claude-sonnet-5-5 medium · checker (a second stranger) claude-sonnet-5-5 medium, not high, so both strangers are the same kind of agent · hand-off claude-haiku-5-5 high
Budgets (tokens): builder 250000 ≤ BUILDER_CAP · checker 250000 ≤ CHECKER_CAP · orchestrator 60000 ≤ ORCHESTRATOR_CAP · fix reserve FIX_RESERVE (the fix session after the first report)
Estimate basis: planner guess, no history. The stranger makes a whole small game and drives the Editor itself.

## Why (owner, 2026-11-29)

This replaces the developer walk. A lesser agent, with nothing but the README and the public API scripts, sets up a game from nothing.
If it cannot, a real developer will struggle too. Its report of what was hard is the bug list. We learn whether the module is easy to
use only by using it from scratch.

## What "stable" means here (DECISIONS.md, 2026-11-29)

A developer goes from nothing to every state made (main states, sub-states, a sub-state with two parents), with no unintended bug, and
each state does what it was set up to do. The public API is predictable. A misconfigured state is easy to debug. Every scenario must PASS.

## Read first (orchestrator, fix builder and checker; the stranger reads only STRANGER-PROMPT.md)

- `../../PIPELINE.md`, `../STRANGER-PROMPT.md`, `../../Sessions/11b-fixes-and-random-tests/HANDOFF.md`.

## Loop for this ticket (differs from the usual loop; the brief says so)

1. **Prepare** (orchestrator): the library's `main` has everything of tickets 10 and 11b committed and `git status` of the module is clean.
   Make an empty folder `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\GmStrangerTest`. Fill the three values in the start message:
   LIBRARY_PATH = `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab\LocalPackages\AbstractPixelLibrary`,
   LIBRARY_COMMIT = its HEAD sha, PROJECT_FOLDER = the new folder.
2. **Builder = the stranger.** Start it with the prompt `Read <path to STRANGER-PROMPT.md> and follow it. LIBRARY_PATH: ... LIBRARY_COMMIT: ...
   PROJECT_FOLDER: ...` and **not** the builder template, and with `cwd` set to PROJECT_FOLDER, so it loads no Lab instructions or memory. It must
   not read BUILDER.md or PIPELINE.md. If the app refuses the `cwd`, print the prompt for the owner to start (LIFECYCLE.md).
3. **Gate by files:** `REPORT.md` exists in the project folder and has all seven sections. No checker runs now. The report's difficulties are the bug list.
4. **Fix builder** (a new session, the normal fix-builder template with this ticket): copy `REPORT.md` and `Stills/` into `Sessions/11c-stranger-test/`, then
   fix each difficulty (must-have 2).
5. **Checker = a second stranger** in a fresh folder `GmStrangerTest2` with the same prompt and the new commit. It writes `REPORT.md` there. The orchestrator
   judges it by must-have 3. A second round is allowed once. After that it goes to the owner.

## Must-haves

1. **Run 1:** the stranger finishes with a report. Its Outcome table says which of the six game rules work. The orchestrator checks the report lists the
   library files it opened. A file outside the allowed list is itself a finding ("had to read internal code").
2. **The fix session** takes every difficulty and files it under one answer, written in the hand-off next to the difficulty Id:
   - README gap: fix the README (it is the front door; it must say what to install and what to do first);
   - API naming or behaviour: change it, with a failing test first, and keep saved data safe;
   - unclear message: change the message so it says what, where and how to fix, and write it into `Sessions/11c-stranger-test/MESSAGES.md`;
   - tool gap (onboarding, inspector, Problems, debugger): fix it, test first where it is logic;
   - not a defect: say why.
   Every blocked and slowed difficulty must be fixed or have a stated reason.
3. **Run 2 passes** when all of these hold: the game works end to end (all six rules PASS); no `blocked` difficulty; no `slowed` difficulty from run 1 comes
   back; no library file outside the allowed list was needed. New `confusing` items are listed, and the owner decides which become tickets.
4. Re-size gate: if run 1 lists more than 12 difficulties of severity blocked or slowed, stop after run 1 and tell the owner. The fix session may need to
   be split.

## Done and verified

- `Sessions/11c-stranger-test/` holds REPORT.md (run 1), REPORT-2.md (run 2), the stills, the fix list with commits, and MESSAGES.md.
- Both projects are left where they are (`GmStrangerTest`, `GmStrangerTest2`), uncommitted and outside every repo. The owner can open them.
- Module tests pass and the compile is clean in the Lab and in Rally after the fixes. The owner's files are unchanged.

## Stale if

Modules/GameManagement/Runtime Modules/GameManagement/Editor Modules/GameManagement/README.md
