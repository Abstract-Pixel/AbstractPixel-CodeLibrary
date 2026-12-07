# 23 Final audit: results (2026-12-07)

Auditor: Opus session started by the orchestrator. Library main at 5dacc8ab / 772d2d64.
Editors: Lab (Unity 7 alpha), GmStrangerTest and SettingsStrangerTest (Unity 6.7 b11, RTX 5070 Ti).
Both 6.7 projects' library clones were fast-forwarded to library main for this audit. SettingsStrangerTest also got
`com.unity.test-framework` + `testables` in its manifest so the tests could run there (backup of the old manifest and
Assets in the session scratchpad).

## Rows

| # | Item | Result | Evidence |
|---|---|---|---|
| 1 | Settings EditMode tests, Unity 7 (Lab) | PASS except row 2 | 387 of 388 passed |
| 1b | Settings EditMode tests, Unity 6.7 (SettingsStrangerTest) | PASS | 257 passed, 0 failed |
| 1c | Compile on 6.7: no Settings errors or warnings | PASS | console after recompile: only Game Management / Save System / Scene samples warnings |
| 2 | Sample 01 scene uses only library assets | **FAIL** | Batch A |
| 3 | API type header shows `BaseSetting<TValue>` | PASS | `07-docs-wide.png`. The owner's still with ``BaseSetting`1`` was from before the reload |
| 4 | `api/Changed.md` header and example | PASS | example compiles |
| 5 | Every docs code block compiles | PASS | 24 of 24 with `script eval --dry-run` (a broken test block is caught) |
| 6 | Docs links and glossary hover targets | PASS | every relative `.md` link resolves, every `term:` is in GLOSSARY.md |
| 7 | Docs window look, wide and narrow | **FAIL** | Batch C: `06-docs-narrow.png`, `07-docs-wide.png` |
| 8 | Settings Page look, wide and narrow | **FAIL** | Batch C: `02-page-narrow.png`, `03-page-wide.png` |
| 9 | Sample 01 starts in Play mode | PASS | `01-sample-play.png` |
| 10 | Sample 01 console in Play mode | **FAIL** | Batch B (Lab: Music mixer warnings twice) |
| 11 | Scene-system start-up log is quiet | PASS | quiet in a fresh 6.7 project. The Lab warning comes from the Lab's own preference "Open a scene in no group with the default scene set" |
| 12 | Wizard from scratch (6.7, Registry, menu and Rows deleted first) | PASS, with one buyer-view FAIL | all 6 steps run, no console warnings. Last page: Batch D |
| 13 | Carried in: wizard Next fills Rows | PASS | pressed Next without "Fill Rows": the prefab has 31 Rows after (`[ResolutionSetting]` … `[Header Controller]`) |
| 14 | Carried in: Camera Shake without Cinemachine | PASS | exactly one warning, clear fix named, in Editor and in the release build's Player.log |
| 15 | Values kept after a restart | PASS | FOV 77, Master 0.3, Upscaler STP set, Play stopped and started: same values |
| 16 | 6.7 upscaler list on RTX 5070 Ti | PASS | Off, FSR 1, STP, FSR 2, FSR 3, DLSS 4 (FSR 4 dropped) |
| 17 | 6.7 each upscaler really runs | PASS | URP `activeUpscalerName` after each pick: Auto, FSR 1.0, STP, FSR 2, FSR 3, DLSS 4. MSAA goes 4 → 1 for every temporal one. `08-upscaler-5.png` (DLSS) |
| 18 | 6.7 DLSS survives Graphics Preset Low/Medium/High/Ultra | PASS | DLSS 4 active after every preset |
| 19 | Graphics Preset names | **FAIL** | Batch E: "Meduim" |
| 20 | Carried in: STP in a release build | **FAIL** | Batch F |
| 21 | 6.7 FSR 4 on NVIDIA warning | **FAIL** (small) | Batch B: `FSR4 is not available on this device.` twice in Play |
| 22 | Menu look in Play (6.7) | **FAIL** | Batch G: `09-menu-open-67.png` |
| 23 | Controller can open Sample 01 menu | **FAIL** | Batch G: nothing is selected at start, `EventSystem.firstSelectedGameObject` is null |
| 24 | Mouse, keyboard, controller on every row; Back everywhere | BLOCKED | Windows would not bring the 6.7 Editor to the front, so Unity ignores virtual keyboard events and half the virtual pad presses. My probe was unreliable, so these are not product findings. Needs a person or a focused Editor |
| 25 | Resolution change in a build | BLOCKED | release build ran windowed 1280x720, but nothing can drive its menu without real input |
| 26 | Volume heard with a real sound | BLOCKED | owner only (needs ears) |
| 27 | Slider drag feel | BLOCKED | owner only |
| 28 | Carried in: toolbar button greyed; `[Serializable]` message from the "+ Add Setting" picker; "Add Ultra" gone after pressing | NOT RUN | the toolbar and the picker's popup can't be grabbed with the Unity-only capture, and Add Ultra needs a project without Ultra (both 6.7 projects already have it) |
| 29 | Settings Page interactions (filters, drag, Undo, presets, Fix navigation, Make a Copy) and Tools menu items | NOT RUN | ran out of safe automation for them; a person should click them |
| 30 | Buyer-view walk, questions 1-11 | PARTIAL | the contents order matches BUYER-VIEW.md (Quick start, Which Settings, Make it yours, Use it from code, Players and input, Saving, Graphics, Troubleshooting, API). Wizard ending: Batch D |

