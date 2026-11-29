# 11b Fixes from the code read (mega ticket, four stages)

Type: orchestration (mega ticket)      Blocked by: 11a
Written 2026-11-29 by `/feature-plan`. It replaces the earlier 10-part split of the same day, at the owner's request (fewer tickets).
Covers the 22 high and medium rows of [FAILURE-SCENARIOS.md](../../Sessions/11a-code-read/FAILURE-SCENARIOS.md) (11 high, 11 medium), plus the random-sequence tests.
"Verifier" means the checker role in LIMITS.md. The stage tickets are the builder's and the verifier's tickets.

## What this file is

One mega ticket. It runs four stages in order: A, B, C, D. Each stage is an ordinary ticket with its own header and budget, in `tickets/`. This file holds the order, the gates, the agents and the stops.
The order comes from "Blocked by": A waits for 11a, B for A, C for B, D for C. The orchestrator takes the first open ticket whose "Blocked by" is done (BRIEF.md), so it runs the stages in this order with no special rule.

## Stages

| Stage | Ticket | Rows (severity) | Builder cap | Verifier cap (sessions) | Orchestrator cap | Blocked by |
|---|---|---|---|---|---|---|
| A | [11b-A-state-machine.md](11b-A-state-machine.md) | 12: F01, F02, F04, F05, F07, F08, F09, F30 (high); F12, F13, F14, F15 (medium) | 300000 | 400000 (2) | 120000 | 11a |
| B | [11b-B-input-settings.md](11b-B-input-settings.md) | 9: F06, F10 (high); F11, F16, F17, F18, F19, F20, F21 (medium) | 250000 | 300000 (2) | 100000 | 11b-A |
| C | [11b-C-broaudio-package.md](11b-C-broaudio-package.md) | 1: F03 (high) | 200000 | 200000 (1) | 60000 | 11b-B |
| D | [11b-D-random-tests.md](11b-D-random-tests.md) | none: random-sequence tests and the 11b hand-off | 300000 | 300000 (2) | 80000 | 11b-C |

- Rows: 22 in all (11 high, 11 medium). Each row is in exactly one stage.
- Each stage with its fix reserve (100000) and its orchestrator cap is under TICKET_TOTAL (1000000): A 920000, B 750000, C 560000, D 780000.
- Low rows stay `OPEN` and are not fixed here: F22 and F23 (A), F26 (A, note for 11e), F24 and F25 (C), F28 and F29 (B, notes for 11e). F27 goes to ticket 11e.
- Area 8 (Unity versions) has no high or medium row, so no stage.

## Agents per stage

| Stage | Builder | Verifier | Why |
|---|---|---|---|
| A | Sonnet, high | Sonnet, high, 2 sessions | Queue and loop logic; F01's mechanism is decided in the ticket. Two sessions so the test and the review do not share one context (owner rule, 2026-11-28). |
| B | Sonnet, high | Sonnet, high, 2 sessions | Input, Editor and watchdog changes; the real-input and keyboard checks need careful review. |
| C | Sonnet, high | Sonnet, high, 1 session | Assembly and build work for one row; one session covers the scratch project and the volume check. |
| D | Sonnet, high | Sonnet, high, 2 sessions | The generator is plain C# with clear invariants; the verifier's planted-bug check is mechanical. |

- **Opus: not used in any stage.** No task in this run is one I expect Sonnet to fail. The owner may start one optional Opus diff review of stage A, at medium effort, after A's verifier passes. It is not in the flow.
- **No stage is marked "no verifier".** Each stage is Big in LIMITS.md's risk tiers (game logic, input, saved data, or builds), so each gets one.
- **Model note:** LIMITS.md still says builder: Sonnet, medium. The stage headers say Sonnet, high, as the owner asked. LIMITS.md is not changed here, because it belongs to the feature-run skill.

## Flow (the orchestrator runs this for each stage, in order)

