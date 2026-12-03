# 03 one-change-path handoff

## Result

PASS. Ticket 03 (The Settings Manager starts itself; one way to change a Setting; the manager saves; WhenLoaded; save v2)
is done. Library main is pushed at 8ad9f889; the verified code is at 7c878e3f. Rally runs save v2, so only the v2 path was built.

## What you can do now

not recorded (OWNER-SUMMARY.md is missing from this session folder).

## Surprises

- The Settings Manager is no longer a singleton or a scene object. A hidden `Settings Runner` object is made in code and
  kept across scenes. Settings start before the first scene, and they also start if the save system starts first.
- The start loop was fixed mid-build: Graphics Preset asked for a child Setting while Settings were still starting, and
  Settings restarted until the Editor crashed. Settings now count as started before they are built.
- Stopping Settings now also stops every Setting's listeners. Before this, an old Graphics Preset kept reacting after a restart.
- The old SavableBridge save hookup on the Lab and Rally boot objects was removed with the object; the adapter saves now.
- Rally's Settings Registry got the old bridge save ID (`aee16383-.../27e1748e-...`), so converted saves keep loading.
- Cinemachine camera axis applier: lint fixes only (braces, no `var`). Same behaviour.
- Deleting only `Global/Settings.json` does not give Defaults in Rally: the save system loads `Backups/Global/Settings.json`
  (save system's own recovery, not this ticket).
- Motion Blur 0 turns the overlay off, so a level's own blur (Level 7: 0.5) still shows. Looks older than this ticket.
- Render Scale label shows "2%" for 1.5 and "1%" for 1.1. Same in the 2026-11-22 still, so older than this ticket.
- After relaunch with preset Custom the quality level is 1 (it was 0 right after choosing Low). Older than this ticket.
- Right after the Graphics Preset dropdown closes, d-pad down did nothing for about 1 s. Not sure if new.
- Rally's console shows an Achievements save error (format 1 with no upgrade step) on every Play. Not Settings; already there.

## Verification

- Verdict: PASS (CHECK-REPORT.md part B).
- Verified commit: 7c878e3f (code). Docs and handoff commits on library main up to 8ad9f889.
- Counts (CHECKS.md, 12 rows): PASS 12, UNVERIFIED 0, NEEDS BUILD 0, OWNER 0.
- EditMode 31/31 (also run straight after PlayMode); PlayMode 6/6 (both start orders, WhenLoaded once, drag write count,
  restart restore). Lab and Rally compile clean; lint 26 files, 0 errors, 0 warnings.
- Search: no SettingsManager script GUID in any Lab or Rally .unity or .prefab.
- Rally settings walk rally-walk-1 to 5 PASS (real d-pad and virtual gamepad); drag write count PASS (one write for a 3 s drag).
- Rally build walk PASS (BUILD-WALK.md): no Settings Manager object in the player, Settings loaded in the first scene,
  15 Set calls over about 4 s wrote the file once, save on quit, values back after relaunch, Player.log clean.

## What changed

- Library code (main): `SettingsActions` gained `Get<T>`, `Set<T>`, `AnySettingChanged`, `ResetToDefaults` (two overloads),
  `WhenLoaded`. `GetSetting`, `GetValue`, `SetValue` and `ApplySetting` were removed; every caller moved to `Get` / `Set`.
- `Set` runs in order: set, apply, re-check Dependency Rules, raise `Changed` and `AnySettingChanged`, ask the manager to save.
- The manager saves 1 s after the last change and on quit, through one v2 adapter file `SettingsSaveAdapter.cs`. The debug
  toolbar's file actions go through it too.
- Rally: Settings Manager object removed from `ManagerBootScene`; Rally's Registry is in Preloaded Assets (one line in
  ProjectSettings.asset); RunTimerUI, StateAudioVolumeController and two dev GPU probes moved to `Get` / `Set`.
- Lab: `LabSettingsRegistry` is the only Registry in Lab Assets; Settings Lab scene drops the old manager object.
- Developer-facing: call sites use `SettingsActions.Get<T>()` / `Set<T>()`. Rows call `Set` on each value change (a slider
  calls it every frame while moving); no Row touches the save system.

