# 34 build progress

Start size: 0k at start; 176k after reading (big reads: AutoSpatialNavigation parts, prefab dumps, Settings menu-check code).

- Row 1 scroll lists in AutoSpatialNavigation: DONE, TEST 11 new tests pass (6.7). ctx 221k
- Row 2 Settings template: prefab switched + TabController done; PLAY NOT RUN (context). ctx 221k
- Row 3 Rally: NOT STARTED
- Row 4 delete old script: NOT STARTED (kept until Rally is switched, as the ticket orders)
- Row 5 compile: 6.7 clean (only old warning Sample08Buttons CS0414). 6.3 not run.

## Handover
Done: library commit f344e209 (pushed nowhere). SettingsStrangerTest library clone fast-forwarded to it and compiled.
Tests on 6.7: Core 40/40, Settings 311/311 (2 tests about the retired `OlderOnly` state removed with it).

Next row: Row 2 PLAY in ../SettingsStrangerTest (6000.7.0f1, Editor open, CLI is the new `unity command <group> <name>`
form: `editor status`, `editor invoke_menu --path "Assets/Refresh"`, `test run --filter <asm> --filter-type Assembly`).
Open the Settings menu, longest tab (Graphics or Display), Input System test gamepad: Down from the tab button walks
every Row to the last (list must scroll each time), Down from the last goes to Back, Up walks back and leaves the top
Row to the SHOWN tab button. Same with keyboard arrows. Watch for focus stuck on a hidden Row.

Then Row 3, Rally (6.3 Editor open, ProjectRallyShift). Rally's library clone is separate: fetch from the Lab clone
(`git fetch <Lab>/LocalPackages/AbstractPixelLibrary main` + `merge --ff-only`); it has unrelated dirty files, leave them.
Per file (old script GUID 2a3f66fc5e1347047b21189488ffa4dd; new AutoSpatialNavigation GUID d212e5dcfdf23af469dfe4e2b979a509):
- `LevelSelectionScene.unity`: old script on Stage1..5Buttons (loop 1), no parent menu script. Replace each with
  AutoSpatialNavigation, navigationAxis VerticalList (1), loop 1, autoSelectOnEnable 0 (old never selected). Check
  level select still picks the right first button; ASN OnEnable clears the selection, which may differ.
- `Game Over Menu .prefab`: Buttons has BOTH scripts (ASN is VerticalList). Just remove the old one.
- `Setting Panel.prefab`: old script on the root. Replace as for level select.
- `SettingsMenu.prefab`: NO menu-wide ASN; Audio and InputRebinding panels already have their own ASN. Display,
  Graphic, Gameplay panels have the old one: replace with ASN VerticalList, loop 1, other fields as Audio's. TabController
  now listens to every ASN in its children, so Up from the top Row still goes to the shown tab button.
  Note: SettingsMenu.prefab was ALREADY modified in Rally before this ticket; diff before and after.
Gamepad check each menu in Play. No Rally commit.

Then Row 4: `git rm` Core/Runtime/CommonUtilities/UiUtilities/Deprecated/AutoVerticalNavigation.cs(+.meta), the
Deprecated folder .meta, Core/Tests/Editor/DeprecatedNavigationTests.cs(+.meta). No other `CS0618` pragma for it is left
(grep shows only that test). Grep library + Rally Assets for name and GUID: zero. Point Rally's clone at that commit too.

