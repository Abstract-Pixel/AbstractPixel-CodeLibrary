# Pipeline: what /feature-run needs from this project

Rules version: 3 (2026-11-30: two-tier reading, see "Rules every role follows"). Version 2 (2026-11-29, from the ticket 10 retro: lint script, known-failures check, orchestrator commits the
hand-off). Rules change only at a ticket close, and each change raises this number. Numbers (token caps, models, usage
limits) live in `~/.claude/skills/feature-run/SKILL.md` ("Numbers") and are never copied here.

This file covers tickets 10 and later on the game management map. Earlier tickets ran under the mega run and
PLAN-OVERVIEW; their files stay as history. Where an older file in this folder disagrees with this one, this one wins.

## Paths

All paths are from the Lab root (`C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab`) unless stated.

| Name | Path |
|---|---|
| LIB | `LocalPackages/AbstractPixelLibrary` |
| AC | `LIB/Modules/GameManagement/AgentContext` |
| T (shared tools) | `AC/Tools` |
| Map | `AC/Wayfinder/map.md` |
| Brief | `AC/Wayfinder/BRIEF.md` |
| Ticket files | `AC/Wayfinder/tickets/<id>.md` |
| Session folder | `AC/Sessions/<ticket file name without .md>/` (hand-off, CHECKS.md, BUILD-NOTES.md, BUG-LIST.md, stills) |
| Traps | `T/TRAPS.md` (read before touching a repo or an Editor) |
| Rally | `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\ProjectRallyShift` (Unity 6.3) |
| Rally recipes | `AC/Wayfinder/mega-07-09/RALLY-DOGFOOD.md` (dev player build, save backup, safety). Still in force. |

## Rules every role follows

Do not restate these in a ticket. **Read them in two tiers** (rules version 3, 2026-11-30): the start-up reading was about 100000
tokens, and the owner will not lower the handover limits, so only what every step needs is read at the start. The rest is read at the
step that needs it. Read a named section by finding its heading with Grep and reading about 60 lines, never the whole file.

**Read at the start (all roles)**

1. Your ticket, all of it. For a mega ticket: the run rules and your stage only.
2. The library `CLAUDE.md` (it already carries the key coding rules) and [ENGINEERING-RULES.md](ENGINEERING-RULES.md).
3. This file: Paths, Commands, Lint, "The owner's files". Skip the other sections until their step.
4. `T/TRAPS.md`, and the glossary `LIB/Modules/GameManagement/GLOSSARY.md`.
5. The previous hand-off: only its "Next session", "Not done" or "For stage E" heading, not the whole file.

**Read when you reach that step (not before)**

| File | Read it when | Never |
|---|---|---|
| [DEFINITION-OF-DONE.md](DEFINITION-OF-DONE.md) | the close step, before you report | at the start |
| `CODING_STANDARDS.md` | a rule in `CLAUDE.md` is not enough or the lint names one | whole, at the start |
| [NAMING.md](NAMING.md) | you add or rename a name | |
| [UI-STYLE.md](UI-STYLE.md) (24 KB) | the ticket builds or changes editor UI. Docs tickets use `EditorModules/Documentation/EDITOR-DOCS-UI-GUIDE.md` instead | for code-only or docs-text tickets |
| [DECISIONS.md](DECISIONS.md) | the ticket names a section; read that section only | the whole file |
| [DOCS-QUALITY-BAR.md](DOCS-QUALITY-BAR.md) | you write or check docs pages | |
| This file: "Edge-case table", "Check record", "Unattended limits" | the checker, at its checking pass. "The stranger test projects": stage 1 of ticket 13 only | builders at the start |
| `FLOWS.md`, `DESIGN.md`, `ANALYSIS.md`, `PLAN-OVERVIEW.md`, `ORCH-STATE.md` | a ticket row names one row or section of it | `ORCH-STATE.md` by builders or checkers: never |
| Other hand-offs, `FAILURE-SCENARIOS.md`, `CHECKS.md` of other tickets | the ticket names a row or id (Grep the id) | whole |

**Measure it.** Right after the start-up reading, every builder and checker reads `get_usage` and writes one line, `START-READ: <tokens>`, at the top of its
BUILD-NOTES.md or CHECKS.md. The retro compares the numbers, so the next plan is sized from facts and not from guesses.

