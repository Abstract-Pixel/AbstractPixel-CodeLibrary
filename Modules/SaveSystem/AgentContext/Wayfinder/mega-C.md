# Mega C: what the developer sees

**Milestone:** when this is done, a developer sets up saving from one onboarding window and one Project Settings page,
reads the save docs inside the Editor, and a cold-start Haiku developer can save and load in a fresh project with few
difficulties. Game Management's onboarding runs on the same shared onboarding framework and looks the same as before.

Estimate: 26 weekly points (stages 2 + 5 + 5 + 10 + 4). C1 done 2026-12-02: look approved on the prototype, see AC/DECISIONS.md "Docs and onboarding look". Run rules: [BRIEF.md](BRIEF.md) "Run rules".

## Stages

| Stage | Ticket | Builder | Checker | Estimate |
|---|---|---|---|---|
| C1 | [Look prototypes (owner gate)](tickets/C1-look-prototypes.md) | Sonnet medium | the owner | 2 |
| C2 | [Shared onboarding framework, Game Management moved onto it](tickets/C2-onboarding-framework.md) | Opus medium | Sonnet high, 1 session | 5 |
| C3 | [Save settings page and save onboarding](tickets/C3-settings-and-onboarding.md) | Sonnet medium, 2 batches | Sonnet high, 1 session | 5 |
| C4 | [Save docs in the in-Editor docs engine](tickets/C4-docs.md) | Sonnet medium (text conversion by a Haiku helper), 3 batches: engine, pages, new blocks | Sonnet high, 2 sessions | 10 |
| C4S | [Docs stranger and docs reader (owner, 2026-12-02)](tickets/C4S-docs-stranger-and-reader.md) | Sonnet medium setup, 2 Haiku medium | fix round Sonnet medium | 3 |
| C5 | [Haiku stranger run and one fix round](tickets/C5-stranger.md) | Sonnet medium (setup and fixes), Haiku medium (stranger) | Sonnet high, 1 session | 4 |

**Order with the owner gate:** C1 sends the owner its stills and stops C2 and C3 until the owner answers. While
waiting, the orchestrator runs C4 (docs content does not depend on the look; the engine items (a), (b), (e) do not
either). Then C2, C3, C5. If the owner asks for a redesign, it is its own ticket and its points come from the extras.

## Exit rows

| Id | Row | Verify by | Evidence |
|---|---|---|---|
| CX1 | Project Settings > Abstract Pixel > Save System and the save onboarding match the approved C1 stills at 480, 760 and 1200 px | LOOK | stills |
| CX2 | Game Management onboarding looks and works the same as before C2 (before and after stills of every step), and its tests pass | LOOK | paired stills, test summary |
| CX3 | In a fresh project (GmStrangerTest) the onboarding takes a developer from nothing to a saved and restored field | PLAY | the C5 report, stills |
| CX4 | The save docs open in the in-Editor docs window; every type name links to its type page; the HTML pages, ping server, PowerShell helpers and browser opener are gone | LOOK | stills, `git diff --stat` |
| CX5 | Scenes and Game Management docs still look the same apart from the intended engine changes (a), (b), (e) | LOOK | paired stills |
| CX6 | Every blocked or slowed difficulty in the C5 report has a fix commit or a stated reason | TEST | the report with commit ids |

At the end: one Haiku hand-off, the owner walk sheet (`AC/Sessions/OWNER-WALK.md`: what only the owner can check), and
one retro for the whole run (`run_stats.py`, then `PROPOSED.md`).
