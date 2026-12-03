# 02 Core cleanup: checker part A progress
Start ctx ~60k.
- [x] A State: HEAD a37d21ce (builder), Rally lib clone ad74ddce, compile fresh Lab + Rally, lint, EditMode 18/18, PlayMode 1/1 ; ctx ~95k
- [x] B Rows 1-9 grep + tests ; ctx ~100k
- [x] C Rally settings walk steps 1-5 (real gamepad input, real save copy) ; ctx ~181k
- [ ] D Rally build walk (BUILD) incl. shipped save in player, Player.log  -> NOT STARTED (would pass WRAP_AT)
- [x] E Surprises + CHECKS.md + BUG-LIST.md + CHECK-REPORT.md ; ctx ~190k

## Handover
Next checker: pass D only (PIPELINE "The Rally build walk", RALLY-DOGFOOD "One-level Mono player builds").
Add the ticket's own row: the owner's shipped save (backup `scratchpad/save-backup-s02chk-20261203-154914`, also
`LocalLow/.../RallyShift/save-backup-s02chk-20261203-154914` with `.hashes`) loads in the player with every value kept;
`Player.log` has no missing Setting type. Then recheck BUG-01 once. Passes A-C need no repeat (stale-check).
Scenario files used here: `scenarios/` (copy into Rally `AgentScripts/Probes/Scenarios/` to rerun, remove after).

# Checker part B
- [x] BUG-01 recheck: closed, not a bug (code + still agree)
- [x] Review (section 5): one wrong doc comment on ISettingBackend.SaveKey fixed; tests would fail without the code; catalog OK
- [ ] D Rally build walk: dev build running (Builds/SettingsDogfood/Dev), owner save == backup s02chk-20261203-154914
- [x] D Rally build walk: PASS (BUILD-WALK.md). Build stuck 50 min on "Opening file failed" (crash handler lock): Try Again fixed it.
- [x] Close: CHECKS all PASS, VERDICT PASS
