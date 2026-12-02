# Save System hardening: owner decisions

Written during the /feature-plan grilling for the save system hardening run. One line per decision, newest round last.
"Owner" means the owner said it in chat. A builder or checker never changes a line here; a new decision is a new line.

## Budget and priority (round 1, 2026-12-01)

- The whole run may spend at most 60 points of weekly usage (counted across the 5 Dec reset). Do what is feasible and
  required; never plan past 60.
- **Mandatory:** save file migration (library step chain + Rally v1 to v2 converter), Rally moved to v2 with its bugs
  fixed, shared onboarding framework + save onboarding, settings in Preloaded Assets with a Project Settings page,
  performance (write each changed file once), the on/off switch for hierarchy labels, architecture items 1, 2, 4, 6, 7
  from `.claude/architecture-reviews/architecture-review-2026-12-01-save-system.html` (Lab root), the cut list, branch
  merge and delete.
- **Only if usage allows:** architecture item 3 (one name for a save file inside the session), item 5 (public storage
  seam), web saving, anything else extra.
- Out: architecture items 8 (bridge split) and 9 (merge game profile modules).

## Migration (round 1)

- Every save file carries a format version. Old files are upgraded on load through an ordered chain of small upgrade
  steps (text in, text out). This lives in the library and any game can add its own steps.
- Rally's v1 to v2 converter is built on that chain. Rally is public, so real players have v1 saves, even though no
  Rally update is planned.
- Rally's code moves from the v1 calls to v2; bugs found on the way are fixed in the library (or in Rally when they are
  Rally's own).

## Settings and setup (round 1)

- Config asset lives anywhere and is kept in Player Settings > Preloaded Assets, like Game Management and Scenes.
- New page: Project Settings > Abstract Pixel > Save System. `Resources.Load` is removed with no fallback. The page offers
  a one-click move for a config still in `Resources`.
- Delete the stray `Runtime/SaveSystemConfigSO.asset` and the `Tools > External Project Tools > Save System > Create Config` menu.

## Debug labels (round 1)

- Preferences > Abstract Pixel > Save System: "Show save labels in the Hierarchy" (default on) and "Only show problems"
  (default off). Per person (EditorPrefs).

## Docs (round 1)

- Save docs move into the shared in-Editor docs engine (`EditorModules/Documentation`). Delete the static HTML pages, the
  ping server, the PowerShell helpers and the browser opener.
- Reuse most content from the existing HTML pages, rewritten for v2 and laid out like the Game Management and Scenes docs.
  The planner lists its own extra improvements separately for the owner to rate.

## Onboarding (round 1)

- Build `EditorModules/Onboarding` by pulling the shared parts out of Game Management's onboarding. Game Management moves
  onto it; Save System's onboarding is built on it; Scenes onboarding stays as is (later ticket).
- Save System icon: a floppy disk.

## Branches (round 1)

- Only after Rally runs on v2 and passes the checks:
  - Library: delete `game-management-rework` (local and GitHub) and Rally's local `rally-save-v1`; Rally's library
    copy follows `main`.
  - Rally: merge `game-management-rework` into `main`, then delete `game-management-rework`, `scene-system-rework`,
    `scene-system-rework-3c` and `backup/pre-5a-sample-cleanup` (local and GitHub).
  - Lab: merge `save-system` and `learn` into `main`, then delete both.
  - Keep all `archive/*` tags.

## Speed, web, consoles (round 1)

- Readable (indented) or compact save files is a setting, so test builds can keep readable files and the shipped build
  uses compact. No compression.
- Web: saving and loading must work; full web polish is not required. Consoles: no console code, but the architecture
  must allow a console storage adapter later.

## Run setup (round 1)

- Mega tickets. Orchestrator: Opus medium.
- Files live in `Modules/SaveSystem/AgentContext/`, reusing Game Management's tools; the lint script takes any module.
- Same lint rules as Game Management. Checks on Unity 6.3 (Rally), 6.7 and 7 (Lab).
- Rule for every builder and checker: add the least code that does the job; a checker flags extra code.

## Round 2 (2026-12-01)

- Migration safety: before an upgrade the original is copied to `Backups/before-v<old>-to-v<new>/` and never deleted
  automatically; a failed data upgrade step leaves the old file untouched, only that one saved object starts from defaults
  (the other objects in the file still load; owner, 2026-12-01: the most stable choice) and the log names the object, the
  file, the step and the backup; library format upgrades keep their backups in `Backups/before-v<old>-to-v<new>/` and data
  upgrades in `Backups/before-<Class>-v<old>-to-v<new>/`; a file newer than the game understands is never overwritten and saving it is blocked with a
  clear error.
- Public names say "game profile", never "slot" (owner, 2026-12-01); the save file class is `SaveFiles.GameProfileData`,
  the handle you hold is `GameProfile`, its number `GameProfile.ProfileNumber`. Names are as specific as possible: say what
  the thing is, never a bare `Number` or `Id`.
- Two versions: the library's **format version** (library upgrades it) and a game's **data version** per saved data
  class (the game adds one small upgrade step per change).
- Rally converter: runs once on the first start of the v2 build, copies the old `GameSaves/...` folders whole to
  `Backups/v1-original/`, writes v2 files, leaves a "converted" marker, keeps the old folders. Covers progress, ghosts,
  leaderboard, achievements, settings, input.
