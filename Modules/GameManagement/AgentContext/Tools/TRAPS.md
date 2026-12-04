# Known traps and shared tools

Every game management session reads this before it touches a repo or an Editor. When you hit a new trap that another
session would hit too, add one line here (builder and verifier both). Delete a line when its cause is fixed.

## Tools (use these before writing your own)

Run from the Lab in Git Bash. `T=LocalPackages/AbstractPixelLibrary/Modules/GameManagement/AgentContext/Tools`

| Need | Use |
|---|---|
| State of all four repos and both Editors | `bash $T/repo_status.sh` (`--no-editors` for git only) |
| Wait for a recompile | `bash $T/wait_compile.sh <lab\|rally> <assembly>` then read the console |
| Which passed checks are still valid | `bash $T/check_stale.sh <session folder>/CHECKS.md` |
| Open, resize, close or capture an Editor window | `EditorProbe.cs`: `Open`, `Resize`, `CloseWin`, `Grab` |
| Queued keyboard or gamepad input in Play mode | `EditorProbe.cs`: `Key`, `Pad` |
| Read and press pop-ups, focus an Editor | `../ProjectRallyShift/AgentScripts/Tools/` |

`EditorProbe.cs` entries run with `unity command script run --file "$(cygpath -w $T/EditorProbe.cs)" --entry
"EditorProbe.<Method>" --args '[...]'`. Before `Grab`, bring the Editor to the front and wait 5 s. Read every still.

A probe only one ticket needs stays in the scratchpad. If a second ticket would need it, add it to `Tools/`. Nothing
saved under `Sessions/` or `Tools/` may point at a scratchpad path.

## Editor traps

- Stop Play mode before `unity command test run` (`unity command editor.playmode stop`). A test run started in Play
  hangs and blocks every later command. If it already hung, a real Ctrl+P in the Lab frees it.
- Command names differ: the Lab takes `editor status` and `script run`; Rally takes `editor_status` and `run_script`.
- `recompile_status` can be stale. The DLL must be newer than the source (`wait_compile.sh`). A checkout or merge
  changes file times without changing code, and Unity then keeps the old DLL. If you get STALE right after one,
  compare the file's content with what was last compiled; if code did change, the DLL really is stale.
- Never `capture editor_window` on the Lab: it crashes Unity 7 alpha.
- `EditorApplication.delayCall` does not run while the Editor is in the background. Foreground it first.
- `EditorWindow.SendEvent` does not reach the shortcut manager.
- Screen-pixel stills capture whatever is on top. Close old Project Settings and Properties windows first, and focus
  Rally with `focus_unity_project.ps1`.
- A Properties window opened right after closing another can come up blank. Open it without a prior close.
- A window needs 3 to 5 s to paint after opening.
- UnityEvent calls added by script run only in Play mode. EditMode tests set them to `EditorAndRuntime`.
- Library menu prefabs are saved with the root switched off, so a reactor on the root never runs.
- Unity's `ListView` overrides a row's padding. Pad the row's body.
- A background Editor does not refresh assets or recompile: `unity command script recompile` (Lab) forces it.
- A Windows Firewall "Windows Security" prompt for `rallyshift.exe` (process `PickerHost`, window class `Shell_SystemDialog`) takes the foreground, so the Lab gets no keyboard focus and queued keys do nothing. Capture only that window with `PrintWindow`, click Cancel.
- Player builds empty TextMeshPro font atlases ("Clear Dynamic Data On Build"), also on owner-modified fonts. Back up Rally's fonts before any build.
- A killed `RallyShift.exe` leaves `UnityCrashHandler64.exe` holding `Temp/StagingArea/WindowsPlayer.exe`; the next Rally build opens "Opening file failed". Kill the handler first.
- Sample 01's PlayMode flow test fails on cursor lock (`None` instead of `Locked`) when the Lab Editor is in the background. Run `focus_unity_project.ps1 -Project Abstract_Pixel_Lab` first, wait 5 s, then run it.
- Real keys in Play: the Input System setting PointersAndKeyboardsRespectGameViewFocus drops queued keys unless the Game view has focus (`EditorWindow.GetWindow(GameView).Focus()`), and a key must be held 40 or more frames. Run the whole key sequence inside ONE `script run` (steps on `EditorApplication.update`, results with `Debug.Log`) and read the console afterwards. Single calls that hold a key while another call reads often time out.
- `unity command script run` stalls while the Lab Editor is in the background, mostly on the first call after a script file changed. Run `focus_unity_project.ps1` once right before that call. Never start a background focus loop (`while true ... &`): on 2026-12-01 one outlived its session and pulled the owner's Lab Editor to the front (with an Alt tap) every 3 s for 20 hours. If you truly need repeats, use a fixed count in the foreground (for example `for i in 1 2 3 4 5`), never an endless loop.

