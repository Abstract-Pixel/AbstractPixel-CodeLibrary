# Ticket C5: Haiku stranger run and one fix round

Tier: big. Models: setup builder Sonnet medium; stranger Haiku medium; fix builder Sonnet medium; checker Sonnet high.
Estimate: 4 weekly points.

## Why
The owner is the only developer reading the package, so a cold reader is the only way to find what is confusing,
overwhelming or hard to navigate. Haiku is the cheapest cold reader and the least able to guess past a bad page.

## What you will see
A short report from a developer who never saw the library: how it set up saving in a fresh project, saved and loaded data,
used game profiles and settings, and every place it got stuck, slowed down or misunderstood the docs, the onboarding,
the settings page or an error message. Then the high and medium difficulties are fixed.

## Defaults and side effects
- Project: the existing `GmStrangerTest` (no new project). confirmed by owner
- The setup builder prepares it so the stranger only sets up saving: library pointed at final `main`, compile clean, 0 errors, 0 warnings from the library, Console cleared, no save config present, no leftover files from the Game Management stranger run that touch saving. confirmed by owner
- Stills come from the Unity Editor (`T/EditorProbe.cs`): every docs page, every onboarding step, the settings page and its problems. The stranger reads the stills like a developer reads the screen. confirmed by owner
- The stranger may also drive the Editor to do the work (create the config, add a saved field, enter Play, save, load). assumed
- Fix round: blocked first, then slowed, at most 12; the rest go to the owner walk sheet. One round only. assumed

## Preconditions
- C3 and C4 closed. `GmStrangerTest` Editor closed before the library moves; then open and compiled.

## Reuse
- `GameManagement/AgentContext/Wayfinder/STRANGER-PROMPT.md` (shape of a stranger prompt: goal, allowed files, report sections). Write `AC/Wayfinder/STRANGER-PROMPT.md` from it for saving.
- The Game Management stranger run's report layout (`GameManagement/AgentContext/Sessions/13-mega-hardening-and-engine/`).

## Read first
- The Game Management STRANGER-PROMPT.md; PIPELINE.md "Stranger project".

## Rules that bite
- The stranger starts with `cwd` set to GmStrangerTest, so it loads no Lab instructions or memory. It reads only its prompt, the stills folder, and the package. A file outside the allowed list is a finding.
- Goal given to the stranger, one paragraph: "Add saving to this small game: the player's score and level in two game profiles, a volume setting in Settings. Save, quit Play, load. Use only the docs and tools you find."
- Each fix gets one of: docs change, API change, message change, tool change, not a defect (with reason).

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | GmStrangerTest ready: compile clean, Console empty, stills folder complete (list of files) | LOOK | console still, file list |
| 2 | Stranger REPORT.md with sections: setup, save, load, profiles, settings, docs, onboarding, messages, difficulties (blocked, slowed, confused) | OWNER | the report |
| 3 | Stranger reached a working save and load (from its report and its scene) | PLAY | its stills, log lines |
| 4 | Every blocked or slowed difficulty has a fix commit or a reason (mega C exit row CX6) | TEST | report with commit ids |
| 5 | GmStrangerTest left as found apart from the stranger's own work; nothing committed anywhere from it | TEST | git status of the library clone there |

## Stale if
Any page, step or message the report names.