Editor note: the first capture of the Inspector froze the Lab Editor. I closed and reopened it. No data was lost.

## Fix batches

### Batch A: Sample 01 scene points outside the library
- How to see it: Test Runner, EditMode, run `LibrarySamplesReferenceOnlyTheLibraryTests`.
- Expected: `Modules/Settings/Samples/01 Settings Menu/Scenes/Settings Menu.unity` uses only library assets and Unity built-ins.
- Happened: it uses URP `Lit.mat` (31321ba1…), uGUI `DefaultFont.asset` (40a9ed5c…) and a missing asset `8f586378b4e144a9851e7b34d9b748ee`.
- Same test also fails for Save System samples 01-03. Not Settings: pass it to the Save System owner.

### Batch B: console warnings while playing
1. Lab, open Sample 01, press Play. `Exposed name does not exist: Music` (Unity) and `[Settings] 'MusicVolumeSetting' could not set the parameter 'Music' on the Audio Mixer 'BroAudioMixer'…`. The Music slider does nothing when BroAudio's mixer has no exposed `Music`. Expected: setup exposes it, or one warning at most.
2. GmStrangerTest (6.7, NVIDIA), Play: `FSR4 is not available on this device.` appears twice. FSR 4 is already dropped from the list, so the player loses nothing. Expected: no warning, if Unity's check can be avoided.

### Batch C: Editor window look
1. Docs window, `api/BaseSetting`, 1400 wide: "On this page" lists Properties, Methods, Events twice (5-7 and 8-10) with no hint that the second set is inherited.
2. Docs window: the contents tree cuts long names at every width ("Quick start: a working menu in", "Camera sensitivity and inversi", "ScreenModeSetting (display m").
3. Docs window at 600 wide: the Namespace / Assembly / File values sit in a narrow right column after a big gap and break mid-word ("BaseSetting.c / s").
4. Settings Page at 700 wide: Setting names shrink to 4 letters ("Grap…", "Lighti…") while "Needs in a scene" keeps its room. The name column should shrink last.

### Batch D: wizard ending (buyer view)
- Expected (BUYER-VIEW.md): onboarding ends with "press Play" and links to the catalog and "Make it yours".
- Happened: step 6 says to put the menu under a Canvas. It has only "Open the Settings Page", no Play step and no catalog or "Make it yours" link.

### Batch E: "Meduim"
- `SettingsRegistryTemplate.asset` lines 612 and 1288: the Graphics Preset tier name is "Meduim". Players see it in the Graphics Preset list. Check first whether the tier name is also a save key.

