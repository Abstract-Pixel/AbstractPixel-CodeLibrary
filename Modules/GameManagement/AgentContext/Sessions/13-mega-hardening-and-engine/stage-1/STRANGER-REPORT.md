# Stranger test report: Game Management (PARTIAL)

Two sessions worked on this (a first session, then a Haiku helper). The helper hit its token limit and the tool refused report files for it, so this file was assembled from both. Most of the game was NOT played. Library commit 039cc58. Unity 6000.7.0b4 (6.7 beta).

## 1. Outcome
| # | Rule | Result | Why |
|---|---|---|---|
| 1 | Start screen with Play and Settings | PASS (wording notes) | Top state = Main Menu, text visible in Stills/01_start_screen.png. The button says "Start", not "Play". Title is the placeholder "Game Name". Start led to Play (cursor locked and hidden, counter visible). |
| 2 | 8 coins -> Win screen with Retry, Main Menu | NOT TESTED | Only 7 of 8 coins reached. |
| 3 | Fall off -> Game Over with Retry, Main Menu | NOT TESTED | Not reached in a controlled way. |
| 4 | Esc / gamepad Start pauses; Resume, Settings, Main Menu; time stops | FAIL | Esc did nothing in Play. Cause 1: the saved scene had no action on the pause key (fixed). Cause 2: Editor not focused, so keyboard events were dropped (not solved). Gamepad Start not tested. |
| 5 | Settings from start and pause, Back returns | NOT TESTED | |
| 6 | Retry restarts, Main Menu returns to start | NOT TESTED | |

## 2. Difficulties
| Id | Step | Expected | Happened | Got past it | Severity | What would help |
|---|---|---|---|---|---|---|
| D01 | Install | README lists needed packages | README says only "Needs the Input System". Project failed to compile: `LaunchSceneReleaseReceiver` not found (CS0234, a SceneManagement editor help file). Needed the Timeline package; also added Addressables and BroAudio from the Lab manifest (not proven needed) | Read a SceneManagement asmdef (NOT allowed) to find Timeline | blocked, then slowed (~40 min) | README line listing every package the whole library needs to compile. The help editor should not break compile when Timeline is missing |
| D02 | Install | New 6.7 project compiles | `unity projects create` added com.unity.pipeline 1.0.1. With it Unity's own URP core 17.7.0 fails (CliArg / CliCommand not found: its CLI asmdef lacks a reference to Unity.Pipeline.Attributes). Not a library bug | Embedded a copy of URP core in Packages/ with that one reference added | slowed (~30 min) | Unity 6.7.0b4 note only |
| D03 | Install | Local package is read-only | Unity wrote many .meta files into the submodule (git shows untracked .meta files and one deleted tracked .meta) | ignored | confusing | README line about it |
| D04 | Setup window, step 5 | Help text | The Input source dropdown (None) has no explanation of None / Project-wide / Chosen asset | left None | confusing | One sentence under the dropdown |
| D05 | Setup window, last page | Lists what is still mine | Says "Nothing left", but the pause key, putting the menus in a scene and a scene start requester are still mine | did by hand | confusing | Final page should list the manual steps |
| D06 | Menus | Text shows | Menus use TextMesh Pro. TMP Essential Resources were not imported, so text did not show, then still missing until the scene was reloaded | Imported by script (a shortcut) and reloaded | slowed | README line: import TMP Essentials once |
| D07 | Setup window, step 4 | Easy to tell menus apart | The two "Include a Settings screen" toggles look the same | n/a | minor | |
| D08 | Setup result | Ranks explained | Catalog made: Game Win > Game Over > Settings > Pause > Play > Main Menu (Main Menu lowest; Main Menu time scale 1; Play cursor LockedHidden). Not explained | accepted | confusing | Say why |
| D09 | Tools | 6 states found | `t:StateSO` finds each state twice | | confusing | |
| D10 | Pause key | README says how | InputToggleRequester needs an InputActionReference. README does not say how to make one. A reference stored inside a hand-written .inputactions file came back null | Standalone PauseReference.asset made with InputActionReference.Create | slowed | README steps for the pause key |
| D11 | Scene | Pause key wired | Console: `[Game management] 'PauseKey' has no input action, so it never sends a request...` The saved scene had no action | Assigned PauseReference.asset in Edit mode, saved | blocked, fixed | README: the Action field must be set |
| D12 | Testing | Queued key events reach Play | With the Editor not focused, Input System drops key events (escapeKey.isPressed stayed false). `unity command editor focus` and SetForegroundWindow did not help | unsolved | blocked (testing only) | Test harness note, not library |
| D13-15 | CLI | Skill flags | `capture game_view --save_path` should be `--output-path`; `set_auto_tick --enable` should be `--enabled`; `script run --dry_run` should be `--dry-run` | fixed | slowed, short | Not library |
| D17 | Menus | Play button, game title | Start button says "Start"; title says "Game Name" | | confusing | Setup window should ask for the title and button names |
| D18-20 | Play | Quiet console | Each Play logs Scene system, BroAudio and SaveSystem warnings although this game does not use them | | confusing | Do not warn when a module is unused |
| D21 | Play | First button click works | First click after entering Play said "NO ACTIVE BUTTON NAMED Start Game Button"; later clicks worked | | confusing | Unexplained |
| D22 | Play | Game Over when ball leaves platform | Ball reached x 6.9, counter 7/8; then ball was back at start, coins 8/8, Top = Play, no Game Over seen. Possible bug in my LevelController or a state change; NOT investigated | open | confusing | Open the Game State Debugger |

