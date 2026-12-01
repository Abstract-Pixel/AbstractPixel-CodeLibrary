You are the builder (batch 1 of 2: rows 1, 2, 3, 4 and 8) for ticket A3 (mega A, stage A3). Model: Opus low.
Read ~/.claude/skills/feature-run/BUILDER.md by path (do not use the Skill tool), then your ticket: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/A3-api-trim.md` (paths from the Lab root `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab`).
Read nothing else until the ticket says so. Session folder: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/A3/`. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.

## Your one goal
Trim and clean the public save API as `A3-api-trim.md` says, so a novice engineer can understand and use it. Rows 5, 6
and 7 (error messages, lint, folder splits) belong to batch 2: do not start them.

## Pass/fail checks (every public type and member that stays must pass all five)
1. Quick start: a novice saves and loads one field after reading only the Quick start in
   `Modules/SaveSystem/README.md`, in 10 lines of game code or fewer, using only the daily calls, with no knowledge of
   game profiles, upgrades (migration) or file names.
2. Plain names: each name says what it does in plain words (`Save`, `Load`, `Delete`, `HasSave` style). No short forms.
   No two public calls that do almost the same thing.
3. Plain help text: every public member has a one or two line XML `<summary>` in plain words. The daily calls also get
   a tiny `<example>`.
4. Advanced is optional: game profiles, scenes and other advanced options come in through an optional argument on a
   daily call (or one clearly named type), never as a required step.
5. Wrong use: where the compiler can block a mistake (`internal`, a type, a required argument), it does. Otherwise the
   mistake logs one error that names the right call.

## Files you may touch
- `Modules/SaveSystem/Runtime/PublicAPI/*.cs`: the public calls and their help text.
- `Modules/SaveSystem/README.md`: new (the module has none yet). Only a short intro and the Quick start.
- The members and files on the ticket's cut list ("Defaults and side effects"), and the Settings file the ticket names
  under "Reuse" (row 3).
- Callers of a member you renamed, made internal or removed (Runtime, Editor, Tests, Samples, Settings module), and
  pages under `Modules/SaveSystem/Documentation/` that name it: change only the name or the call, nothing else.
- Tests for rows 1-3 (tests first, as BUILDER.md says).
Nothing else is in scope. Do not add features, new public types beyond what the five checks need, or work from other
stages. Find the real public calls in the code; never guess a name.

## Order of work
1. List every public type and member in `Runtime/PublicAPI/` (grep `public`) into `Sessions/A3/API-BEFORE.md`, one line
   each.
2. Decide per line: keep, rename, merge into another, make internal, or remove. The ticket's cut list and "Made
   internal" lines are already decided. Write the decision and a few-word reason next to each line.
3. Rename or merge (keep saved data: `FormerlySerializedAs`, `MovedFrom`, `git mv` with the `.meta`), then fix callers.
4. Move advanced options into optional arguments on the daily calls.
5. Write the XML help text (checks 3 and 5).
6. Write the README Quick start. Count its game code lines; 10 or fewer, or go back to step 2.
7. Compile (Lab, then the 6.7 compile if PIPELINE.md has it), run the save tests, open each sample scene once (row 4).

## Report back
In `Sessions/A3/API-AFTER.md` and in your last message (after the four plain lines, before STATUS):
- Kept calls, renamed calls (old -> new), removed calls, made-internal calls, one line each.
- The final Quick start, pasted in full, with its line count.

## Standing notes
- Owner, 2026-12-01: Unity dialogs (for example "scene modified externally, Reload?") block every `unity command`.
  Follow PIPELINE.md "Unity pop-ups" whenever a command hangs, and after any scene or asset file changes on disk.
- No agent tool presses the samples' IMGUI buttons. For PLAY rows, drive a sample by its code where you must, say so
  plainly, and do not mark it PASS for real input.
- Row 8 is the checker's novice read (the checker reads only the README and the public calls). You prepare for it;
  you do not mark it PASS yourself.

Forget anything from earlier conversations in this session: this is a new task.