### Batch F: STP in a release build (carried in from 21)
1. In a 6.7 project, pick Upscaler STP in the Editor (it runs there).
2. Make a release (not Development) Windows build and run it.
3. Player.log: `[Settings] The saved Upscaler 'unity.stp' cannot run on this machine, so the Upscaler is Off.`
- The player is told nothing, and the machine (RTX 5070 Ti) runs STP in the Editor. Expected: STP works in the build (shaders kept), or the menu row says why it is unavailable.

### Batch G: Sample 01 menu in Play (6.7, 1280x800)
1. Nothing is selected at start, so a controller-only player can't press "Settings". Expected: the Settings button is selected at start.
2. With the menu open, the start screen's "Settings" button still shows at the bottom beside "Back", and the scene shows through behind the list. Expected: the start button hidden while the menu is open.
3. "Monitor Display Output: Display 0" (players count from 1); "Game Brightness -1%" reads oddly. Both small.

## Builder fixes: F
- **Cause:** URP's `STPResourceStripper` drops STP's shaders when no URP asset in the build lists `unity.stp` in its upscaler priority list. The test project's assets list only `unity.auto`.
- **Fix (6.7 and later):** new `Editor/Build/KeepStpInBuild.cs`. Only when the preloaded Registry has the Upscaler Setting, it adds `unity.stp` at the END of each URP asset's priority list during the build. Auto stays first, so the default upscaler doesn't change. After the build, even a failed one, it removes STP again and saves, so the files end byte-for-byte unchanged (checked with md5). The type the stripper uses is internal, so I couldn't add our own stripper.
- **Proof:** a release (not Development) Windows build of SettingsStrangerTest on 6000.7.0b11 and the RTX 5070 Ti. A temporary probe, since deleted, picked STP through `SettingsActions.Set`. It wrote: `choices: off, amd.fsr1, unity.stp` and `picked: unity.stp ; URP runs: Spatial-Temporal Post-Processing`. No "cannot run" line, no errors. The fix also compiles clean in the Lab (Unity 7).
- **Decided, owner asleep:**
  - On Unity 6.3 nothing changes. The whole file sits behind `#if UNITY_6000_7_OR_NEWER`, so it compiles empty there. On 6.3, the only way to keep STP's shaders is to set the asset's Upscaling Filter to STP, and that would change the game's default look.
  - On 6.3, STP still leaves the list when no asset picks it, and the docs say so.
- **Docs:** `catalog/upscaler.md` and `guide/upscaler.md` updated.
- **Not proven:** a real 6.3 compile. The guard makes it an empty file there.

## Builder fixes (2026-12-07, Sonnet builder, Lab Editor Unity 7)

Commits: A+E `ab0eb6cc`, C+D `a9106c64`, B `f02b4a86`, G `47ca21fe`. Batch F was left to another session. Nothing pushed.
Settings tests in the Lab after the fixes: 387 passed. The 2 failures are Game Management tests
(`OnboardingBuilderTests.Find_PrefersTheProjectsSettingsOverAPackageSample`, `OnboardingMenuButtonTests.SettingsMenu_BackLeavesSettings`),
which read the Lab's own GM assets. Not touched by these fixes.

