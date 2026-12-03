# Pipeline: what /feature-run needs for the save system hardening run

Rules version: 1 (2026-12-01, written by /feature-plan). Rules change only at a mega ticket close, and each change raises
this number. Numbers (token caps, models, usage limits) live in `~/.claude/skills/feature-run/SKILL.md` ("Numbers").
This file reuses the Game Management run's tools and rules; where they disagree, this file wins for save work.

## Paths

All paths are from the Lab root (`C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab`) unless stated.

| Name | Path |
|---|---|
| LIB | `LocalPackages/AbstractPixelLibrary` |
| SAVE | `LIB/Modules/SaveSystem` |
| AC | `SAVE/AgentContext` |
| T (shared tools, from the Game Management run) | `LIB/Modules/GameManagement/AgentContext/Tools` |
| Brief, tickets list, mega files | `AC/Wayfinder/BRIEF.md`, `AC/Wayfinder/TICKETS.md`, `AC/Wayfinder/mega-<A,B,C>.md` |
| Ticket files | `AC/Wayfinder/tickets/<id>.md` |
| Session folder | `AC/Sessions/<ticket id>/` (BUILD-NOTES.md, CHECKS.md, BUG-LIST.md, stills, hand-off) |
| Owner decisions | `AC/DECISIONS.md` |
| Architecture report | `.claude/architecture-reviews/architecture-review-2026-12-01-save-system.html` (Lab root, not in git) |
| Traps | `T/TRAPS.md` (read before touching a repo or an Editor) |
| Rally | `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\ProjectRallyShift` (Unity 6.3) |
| Rally recipes (dev player build, save backup, safety) | `LIB/Modules/GameManagement/AgentContext/Wayfinder/mega-07-09/RALLY-DOGFOOD.md` |
| Stranger project | `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\GmStrangerTest` (outside every repo, never committed) |

## Rules every role follows

**Read at the start (all roles)**, nothing else:
1. Your ticket, all of it. For a mega ticket: its run rules and your stage only.
2. The library `CLAUDE.md`, `LIB/Modules/GameManagement/AgentContext/ENGINEERING-RULES.md`, and "Save rules" below.
3. This file: Paths, Unity pop-ups, Commands, Lint, Save rules, The owner's files.
4. `T/TRAPS.md` and `SAVE/GLOSSARY.md`.
5. The previous hand-off: only its "Next session" or "Not done" heading.

**Read at the step that needs it**: `LIB/CODING_STANDARDS.md` (a rule in CLAUDE.md is not enough), `GameManagement/AgentContext/UI-STYLE.md` (editor UI tickets only, mega C),
`LIB/EditorModules/Documentation/EDITOR-DOCS-UI-GUIDE.md` (docs tickets only), `GameManagement/AgentContext/DOCS-QUALITY-BAR.md`
(docs tickets only), `AC/DECISIONS.md` (the section the ticket names), `RALLY-DOGFOOD.md` (mega B only).

**Measure it.** After the start-up reading, every builder and checker writes `START-READ: <tokens>` (from `get_usage`)
at the top of its BUILD-NOTES.md or CHECKS.md.

The owner's request in a ticket wins over any hand-off. A builder or checker never asks the owner anything; an unwritten
choice goes to "Decisions made without you" in its notes, following DECISIONS.md.

## Save rules (owner, 2026-12-01; the checker fails a row that breaks one)

1. **Least code.** Add the least code that does the job. Prefer deleting and reusing to adding. The checker lists any
   code it thinks is extra (a wrapper with one caller, an option nobody asked for, a second way to do one thing) as a bug.
2. **Readable at a glance.** A stranger opening any script knows what it does from its class name, method names and
   the one-line summary. Glossary words, no abbreviations (`profile` not `prof`, `index` not `idx`), no `var`, one
   idea per line, no code crammed on one line. Names say what the thing does, and it does exactly that and nothing else.
3. **Patterns with intent.** Use a pattern only where it removes code or a real coupling; name it in the class summary
   ("Strategy: one storage adapter per platform"). The patterns chosen are in the architecture report, "Patterns".
4. **Coupling only where it makes sense.** Allowed: save to Unity, save to the library's scene system (to know when a
   scene loaded), save to Core. Every new asmdef reference, and every new `using` of another module's namespace, is
   written in BUILD-NOTES.md with its reason; the checker reads the asmdef diff. Inside the module, a class reaches
   only what its job needs: no static reached from everywhere, no "manager" that every class calls.
