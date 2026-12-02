# Ticket C4S: docs stranger and docs reader (owner request, 2026-12-02)

Tier: medium. Group: C. Runs right after the C4 checker passes, before C2.
Models: setup builder Sonnet medium; stranger Haiku medium; reader Haiku medium; fix builder Sonnet medium (one round).
Estimate: 3 weekly points.

## Why (owner's words, shortened)
When the docs are done, two cold Haiku agents test them before anything builds on them:
1. A **setup stranger** sets up the save system in GmStrangerTest using only the docs and the README.
2. A **docs reader** reads the docs and says where it finds them hardest to understand: wording, formatting, how
   sentences are put together, and what is missing. **Above all the upgrading part** (data versions): the owner also
   found it hard when the samples' upgrade example was made.

C5 still runs later with the onboarding window and settings page. This stage tests the docs alone.

## Setup (setup builder, Sonnet medium)
The stranger must only focus on setting up saving. It must not get stuck on anything else.
- `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\GmStrangerTest` is a git repo (branches `master`, `save-system`).
  Commit or stash nothing of the owner's: first record `git status` and the hashes of the changed files into the session folder.
- Make a new branch `save-docs-stranger` there. On it, remove every bit of save setup: the `Assets/SaveSystem` folder,
  any save config asset, any saved field or save call in the game scripts, leftover save files in the project's save folder
  (back them up to the session folder first). Keep the Roll-a-Ball game itself working.
- Point the library at final library `main` (after C4). Close the GmStrangerTest Editor before the library moves; then open,
  compile: 0 errors, 0 library warnings, Console cleared.
- Remove or move out of the project root the old notes the stranger could read and copy from (`REPORT.md`, `SAVE-NOTES.md`,
  `SAVE-CHECKS.md`, `FINDINGS-SO-FAR.md` and similar) into a folder outside the project. Put them back at the end.
- Take Editor stills (`T/EditorProbe.cs`) of every save docs page into `GmStrangerTest/Stills/save-docs/`, so the stranger
  can read the docs like a developer sees them. The stranger may also read the docs source files in the package.
- Write `AC/Wayfinder/STRANGER-PROMPT-DOCS.md` from `GameManagement/AgentContext/Wayfinder/STRANGER-PROMPT.md` (shape:
  goal, allowed files, report sections, no excuses).

## Stranger (Haiku medium, cwd GmStrangerTest, no Lab instructions)
Goal, one paragraph: "Add saving to this small game: the player's score and level in two game profiles, and a volume
setting. Save, quit Play, load. Then ship an update: split the score into best score and last score, and make sure a save
made before the update still loads with the right values. Use only the save docs and the package README."
Do not name `[DataVersion]`, upgrade steps or "migration" in the goal. No excuses: every step is done or `BLOCKED at <step>`
with everything tried. Report `REPORT.md` in the session folder: setup, save, load, profiles, settings, versions, docs,
difficulties (blocked, slowed, confused), each with the page it was reading.

## Reader (Haiku medium, cwd GmStrangerTest, no Lab instructions)
Reads every save docs page (stills and source) and the README, front to back, as a developer new to the library.
Report `READER-REPORT.md`: for each page, the hardest sentences (quoted), confusing words, formatting that gets in the way,
what is missing, and what it expected to find but did not. A separate long section on **upgrading / data versions**:
could it explain back, in its own words, how to change a saved class's shape without losing old saves? Where did it fail?
Rank the top 10 difficulties.

## Fix round (one)
A Sonnet medium fix builder takes both reports: blocked first, then slowed, then the reader's top 10, at most 12 fixes,
docs changes first. The rest go to `AC/Sessions/OWNER-WALK.md`. The C4 checker's look rules still apply to changed pages.

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | GmStrangerTest on branch `save-docs-stranger`, no save setup, compile clean, Console empty, old notes moved out | LOOK | console still, git status, file list |
| 2 | Stranger REPORT.md with every section; save and load worked in Play, or `BLOCKED at` with what it tried | PLAY | its stills, log lines |
| 3 | Stranger's versions section: old save loaded with right best and last score after the shape change, or exactly where it got stuck | PLAY | old and new save file, log lines |
| 4 | Reader READER-REPORT.md with per-page findings, the upgrading section and a top 10 | OWNER | the report |
| 5 | Each blocked or slowed item and each top-10 item has a fix commit or a stated reason | TEST | list with commit ids |
| 6 | GmStrangerTest back to how it was found: owner's branch checked out, old notes back, hashes match; nothing of it committed in the Lab or library | TEST | git status, hash list |