Open findings: none failing. Uncommitted: none of mine (library has other sessions' dirty files; untouched).

## Builder 2 (2026-12-10)
Start size 117k (prompt + memory). Stopped at ~185k to leave room; Rows 3-5 not started.

- Row 2 PLAY in ../SettingsStrangerTest (6.7), probe `SettingsStrangerTest/AgentScripts/Nav34.cs`
  (`unity command script run --file AgentScripts/Nav34.cs --entry Nav34.Walk --args '["pad", false, ""]' --timeout 400`;
  "kb" for keyboard; `true, "Display"` for a step trace of one tab). It shows the menu's Content (the sample opens it from a
  GM state), selects each tab button, presses Down until it comes back to the tab button, then Up from Back to the tab.
  `Nav34Links.cs` dumps the shown tab's Up/Down links.
  - FOUND + FIXED: every press moved TWO rows (pad and keys). `SettingsRowRepeater.WrapIfStuck` took the selection at
    the press frame; when Unity's module ran first that frame it was already the moved-to row, so next frame looked
    "stuck" and stepped again. Now it uses last frame's selection. Before/after traces: Display Down went
    Res>Screen skipped every other row; after: all 10 rows one by one. ctx 177k
  - After the fix: Display 10/10, Graphics 12/12, Audio 6/6, Controls 0/0 rows, pad and keyboard: every row reached,
    0 rows out of view, Up from the top row lands on the SHOWN tab button, Back Down goes to the shown tab.
  - OPEN (flaky, 2 of 5 runs): Gameplay tab, when it is the FIRST tab walked in a run: Down reaches Reset To Defaults,
    then Reset does not move Down (to Back) or Up for ~1 s. Walked alone it passes, and the link dump right after shows
    Reset up=Slider down=Back. Guess: an AutoSpatialNavigation rebuild (tab switch from Audio, or the list scrolling)
    leaves Reset without links for a moment, or skips it while it is outside the viewport. Next step: in Play, select
    Audio tab, then Gameplay tab, Down x6 quickly, dump Reset's navigation every frame for 1 s.
  - Note: test devices must be removed and re-added each run (a device kept from an earlier Play session gets no UI input).
- Tests on 6.7 (SettingsStrangerTest, clone + copied SettingsRowRepeater.cs): Settings 311/311, Core 40/40, 0 CS warnings.
  Play-mode assembly run returned no results (not checked).
- Lint: 1 old error, `Runtime/UI/Navigation` has 9 scripts (limit 8); it had 9 before this ticket, nothing added.

## Handover 2
Done: commit "34: row repeater steps one row" (SettingsRowRepeater only). Next: the flaky Gameplay Reset finding above,
then Row 3 Rally exactly as Handover 1 says, Row 4 delete, Row 5 compile 6.3 + tests + lint.
SettingsStrangerTest clone: fast-forward to the new commit (its copied SettingsRowRepeater.cs equals the commit).

## Builder 3 (2026-12-10)
Start size 115k. Stopped at 282k (over the ~200k stop) mid-diagnosis; clean state, debug patches removed.