5. **Error pattern.** Every save warning or error says what went wrong, which object or file, how to fix it, and gives
   a click that selects the object or opens the settings page (an object context or the settings path). A message that
   breaks this is a bug.
6. **Warnings, fixed as you go** (owner, 2026-12-01). Fix compiler and Console warnings in the scripts you are
   already working in, then and there: it is cheap now and keeps the noise down for the owner and later agents.
   - Builders: the files you write or edit. Checkers: the files you review (within `SMALL_BUG`); list any you could
     not fix, with the reason.
   - Do not open other files or start a refactor just to fix a warning.
   - Leave a warning, and list it in your notes with the reason, when it comes from a third-party package or when fixing
     it would change saved data or the public API. Never weaken or delete a test to clear one.
   - Fixes go in your task's own commit, staged by path, keep the version guards, and still compile on 6.3 and 6.7.
   Record before and after counts in the notes.
7. **Saved data is sacred.** Never delete or overwrite a player save file without a backup first. Tests use the memory
   storage or a temp folder, never `persistentDataPath` of the Lab or Rally. Renames keep GUIDs and serialized names.
8. **Unity 6.3 must compile** (Rally), as must 6.7 and 7 (Lab). Newer APIs go behind the version guards in CLAUDE.md.

## Unity pop-ups (owner, 2026-12-01: a builder got stuck on a "reload scene" dialog)

A Unity dialog blocks every `unity command` until someone clicks it. Nobody is at the desk, so you click it.
`TOOLS=C:/Users/avig7/Desktop/AllUnity/ActiveProjects/ProjectRallyShift/AgentScripts/Tools`

- **When to look:** any `unity command` that hangs, times out or says the Editor is busy for more than 30 seconds; right
  after you change a scene, prefab or asset file on disk while the Editor has it open (git checkout, revert, a scratch
  edit undone); after a test run or a build.
- **Read it:** `timeout 40 powershell -NoProfile -ExecutionPolicy Bypass -File $TOOLS/ReadUnityDialog.ps1` prints the
  title, message and buttons. Read-only.
- **Press it:** `timeout 40 powershell -NoProfile -ExecutionPolicy Bypass -File $TOOLS/AcceptUnityDialog.ps1 -Buttons "<button>"`.
  If the dialog is still there afterwards, run it again with `-RealClick` (some Unity dialogs ignore the plain press).
- **Which button:** "scene(s) modified externally" -> `Reload` (you changed it on purpose). "Save changes to scene?" ->
  `Don't Save` unless your task made that change. A file-lock "Try Again / Force Quit / Cancel" -> `Try Again` once, then
  `Cancel`. Safe Mode or "Enter Safe Mode?" -> `Ignore`. An "Enable Build Report" or other Addressables prompt -> `Cancel`.
  Anything you do not understand -> `Cancel`, and write its full text in your notes and the inbox.
- Never press a button that deletes, overwrites a save, upgrades the project or changes the Unity version.
- Write every dialog you pressed in your notes (title, button), so the next role knows.

## Verify UI with ffmpeg (owner, 2026-12-02)
Every builder and checker that touches UI uses ffmpeg (on PATH, version 9) to check its own work, not only a single still:
- Animation or motion: take a run of 2x stills while it plays (for example every 0.1 s into `stills/<row>-frames/f%03d.png`), then join them: `ffmpeg -framerate 10 -i f%03d.png -vf "tile=6x3" sheet.png` (one sheet shows every frame; read it to catch overlaps mid-move) and `ffmpeg -framerate 10 -i f%03d.png -vf "fps=10,scale=760:-1" anim.gif` for the owner.
- Before/after: `ffmpeg -i before.png -i after.png -filter_complex hstack pair.png`.
- Sharpness or a small area: crop and zoom, `ffmpeg -i in.png -vf "crop=400:200:X:Y,scale=iw*2:ih*2:flags=neighbor" zoom.png`.
Read every sheet or crop you cite. ffmpeg only joins Editor stills; it never captures the Windows screen.

## Commands

Run from the Lab in Git Bash. `T=LocalPackages/AbstractPixelLibrary/Modules/GameManagement/AgentContext/Tools`.