- Prove the converter in a Rally **development build** on a copy of the owner's real save (back up, run, restore byte
  for byte). No edit may weaken Rally's `SteamWriteGuard`: development builds must keep blocking leaderboard, achievement
  and stat writes, because the game is public.
- Readable files setting: Auto (readable in Editor and development builds, compact in release), Always readable, Always
  compact. Default Auto.
- Look prototypes before engine UI, made to look like the Game Management and Scenes pages, with the planner's extra
  touches shown for approval.
- Save onboarding steps: create config (into Preloaded Assets); choose save files, including adding your own save file
  types; autosave; readable files; done with a docs link. Opens once, re-runnable from the settings page.
- Docs and engine: do (a) narrow toolbar collapses to icons, (b) module accent colour and icon (floppy disk for save),
  (e) copy button on code samples. Every script or type name in the docs links to its type page.
- UX check: a Haiku agent (medium) sets up the save system in the existing GmStrangerTest project, reading Editor stills
  of every docs and onboarding page, and reports its difficulties. Fixes follow.
- Error pattern everywhere: what went wrong, which object or file, how to fix it, a click that selects it or opens the
  settings page. A checker treats a break of it as a bug.
- Rally's Settings module moves to v2 in the same pass; its saved settings are converted too.
- Extras order if usage is left: web saving, architecture item 3, docs extras, Scenes onboarding on the framework.
- Run order: most autonomous first (migration and back-end architecture), owner-taste work (look, onboarding, docs) last.
- Models: builders Sonnet medium, checkers Sonnet high, hard-logic stages Opus medium, text work Haiku. The orchestrator
  records the effort each child actually ran at.

## Round 3 (2026-12-01)

- Three mega tickets in this order: A back end, B Rally on v2, C what the developer sees; extras after, ranked web
  saving, one save file name, docs extras, Scenes onboarding.
- Commits: library save work on `main` only; Rally work on Rally `game-management-rework` until B4 merges it; Rally's
  library copy moves to the mega A tip.
- Budget short: drop extras first, then finish the stage in hand, write what is done and left, and stop. Never past 60
  points. Never ask "continue?" mid-stage.
- While C1 waits for the owner, the run does C4 (docs).
- Haiku stranger: GmStrangerTest prepared first (library on final `main`, compile clean, no errors, nothing to fix
  before starting), so the stranger only sets up saving; it saves and loads and reports difficulties from docs, tools and
  messages.
- After migration, a Rally development build must show everything Rally did on v1 working on v2 (V1-FEATURES.md and
  V1-PARITY.md in B1 and B3).
- Warnings: fix warnings in files a stage touches; more when time allows.
- Code quality: readable at a glance, no abbreviations, no `var`, patterns used with intent, names that say what a
  class does, coupling only where it makes sense (save to Unity, save to the scene system, save to Core), least code.

## Docs ideas (2026-12-01)

- Planner ideas 1, 3, 4, 5, 6 go into C4. Idea 2 (Common problems page) dropped: the existing Problems page does it; it must cover every message in MESSAGES.md.

## Docs and onboarding look (owner, 2026-12-02)

Approved on the throwaway prototype `Lab Assets/SaveDocsLookPrototype/` (menu Tools/Prototype/Save Docs Look). It is the
look reference for C3 and C4; the real work adds these to the shared docs engine and uses its real formatting, not the
prototype's hand-copied styles. Delete the prototype after C4.

- Try-it block (shared engine block, all modules may use it): lesson chips, "Good way" / "Common mistake", Run, a
  result line (green or red), a small grey log, then the save file the run wrote. No highlighted line. Runs the real
  save code on a throwaway folder in `Temp/`. Lessons: `[Save]` field, `ISavable`, `UpgradeStep`. Must stay simple:
  three controls, no free typing.
- The Scenes `scene-status-demo` moves into the engine as a try-it-style block; its look stays the same.
- Animated step-through block (UI Toolkit, USS transitions) for "What happens when you press Save", true to
  `DiskStorageService.SwapIn`: live chip goes into `progress.tmp` with a fill bar and turns grey; the grey chip goes;
  the one temp file moves into the old file's spot and is renamed `progress.sav`; the old file slides aside to backup;
  never two copies; Saved event shows rings and listeners lighting up. Back restores each step.
- File format preview: format chips plus a Development build switch; the panel shows the file as it would be written,
  its size and why Auto chose it.
- "Find it in": keep the Scenes look (icon + bold name buttons, select button on the right), more contrast: lighter bar,
  1 px border, brighter text. Use it on Save how-to steps; Game Management if budget allows.
- Page header: accent strip, icon, title, "Guide · N min · Module", translucent accent background; section headings a
  lighter tint. No "On this page" chips (the right panel does that). Save first, Game Management if budget allows.
- Word cards on glossary words: Save docs only for now.
- Every save warning in the Console gets a "Read why" link to its Problems entry.
- History row: shows as many pages as fit, rest behind "N earlier"; its separator turns white on hover and drag and
  resizes, like the side panels. Engine-wide.
- Onboarding: steps rail on the left with ticks, live preview of what the step changes; Save onboarding only, all
  pages, an experiment. Game Management onboarding unchanged.
- Docs speed: measure page open time first, fix the slowest part; done when a page opens in under 0.2 s (assumed).