- Queued keys reach the game only while Unity is in front. The Claude window takes the front back within seconds, so call `focus_unity_project.ps1` and then the `EditorProbe.Key` call right after it, with no sleep between them. A fixed-count foreground loop is fine; an endless or background one is not (see the line above).
- A test that loops forever (for example a missing step limit) freezes the Lab Editor main thread; `test run` times out after 600 s and the Editor restarts. Run a test of a possible endless loop with `unity command test cancel` ready, or only after the fix.
- Rally's Editor rewrites `GameManagment.prefab` on every compile (new serialized fields, a new `UniqueId`). Restore the committed text by editing the lines back, and record the hash before.
- `git stash push` needs `-u` when the stashed paths include new files, or the following merge of the same files from the branch fails.

- A Play-mode key script must run its waits inside the same step runner: a `yield return` of another `IEnumerator` is skipped by a plain `MoveNext` loop (all waits collapse to one frame and keys never register). `Tools/PlayChecks11bE.cs.txt` has a runner that nests them.
- Keys reached Unity only when `Application.isFocused` was true. Play opens a floating Game window that takes the keyboard by itself. Do NOT pull the Editor main window forward during the run (a focus loop or `SetForegroundWindow` on the main window, as the old `KeepInFront` did): it made `isFocused` False and the Input System dropped the queued keys. If another program is in front, `Tools/PlayChecks11bE.cs.txt` brings Unity forward only then. Log `Application.isFocused` before trusting a key run; a run with False is not a FAIL.
- A PlayMode test of scene-change order must delete earlier `GameStateDriver` objects first (`Resources.FindObjectsOfTypeAll`), or an older driver always listens first and hides the race.

- A Play run in a nameless unsaved scene makes the Lab's save system log "save file 'Scene' ... no scene name was given" every frame. It is not a GameManagement error; it fills the console, so read your lines with `console get --tail 2000`.

## Repo traps

- A module test run can add a dead preload line to the Lab's `ProjectSettings.asset`. Check it after tests.
- Rally's recompile regenerates `ProjectRallyShift.slnx`. Revert it.
- Switching the library from `main` to `game-management-rework` fails while tracked docs (for example `LEDGER.md`) are modified, and a commit made before the switch lands on `main`. Stash the doc file, switch, commit, switch back, merge, pop. The two branches also differ in `CLAUDE.md` (the gmr copy still says "Never push").
- Claude Code's permission check refuses `git checkout --` on Rally files. For a one-line Play churn (Rally `GameManagment.prefab` UniqueId) edit the line back to HEAD's value.
- Unity 6.3 rewrites the Unity 7 PanelSettings `DebuggerOverlayPanel.asset` in Rally's library clone (dirty submodule). Leave it.
- `check_stale.sh` reads a bare commit sha and the exact word PASS. Keep session notes out of a row's "Stale if" paths (for example all of `Modules/GameManagement`), or every notes edit makes the row stale.
- `owner-hashes-rally.txt` has CRLF: `tr -d '\r' < file | sha256sum -c`.
- Saving a sample state asset rewrites old serialized fields. Back it up first and restore it byte for byte.
- With no settings of its own the Lab uses Sample 01's, so "Add to list" writes into the library's sample catalog.
- Creating `PanelSettings` can create a stray `Assets/UI Toolkit/` theme in the Lab.
- Before saying a feature works in Rally: Rally's library is on the tested commit, its DLL is newer than the source,
  and you opened the feature the way a user would.
