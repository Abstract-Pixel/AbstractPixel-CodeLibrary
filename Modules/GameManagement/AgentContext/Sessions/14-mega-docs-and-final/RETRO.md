# Retro: mega tickets 13 and 14 (Game Management)

Nothing here is applied yet. The owner approves the list at the bottom, line by line.
AC = Modules/GameManagement/AgentContext. Rules files named below live in AC or in ~/.claude/skills/feature-run.

## What went well

- The run went unattended for about 4 hours with no question to the owner and no stop. It ended near weekly 95%, under the 98% limit.
- No builder hit the hard stop. Each reached about 210k to 250k of context (warn 250k, stop 275k).
- Reusing idle children (clear_session, then a message that points at a PROMPT-*.md file) worked every time. Hand-offs by a Haiku subagent took about 30 seconds each.
- The checker earned its cost. At stage 3 it found 5 real defects the builder missed: API pages missing from the contents tree, no refusal-reasons section, 3 wrong /// comments, missing statics attributes, a crash in the coverage test.
- The checker also counted tests itself (573 of 573). The builder had said 574. The checker was right.
- In ticket 13 the checker found that the builder's picture guard (`pixdiff.ps1`) said IDENTICAL for any two files. It fixed the tool and proved the Scene docs unchanged another way (9 of 9 pages).
- The owner's cold-read request and the win/lose question exposed a real docs gap: no page said "the game decides when, the system decides if". It is fixed in stage 4.
- The UNVERIFIED label worked. Rows a builder could not finish were passed on honestly (stage 1 rows 9 to 11 went to the stage 3 checker).

## What cost time or tokens

