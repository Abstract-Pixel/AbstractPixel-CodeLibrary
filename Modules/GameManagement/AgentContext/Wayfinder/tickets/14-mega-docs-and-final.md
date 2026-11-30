# 14 Mega ticket B: Game Management docs, API section and the final review

Type: orchestration (mega ticket)      Blocked by: ticket 13 closed (it needs the shared docs engine from stage 3)
Written 2026-11-30 at the owner's request, after the owner's changes: **Requesters and Reactors are two separate guide pages, and every public API has its own
section in the docs.** It covers old 12c, 12d, 12e (reshaped), 12g (shrunk), 11e (folded in) and 12h. Old 12f (five new samples and tick-along pages) is cut.
The old ticket files stay as the detail source: read only the parts a stage names.

## Run rules

The same nine rules as [ticket 13](13-mega-hardening-and-engine.md) "Run rules" apply (fresh orchestrator, one checker session per stage group, no per-stage retro, Haiku
session hand-off of at most 60 lines, no cron watch, one fix round, never ask the owner, push at stage close). Two differences:

- **One retro for both mega tickets** runs at the end of this one, with the inbox lines of 13 and 14 together. Output is `RETRO.md`; the owner reads it later.
- **Docs checker effort is medium**, except in stage 3 (API test and comment review) and stage 5 (code), which are high.

## Stages

| Stage | What | Builder cap | Checker cap | Orchestrator cap | Source |
|---|---|---|---|---|---|
| 1 | Docs wiring, Learn more, quality tests | 220000 | shared with stage 2 and 3 | 30000 | [12c](12c-gm-docs-wiring.md) |
| 2 | Seven guide pages with three image sets | 200000 | shared | 30000 | [12d](12d-gm-docs-guides.md) |
| 3 | The API section (every public type) | 200000 | 300000, 1 session, high, covers stages 1 to 3 | 30000 | new, uses [12e](12e-gm-docs-types.md) rules 1 to 3 and 5 |
| 4 | Cold read and owner review pack | 50000 fix builder | cold reader 100000, medium | 20000 | [12g](12g-docs-improvement-pass.md) items 5 and 7 |
| 5 | Versions, code review, final hand-off | 250000 | 150000, 1 session, medium | 40000 | [11e](11e-versions.md), [12h](12h-code-review-and-final.md) |

Fix reserve for the whole ticket: 100000. Planned total at the caps: about 1.6 million tokens.

### Stage 1: wiring (old 12c, unchanged)

All of old 12c "Must-haves" 1 to 7, in the engine from ticket 13. Add: topic ids and Learn more targets for the two separate pages `guide/requesters` and `guide/reactors`, and
for the whole `api/` section. Tests first, as old 12c rule 6 says. The Scene docs are not touched.

### Stage 2: guide pages (old 12d, trimmed from eleven pages to seven)

Same visual format and quality bar as old 12d rule 1 (about 80 lines, level pill on the title only, foldouts for "If it goes wrong"). The seven pages:

| Page | Must contain |
|---|---|
| `get-started` | the four-level table, a one-script quick start with "Show the result", the three ways in |
| `concepts` | state, catalog, rank (the rank rule with one picture), sub-state, parent, effects, requester, reactor, in the glossary's words |
| `set-up-a-game` | the onboarding window page by page, both menu paths, safe to run twice. **Foldouts inside it:** the Project Settings page cards, the state inspector fields and the "over each parent" table, and the three input sources |
| `requesters` | each requester component and what it is for (the README table, expanded): when you add one, what it asks for, what the player sees |
| `reactors` | each reactor component and what it is for: what it reacts to, the order it runs in, what happens when it throws |
| `debugger` | overlay (show, hide, never takes input, release opt-in), window (the old 12d "Facts to include" list), and the watchdog (two rules, 3 second grace, the messages, how to turn it off) |
| `troubleshooting` | symptom to fix, every Console message word for word from `MESSAGES.md` of tickets 11c and 13 |

Image sets: three only (the onboarding window, the debugger window, the state inspector), captured and marked as old 12d says. The other pages use no new images.
Split into two builder sessions at `HANDOVER_WARN_TOKENS` if needed.

### Stage 3: the API section (new)

The owner wants every public API to have a place in the docs. It must be cheap, complete and checked by a test, not hand-written type by type.

1. **A generator** (a small Editor script or test helper) reads the module's public types by reflection (the engine's type index does this) and writes a stub page for each
   into `Pages/api/`: title, kind, namespace and file block, a "Part of" link, a "Select the script" chip and the engine's `members` directive (it reads the `///` comments).
   Small enums and small records sit on the page of the type that owns them.
2. **Coverage.** "Every public API" means every `public` type in the module's Runtime assemblies, plus the public Editor types listed in `API-REVIEW.md`.
   **A test fails when a public type has no page**, so a new type cannot be forgotten.