| Batch | Result | What was done and how it was checked |
|---|---|---|
| A | PASS (Settings sample) | Scene uses the library's Sample Default material; the uGUI font references and the missing font are gone (the Text uses TMP's default). `LibrarySamplesReferenceOnlyTheLibraryTests`: the Settings Menu scene passes. The Save System samples 01-08 still fail the same test: not Settings, for the Save System owner. |
| B1 | PASS | Lab, Sample 01, Play: console has no Music mixer warning (only the Lab's own scene-system warning, row 11). A mixer that fails once is now skipped, so Unity cannot repeat its error. |
| B2 | NOT RUN here | Needs the NVIDIA 6.7 project. Code: each upscaler is asked once if the device supports it (`UrpUpscaler`), so Unity's `FSR4 is not available` shows at most once, not twice. Decision: Unity's own log cannot be turned off, so one line is the floor. |
| C1 | PASS | `b-docs-wide.png`: second and third member blocks are named ("Properties: ISettingBackend"). |
| C2 | PARTIAL | `b-docs-narrow.png`: long titles wrap (Quick start, ScreenModeSetting). "Camera sensitivity and inversion" still shows cut at 600 wide. Left as is. |
| C3 | PASS | `b-docs-narrow.png`: Namespace/Assembly/File drop under their label and break at slashes. |
| C4 | PASS | `b-page-narrow.png` at 700: Setting names stay readable ("Lighting Quality"); other columns shrink first. |
| D | PASS by code, not seen | Step 6 now says press Play and has "See every Setting" and "Make it yours" buttons; step 5 says the prefab brings its own Canvas. Onboarding tests pass. I did not open the wizard window to look at it. |
| E | PASS | Tier is "Medium". The name is the save key, so a saved "Meduim" is read as Medium (new test `OldMeduimSaveReadsMedium`, passes). |
| G1 | PASS | Play: `EventSystem.currentSelectedGameObject` is "Settings Button" at start. |
| G2 | PASS | `b-menu-open.png`: start button hidden while the menu is open. Real Esc through the Input System closed it: button shown and selected again. The scene still shows through behind the list: the menu has no backdrop of its own, left as is. |
| G3 | PASS | `b-menu-open.png`: "Display 1", "Game Brightness 0%" (display range is now -100..100 percent of the range; the stored value is still -2..2 EV). |

## Checker (2026-12-08, Opus, Lab Editor Unity 7 + GmStrangerTest 6.7 + Rally 6.3)

Checked commits ab0eb6cc, a9106c64, f02b4a86, 47ca21fe, cc26a2bd. Stills: `checker-stills/`.
Checker fix commit `418de687`: shorter test name (lint), and `NoAutoStaticsCleanup` on `UrpUpscaler` and `KeepStpInBuild`
(6.7 gave two UAL warnings for their statics; gone after the fix, checked in GmStrangerTest).

| Row | Result | Evidence |
|---|---|---|
| State: tests | PASS | Settings EditMode: 258 passed. |
| State: lint (`--since 1c06dd45 --module Settings`) | PASS | 0 errors, 1 warning (left as is). |
| 1, 2 (Sample 01 uses only library assets) | PASS for Settings | The Save System samples 01-08 still fail the same test: Save System owner. |
| B1 mixer error not repeated | PASS | Lab Play: no Music mixer error. |
| B2 FSR 4 message (NVIDIA, 6.7) | PASS, small | Asked once per upscaler. One line is left in the log; two Unity warnings exist and one is Unity's own. |
| C1, C3, C4 docs and page look | PASS | `docs-600-fixed.png` and the page at narrow width. |
| C2 docs tree row "Camera sensitivity and inversi" | FAIL (small) | Still cut at 600 wide. Two style tweaks had no effect and were reverted. Cause not found. Cosmetic. |
| D wizard last page | PASS (seen) | `wizard-1..6.png`: Press Play text and both buttons show. |
| E Medium spelling | PASS | Old "Meduim" save loads as Medium (test renamed, see above). |
| G1, G2, G3 sample menu | PASS in the Lab | Opened with the button's own click handler: real mouse/keys were blocked because the owner's fullscreen browser stayed on top. Real Esc was proven by the builder. |
| F / row 20 STP kept in a release build | PASS by builder proof + compile | Release build proof is the builder's. Rally (6.3) compiled with no Settings error or warning; the file is empty there. 6.7 compiles with no new warning. |
| Readability review of the five diffs | PASS | No `var`, no one-line `if`, comments say why, one idea per method. |

Side effects I caused and cleaned: running the wizard with Next really creates assets. I deleted them and restored the project settings. Rally and GmStrangerTest library clones are back on their old commits. Nothing committed in Rally.

VERDICT: FAIL (one small cosmetic row open: docs tree row C2). Not pushed, because a row is open.