- Gameplay Reset stick: CAUSE NARROWED, NOT FIXED. Now reproduces every time with the KEYBOARD and Gameplay walked first
  (`Nav34.Walk` arg `"first:Gameplay"`; kb 5/5 WRONG, pad 5/5 pass). Evidence (probe `SettingsStrangerTest/AgentScripts/Nav34Frames.cs`,
  args `["kb", 2, false, ""]`, last arg = a MonoBehaviour type name to disable):
  1. First keyboard press: device family changes, `DeviceFamilyVisibilityToggler`s swap Gameplay rows; that frame is slow (~150-350 ms).
  2. AutoSpatialNavigation's 0.25 s poll (`StateEvaluationRoutine`) rebuilds: Gameplay Reset down = Back (correct).
  3. Later in the SAME player-loop phase (between `Update.ScriptRunBehaviourUpdate`/`ScriptRunDelayedDynamicFrameRate` and
     `ScriptRunDelayedTasks`) Reset's `selectOnDown` becomes the list's first Toggle (= the "loop" value, as if no down exit).
  4. No `.navigation =` site in library or test project wrote it: all 6 sites (Links.cs 102/211/238, NestedLists 156,
     TabController 229/248) were logged; every write said Back. No other writer found by grep (Assets has none).
  5. Disabling `TabController` or `SettingsRowRepeater`: bug stays. Disabling `DeviceFamilyVisibilityToggler`: bug gone.
  6. A fresh `BuildNavigation()` afterwards restores down = Back (`Nav34State.cs` shows before/after).
  Player effect: on keyboard, after the first key press, Down from Reset wraps to the top instead of going to Back; Up from
  Reset still works (probe's "stuck" = its own stop rule after the wrap). Gamepad unaffected.
  Next steps: (a) check `SelectPartnerNextFrame` (toggler coroutine, same phase) and whatever OnSelect/OnDeselect handlers
  the Gameplay rows have; (b) check whether the Reset that is written is the same instance the probe reads (4 Resets, one per
  panel, all named "Reset To Defaults"); (c) likely fix whatever it is + have ASN rebuild after a device-family change.
  Then rerun pad+kb walks 5x each (`first:Gameplay`).
- Row 3 Rally: DONE except Play checks. Library clone at be0ebcfe, compiles (6.3, compilationFailed false). Switched by
  `ProjectRallyShift/AgentScripts/Nav34SwitchToSpatial.cs`: LevelSelectionScene Stage1-5Buttons and Setting Panel root got
  ASN VerticalList loop 1 autoSelect 0; Game Over Menu Buttons: old removed (had ASN already); SettingsMenu Display/Graphic/
  Gameplay panels got ASN VerticalList loop 1 autoSelect 0 (they keep their AutoSelectUIOnEnable). SettingsMenu diff vs the
  pre-ticket copy touches only those 3 components. GameManagment.prefab untouched by me.
  NOT RUN: gamepad Play checks. Ready: scenarios in scratchpad were `nav34_settings` / `nav34_levelselect` (start mainMenu,
  afterRun keep), then `run_script AgentScripts/Nav34Walk.cs --entry Nav34Walk.Walk --args '["pad", true, ""]'` for
  Settings and `AgentScripts/Nav34Presses.cs --entry Nav34Presses.Run --args '["D,D,D,D,U"]'` for level select; Game Over
  via `parity_gameover.json` steps up to RestartButton selected.
  Left: `Assets/[1]Project/ProjectServices/Settings/SETTINGS_NAVIGATION_HANDOFF.md` still names AutoVerticalNavigation (doc).
- Row 4: DONE, commit be0ebcfe (script, .meta, Deprecated folder .meta, DeprecatedNavigationTests + .meta; that test had the
  only CS0618 pragma). Library grep outside AgentContext history: 0. Rally Assets grep: only the handoff doc above.
- Row 5: 6.7 compile clean (only old Sample08Buttons CS0414). Rally 6.3 compiles. Tests NOT run this session.

## Handover 3
Next: finish the Gameplay Reset diagnosis (steps above), fix, 5x pad + 5x kb walks; Rally gamepad Play checks per menu;
update the Rally handoff doc line; Core + Settings tests on 6.7; Rally warning count check.
Uncommitted Rally (owner commits): LevelSelectionScene.unity, Game Over Menu .prefab, Setting Panel.prefab, SettingsMenu.prefab,
submodule pointer (be0ebcfe), AgentScripts/Nav34*.cs probes. SettingsStrangerTest clone at be0ebcfe.

## Builder 4 (2026-12-10): Gameplay Reset diagnosis
- Old symptom (keyboard, Gameplay first: Down on Reset goes to the first Toggle) did NOT reproduce, before any change:
  0 of 9 keyboard runs (`Nav34.Walk` first:Gameplay x7 at 1280x800, 800x600, 1280x720, 1920x1080, 2560x1080 and in a
  fresh Play session; `Nav34Frames` kb x2). Nothing outside AutoSpatialNavigation and TabController sets Selectable
  links: checked library, test project Assets, Packages and every PackageCache package (ugui sets only dropdown items).
- Proven instead (probe `SettingsStrangerTest/AgentScripts/Nav34Flip.cs`): with a device-only Row selected (controller
  X/Y or mouse X/Y), one press on the other device threw the selection out of the list. Keyboard: to the Display tab
  button (the tab switches). Gamepad: to the Display tab's Resolution dropdown. Every device-only Row, both directions.
  Cause: `DeviceFamilyVisibilityToggler` hid the selected Row and waited a frame to select the partner
  (`SelectPartnerNextFrame`). In that gap AutoSpatialNavigation saw no usable selection and picked the top-left
  button (keyboard: `SelectClosestAtFrameEnd`; gamepad: `DetectControllerInputAndAdaptSelection`). This is the toggler
  step builder 3 suspected (disabling the toggler made the old symptom vanish), so it is the likely source of the old
  symptom too. That link is a guess, not proven.
- Fix: the toggler selects the partner in the same call. It first applies the panel's other togglers (so the partner
  Row is on), rebuilds the panel layout, then picks the closest Row. No coroutine. `Apply` takes the EventSystem
  (`EventSystem.current` from the device event) so the EditMode test can pass its own.
  Test `DeviceRowTests.HidingTheSelectedRow_SelectsThePartnerAtOnce`: failed before (selection stayed on the hidden
  Row), passes after.
