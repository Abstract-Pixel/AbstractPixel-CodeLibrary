# Known test failures

Tests that fail for a reason outside the ticket under check. `check_known_failures.sh` reads this file: a failing test
passes the gate only when its name (or its class name) appears in the first column. Fix the cause when you can, then delete
the row. Never add a row to hide a failure a ticket caused.

| Test or class | Why it fails | Proof | Goes away when |
|---|---|---|---|
| `OnboardingBuilderTests.Find_PrefersTheProjectsSettingsOverAPackageSample` | The owner's untracked Lab file `Assets/GameManagement/GameManagementSettings.asset` makes a second project settings asset | Passes with that file moved aside (ticket 10 checker, 2026-11-29) | The owner moves or deletes that asset, or the test stops reading project assets |
| `LibrarySamplesReferenceOnlyTheLibraryTests` | Ten Scene editor tests fail on the Save System samples (library sample rule) | Not touched by tickets 09 or 10 (ticket 10 CHECKS b2) | The Save System samples are fixed |