- The Lab does not compile on `game-management-rework` (Save System code in the Lab's own tests needs `main`). Keep the library checkout on `main`; commit code on gmr through `git worktree add <scratchpad>/wt game-management-rework`, then `git merge --no-ff` it into `main` (stash any identical uncommitted copy first, drop it after).
- Switching the library from gmr to `main` is blocked by Unity's untracked `.meta` files for docs that `main` tracks (and by rewritten Rebinding icon `.meta` files). Move the listed metas to the scratchpad, stash the icons, then switch.
- Rally cannot compile library `main` (its SaveSystem differs). Check Rally's library clone out on the `game-management-rework` tip. Checking out `main` there fails on untracked `.meta` files that `main` tracks: move them aside first.
- A Rally Editor in the background does not recompile new library code: focus it with `focus_unity_project.ps1`, then run `wait_compile.sh rally`.

## Shell traps

- Long Bash heredocs fail on some quote patterns. Write files with the Write tool.
- A Lab player build (even a failed one) rewrites `Assets/Settings/PC_RPAsset.asset` and adds `Assets/AddressableAssetsData/link.xml` and `ProfileDataSourceSettings.asset`; revert/delete them. An Addressables dialog "Enable Build Report" can block every command: press Cancel with `AcceptUnityDialog.ps1 -Buttons Cancel -RealClick` (plain Invoke does not reach it).
- A full module test run adds a dead preload line (a guid with no asset) to the Lab's `ProjectSettings.asset`; hash it before and after, do not mistake it for the owner's edit.
- Rally cannot compile library `main` for a deeper reason than the sample tests: Rally's own scripts use the save v1 API (`Savable`, `SaveCategory`, `SaveScope`) and `main` has save v2. After the sample-test fix the library adds 0 errors in Rally and Rally's own code adds 18. Keep the clone on the `game-management-rework` tip.
- After a Lab player build Unity writes `ProjectSettings.asset` a few seconds late: the file can still list the debugger assets while the Editor already has them removed. Save (`editor save_all`) and look again before calling it a leak. `unity command build run --options '["Development"]' --output-path <folder outside the repo> --confirm`, poll `build status`.
- `InputDeviceTracker.LastUsedDevice` is a static that survives into the next Play session (domain reload off). After a keyboard Play script the Sample 01 flow test can fail on the first cursor (`None/visible` instead of `Locked/hidden`); `EditorUtility.RequestScriptReload()` then a rerun passes. Do not read it as a cursor regression.
- A focus loop (`focus_unity_project.ps1` every few seconds) during a key run pulls the main window forward and makes `Application.isFocused` False mid-run. Focus once right before the run, then wait.
- Real Esc in Play (13-1bB2a): the Claude app and the stranger Editor take the foreground every few seconds, so `Application.isFocused` flips to False. Fix inside the ONE script: before each key press, loop until `Application.isFocused` is True (Alt tap, `SetForegroundWindow(own main window)`, `GameView.Focus()` every 30 frames), then press. Working script: `Tools/EscProof.cs.txt` (copy to a .cs outside Assets, `script run --entry EscProof.Run --args '[false]'`).
- Setup window still (13-1bB2a): Tools/SetupStill.cs.txt opens the window on the last page and grabs it; Show(width,height) then Grab("C:/abs/path.png") with a Windows-style path, Editor must be focused.
- **Stills must be sharp (2x).** This Editor draws at 1x and Preferences > UI Scaling needs a restart and changes nothing visible, so after `EditorProbe.Open` call `EditorProbe.ScaleUp <type> <w> <h> 2` (it draws the window at 2x and sizes it to 2x pixels), then `Grab`, then `Unscale`. The screen is 1920x1080: keep height at about 500 for 2x, and use factor 1.6 for a 1200 wide window (2400 px does not fit). Close other floating windows first (`CloseWin OnboardingWindow`). `Open`/`Grab` take the window's short type name.
- **Quitting the Editor can crash 7000.0.0a16.** `unity command editor quit` (pipeline EditorQuit) can crash at CoreCLR cleanup and open the Unity Bug Reporter; nothing is lost. Close the bug reporter (never send), reopen with `unity open .`. Prefer a script reload or `Assets/Refresh` to quitting.
- A Lab Settings compile + EditMode/PlayMode run (07 checker C) set the Lab's `QualitySettings.asset` quality level 1 `antiAliasing` 4 to 0, undoing the owner's change. Hash it before; restore with `unity command eval` (`QualitySettings.antiAliasing = 4` at level 1, `AssetDatabase.SaveAssets()`), not by editing the file.
