# Checker A progress
Passes: state, rows (tunnel, blur at speed, owner video, missing scripts), surprises, bugs.
- state + tests + lint: done. ctx 120k
- tunnel, blur, video: done. ctx 184k
- missing scripts, reports: done. ctx ~195k

## Handover
Next checker (A continued): Rally settings walk (PIPELINE.md), aa-every-camera re-read (probe-log shows AA=None after choosing FXAA), Rally build walk with levels 3, 5, 10 (stills before/after), Unity 6.7 compile, find the 3 runtime "missing script" warnings (level 9 Play; not from any scene file). Commit Rally pointer 389d1a57 only after those pass.
Saves: all my Play runs used the throwaway save (ProbeSaveIsolation Begin/End, End confirmed). One early exploration run (s04_explore_pause, run_scenario_real.sh) used the Editor's normal save; it changed no setting.

# Checker B progress
Passes: AA re-check, Rally settings walk, B1/B2, review + SettingsLog, Unity 6.7 compile, Rally build walk, close.
- AA re-check: PASS (builder read the camera before it rendered). Settings walk 1-5: PASS. B1 not a bug (selection wraps; 8-9 presses wrapped). B2 fixed 10e807ff, checked in level 10. SettingsLog kept. ctx 210k
- 6.7 compile PASS; dev player built; owner fonts restored (4 emptied), 12 owner files and save hashes match. ctx 228k

## Handover (checker B, wrap point)
Left: only the Rally build walk (PIPELINE.md) with the ticket rows: brightness + blur in level 3, level 5, level 10 tunnel, software AA on every camera, stills before/after. The dev player is already built at Rally Builds/SettingsDogfood/Dev from library 10e807ff (do not rebuild unless the Stale-if paths changed). Read values with 03's build-walk/rt.sh (change B to your scratchpad). Back up + move aside the save first (RALLY-DOGFOOD.md), Steam closed, close the player after.
Then close: Rally pointer to 10e807ff (Rally clone is already checked out there; commit pointer only), push library main, CHECK-REPORT verdict. AA clip: skipped, FXAA vs off is not visible at 480p (check-a stills level2_aa_*).

# Checker C progress
Passes: Rally build walk (levels 3, 5, 10), two owner clips, close.
- Dev player rebuilt with levels 5 and 10 (B's had level 3 only). Walk PASS, both clips made, save and owner files restored. ctx ~95k
- Close: lint 0/0, reports, Rally pointer, push. ctx ~100k