- After the fix: `Nav34Flip` both directions: device-only Rows go to the partner Row and then the next Row; Reset goes
  to Back. Walks 5 kb + 5 pad, alternating so each starts with a device switch, all tabs, Gameplay first: 50/50 tab
  walks OK (every Row, bottom Back, Up ends on the shown tab), nothing lost or hidden, console clean.
  EditMode on 6.7: Core 39/39, Settings 312/312.
- Seen, not changed: the test project's `Settings Menu.prefab` Gameplay panel carries 30 togglers, 24 with no target.
  They were left by repeated Fill Rows (`DeviceRowSetup.Show` adds a new toggler when the old Row was deleted). Harmless
  at runtime (a missing target returns early). Follow-up: `Show` could remove togglers whose target is gone.

## Rally Play checks (2026-12-10, Rally 6.3 Editor, test gamepad + test keyboard)
- Level select: PASS. First selected = last unlocked level button (Stage2 RallyLevelButton (3)), same rule as before.
  D-pad Up/Down loops the 4 level buttons; Left/Right do nothing (same as old vertical script). Back/Prev/Play are
  reached by their own buttons, not the D-pad, as before. Only Stage2Buttons ASN active (others are inactive stages).
- Game Over: PASS. First selected RestartButton; Up/Down loop Restart <-> MainMenu; Left/Right stay. Nothing stuck.
- Settings (main menu > Settings), pad and kb gave identical results: every row of every tab reachable (Display,
  Graphics, Gameplay, Controls loop; Audio stops at both ends: its own pre-ticket ASN, loop 0, axis 0). Out of view 0
  in every tab. First selected = first Display row (Dropdown). Up from the top row never reaches the tab bar: Rally's
  SettingsMenu has NO TabController (only TabButton/TabPanel), so the "TabController listens to every ASN" rule does
  not apply in Rally. Loop counts are the same as HEAD (4 looping lists before and after) → not a regression.
  Nav34Walk prints "(WRONG)"/"rows 0/0" for this reason (it expects TabController + ScrollRect); read as expected.
  Frame spikes ~450 ms per press while the Editor was unfocused (throttled); not judged.
- Nav34Walk needs > 30 s per tab, past the CLI's 30 s cap; ran it fire-and-forget writing to Rally Temp/Nav34/.
  Firing several overlapping walks jammed the CLI once; bringing the Editor to the front freed it.
- Library warnings after a CleanBuildCache recompile: only the 3 known InstanceIDToObject (HierarchySavedBadge.cs:95,
  SavableBridgeEditTimeWatcher.cs:102, :112).
- Rally changes this session: SETTINGS_NAVIGATION_HANDOFF.md (old script row removed, ASN row updated). Reverted
  GameManagment.prefab bridge-ID churn. No Rally prefab/scene edits needed. Not committed.
- Found, not fixed (outside this job): main menu now starts on Button_PLAY, so old scenarios that press DpadUp first
  land on Button_QUIT (level_select_board, game_over_stills, game_over_retry_time, settings_open_for_sampling...).
  SaveSystem error: 'Global/Achievements' format 1 has no upgrade step to 2 (seen on the Game Over run).
- Library code: no issue found for the keyboard-bug session.
