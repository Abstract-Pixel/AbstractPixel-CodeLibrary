# 23 Final audit: results (first pass, 2026-12-07)

Auditor: Opus session started by the orchestrator. Lab Editor (Unity 7 alpha), library at 427f9ce5.
Note: another session was editing Game Management in the same library folder during this audit. Its half-done edit
once broke the compile (`GameManagementDocsModule.cs(34,67): CS0122 'GameManagementBranding' is inaccessible`), which
blocked Play mode until it finished. Not a Settings finding, but two sessions should not share one Editor.

## Rows

| # | Item | Result | Evidence |
|---|---|---|---|
| 1 | Settings EditMode tests (Lab) | PASS except row 2 | 387 of 388 passed (`test run --filter Settings`) |
| 2 | Sample 01 scene uses only library assets | **FAIL** | see Batch A |
| 3 | API type header shows `BaseSetting<T>` (owner's still showed ``BaseSetting`1``) | PASS | `DocsDeclarations.ReadableName(BaseSetting<>)` returns `BaseSetting<TValue>` (fix 427f9ce5). The owner's still predates the reload: close and reopen the docs window. |
| 4 | `api/Changed.md` has a header and its example | PASS | page renders header + example (owner still 1); example compiles |
| 5 | Every docs code block compiles | PASS | 24 of 24 blocks compiled with `script eval --dry-run` (checked the tool does report errors on a bad block) |
| 6 | Every docs page link and glossary hover target exists | PASS | all relative `.md` links resolve; every `term:` word is in GLOSSARY.md |
| 7 | Sample 01 starts in Play mode | PASS | `01-sample-play.png` (cube, floor, Settings button) |
| 8 | Sample 01 console is clean in Play mode | **FAIL** | see Batch B |
| 9 | Quiet scene-system start-up log | **FAIL** | it is a Warning, not a quiet Log: `[Scene system] Start-up: 'Settings Menu' is in no scene group, so start-up opens it in a temporary scene group…` (Batch B) |

## Not run in this pass (honest list)
Still to do, by hand, in a pass with the Editor to itself:
- Settings Page (filters, columns, presets, + Add Setting, drag, Undo), wizard from scratch, toolbar greyed, Make a Copy, Fill Rows, "Fix navigation", tooltips, Tools menu.
- Every built-in Setting through mouse, keyboard and controller, Back, kept after restart.
- Narrow and wide stills of every tool.
- Unity 6.7 b11 (SettingsStrangerTest): compile, tests, DLSS/FSR/STP; builds for resolution, STP reason in release, volume heard.
- Carried-in rows: `[Serializable]` picker message, Camera Shake without Cinemachine, "Add Ultra" gone.
- Buyer-view walk of BUYER-VIEW.md questions 1–11.

## Fix batches

### Batch A: Sample 01 scene points outside the library
- How to see it: Test Runner, EditMode, run `LibrarySamplesReferenceOnlyTheLibraryTests`.
- Expected: `Modules/Settings/Samples/01 Settings Menu/Scenes/Settings Menu.unity` references only library assets and Unity built-ins.
- Happened: it references `Packages/com.unity.render-pipelines.universal/Runtime/Materials/Lit.mat` (31321ba1…),
  `Packages/com.unity.ugui/Package Resources/Fonts & Materials/DefaultFont.asset` (40a9ed5c…), and a missing asset
  `8f586378b4e144a9851e7b34d9b748ee` ("not in this project"). Swap to the library's sample material and a library font.
- Same test also fails for SaveSystem samples 01–03 (URP camera/light data, Lit.mat, missing 22e4b77e…): not Settings, pass to the Save System owner.

### Batch B: Sample 01 Play-mode warnings
1. Open the Sample 01 scene, press Play, read the Console.
2. Expected: no warnings.
3. Happened: three warnings.
   - `Exposed name does not exist: Music` (Unity) and `[Settings] 'MusicVolumeSetting' could not set the parameter 'Music' on the Audio Mixer 'BroAudioMixer'…`: the Music slider changes nothing in a project with BroAudio whose mixer has no exposed `Music`. Either expose it in setup (wizard button) or have the sample skip the Music row quietly; one warning at most, not two.
   - The scene-system start-up line is a Warning; the carried-in row wants it quiet (a Log, or none) when a sample is opened on its own.
