# 17 batch 4 build notes (tests for rows 7 and 8, code only)

Start commit 6b6d629b (library).

## Built
- No code change. This batch only ran the EditMode tests that batch 3 could not run.

## Checked
- Row 7/8 tests, GmStrangerTest (Unity 6.7), no save dialog this time: Core assembly AbstractPixel.Core.Tests.Editor 15 passed, 0 failed (includes DeprecatedNavigationTests, NestedListNavigationTests, InputDeviceTrackerTests). Settings assembly AbstractPixel.Settings.Tests 160 passed, 0 failed.
- Lint: see commit step; no scripts changed.

## Not checked
- PLAY of navigation after the split (real input). Row 6 (card 3 + Fix navigation) not started. Rows 1-5 PLAY/BUILD open.

## Surprises
- Settings test assembly is named AbstractPixel.Settings.Tests (not .Tests.Editor); notes of batch 3 gave the wrong Core command filter only for Settings.

## Decided without you
- Nothing.
