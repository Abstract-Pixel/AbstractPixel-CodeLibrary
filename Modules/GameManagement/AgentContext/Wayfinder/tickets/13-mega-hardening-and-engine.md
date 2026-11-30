# 13 Mega ticket A: last hardening, Rally and the shared docs engine

Type: orchestration (mega ticket)      Blocked by: 11b-E closed (stage E of mega ticket 11b)
Written 2026-11-30 at the owner's request. Reason: the owner has about 47% of one week left for ALL remaining work, so the 14 open tickets
were cut and merged into two mega tickets (this one and [14](14-mega-docs-and-final.md)). The old ticket files stay as the **detail source**:
a stage below says which of their sections to read and which to skip. Do not read the rest.
It covers old 11c, 11c2, 11d, 11f, 11g, 11h, 12a and 12b. Old 11d is cut (see "What was cut").

## Run rules for this mega ticket (they override LIFECYCLE.md and ORCHESTRATOR.md where they differ)

The aim is the same quality for less usage. Every rule below removes a cost the 11b run had, not a check.

1. **Fresh orchestrator.** Start a new orchestrator session for this ticket. It reads this file, BRIEF.md, PIPELINE.md and the first 20 lines of
   ORCH-STATE.md. It does not reread old ledger rows. Its first action: move every ledger row of tickets 10 to 11b into `ORCH-STATE-ARCHIVE.md`
   (ORCH-STATE.md is 19 KB, mostly old rows), keeping the Order table, "Current" and the Autonomy section.
2. **One checker session per stage**, not two. The second look at code quality is done once for the whole module by the code review in
   ticket 14 (stage 5). Checker effort: high for stages 2 and 3 (big), medium for stage 1.
3. **No retro per stage.** One retro runs at the end of ticket 14. Inbox lines wait until then.
4. **Hand-off: one per stage**, a Haiku session (not the Agent tool), at most 60 lines, from the template. No hand-off for stage 4.
5. **No cron context watch.** Builders and checkers already read `get_usage` after every row and stop at `HANDOVER_WARN_TOKENS`.
6. **Reading comes in two tiers** (PIPELINE.md rules version 3). The handover limits stay at 250000 and 275000: the owner does **not** want them lowered,
   because the start-up reading alone was about 100000 tokens. So the saving comes from reading less at the start, not from stopping earlier.
   Read at the start only the ticket's run rules and your stage, the library `CLAUDE.md`, `ENGINEERING-RULES.md`, PIPELINE.md Paths, Commands, Lint and the owner's files, `TRAPS.md`, the glossary and
   the "Next session" or "Not done" heading of the previous hand-off. Everything else in PIPELINE.md's "Read when" table is read at its step, by finding the named heading with Grep.
   The "Read first" lists in the old ticket files are read the same way: a section or a row, never a whole file. `UI-STYLE.md` is not read in this ticket at all.
   Skip `Samples/`, `Tests/` and `Editor/Documentation/Content` unless the stage is about them. Check results go in `CHECKS.md` rows of one line each.
   Every builder and checker writes `START-READ: <tokens>` (from `get_usage`) at the top of its notes right after the start-up reading.
7. **One fix round per stage.** A second round is not asked from the owner: the open item goes into `OWNER-WALK.md` (stage 4) and the run
   goes on. Never ask the owner "continue?" (owner rule, 2026-11-29). Stop only for the stops at the end of this file.
8. **Order stays**: stages run one at a time because one agent drives the Editors. Code changes come first (stage 1), so the Rally check in stage 2 runs on the final module code.
9. **Push** at each stage close once tests pass (DECISIONS.md, 2026-11-28), library branches only, as before.

## Stages

| Stage | What | Builder cap | Checker cap | Orchestrator cap | Source (read only the named parts) |
|---|---|---|---|---|---|
| 1 | Stranger run, break on purpose, API check | 200000 stranger, 250000 fix builder | 150000, 1 session, medium | 40000 | [11c](11c-stranger-test.md), [11c2](11c2-developer-checks.md) |
| 2 | Rally in a dev player, break scenarios and parity | 290000 | 250000, 1 session, high | 50000 | [11f](11f-rally-start-to-play.md), [11g](11g-rally-parity.md) |
| 3 | Shared docs engine | 300000 (two batches) | 300000, 1 session, high | 60000 | [12a](12a-docs-engine-services.md), [12b](12b-docs-engine-shell.md) |
| 4 | Owner walk sheet (no stop) | orchestrator writes it | none | 20000 | [11h](11h-owner-walk.md) |

Fix reserve for the whole ticket: 150000 in total (not per stage). Planned total at the caps: about 2.1 million tokens.