## Repo and editor state

- Library: branch main, HEAD 8ad9f889 (pushed). Uncommitted: `Modules/Settings/AgentContext/Wayfinder/map.md` (modified),
  and other sessions' AgentContext .meta and session files. Not this ticket's code.
- Lab (Abstract_Pixel_Lab): HEAD 20551e5 (S03 library pointer). Uncommitted: `Assets/_Recovery/`
  and `Assets/_Recovery.meta` (Unity crash backups; not deleted), `ProjectSettings/ProjectSettings.asset` and
  `QualitySettings.asset` (owner's). Library submodule pointer modified.
- Rally: branch main, HEAD 4fa94bf4b (S03 start in code). The library submodule shows as modified. Uncommitted owner files
  (fonts, materials, MainMenu, GameManagment, ProjectRallyShift.slnx, probe scenarios, `Assets/Settings`): all were there
  before this session per BUILD-NOTES. The build emptied three of them; they were restored from backup and hashes match.
- Owner save and owner asset hashes: unchanged after part A and part B (Lab and Rally).

## Decided without you

- Lab Editor "Scene Backup Detected" pop-up: closed the Editor, moved `Temp/__Backupscenes/0.backup` to the scratchpad
  (kept, not deleted), reopened the Editor.
- Deleted two leftover untracked test scenes `Assets/InitTestScene*.unity` (one was from an older run, not this session's).
- Committed Rally's own files for this ticket (4 scripts, Registry, ProjectSettings Preloaded line, boot scene), as S02 did.
- Set Rally Registry `saveId` to the old bridge save ID so converted saves load.
- Rows call `Set` every frame while a slider moves (not a throttled write).

## Not done / not verified

- PLAY (open, from BUILD-NOTES): slider feel with `Set` on every frame. Not recorded as checked. Check sliders in Rally
  Play mode with real input: drag a volume or FOV slider and confirm it still feels right.
- Evidence only (BUILD-WALK.md): "WhenLoaded fires after the save is read; Settings exist from the first scene". The exact
  first-Awake moment cannot be read from outside the player. Lab PlayMode test covers it. Owner may read a log line if wanted.
- Build walk limits (BUILD-WALK.md): values were changed by `SettingsActions.Set` through eval, not with a gamepad in the
  menu (part A did the menu walk with real gamepad input). Quit used `Application.Quit`, not the menu's Quit button.
- Owner look: Custom preset quality level 1 after relaunch (see Surprises). Not a ticket 03 row.
- Hardening list: no UNVERIFIED or NEEDS BUILD rows, so nothing appended to a hardening list.

## Traps found

- Rally builds empty the owner's uncommitted font and material files (TRAPS.md). Back them up before any Rally build.
- A Lab Editor pop-up "Scene Backup Detected" blocks the Editor. Automation (UI Automation invoke, real click, SendKeys)
  failed to press it. Needs one owner click on "Keep Backups", or close the Editor and move the backup folder aside.
- The async PlayMode test run returns at once; read results with `unity command test status`.
- The PlayMode connection drops when Play is entered; poll `test status`.
- Deleting `Global/Settings.json` alone gives the backup, not Defaults. Move the backup aside too when testing Defaults.
- The Lab Editor was stuck and did not answer for 10 min in one builder run (builder 2 BLOCKED, no rows done). Check the Editor is running first.

## Next session

- Next ticket per `Wayfinder/map.md`: 04 "Settings Volume: brightness, motion blur and anti-aliasing with no per-level setup"
  (`Wayfinder/tickets/04-settings-volume.md`). Blocked by 03, which is now done. Status open.
- Start by reading that ticket's "Read first" list. Do not redo the 03 rows (EditMode, PlayMode, Rally walk, build walk),
  nor the 02 rows.
- Half set up: Rally's library submodule pointer is modified, but BUILD-WALK ran against library 7c878e3f, not the pushed
  main 8ad9f889. Check the pointer before any Rally commit or build.
- Rally owner files are still uncommitted: back up fonts and materials before any build.
- Open items under Not done / not verified go to whatever list the owner names.
