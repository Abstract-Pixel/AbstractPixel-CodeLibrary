# 28 + 29 check report (2026-12-10)

Editor: GmStrangerTest, Unity 6000.7.0f1 (6.7 LTS). Both stranger-test clones fast-forwarded to library HEAD first
(GmStrangerTest's copied-in files stashed as "28-29 check: copied-in 29 files").

## Rows

| Row | Kind | Result | Evidence |
|---|---|---|---|
| 29 Onboarding + Documentation + scene doc tests | TEST | PASS 13/13, 116/116, 32/32 (after my fixes) | `tests3.txt` |
| 29 SceneManagement.Editor.Tests | TEST | 570/571; the 1 failure is the known Addressables-settings one ticket 28 logged | console message in this report |
| 29 SceneManagement.Tests.Editor | TEST | PASS 229/229 | `tests2.txt` |
| 29 Lint (lint_gm --module SceneManagement --since ab6a278d) | lint | New 29 code: only `SceneSetDraftCard` 50-line method (fixed) and 5-param SceneList (left: module style). Rest is old module style (PascalCase consts, big old files, asmdef allowlist is GM-only) | run output |
| 29 First-time setup, played for real | PLAY | PASS: scene settings moved aside, window opened from the menu, Start, Next x2, Skip, Next x3, Set up made `Assets/SceneSystem` (settings, Default Scene Set, Managers, Loading Scene, Fade), All set, Finish closed it. Test project put back after (asset, build list, preloaded list) | `stills/dark-*.png` |
| 29 Welcome / step / All set, dark + light | LOOK | PASS dark. Light: accent fine, but see BUG-1 | `stills/dark-*.png`, `stills/light-*.png` |
| 29 Selected choice card uses the accent | LOOK | PASS (fixed here) | `stills/dark-step3.png`, `light-step3.png` |
| 29 Guide image of the setup window | LOOK | PASS (retaken at Scene Sets, now `scene-system-setup@2x.png`, marks moved) | `stills/guide-scene-sets.png` |
| 28 Build claims | BUILD spot-check | PASS: `Builds/T28` report says `development=False`, 1 warning (FSR4 not on this device, Unity's), no Samples/Editor/Tests DLLs in Managed. Not rebuilt | `GmStrangerTest/Builds/T28/build-report.txt` |
| 28 No suppressed warnings | grep | PASS: no `#pragma warning`, `NoWarn`, `SuppressMessage`, `.rsp` added since ab6a278d. The two CS0414 fixes move Editor-only fields inside `#if UNITY_EDITOR` (real fix) | diff |
| Code quality (28+29 diff) | review | PASS: plain names, no var, one type per file, files under 400 lines, no dead code, old SceneSystemSetupView fully gone, pages reuse the shared onboarding base (no fourth copy) | this report |

## Found and fixed here
1. Selected choice cards were the shared blue: `EditorUI.ChoiceCard` gets an overload with the selected colour; scene pages use it through `SceneOnboardingPage.Choice`.
2. All set said "Scene picker" twice (title and row label): new `ScenePickerToolbarHint.ButtonOrHint()`, used on All set; `Row()` unchanged for the settings page.
3. `SceneSetDraftCard.Create` was 50 lines: name row moved to `AddName`.
4. Doc test `EveryOpenCallUsesATopicConstant` failed on the builder's `LearnMore(Topic)`: now a local `topic` (the test's pass-through rule); every page's Topic is a constant.
5. Guide image showed the old window: retaken, marks updated.

## Bug list
- **BUG-1 (OPEN, shared, not 29 only):** light Editor theme: the steps rail shows white text on pale grey, and the logo and pill look faded. Comes from the shared onboarding shell styles (Save copy). Steps: switch Editor to Light, open Set Up Scene System. Expected readable rail; actual near-white on light grey. Check Save, GM, Settings windows too; fix in the shared USS with a light-theme rule. Rows to rerun: light stills.

VERDICT: PASS (BUG-1 is shared styling, logged for its own ticket)
