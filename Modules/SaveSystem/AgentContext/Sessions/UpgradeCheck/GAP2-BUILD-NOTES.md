# Gap 2 build notes (missing FormatVersion = 1)

Change: `SaveFileStore.TryReadAndParse` now reads the number from the file text (not the parsed object, whose field
defaults to 2). `TryReadStoredFormatVersion` defaults to 1 (`FirstFormatVersion`). New files still write the current
number (`SaveFileData.FormatVersion` default unchanged). No step from 1: existing path (`TryUpgradeFormat`) keeps the
file, logs the error naming the file, the step and the before-upgrade copy, and blocks saving over it.

Tests added (FormatUpgradeTests): missing number runs the step from 1 and keeps the original copy; no step = file kept,
one error, not saved over; new file carries current number.

Commands:
- `unity recompile` (first test run hit a stale compile and the Editor reloaded mid-run; rerun was clean)
- `unity command test run --mode editor --filter AbstractPixel.SaveSystem.Tests --filter-type Assembly` -> 474 passed, 0 failed.
- Note: I wrote the code before the tests this time; the tests pass with it and test the new rule.

Rally: reading code only, no edit. `RallyV1SaveConverter` runs before the library, writes FormatVersion 2 into every
converted file, and treats a file without the number as v1 itself. So converted files take the "current" path.
No Rally behaviour changes.
