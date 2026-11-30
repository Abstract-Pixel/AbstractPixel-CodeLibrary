# Stage 3 checks (builder 1, batch 1)

| Row | Check | Result | Evidence |
|---|---|---|---|
| 1 | 12a: six pages at 760x900 before vs after, pixel diff | PASS all 6 IDENTICAL | `stills/before`, `stills/after`, `tools/pixdiff.ps1` |
| 2 | Scene docs tests (31) | PASS 31 of 31, none changed in meaning | assembly AbstractPixel.SceneManagement.Documentation.Tests.Editor |
| 3 | Documentation engine tests incl. boundary test and 8 new service tests | PASS 39 of 39 | `Tests/DocsEngineServicesTests.cs` |
| 4 | Lab compile (Unity 7) | PASS 0 errors | wait_compile lab |
| 5 | Lint `--since 3396038` on changed folders | 4 old findings, none new: Diagram line 183 (char literal false positive), Window 693 lines (12b item 1 splits it), Rendering 32 scripts (old), Content folder 16 (was 24) | lint_gm.sh |

## Batch 2 (builder 2, Unity 7 Lab)

| Row | Check | Result | Evidence |
|---|---|---|---|
| 6 | 12a guard (c): real "?" from five Scene places, clicked through the button's own click handler; the Scene docs window must land on the topic the button names with a page drawn | PASS 5 of 5 places, 7 buttons: scene group inspector, scene set inspector, a help editor built on the engine base (ImageFadeProfile), Project Settings Scene System page (4 buttons), spawn point inspector | probe `HelpCheck.Run` (scratch, outside Assets); each line printed button topic = window topic, pageDrawn=True |
| 7 | Same for "Learn more" (scene group problems view, real `SceneGroupProblemsView` on an empty group) | PASS: topic `reference/find-a-problem#scene-group-problems` | probe `LearnMoreCheck.Run`. The Project Settings page had 0 Learn more links on screen, so this one place stands for them |
| 8 | Six Scene docs pages at 760x900 after each batch-2 step (A settings/strings, B directives/actions/help bases, C host base, D window base + toolbar split, final after relaunch) vs `stills/before` | PASS all 6 IDENTICAL every time | `tools/stills.sh after2`, `tools/pixdiff.ps1` |
| 9 | Scene docs tests | PASS 31 of 31 after every step, none edited | assembly AbstractPixel.SceneManagement.Documentation.Tests.Editor |
| 10 | Documentation engine tests | PASS 71 of 71 (was 39): +1 string boundary test, +10 actions/directives/opener tests, +12 host base tests, +9 window/tree/search/pager tests | assembly AbstractPixel.EditorModules.Documentation.Tests.Editor |
| 11 | Saved layout check (12b item 1): Scene docs window docked in the Scene view's tab group, `guide/change-scene` open, `EditorUtility.RequestScriptReload`, then asked again | PASS: still docked, same topic, page redrawn, title kept | probe `DocsLayoutCheck`. NOT done: closing and reopening the whole Editor with the saved layout file |
| 12 | Lab compile | PASS 0 errors (one compile hit a Windows out-of-memory error and the Editor crashed; relaunched with editor_recover.sh, compiled clean) | console |
| 13 | Lint `--since 1fee58e` on the changed folders | 3 old findings, none new: Rendering folder 35 scripts (was 32; +3 new files from splitting DocsNewLayout and the core directive names), Scene Content folder 16, HelpEditors folder 9 | lint_gm.sh |
| 14 | Tests-first honesty | The new engine tests were written before the code. Their first run was a compile failure (the types did not exist), not a red run per test. Two of my own tests then failed once on wrong guesses (anchor format, search word) and I fixed the tests, not the code | |