### Stage 1: stranger run, break on purpose, API check

- **1a. The stranger** (Sonnet medium, only `Wayfinder/STRANGER-PROMPT.md`, a new project outside every repo): old 11c, **Run 1 only**.
  No second stranger. The report lists the library files it opened; a file outside the allowed list is a finding.
- **1b. One fix builder** (Sonnet medium, batches of at most 5 rows) takes the stranger's difficulties, **blocked first, then slowed, at most
  12 in all** (the rest go to `OWNER-WALK.md`). Each one gets one of the five answers in old 11c "The fix session" (README, API, message, tool gap, not a defect), test first where it is logic.
  Then the same builder does the **break-on-purpose cases and the API check** from old 11c2 "Must-haves" in `GmBreakTest`, and writes
  `MESSAGES.md` (exact Console, Problems and inspector text per case). **Skip** the "carried UI walks" of 11c2: they are in `OWNER-WALK.md`.
- **1c. Checker** (medium, 1 session): every blocked or slowed difficulty has a fix commit or a stated reason; all 12 break cases read well
  in their first place; module tests pass; Lab (Unity 7) and Rally (Unity 6.3) compile clean; lint 0 on changed files.
  The stranger's six game rules are re-read from the report, not re-run (old 11c Run 2 is cut).
- Done: the checks above pass, `Sessions/13-mega-hardening-and-engine/stage-1/HANDOFF.md` exists.

### Stage 2: Rally

- One ticket, one builder, from old 11f and 11g. Read the "Must-haves" and "Safety" parts of both, and `RALLY-DOGFOOD.md`.
- **From 11f: all of it.** Save a byte copy of the owner's uncommitted `RallyGameStateCatalog.asset` and the four font assets first. Fix F30 in Rally
  (set `SceneStartRequester` "fire on every scene change" on, per the 11b assumed decisions) and prove it in the player. Flows P1 to P8, R1 to R8, watchdog silent, player log clean.
- **From 11g: all nine scenarios in the default mode, and `parity` comparison with `Parity/baseline/`.** Run the `SetToOne` mode only for scenarios 1, 2 and 5 (the three with a time ease or delay). Rows of 11g steps 2, 4, 5 and 6 stay.
- **Known carry-over (11b-E row 20):** Rally on library `main` has 18 errors in Rally's own save v1 code (main has save v2). Do not rewrite Rally's save code.
  Run Rally on the tested `game-management-rework` tip and write the problem plainly in the hand-off for the owner.
