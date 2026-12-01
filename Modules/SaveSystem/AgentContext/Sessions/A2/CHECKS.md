START-READ: ~100k
| Row | Kind | Result | Commit | Evidence | Stale if |
|---|---|---|---|---|---|
| 1 | TEST | PASS | 917580d | FormatUpgradeTests (3 tests); suite 438/438 by orchestrator; tests read, they use fake steps because the real format list is empty (no older real format exists) | Runtime/Storage/**, Runtime/Data/**, Runtime/Upgrades/** |
| 2 | TEST | PASS | 917580d | DataUpgradeTests.OldDataVersion_..., MissingStep_... (message names class and version 2 to 3) | same |
| 3 | TEST | PASS | 917580d | Backup copy tests; code check: copy folder is outside the folders SaveProfileManager.Delete/DeleteAll remove. Data-upgrade folder name has the class in it (see BUG-1 note) | same |
| 4 | TEST | PASS (with BUG-1) | 917580d | StepThatThrows_* (4 tests, message has file, step, backup path) | same |
| 5 | TEST | PASS | 4b26128 | NewerFileTests (3 tests): Write and WriteText refused, disk text unchanged, other files and objects save | same |
| 6 | TEST | PASS | 4b26128 | LibraryFileUpgradeTests (3 tests) | same |
| 7 | PLAY | OWNER | f1797e3 | Builder proved it by script eval only (log, Health 35 to 45, dataVersion 2, copy file). Not real button input. Owner steps in CHECK-REPORT.md | Runtime/** |
Lint --since 917580d: 0 and EditMode 438/438: from the orchestrator, not repeated.
