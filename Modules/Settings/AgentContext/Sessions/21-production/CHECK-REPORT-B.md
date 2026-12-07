# Checker B: upscalers on Unity 6.7 b11 (ticket 21, section 7)

Machine: RTX 5070 Ti (NVIDIA, so DLSS yes, FSR 4 no). Project GmStrangerTest, Unity 6000.7.0b11, URP 17.7.
Library: builder ae50c3a4, plus my two commits 4a66b779 and 747b78a7 (both on library main).
Tests used a temporary script in the project (deleted after) that calls the real Settings (`SettingsActions.Set`), plus Unity's own list. Menu clicks were not used: the dropdown reads the same Setting.

| # | Row | Result | Evidence |
|---|-----|--------|----------|
| 1 | Dropdown follows Unity's list, names right | PASS (after fix) | Unity lists amd.fsr1, unity.stp, amd.fsr2/3/4, nvidia.dlss4 (+auto/bilinear/point, not offered by design). Names FSR 1/2/3, STP, DLSS 4 are correct. The names and the order are fixed in `UpscalerChoices`; only which ones show comes from Unity. A new Unity id would be dropped until the library adds it (note, not a bug). |
| 2 | Each pick changes the frame, Unity reports it, Quality and Render Scale follow, MSAA off while temporal | PASS | Editor: all 6 picks report the right `activeUpscalerName`. Render scale 1 (Off) then 0.67. Build: stills `stills-B/build-crops-off-fsr1-fsr2-fsr3-dlss.png` (5 different files, jagged edge with Off, soft with the others). MSAA 4x then DLSS gives msaa 1; FSR 1 (spatial) keeps 4 (build log `player-cycle.log`). Editor stills of FSR 1 and STP are byte-identical, and FSR 2/3/DLSS too: a single Editor capture is not enough to tell them apart. The build stills are all different. |
| 3 | Hardware that cannot run an upscaler: hidden | FAIL then fixed, PASS | Before: FSR 4 was offered on this NVIDIA card. Picking it was accepted and logged "Temporal upscaler FSR 4 returned null context" every frame (572 warnings in about 20 s), with no upscaling. Fix 4a66b779: ask Unity (`isSupportedOnDevice`) and hide the ones that say no. Menu is now Off, FSR 1, STP, FSR 2, FSR 3, DLSS 4 in the Editor. |
| 3b | STP in a release build | NOTE | The build's menu has no STP: Unity strips STP shaders when no URP asset picks STP (existing rule, `StpCanRun`). It is hidden with no reason shown to the player. Not new, but the player never sees why. |
| 4a | Choice kept after quit and relaunch | PASS | Build: pick DLSS, quit, relaunch: `startup selected=nvidia.dlss4`, active DLSS (`player-cycle.log` and pick/persist logs). |
| 4b | Presets Low/Medium/High/Ultra/Custom set the upscaler as the table says | FAIL then fixed, PASS | Table: best upscaler for the card (DLSS here) with Performance/Balanced/Quality/Native. Values were right (0.5/0.58/0.67/1) but after Low and Medium, `activeUpscalerName` was empty: URP made a new pipeline that lost the upscaler, so the frame had no upscaling while the Setting said DLSS. In the Editor the same bug left MSAA 4 with DLSS selected. Fix 747b78a7: re-apply on the next frame when the name is empty (new `ApplyAgainIfLost`). After: all 5 presets active, msaa 1, in the Editor (7 preset switches) and in the build (`player-presets.log`). Hand-picking FSR 1 afterwards makes the preset Custom, as expected. |
| 5 | No errors in Player.log, Editor console clean | PASS with a note | Player.log: 0 error or exception lines in all 5 runs. Editor errors: 0. One new warning "FSR4 is not available on this device" comes from checking support (making an FSR 4 object), once per Play. Unity makes the same object itself, so it is a second copy of its own warning. |
| 6 | Unity 6.3 still compiles | PASS | Rally (6000.3.15f1) on library main b67ceb7e (has both of my fixes): recompile finished, 0 errors, 0 warnings from `Modules/Settings` code. Every 6.7 upscaler API is under `#if UNITY_6000_7_OR_NEWER`; none reached without the guard. Rally has only its old unrelated warnings (e.g. `HierarchySavedBadge.cs:95`, Atlas Terrain). Rally's library clone is left on b67ceb7e, its stash kept. `UpscalerRegistry` also exists in Unity 7 a16 (Lab not recompiled by me). |

## Not done
- No real mouse clicks on the dropdown in the build (script picks, same Setting).
- FSR 4 / MetalFX on supported hardware not testable here.
- Library EditMode tests not run by me after my two edits (no logic changes to `UpscalerChoices`).

## Left for the owner
- Typo in the Settings Registry Template and the project's registry: preset name "Meduim" (shown in the Graphics Preset list). One word to fix in `SettingsRegistryTemplate.asset`.

VERDICT: PASS (two bugs found and fixed; 6.3 compile checked in Rally)