3. **The builder writes one or two plain sentences per page** (what it is for, what happens when it is used wrongly) and fixes every empty or wrong `///` comment on a public member.
   This is a change to comments only. No "Try it" or "If it goes wrong" block per type: those live on the daily page below and in the guide pages.
4. **`api/daily-api`** is the first page of the section: the few calls most games need (`GameStates.Request`, `Leave`, `IsActive`, `Top`, `Changed`), each with one real example from
   a sample or a test, and the optional requester object (`GameStates.Request(state, requester, requesterObject)`: held weakly, Editor only, never stored in a player build).
5. Every page meets DOCS-QUALITY-BAR rules 1 to 13 and the stage 1 tests pass on it. Every code block is real code from a sample or a test.
6. **Cut from old 12e:** the eight decision pages (the decisions stay in DECISIONS.md; `concepts` carries the ones a reader needs) and "Try it" per type.
7. **Checker for stages 1 to 3** (one session, high): runs the quality tests, checks links and anchors, reads stills at 760 px of the home page, one guide page, one API page and
   the troubleshooting page, checks the coverage test fails when a type page is removed (plant, then undo), and reads five `///` comments cold. Hand-off: one for stages 1 to 3.

### Stage 4: cold read and owner review pack

- One fresh cold-reader agent (Sonnet medium, only the pages and the glossary) reads `get-started`, `set-up-a-game`, `api/daily-api` and `troubleshooting`, and lists every guess it had to make
  (old 12g item 5). One small fix builder applies the real ones.
- The orchestrator writes `Sessions/14-mega-docs-and-final/DOCS-REVIEW.md`: the stills (480, 760 and 1200 px for home, one guide, one API page, troubleshooting), the guesses and what changed.
  **The run does not wait for the owner's approval.** The owner reads it later; changes they ask for become one fix list.
- Skipped from old 12g: the page-by-page improvement pass and `SCENE-DOCS-IDEAS.md`.

### Stage 5: versions, code review, final hand-off

1. **Versions** (old 11e, trimmed): full EditMode tests on Rally 6.3, a 6.7 Editor and the Lab on 7, each run in `CHECKS.md` with its Unity version. Fix the CS0618 (8) and CS0414 (1) warnings, 6.3 must still compile.
   For UAC1002 and UAC1009 write one line each; UAC1015 is left (saved data), with the reason; the Unity 7 static-field warnings: say GameManagement adds none.
   Run the 11 `SceneManagement*` test failures on the commit before game management work started and write the comparison. One still each of the five tools on 6.7, read by the checker.
   **Skip:** "without BroAudio" (done in 11b-C) except one rerun of its scratch test at the end.
2. **Code review** (old 12h): `/code-review high` over `Modules/GameManagement` (Runtime, Editor, Tests) and `EditorModules/Documentation`, from the first commit of ticket 10 to HEAD (base in ticket 10's hand-off).
   Do not use `max` or `ultra`. Skip docs page text and the Scene docs content (the ticket 13 stage 3 guard covers the Scene docs). Fix each finding, test first when it is logic; a big one goes in the hand-off as open.
3. **Housekeeping and the final hand-off** (old 12h items 3 to 6): README, `GLOSSARY.md`, `CHANGELOG.md`, `DOCUMENTATION-PLAN.md`, the map; the Asset-Store-ready table against the five must-haves; the not-built list (extra samples
   and tick-along pages, decision pages, side-by-side effect compare, journal export, `StateAudioVolumeController` move) and the out-of-scope list; every `UNVERIFIED` and `NOT POSSIBLE UNATTENDED` row with its final status,
   pointing at the owner sheet of ticket 13.
4. Checker (medium, 1 session): reruns the suites on the three Editors it can reach, reads the review fixes, checks the hand-off table against evidence.
5. **Retro** (once, both mega tickets) → `RETRO.md`. Then tell the owner: an architecture pass is due (`improve-codebase-architecture`), their yes or no, no run of it unasked.

## Stops

Same as ticket 13. The only thing that is never skipped is the Scene docs guard from ticket 13 stage 3: if it is red, this ticket does not start.

## Launch

```text
/feature-run run C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab\LocalPackages\AbstractPixelLibrary\Modules\GameManagement\AgentContext\Wayfinder\tickets\14-mega-docs-and-final.md
```

Prompt to paste in a new session: "Run mega ticket 14 with /feature-run run (path above). Work autonomously, do not ask me questions, stop only for the stops in the file."

## Done when

Stages 1 to 5 are closed; `Sessions/14-mega-docs-and-final/HANDOFF.md` is the final hand-off; `DOCS-REVIEW.md` and `RETRO.md` exist; the map rows 14 and the old rows folded into it are `done`.

## Stale if

Modules/GameManagement EditorModules/Documentation
