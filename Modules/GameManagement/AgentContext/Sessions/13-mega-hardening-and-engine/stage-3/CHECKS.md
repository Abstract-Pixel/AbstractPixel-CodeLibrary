# Stage 3 checks (builder 1, batch 1)

| Row | Check | Result | Evidence |
|---|---|---|---|
| 1 | 12a: six pages at 760x900 before vs after, pixel diff | PASS all 6 IDENTICAL | `stills/before`, `stills/after`, `tools/pixdiff.ps1` |
| 2 | Scene docs tests (31) | PASS 31 of 31, none changed in meaning | assembly AbstractPixel.SceneManagement.Documentation.Tests.Editor |
| 3 | Documentation engine tests incl. boundary test and 8 new service tests | PASS 39 of 39 | `Tests/DocsEngineServicesTests.cs` |
| 4 | Lab compile (Unity 7) | PASS 0 errors | wait_compile lab |
| 5 | Lint `--since 3396038` on changed folders | 4 old findings, none new: Diagram line 183 (char literal false positive), Window 693 lines (12b item 1 splits it), Rendering 32 scripts (old), Content folder 16 (was 24) | lint_gm.sh |