## 3. Wrong guesses about the API
- Guessed my own level reset wired from buttons; the menus only enter / leave states, so LevelController watches `GameStates.Top`.
- Wanted `TransitionRecord` fields from `GameStates.Changed`; the README does not describe them (file read was blocked).
- Assumed the scene's pause key already had its action (it did not).
- Assumed `unity command editor focus` would let key events through (it does not).

## 4. Messages I did not understand
- `[Scene system] Start-up: no scene system settings asset was found, so start-up did nothing. Create one on the Scene System page (Project Settings > Abstract Pixel > Scene System).`
- `[BroAudio] Initialize failed, please check SoundManager.prefab in your Resources folder!`
- `[SaveSystem] No save system config named 'SaveSystemConfig' was found in a Resources folder, so saving is off and every save system call does nothing. Create one with Tools > External Project Tools > Save System > Create Config.`
- `Prefab instance problem ... Missing Prefab with guid 27c95c219a3d846429ccf64e330e6fe0` (Settings module prefabs, first open).
- `Serialized file "Assets/TextMesh Pro/Fonts/LiberationSans.ttf.meta" contains a TrueTypeFontImporter object at version 2, below the supported minimum (4).`

## 5. Library files opened
Allowed: Game Management README.md and GLOSSARY.md; Runtime/Configuration/StateSO.cs; Machine/Settings/GameManagementSettings.cs and GameStateCatalog.cs; Machine/Effects/StateEffectSettings.cs, GameCursorMode.cs, StateEffectSource.cs; Requesters/SceneStartRequester.cs, StateButtonRequester.cs, InputToggleRequester.cs, Shared/StateRequesterBase.cs, StateRequestKind.cs; Reactors/StateMenuReactor.cs and HudToggleReactor.cs; Machine/GameStates.cs; Unity/Input/InputSourceKind.cs. Also the Lab manifest.json (allowed because the README gave no package list).
NOT allowed: Modules/SceneManagement/SceneScreens/Runtime/AbstractPixel.SceneManagement.SceneScreens.asmdef; Modules/SceneManagement/Editor/Documentation/HelpEditors/LaunchSceneReleaseReceiverHelpEditor.cs (head); a file listing of SceneManagement/SceneScreens/Runtime/LaunchScene/. The library root CLAUDE.md was shown automatically after the README. A read of Machine/Journal/TransitionRecord.cs was blocked and not done.

## 6. What I did not finish
- Rules 2, 3, 5, 6 and the pause rule (Resume, Settings, Main Menu, gamepad Start).
- Pausing through the Pause state asset (Input Maps effect and the settings Input Source). Never tried; still unknown whether input maps on a state can enter that state. The README should say.
- Settings over Main Menu and over Pause; Game Over / Win / Retry; HUD per screen; both debuggers (F8 and the window).
- Screenshots: only Stills/01_start_screen.png.
- D22 not investigated.
- Shortcuts I took: TMP Essentials imported by script; scene built and wired by editor scripts (not by hand in the Inspector). A first builder-script attempt was discarded into Discarded_ShortcutAttempt/.

## 7. Version, tokens, time
Unity 6000.7.0b4. Roughly 250k+ tokens across both sessions (the helper about 155k). Time not measured.
