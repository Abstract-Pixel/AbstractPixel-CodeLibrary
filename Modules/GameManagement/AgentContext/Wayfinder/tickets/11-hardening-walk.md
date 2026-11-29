# 11 Hardening walk

Type: implement. Blocked by: 10. Budget: `plan: gm-finish, step 11`.

## Goal

Find and fix what the per-piece checks missed, the way the scene system's hardening did (`SceneSystemHardeningTests`).
Earlier tickets do only a basic real-use check (CODING_STANDARDS.md); deliberate edge-case hunting happens here.

## Work

- Every developer workflow through the real buttons and menus (settings page, inspector, drawer, onboarding, debugger),
  never the method behind them.
- Every player flow in Sample 01 and Rally with keys, gamepad and mouse, and all nine transition break scenarios in
  `../../PLAN-OVERVIEW.md`.
- Unity 6.3 (Rally), Unity 6.7 compile, Unity 7 (Lab): clean compile and full tests.
- Domain reload off: statics reset, and a second Play session behaves like the first.

## Done and verified

- Every bug found gets a failing test first, then the fix.
- The handoff lists what was walked and the result of each.

## From ticket 04

- Unity 6.7.0b4 compiles the library with 0 errors but 25 warnings, none in GameManagement: UAC1002 x10, UAC1009 x2, UAC1015 x4 (serialization rules; check saved data before changing Settings types), CS0618 x8 (deprecated Find calls; keep 6.3 compiling), CS0414 x1. Clear them or record why not.
- Without BroAudio the GameManagement and Settings assemblies are skipped whole, and their samples and tests then fail with CS0246. The library CLAUDE.md asks for a clean compile plus one error naming the missing package.
- Detail: `../../Sessions/04-stability-gate/HANDOFF.md`.

## From ticket 05

- Not verified (owner dropped them): + menu (both entries, cancel on save dialog), - button, hover + sub-state, each problem kind's fix button with Undo/redo, no-asset view and Create settings, Fix now, Move..., input source warnings, pre-build check in a real build, stills at 480/1200 with problem rows, the 'no listed parent' group and its indent, long names, many states, read-only package asset, Scene System page look after the EditorUI move, drops on empty list / Sub-states tab / sub-state group, reorder of two sub-states in one group, flicker sweep, Unity 6.7.
- The 11 SceneManagement* failures were judged pre-existing by cause only; no baseline run.
- Added after the owner's two fixes: New state through the real + menu and the hover + (only the save window's folder was checked, by calling the code); the empty-row rank wording on the page; settings inside a package being editable (owner undecided, see the 05 handoff).
- Scripted UI checks: turn on `set_auto_tick` first, or delayed page rebuilds never run.
- Detail: `../../Sessions/05-settings-page-build/HANDOFF.md`.

## From ticket 06

By mouse: drag-reorder parents and input actions, drag and drop onto fields, the object picker. Also: the table after
renaming a state or input map; Project Settings keeping focus while typing with its new asset watcher; "Leave on scene
change" is cut below about 375 px. Detail: `../../Sessions/06-state-inspector-build/HANDOFF.md`.

## From ticket 06 (S0 close-out)

"Leave on scene change" now wraps (fixed in S0, still seen at 275 px only). Not done, no verifier, owner skipped: Project
Settings focus while typing under real input (the page has no editable text field, so the risk looks nil); narrow-table
"Locked Hidden" wrap re-capture in the Lab; drawer stills re-captured in both Editors; Unity 6.7; the table after a real
rename in the Project window (state rename checked by script, input map rename only showed "All off" because the probe's
JSON edit broke the reference).

## From the mega run (tickets 06-09)

Checks no unattended run can do (physical mouse drag and drop and object picker, physical gamepad, rumble, real
Steam, hearing audio, Unity 6.7) land here. Each step lists its own under "Not done / not verified" in
`../../Sessions/<ticket id>/HANDOFF.md`; the final list is `../../Sessions/mega-07-09/FINAL-REPORT.md`. Step S0 is
told to fix the 375 px cut above and to check the table after renames and Settings focus: read its handoff for the
result. Plan: [../mega-07-09/MEGA-TICKET.md](../mega-07-09/MEGA-TICKET.md).

## From ticket 07 (S1, no verifier)

Not checked, carried here: keyboard arrows on Main Menu pick the second button first (Core `AutoSpatialNavigation` behaviour, not changed); real OS mouse and keyboard typing in the window (folder field, object picker, drag onto the prefab field); the Choose... folder dialog; a copied menu in a real scene with the owner's input actions; Unity 6.7; the settings page with an enabled-but-package object field ("Set up" can still pick a package asset); batch-mode auto-open (rule is unit-tested, not run in a batch Editor); Lab trials of every own-prefab combination beyond the mix; the Settings menu in the Lab's own Preloaded flow; 6.3 module tests (only compile in Rally).

## From ticket 08 (S2)

- Rally dev player flows P2-P8 (Play to level, pause, game over, win, shown and hidden), the gamepad Submit comparison and the parity scenarios with the owner's own `RallyGameStateCatalog.asset` could not run. With the committed catalog Start outranks Play and nothing ends `StartStateSO` in the player, so Play is refused ("PlayStateSO refused (PlayState): StartStateSO is higher."). With the owner's reorder (Play outranks Start) the menu never becomes input-ready. Rerun them once the owner has settled the order. HEAD's catalog passed parity 9/9 at `ad5e7aa`.
- Release build start was checked only by simulation (dev player with the debugger DLL removed). The real Release exe was not run (RALLY-DOGFOOD: never launch a release build).
- Unity 6.7: overlay and Debugger card not run there.
- Four owner font assets in Rally lost their atlases to earlier player builds (see the S2 handoff, Traps found).

## From ticket 09 (S3)

- Not checked by hand, carried here: the debugger window staying docked across a script reload (the probe docks by reflection and a Profiler window docked the same way also undocks, so the result says nothing); real OS mouse drag to dock and to resize the footer; Unity 6.7.
- Rally Play with the window (R8: real journal, click to a Rally state and requester) and the parity scenarios after S3's runtime changes could not run: Start outranks Play in the owner's uncommitted `RallyGameStateCatalog.asset`. Rerun them once the owner settles the order.
- Requester names that differ only after about 28 characters look alike in the window's row and in the overlay. The window gives the full text in the tooltip and the footer; the overlay cannot (no input). Accepted as the spec's "cut with ...", not a defect. A middle cut for the overlay needs text measuring per resolution, which is not small.
- After Play stops, the window keeps showing the last session's journal because `GameStates` keeps the machine. Not a defect by the spec; decide in the walk whether a "Play ended" hint is wanted.
- The library still prints about 400 UAL0010/UAL0013 static-field warnings (not S3's); S3 added none (`RequesterLabel` is marked).
- The Lab flow test (Sample 01 PlayMode) fails on cursor lock unless the Lab Editor is in the foreground. Focus it first (`focus_unity_project.ps1 -Project Abstract_Pixel_Lab`).
