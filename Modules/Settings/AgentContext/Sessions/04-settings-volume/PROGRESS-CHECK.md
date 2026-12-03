# Checker A progress
Passes: state, rows (tunnel, blur at speed, owner video, missing scripts), surprises, bugs.
- state + tests + lint: done. ctx 120k
- tunnel, blur, video: done. ctx 184k
- missing scripts, reports: done. ctx ~195k

## Handover
Next checker (A continued): Rally settings walk (PIPELINE.md), aa-every-camera re-read (probe-log shows AA=None after choosing FXAA), Rally build walk with levels 3, 5, 10 (stills before/after), Unity 6.7 compile, find the 3 runtime "missing script" warnings (level 9 Play; not from any scene file). Commit Rally pointer 389d1a57 only after those pass.
Saves: all my Play runs used the throwaway save (ProbeSaveIsolation Begin/End, End confirmed). One early exploration run (s04_explore_pause, run_scenario_real.sh) used the Editor's normal save; it changed no setting.