- Builder context: stage 1 started at 157k (big reads of the Scene docs template and engine) and ended near 228k. Stage 2 about 225k. Stage 5 started at 109k and ended near 225k. Stage 4 fix builder reached about 210k to 250k. Three stages ran out of context before finishing checks (stage 1 clicks, stage 5 Rally 6.3 and stills).
- START-READ was "not measured" in stage 2 and stage 3 (the builder had no usage tool). So two of five builders gave no start size.
- start_session was refused on turns that a child's note started. Each time the orchestrator used clear_session plus a prompt file instead. A session the owner had open on screen cannot be cleared.
- The Skill tool refuses `feature-run build` inside sessions. Every prompt had to say "Read BUILDER.md directly".
- The weekly plan decided the scope. Ticket 14 went from 88% to about 95%. The plan said about 1.6 million tokens. Real use was lower only because stage 4 (cold read) and stage 5 were shortened.
- The code review was narrowed by hand to ticket 14's own diff (changes since 4c5fc9d). The ticket asked for ticket 10 to HEAD. Three items stay open: lint on the shared engine Rendering folder (35 scripts, limit 8), stale CLAUDE.md guard text, older code not reviewed.
- Rally 6.3 stayed UNVERIFIED. The Rally clone sits on the save-v1 branch. The 11 SceneManagement failures were not rerun.
- Ticket 13 numbers: weekly 59% to 87% (28 points). The 150k fix reserve was spent in stage 1 on the owner's input redesign (rows 13 to 15). Stage 2 passed its builder cap (290000) with three builders. Stages 2 to 4 had no reserve.
- Ticket 13 mistakes: the orchestrator edited two code lines itself (a builder committed them later). Stage 3 builder 1 ignored the "engine already exists" rule and wrote INVENTORY.md late. Several test runs hung when the Lab Editor was not in front.
- Cold read came at stage 4, after the docs were written. Its 40 items needed a whole extra fix pass (items 1 to 8 plus the owner's trigger section).

## Inbox lines (WORKFLOW-INBOX.md)

The inbox has 9 lines. All date from 2026-11-29 (tickets 10 to 11b). Tickets 13 and 14 added none, so the new findings are listed after them as N1 to N11.

| # | Line (short) | Call | File it would change |
|---|---|---|---|
| I1 | Lint is manual | DONE (script exists, approved at the ticket 10 retro). Drop | none |
| I2 | Wrong test command in DEFINITION-OF-DONE | Drop (fixed) | none |
| I3 | No cold-start tester role in feature-run | Promote to a rule: add a "stranger" mode. Ticket 14 shows a cold read is wanted | ~/.claude/skills/feature-run ORCHESTRATOR.md, SKILL.md; then IMPROVEMENTS.md |
| I4 | Estimates for tickets 10 to 12h were guesses | Promote: now we have real numbers (see N9). Re-size headers once | Wayfinder ticket headers |
| I5 | Ticket 10 retro, owner approved 7, 4, 2, 1 | Drop (already applied) | none |
| I6 | 11a gate: keep umbrella name, check every area | Drop (superseded by I8) | none |
| I7 | wayfinder skill refused by the Skill tool | Drop (the workaround is already in feature-plan) | none |
| I8 | Gate should count tokens per stage, not bugs | Promote to a rule | feature-plan step 4, Wayfinder/BRIEF.md re-size gate |
| I9 | Back up the owner's Rally files before moving the clone | Turn into a script: `Tools/rally_backup_owner_files.sh`, plus one CHECKER.md line. Ticket 13 had the same clone problem (save-v1 branch) | Tools/, CHECKER.md, PIPELINE.md, TRAPS.md |

## New findings from tickets 13 and 14 (not in the inbox yet)

| # | Finding | Call | File it would change |
|---|---|---|---|
| N1 | `feature-run build` refused in sessions; prompts say "Read BUILDER.md" | Promote to a rule: the prompt template always says this | ORCHESTRATOR.md prompt template, SKILL.md |
| N2 | start_session refused on child-note turns; clear_session plus PROMPT file worked every time | Promote to a rule: this is the default chain. Note the open-on-screen exception. This corrects the 2026-11-29 line that said clear_session was denied | LIFECYCLE.md, ORCHESTRATOR.md, IMPROVEMENTS.md |
| N3 | Haiku subagent hand-off works in about 30 s; ticket text says "session" | Promote to a rule: hand-off is a Haiku subagent, ticket template says so | ORCHESTRATOR.md, ticket template |
| N4 | Builder test count was wrong, checker's was right | Turn into a script: `Tools/count_tests.sh` prints the count from the run result. BUILD-NOTES quote the script output only | Tools/, BUILDER.md, CHECKER.md |
| N5 | Checker caught 5 docs defects the builder's tests missed | Turn into a script: add coverage tests (every API page in contents tree, every refusal reason documented, statics attributes present, /// comment not empty) so the builder sees them | AC Tools/ or docs tests, DOCS-QUALITY-BAR.md |
| N6 | START-READ not measured in 2 of 5 builders | Turn into a script: orchestrator reads the child's context with get_usage and writes it into the prompt, so the builder only copies it | ORCHESTRATOR.md, BUILDER.md |
| N7 | Builders end at 210k to 250k; checks were left UNVERIFIED when context ran out | Promote to a rule: split stages so the checks fit before 200k. Do the clicks and stills first, the extra pages last | feature-plan step 4, BUILDER.md |
| N8 | Review scope narrowed by hand because weekly was 94% | Promote to a rule: a ticket names a cheap fallback review scope up front, and the review runs before the last docs stage, not last | ticket template, ORCHESTRATOR.md |
| N9 | Plan said about 1.6M tokens; real use was lower. Ticket 13: 28 points; ticket 14: about 7 points | Promote: write both real figures into the estimate table for the next tickets | Wayfinder/BRIEF.md, estimate history |
| N10 | Cold read at the end cost a full fix pass; the owner found a docs gap only by asking | Promote to a rule: run the cold read after the first two guide pages, and every concept page answers "who decides when, who decides if" | DOCS-QUALITY-BAR.md, Wayfinder ticket template |
| N11 | pixdiff.ps1 said IDENTICAL for any two files; hung tests when the Editor is not in front | Turn into a script: pixdiff self-test (two different files must say DIFFERENT) run before every use; test wrapper brings the Editor forward | Tools/pixdiff.ps1, Tools/ test run script |
| N12 | Orchestrator edited code itself; builder ignored "engine exists" rule | Promote to a rule only if it repeats: one line in the orchestrator file "never edit code, send it to a builder". Otherwise drop | ORCHESTRATOR.md |
| N13 | Owner redesign mid-run (rows 13 to 15) ate the whole fix reserve | Promote: mid-run owner redesigns become their own ticket with their own budget | ORCHESTRATOR.md, Wayfinder/BRIEF.md |

## Open questions for the owner

- Approve, change or drop each row above. I suggest approving N1 to N6 and I9 first because they are cheap and mechanical.
- Should the three open review items (Rendering folder split, stale CLAUDE.md guard text, older code not reviewed) become ticket 15?