1. **Start.** Stage X starts only when the stage in its "Blocked by" is CLOSED in `ORCH-STATE.md`. Stages never run in parallel, because one agent drives the Editors.
2. **Builder.** One builder session, from the stage ticket. Per row: the test first, seen failing; then the fix. Then the compile, the stage's checks (one each), and commits by path. It reports to the orchestrator with a status block (feature-run's BUILDER template).
3. **Gate, builder to verifier.** Checked by file and git output: each row of the stage reads `FIXED <commit>` in FAILURE-SCENARIOS.md; module tests pass, or each failure is `KNOWN`; lint is clean on the changed files; the Lab (Unity 7) and Rally (Unity 6.3) compile clean; the library has no uncommitted code of this stage.
4. **Verifier.** Session 1 tests thoroughly, fixes what breaks, and writes `VERIFY-1.md`. If the stage lists two sessions, session 2 reviews the code against the coding standards and closes the stage. The verdict line goes at the end of `VERIFY-1.md`.
5. **Stage PASS.** `VERIFY-1.md` ends with `VERDICT: PASS`, and no later commit changes code. The stage hand-off `Sessions/<stage file name>/HANDOFF.md` exists (hand-off template, Haiku, high). The orchestrator commits the hand-off (PIPELINE.md, rules version 2). The stage's ticket goes to CLOSED in `ORCH-STATE.md`, and the map row is marked done.
6. **Stage FAIL.** Only the failed items go to a fix builder for the same stage, within that stage's fix reserve (100000). The verifier then re-checks those items at one effort step below its own (RECHECK_EFFORT: medium). Two rounds with no progress: stop (see "Stops").
7. **Next stage.** Repeat from step 1 with the next stage.
8. **After stage D.** Stage D writes the 11b hand-off `Sessions/11b-fixes-and-random-tests/HANDOFF.md`. The map row 11b becomes `done`. Ticket 11c may start.

No owner stop is inside this mega ticket. The owner gates in BRIEF.md are 11h and 12g only.

## Assumed owner decisions (they stand until the owner changes them)

The owner confirms these at go. Each is written in its stage ticket.

| Decision | Stage | Assumed answer |
|---|---|---|
| F01 | A | A refused request is kept and tried again when the higher state leaves. |
| F30 | A | `SceneStartRequester` gets an option, "fire on every scene change", off by default. Rally turns it on in 11f. |
| F09 | A | After a script reload during Play, the stack is not restored. The world goes to an empty stack and one message says so. |
| F16 | B | "Add to list" puts the new state at the bottom (lowest rank). The tooltip stays. |
| F11 | B | One Escape press goes back one step: Settings closes, Pause stays. |
| F03 | C | The test without BroAudio runs in the scratch project `GmNoBroAudioTest`, outside every repo. BroAudio is never removed from the Lab or Rally. |

No architecture pass is part of 11b.

## Risks

- **Stage A's builder cap is 300000 for 12 rows.** The four old parts for these rows had builder caps adding up to 900000. If the builder reaches its cap, the stage stops and the run reports it; it does not overspend. Two owner options if this happens: raise A's builder cap, or split A into two stages.
- **Every estimate is a planner guess** (about 15000 tokens per row), with no history. After stage A closes, compare its real tokens with its header and re-size B, C and D if needed.

## Stops

Stop cleanly and write the final report, only for:
- a must-have that needs a login, a purchase, or hardware;
- no progress after two fix rounds on the same stage;
- an Editor that cannot be made to work;
- a stage that reaches its builder or verifier cap with its must-haves unfinished;
- the scratch project cannot be created for stage C.

To stop: both repos compile and are committed or clearly listed, the Lab and Rally are on tested commits, and the final report gives the exact resume command.

## Launch and resume

Resume (the orchestrator's skill invocation, from `feature-run`'s SKILL.md, `resume` mode):

```text
/feature-run resume C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab\LocalPackages\AbstractPixelLibrary\Modules\GameManagement\AgentContext\Wayfinder\ORCH-STATE.md
```

Prompt to paste in a new session:

```text
Resume the Game Management run with /feature-run resume C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab\LocalPackages\AbstractPixelLibrary\Modules\GameManagement\AgentContext\Wayfinder\ORCH-STATE.md
Next is the mega ticket 11b (tickets/11b-fixes-and-random-tests.md). Run its stages A, B, C and D in order, one at a time, following the flow in that file. Work autonomously. Do not ask me questions. Stop only for the stops in that file.
```

## Done when

- Stage D is CLOSED; the 11b hand-off `Sessions/11b-fixes-and-random-tests/HANDOFF.md` lists all 22 rows with status and commit, the four stage commits, and the low rows with the ticket that sees each one.
- The map row 11b is `done`. Ticket 11c may start.

## Stale if

Modules/GameManagement/Runtime Modules/GameManagement/Editor Modules/GameManagement/Tests Modules/GameManagement/Samples