The owner's request in a ticket wins over any hand-off. A builder or checker never asks the owner anything. An unwritten
choice goes to "Decisions made without you" and follows DECISIONS.md.

## Commands

Run from the Lab in Git Bash. `T=LocalPackages/AbstractPixelLibrary/Modules/GameManagement/AgentContext/Tools`.

| Need | Command |
|---|---|
| State of the four repos and both Editors | `bash $T/repo_status.sh` (`--no-editors` for git only) |
| Compile (Lab, Unity 7) | `bash $T/wait_compile.sh lab <assembly>`, then read the console with `unity command console` (list the group first). Clean means 0 errors and no new GameManagement warning. |
| Compile (Rally, Unity 6.3) | `bash $T/wait_compile.sh rally <assembly>`. Rally's Pipeline package is older: list `unity command` there before using a name. |
| Unity 6.7 compile | The method ticket 04 used: `Sessions/04-stability-gate/HANDOFF.md`. |
| EditMode tests (Lab) | `unity command test run --mode editor --filter AbstractPixel.GameManagement.Tests --filter-type Assembly`. Stop Play mode first (`unity command editor.playmode stop`). |
| PlayMode tests (Lab) | `unity command test run --mode playmode --filter <name> --async-tests true`, then poll with the test group's status command. Focus the Lab first (`focus_unity_project.ps1 -Project Abstract_Pixel_Lab`) or the cursor-lock test fails. |
| Stale-check | `bash $T/check_stale.sh <session folder>/CHECKS.md` |
| Lint | `bash $T/lint_gm.sh [--all \| --since <commit>] [path ...]`. Default: files changed since `HEAD` in the module's Runtime, Editor, Tests and Samples. A ticket that changes another module passes its folders. |
| Known test failures | `bash $T/check_known_failures.sh <failing test name> ...` (or names on stdin). `NEW` fails the gate. The list is `T/KNOWN-FAILURES.md`. |
| Editor window open, resize, capture, queued keys and pad | `T/EditorProbe.cs`. Never `capture editor_window` on the Lab. |
| Pop-ups and focus | `../ProjectRallyShift/AgentScripts/Tools/` (`ReadUnityDialog.ps1`, `AcceptUnityDialog.ps1`, `focus_unity_project.ps1`) |
| Parity scenarios | `bash AgentScripts/Probes/run_scenario.sh <name>` in Rally, compared with `AC/Parity/baseline/` |

## Lint

`T/lint_gm.sh` checks the mechanical rules. The builder runs it on the ticket's changes before reporting `BUILT`,
the checker runs it again, and both write the result in `CHECKS.md` (a finding is fixed, not waived).

| Rule | Script result |
|---|---|
| No `var` (not even `out var`) | ERROR |
| No `GetInstanceID` | ERROR |
| File 400 lines or less | ERROR |
| No folder with more than 8 scripts | ERROR |
| One type per file, plus at most one small type that belongs to it | ERROR for 3 or more, WARN for 2 (the checker judges "small") |
| No code crammed on one line (`if`, `else`, `for`, `foreach`, `while` and their body, or two statements) | ERROR |
| A mutable static has a SubsystemRegistration reset, or `[NoAutoStaticsCleanup]` behind `#if UNITY_6000_7_OR_NEWER` if it only holds names | WARN |

Not scripted, so the checker reads them: no string that configures anything, and Unity 7 only APIs behind
`#if UNITY_7000_0_OR_NEWER`. Old findings in files a ticket did not touch stay out of the ticket (use `--since`);
`--all` lists them. Five exist today (a 443-line settings provider, a 425-line machine test file, two `var`, the
14-script `Editor/Inspector` folder): a cleanup ticket may take them.

## Close checks (rerun at every ticket close, even when VALID)

1. Full module EditMode tests in the Lab pass, or every failing test is `KNOWN` in `check_known_failures.sh`. Any
   `NEW` failure is a bug to fix or to explain in the ticket.
