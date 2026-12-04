# Pipeline: what /feature-run needs from the Settings plan

Rules version: 4 (2026-12-03; v2 adds the hardening tickets, v3 the Rally build walk, v4 drops save v1 and adds the Settings Page style and editor stills on Rally). Rules change only at a ticket close, and each change raises
this number. Numbers (token caps, models, usage limits) live in `~/.claude/skills/feature-run/LIMITS.md` and are never
copied here.

The Settings plan reuses the game management tools and engineering rules instead of copying them. Where a rule below
and a game management file disagree, this file wins for Settings tickets.

## Paths

All paths are from the Lab root (`C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab`) unless stated.

| Name | Path |
|---|---|
| LIB | `LocalPackages/AbstractPixelLibrary` |
| AC | `LIB/Modules/Settings/AgentContext` |
| GMAC (shared tools and rules) | `LIB/Modules/GameManagement/AgentContext` |
| T (shared tools) | `GMAC/Tools` |
| Map (the only route and status) | `AC/Wayfinder/map.md` |
| Brief | `AC/Wayfinder/BRIEF.md` |
| Ticket files | `AC/Wayfinder/tickets/<id>.md` |
| Mega groups | `AC/Wayfinder/mega/<id>.md` |
| Session folder | `AC/Sessions/<ticket file name without .md>/` (BUILD-NOTES.md, CHECKS.md, BUG-LIST.md, HANDOFF.md, stills) |
| Analysis and design | `AC/ANALYSIS.md`, `AC/DESIGN.md`, `LIB/Modules/Settings/GLOSSARY.md` |
| Research | `AC/Research/settings-research.md` |
| Stranger brief (tickets 12 and 13) | `AC/Wayfinder/STRANGER-PROMPT.md`; projects `ActiveProjects/SettingsStrangerTest` and `SettingsStrangerTest2`, outside every repo |
| Traps | `T/TRAPS.md` (read before touching a repo or an Editor) |
| Rally | `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\ProjectRallyShift` (Unity 6.3, save system v2) |
| Rally recipes | `GMAC/Wayfinder/mega-07-09/RALLY-DOGFOOD.md` (dev player build, save backup, safety) |

## Rules every role follows

Read these; do not restate them in a ticket:

1. The library `CLAUDE.md` and `CODING_STANDARDS.md`.
2. `GMAC/ENGINEERING-RULES.md`: code, repos, commits, context limit and check record. Read "game management" as
   "Settings" in it. Its parity rule is replaced by the Settings check list below.
3. `GMAC/DEFINITION-OF-DONE.md`.
4. `AC/DESIGN.md` (the decisions) and the Settings `GLOSSARY.md` (the words).
5. The ticket file. The owner's request in a ticket wins over any hand-off.

A builder or checker never asks the owner anything. An unwritten choice goes to "Decisions made without you" in the
hand-off and follows DESIGN.md.

## Branches (changed 2026-12-03)

- The owner says the save system migration is done: Rally and the Lab both run save system v2.
- Settings code, docs, map, tickets and hand-offs all go on library `main`. The old rule (code first on
  `game-management-rework`, save v1) no longer applies to Settings.
- Check `git branch --show-current` before every library commit.

## Never at the same time as another run

Settings tickets and game management tickets use the same two Editors and the same library branches. **Never start a
Settings session while a game management session is building or checking** (look at `GMAC/Wayfinder/ORCH-STATE.md`
and the open sessions). Finish or pause one run at a ticket boundary first.

## Commands

Run from the Lab in Git Bash. `T=LocalPackages/AbstractPixelLibrary/Modules/GameManagement/AgentContext/Tools`.

