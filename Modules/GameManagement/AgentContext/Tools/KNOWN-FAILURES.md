# Known test failures

Tests that fail for a reason outside the ticket under check. `check_known_failures.sh` reads this file: a failing test
passes the gate only when its name (or its class name) appears in the first column. Fix the cause when you can, then delete
the row. Never add a row to hide a failure a ticket caused.

Get the failing names from a saved test run (`unity command test run ... > run.txt`) with:
`grep '^AbstractPixel' run.txt | grep -v '  Passed  ' | sed -E 's/  +(Failed|Error|Skipped|Inconclusive).*//' | bash Tools/check_known_failures.sh`
(Tests with parameters print spaces in their names, so do not split on spaces.)

| Test or class | Why it fails | Proof | Goes away when |
|---|---|---|---|
| `LibrarySamplesReferenceOnlyTheLibraryTests` | Ten Scene editor tests fail on the Save System samples (library sample rule) | Not touched by tickets 09 or 10 (ticket 10 CHECKS b2) | The Save System samples are fixed |