- Safety is unchanged: Steam closed, no `-allowSteamWrites`, real save backed up and restored, no release build, `ProjectSettings/` diff empty afterwards.
- **Owner additions to stage 2 (2026-11-30, while stage 1 ran; they are must-haves):**
  1. **Step 0, before any flow or parity run: Rally must compile clean in Unity 6.3.** The owner sees compile errors in Rally. The Rally library clone was last left detached at 4b836e1 (the `game-management-rework` line, save v1) and Rally's real pointer is f48c739; the earlier agents also ran Rally on `main` (save v2). Find the real cause of every error (clone on the wrong commit, an asset or save file Unity or a test rewrote in the v2 format, a stale `Library/`, or something else), and fix the environment so the tests are accurate: put the clone on the tested `game-management-rework` tip that holds all of stage 1's commits, restore any file a v2 run rewrote (from git or the byte copies, never touching the owner's files: four fonts, `RallyGameStateCatalog.asset`), and recompile until 0 errors. Write the cause and the fix in the notes. Rally's own save code stays unchanged (the 11b-E row 20 rule stands); the library side stays save v1 on that branch. Parity and every flow run only after this is clean. If a clean compile is impossible without changing Rally's save code, report it in `OWNER-WALK.md` and the final report, and run parity on the closest clean state, saying so.
  2. **Pause must work through the state itself.** The Pause flow, in Sample 01 and in Rally, is proven with the state's own "Toggle with this action" setting and **no** Input Toggle Requester in the scene (stage 1 added the setting; the Input Toggle Requester is only an extra helper for special cases, not the main way, because the aim is less setup for the developer). Do it with real key input (Esc) and the gamepad Start path as far as the unattended limits allow. Where Rally's own scene uses an Input Toggle Requester, leave Rally's committed scene as it is, and prove the state-level way in a scratch copy or scratch scene that is deleted afterwards.
  2b. **What the Rally dev player and parity now are (owner, 2026-11-30): a dogfood of the new setup.** Game Management must behave as the shipped Rally Shift did, but with the new simpler, clearer setup. Pause must open and close with the keyboard Esc, the gamepad Start (small oval) button, and the gamepad O button (East, the global back button) must close Pause (and Settings), never open it. All of it comes from the state itself ("Toggle with this action" for Esc and Start, "Leave with" for back; stage 1 rows 13 and 15), with no Input Toggle Requester: three components for one behaviour is exactly the setup work the library removes. Prove each of the three inputs in the dev player with real keys and with a simulated gamepad (queued gamepad events); a real physical pad goes to `OWNER-WALK.md`. The reasoning is in `DECISIONS.md`, "2026-11-30: input belongs on the state".
  3. **Input rules from stage 1 (row 14).** If stage 1 changed how a state switches input maps (per-map On / Off / Leave and an input asset choice), Rally's six state assets still hold the old list and must behave exactly as before. The parity scenarios must pass with them unchanged; add one explicit check that an old-list state in Rally enables and disables the same maps as on the old commit.
- Checker: one high session runs P1 to P8 again from a clean state and reads the parity differences. Only things a person must do (real gamepad, real Esc cursor unlock) go to `OWNER-WALK.md`.

### Stage 3: shared docs engine

- From old 12a: **all of it** (services moved with `git mv` and `.meta`, Scene keeps thin classes, engine tests, boundary test).
- From old 12b, **do items 1 to 5** (window base, host base, generic actions, directives, help bases) **and these cleanups only**: per-module settings
  (title, prefs key prefix, log prefix, accent); Scene words out of engine strings (log prefix, foldout key, tooltip; the Scene passes its old
  `RailWidth` key so saved widths survive); `SearchNamespaces` per host; the search index refreshes and `FileFor` stops rescanning; delete
  `SceneDocsMembers.cs` after a Grep shows no references.
- **Skip from old 12b:** item 6 (timeline in the engine), the USS rule move, and the `EDITOR-DOCS-UI-GUIDE.md` fixes. They only served tick-along pages, which are cut.
- **Scene docs guard stays in full** (it protects code that works today): all Scene docs tests pass, no test weakened; before and after stills of the six pages
  of old 12a rule 3(b) compared by eye and by pixel; the "?" and "Learn more" buttons from five Scene places. The Scene docs do not change.
- Checker: one high session runs the guard again and reads the stills. Milestone: tell the owner the Scene docs looked and worked the same (in the report file, no stop).

### Stage 4: owner walk sheet (the run does not wait for it)

The orchestrator (or one Haiku session) writes `Sessions/13-mega-hardening-and-engine/OWNER-WALK.md` from old 11h and these carried items. Each row: what to do,
what you should see, a blank Result. Items: real mouse, key and gamepad runs of the Sample 01 flows in `WORKFLOW-SCENARIOS.md` group e (this replaces the cut 11d); the items marked
`NOT POSSIBLE UNATTENDED` or `UNVERIFIED` in the 11b-E `CHECKS.md` and hand-off (BroAudio sound by ear, real Esc cursor unlock, overlay key in a running player, mouse presses of fix buttons,
Undo, the F19 box by eye); stranger difficulties not fixed; Rally items a person must do. Then the run goes on to ticket 14. The owner's findings come later as one fix list.

## What was cut, and why it is safe

- **Old 11d (player walk):** the flows are covered by the Sample 01 flow test, 11b-E rows 14 and 15 (Esc 18 of 18, menu keys), ticket 10's domain reload checks and the random-sequence tests. Real mouse and gamepad cannot be done unattended, so they are rows in the owner sheet either way.
- **Second stranger run, second checker sessions, per-stage retro, per-stage cron watch:** cost without a new check.

## Stops

A must-have that needs a login, a purchase or hardware; an Editor that cannot be made to work; a stage that reaches its builder or checker cap with must-haves unfinished
(write it in the final report, do not overspend); the weekly limit (`USAGE_STOP_WEEKLY`). To stop: both repos compile and are committed or listed, Rally and the Lab are on tested commits, and the final report gives the resume command.

## Launch

```text
/feature-run run C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab\LocalPackages\AbstractPixelLibrary\Modules\GameManagement\AgentContext\Wayfinder\tickets\13-mega-hardening-and-engine.md
```

Prompt to paste in a new session: "Run mega ticket 13 with /feature-run run (path above). Work autonomously, do not ask me questions, stop only for the stops in the file."

## Done when

Stages 1 to 4 are closed; `Sessions/13-mega-hardening-and-engine/HANDOFF.md` lists each stage, its commit and its open items; the map rows 13 and the old rows folded into it are `done`. Ticket 14 may start.

## Stale if

Modules/GameManagement/Runtime Modules/GameManagement/Editor EditorModules/Documentation Modules/SceneManagment/Editor/Documentation