| Need | Command |
|---|---|
| Next ticket and mode check | `bash LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Tools/next_ticket.sh` |
| State of the repos and both Editors | `bash $T/repo_status.sh` (`--no-editors` for git only) |
| Compile (Lab, Unity 7) | `bash $T/wait_compile.sh lab AbstractPixel.Settings`, then read the console. Clean means 0 errors and no new Settings warning. |
| Compile (Rally, Unity 6.3) | `bash $T/wait_compile.sh rally AbstractPixel.Settings`. Rally's Pipeline package is older: list `unity command` there before using a name. |
| Unity 6.7 compile | The method in `GMAC/Sessions/04-stability-gate/HANDOFF.md`. |
| EditMode tests (Lab) | `unity command test run --mode editor --filter AbstractPixel.Settings.Tests --filter-type Assembly` (stop Play mode first) |
| PlayMode tests (Lab) | `unity command test run --mode playmode --filter AbstractPixel.Settings.PlayModeTests --filter-type Assembly --async-tests true` |
| Lint | `bash $T/lint_gm.sh --since <ticket start commit> Modules/Settings/Runtime Modules/Settings/Editor Modules/Settings/Tests Modules/Settings/Samples` |
| Stale-check | `bash $T/check_stale.sh <session folder>/CHECKS.md` |
| Known test failures | None. Every Settings test must pass. |
| Editor windows, pop-ups, focus | `T/EditorProbe.cs`; `../ProjectRallyShift/AgentScripts/Tools/` (`ReadUnityDialog.ps1`, `focus_unity_project.ps1`). Never `capture editor_window` on the Lab. |

### Lint rules

Lint checks only the files a ticket changed (`--since`), so old code doesn't block a ticket. ERROR fails the ticket.

- ERROR (old): `var`, `GetInstanceID`, file over 400 lines, folder over 8 scripts, more than 2 types in a file, code crammed on one line.
- ERROR (new, 2026-12-03):
  - every field and method has an access word (interface members and enum values are exempt);
  - `const` names are UPPER_SNAKE_CASE;
  - a public class with no base class has `[Serializable]` (static and abstract classes are exempt);
  - method names at most 6 words and 25 characters; method body at most 40 lines; nesting at most 3; at most 4 parameters;
  - in Runtime folders: no `FindObjectOfType`-style calls or `GameObject.Find`, no `Debug.Log` (use `SuperLogger`).
    One exception: `Settings/Runtime/.../UIScale/CanvasScalerSizes.cs` may call `FindObjectsByType` (UI Scale finds
    spawned canvases with zero setup; ticket 05 bug B1). The path is listed in `lint_gm.sh` next to `findAllowed`;
  - no empty `catch`;
  - an asmdef may only reference what `$T/asmdef-allowlist.txt` lists for it.
- WARN: 2 types in a file, a static with no reset, a class with more than 15 public members.
- Rule tests: `bash Modules/Settings/AgentContext/Sessions/lint-rules/test_lint.sh` (from the library root).

## Close checks (at every ticket close)

1. Settings EditMode and PlayMode tests pass in the Lab.
2. Clean compile in the Lab. A ticket that changed runtime code: also a clean compile in Rally.
3. A ticket that changed runtime code: the **Rally settings walk** below passes in Rally Play mode, **and the checker
   runs the Rally build walk** in a Rally development build (many Settings do nothing in the Editor).
4. The owner's uncommitted files are unchanged (hashes before and after; list in `GMAC/PIPELINE.md`, "The owner's files").
5. Commits per task, staged by path, ticket id first (`S03: ...`). Push the library branches a closed ticket changed,
   once its tests pass. In the Lab and Rally commit only the submodule pointer.

## The Rally settings walk (replaces the parity scenarios)

Rally Play mode, starting from the boot scene, keyboard and a virtual gamepad:

1. Main menu, open Settings. Every tab opens; every row shows a name and a value.
2. Change brightness, motion blur, master volume, FOV, resolution and the graphics preset. Each change is visible or
   audible at once (brightness and motion blur in a level, step 4).
3. Leave Play mode, enter again: every changed value is back.
4. Load level 2 and level 9: brightness and motion blur from step 2 are applied there too.
5. Delete the settings save, enter Play mode: defaults apply, no error in the console.

## The Rally build walk (checker, every ticket that changed runtime code)

Why (owner): many Settings do not work in the Editor. Resolution, display mode, monitor, VSync and frame rate, the
quality level and URP asset values, the Upscaler, the FPS counter and the player's own save file only behave for real
in a player. A Play-mode pass proves nothing for them.

**Build.** The checker makes a Rally **development** build with `RALLY/AgentScripts/Tools/BuildDevPlayer.cs`, following
`GMAC/Wayfinder/mega-07-09/RALLY-DOGFOOD.md`, "One-level Mono player builds": Mono (restore IL2CPP after), the boot,
menu and loading scenes plus level 3 through Addressables, the Pipeline runtime switched on for this build only and
restored after, output under `RALLY/Builds/SettingsDogfood/` (never committed). A ticket that needs more levels adds
them to the probe's level list only, never to Rally's build settings.