2. Clean compile in the Lab. For a ticket that changed runtime code, also a clean compile in Rally.
3. The parity scenarios a runtime change could affect (ticket 11g runs all nine).
4. The owner's uncommitted files are unchanged (hashes before and after).
5. Commit per task, staged by path, task ID first in the message. Code goes on `game-management-rework` and is merged
   into `main`; docs and the map go on `main` only (TRAPS has the worktree recipe). Push the library branches a closed
   ticket changed, once its tests pass (DECISIONS 2026-11-28). In the Lab commit only the submodule pointer.

## The owner's files (never revert, never commit)

| Where | Files |
|---|---|
| Lab | `Core/Runtime/SuperLogger/DebugDataBase.asset` in the library; `Assets/GameManagementUIPrototype/` stays untracked and is never deleted |
| Rally | four TMP font assets, `RallyGameStateCatalog.asset` (ticket 11f may replace it, see below), the library submodule pointer |

- Before touching Rally, record `git status --porcelain` and a hash of every modified or untracked file. Compare after.
- Play mode and player builds can rewrite fonts, `GameManagment.prefab` and `SaveSystemConfigSO.asset`. Back them up first,
  restore byte for byte after. Never run `revert_probe_churn.sh` without checking it would not discard owner files.
- Never copy library files into Rally. Commit in the Lab library, then fetch and check out the commit in Rally's clone,
  and leave Rally on the tested commit.
- Rally catalog (owner, 2026-11-29): ticket 11f may replace the uncommitted reorder with the committed order if that is
  what works. It first saves a byte-for-byte copy and lists it in its hand-off.
- Never launch a release build. Steam stays closed. Back up and restore the real save, as RALLY-DOGFOOD.md says.

## The stranger test projects (ticket 11c and 11c2)

Ticket 11c makes `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\GmStrangerTest` and `GmStrangerTest2`, and ticket 11c2 makes `GmBreakTest`.
They are outside every repo and never committed. The stranger session works there with its `cwd` set to the folder, so it loads no Lab
instructions or memory. It reads only `Wayfinder/STRANGER-PROMPT.md`, the allowed library files named there, and the Lab's
`Packages/manifest.json`. Every other role keeps to the "stay inside" rule in ENGINEERING-RULES.md.

## Unattended limits (mark `NOT POSSIBLE UNATTENDED`, never `PASS`)

Physical mouse gestures (drag and drop, object picker), a physical gamepad, rumble, real Steam, audio by ear, a dock
layout changed by hand. These go to ticket 11h, the owner's walk, where they must pass.

## Edge-case table the checker uses

| Area | Cases |
|---|---|
| Ten hardening areas | throwing listeners and reactors; spammed or same-frame input; destroyed objects mid-flight; domain reload off and a second Play; settings save, load and old formats; real keys, gamepad and mouse; Release builds and a missing package; Unity 6.3, 6.7 and 7; Undo, Redo and refresh after an outside change; large catalogs and per-frame allocation |
| Editor widths | 480, 760 and 1200 px for every UI still |
| Developer data | no settings asset, a package (read-only) asset, 1 state, 12 states, long names (over 28 characters), a deleted state still referenced |
| Player | key, gamepad and mouse for every flow in Sample 01; the nine break scenarios in Rally |
| Versions | Unity 6.3 (Rally), 6.7 compile and tests, 7 (Lab) |

## Check record, hand-off and map

- `CHECKS.md` per ticket, columns as in ENGINEERING-RULES.md. A waived check is `UNVERIFIED`, never `PASS`. Hardening
  tickets (11a to 11h) need every scenario to end `PASS`: a `FAIL` is fixed and rerun.
- The hand-off follows `~/.claude/skills/feature-run/HANDOFF.md`. In addition it says what the developer sees
  differently, lists commits and pushes, and carries unfinished items into later tickets as `## From ticket NN` notes
  (notes add must-haves or checks only; they never change a ticket's goal or the map's order).
- Close of a ticket: set its row on the map to `done` and add one line to "Decisions so far".
- After the hand-off session ends, the orchestrator commits what it left (the hand-off, the `## From ticket NN` notes in
  later tickets, `ORCH-STATE.md`) by path on library `main`, task ID first in the message, and pushes `main`. The ticket
  is not closed until that commit exists.

## Budgets

The numbers in `feature-run/SKILL.md` replace the old `plan: gm-finish, step N` lines. Nobody calls `budget start` inside a run.