| Need | Command |
|---|---|
| State of the repos and both Editors | `bash $T/repo_status.sh` (`--no-editors` for git only) |
| Compile (Lab, Unity 7) | `bash $T/wait_compile.sh lab <assembly>`, then read the console with `unity command console`. Clean: 0 errors, no new save warning. |
| Compile (Rally, Unity 6.3) | `bash $T/wait_compile.sh rally <assembly>`. List `unity command` in Rally before using a name (older Pipeline package). |
| Unity 6.7 compile | The method in `GameManagement/AgentContext/Sessions/04-stability-gate/HANDOFF.md`. |
| EditMode tests (Lab) | `unity command test run --mode editor --filter AbstractPixel.SaveSystem.Tests --filter-type Assembly`. Stop Play mode first. |
| PlayMode tests (Lab) | `unity command test run --mode playmode --filter AbstractPixel.SaveSystem.PlayModeTests --filter-type Assembly --async-tests true`. Focus the Lab first (`focus_unity_project.ps1 -Project Abstract_Pixel_Lab`). |
| Sample tests (Lab) | same as EditMode with `--filter AbstractPixel.SaveSystem.Samples.Tests` |
| Lint | `bash $T/lint_gm.sh --since <commit> LIB/Modules/SaveSystem/Runtime LIB/Modules/SaveSystem/Editor LIB/Modules/SaveSystem/Tests LIB/Modules/SaveSystem/Samples` (add `LIB/EditorModules/Onboarding` and other touched folders). Stage A0 of mega A makes it take `--module SaveSystem`. |
| Known test failures | `bash $T/check_known_failures.sh <failing test name> ...`. `NEW` fails the gate. |
| Editor window open, resize, capture | `T/EditorProbe.cs`. Never `capture editor_window` on the Lab. Stills come from the Unity Editor only, never a Windows screen capture. |
| Pop-ups and focus | `../ProjectRallyShift/AgentScripts/Tools/` (`ReadUnityDialog.ps1`, `AcceptUnityDialog.ps1`, `focus_unity_project.ps1`) |
| Rally dev player | `RALLY-DOGFOOD.md` "One-level Mono player builds" (Mono, restore IL2CPP in a `finally`, never a release build) |
| Parity scenarios (Rally) | `bash AgentScripts/Probes/run_scenario.sh <name>` in Rally |

## Lint

`T/lint_gm.sh` checks: no `var`, no `GetInstanceID`, files of 400 lines or less, no folder with more than 8 scripts,
one type per file (plus one small type), no crammed lines, statics reset at SubsystemRegistration. The builder runs it
before `BUILT`, the checker again; both write the result in CHECKS.md. A finding is fixed, not waived. Old findings the
architecture report lists (SavedObjectCard.cs 442 lines, SaveSystemTests.cs 417, seven folders over 8 scripts, 18 `var`)
are fixed in mega A stage A3.

## Close checks (every stage close)

1. Save module EditMode, PlayMode and sample tests pass in the Lab, or every failure is `KNOWN`.
2. Clean compile in the Lab. A runtime change also needs a clean Rally compile once Rally is on v2 (mega B onwards).
3. Lint 0 on the stage's changes.
4. The owner's files are unchanged (hashes before and after).
5. Commit per task, staged by path, task ID first in the message. Library save work goes on library `main` only;
   `game-management-rework` gets no new commits. Push library `main` at each stage close once tests pass. In the Lab
   commit only the submodule pointer. Rally commits go on Rally `game-management-rework` until stage B4 merges it.

## The owner's files (never revert, never commit)

| Where | Files |
|---|---|
| Lab | `LIB/Core/Runtime/SuperLogger/DebugDataBase.asset`; anything under `Assets/GameManagementUIPrototype/` |
| Rally | four TMP font assets, `RallyGameStateCatalog.asset`, the library submodule pointer (only the ticket's own pointer commit changes it) |
| Rally safety | `Assets/[1]Project/ProjectServices/PlatformServices/Steam/SteamWriteGuard.cs` and `SteamWriteGuardMenu.cs`: byte for byte unchanged |
| Real save | `%USERPROFILE%\AppData\LocalLow\Abstract Pixel Studios\RallyShift\SaveFiles`: back up with hashes before any Rally Play or player run, restore and compare after, even if the run fails. Never overwrite an existing backup. |

- Before touching Rally, record `git status --porcelain` and a hash of every modified or untracked file; compare after.
- Play mode and player builds can rewrite fonts, `GameManagment.prefab` and the save config asset: back up first.
- Never copy library files into Rally: commit in the Lab library, then fetch and check out that commit in Rally's clone.
- Never launch a release build. Steam stays closed. Never pass `-allowSteamWrites`.

## Unattended limits (mark `NOT POSSIBLE UNATTENDED`, never `PASS`)

A physical gamepad, real Steam, audio by ear, drag and drop by hand. They go to the owner's walk sheet at the end of mega C.