**Safety** (same as RALLY-DOGFOOD.md): Steam stays closed; never `-allowSteamWrites`; **never build or launch a release
build**. Back up the owner's real save folder with hashes, move it aside, and restore it after every run, even a failed
one. Close the player after every run.

**Walk.** Drive the player through the Pipeline runtime with queued keyboard and virtual gamepad input. Read each value
back from the player (`Screen`, `QualitySettings`, the URP asset, `SettingsActions.Get`) and take stills from inside
the player.

1. First launch with no save: Defaults apply, the Settings menu opens from the main menu, no Settings error in
   `Player.log`.
2. Change resolution (to 1280x720 and back), display mode (windowed and fullscreen), VSync, the graphics preset and
   master volume. Each value read back matches, and the still shows it.
3. The ticket's own rows (its "Done and verified" names them).
4. Quit through the game's own Quit, launch again: every changed value is back from the player's save file.
5. `Player.log`: no Settings error or warning, no Steam write allowed. The owner's save restored, hashes match.

Results go to `<session folder>/BUILD-WALK.md` with the stills. A row the player cannot show unattended (a second
monitor, DLSS hardware Rally does not use) is `NOT POSSIBLE UNATTENDED` and goes to the owner walk.

## Unattended limits (mark `NOT POSSIBLE UNATTENDED`, never `PASS`)

A physical gamepad, audio by ear, a second monitor, a real Steam Deck, DLSS or FSR on hardware the machine does not
have. These go to the owner walk (ticket 16).

## Edge-case table the checker uses

| Area | Cases |
|---|---|
| Saved data | no save file; old save from before this plan (Rally's real save, backed up); a renamed setting; a removed setting; a corrupt value (out of range, wrong type) |
| Registry | empty; a duplicate setting; a missing type (class deleted); a setting from another assembly (Rally's `CarVolumeSetting`) |
| Packages | no BroAudio; no Cinemachine; URP present (required) |
| Scenes | a scene with no Volume; a scene with a local Volume; two global Volumes; domain reload off and a second Play |
| Input | mouse, keyboard, virtual gamepad on every row type |
| Versions | Unity 6.3 (Rally), 6.7 compile, 7 (Lab) |
| Editor widths | 480, 760 and 1200 px for every editor UI still |
| Editor stills on Rally | Rally's Pipeline has no editor-window capture and the Lab crashes on it: open the window floating and read it with `InternalEditorUtility.ReadScreenPixel` via `unity command eval` (see `Sessions/01-settings-page-look/LOOK.md`) |
| Settings Page look | `AC/SETTINGS-PAGE-STYLE.md` and the approved stills; checkers compare every page still with them |

## Check record, hand-off and map

- `CHECKS.md` per ticket, columns as in `GMAC/ENGINEERING-RULES.md`. A waived check is `UNVERIFIED`, never `PASS`.
- The hand-off follows `~/.claude/skills/feature-run/HANDOFF.md`. It reports; it never names the next ticket as an order
  (the map decides). Unfinished items go into later tickets as `## From ticket NN` notes (they add checks only).
- Closing a ticket: its map row says `done`, one line goes to "Decisions so far", the orchestrator (or the owner's
  session in single-ticket mode) commits the hand-off by path on library `main`.

## Budgets

Token caps come from LIMITS.md. The usage guide per mega group is in `AC/Wayfinder/BRIEF.md`. Nobody calls
`budget start` inside a run.

## Real mouse and keyboard (owner away, 2026-12-04)
- `powershell -File Modules/Settings/AgentContext/Tools/os_input.ps1 <focus|where|click|drag|wheel|key> ...` sends real
  Windows input (cursor, clicks, drags, wheel, keys). Use it when a row asks for the real OS mouse or keyboard, after
  checking with Unity's own events. `focus` first, then act; take a Unity still before and after.
- Only Unity Editor and Unity player windows. Never touch Windows Security, sign-in, UAC, browser or other windows.
  Owner rule: the only Windows boxes an agent may answer are Windows Firewall network-access prompts for Unity or a
  Unity build: choose Private networks only, never Public. Anything else: leave it and note it.
- The owner is away for 3 days: an OWNER row that needs real input is tried with this tool before it is left OWNER.
