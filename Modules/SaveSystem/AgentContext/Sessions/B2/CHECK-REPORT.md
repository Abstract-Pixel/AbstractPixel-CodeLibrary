# B2 check report

## Passes
One pass: state, rows 1-6, surprises, review. ctx 187k at the end of the pass.

## Found and fixed (Rally 1daf52f1b, one file, +23 lines)
1. **Wrong file name inside the converted GameProfile file.** The converter wrote `"FileName": "GameProfileData"` (the class
   name) and no `ProfileID`. The library writes `"GameProfile"`, keeps the loaded name, and uses it to find the file for
   `OnSaveCompleted` / `OnSaveFailed` and for `Reload`. So for a converted player those never worked for the GameProfile
   file, forever. Rally doesn't use them today; later save UI would. Now the name and ID come from the file's real path.
2. **Rerun over newer progress.** With `v1-converted.txt` missing (deleted, or save files copied from another PC), the
   converter ran again: it made a new profile with the old v1 progress, opened it (newer progress hidden; no profile
   screen in Rally), and rewrote Settings.json without a backup (breaks save rule 7). Input and Achievements were safe
   (they have FormatVersion). Now it does nothing when any game profile already has its GameProfile file. Proven in Play.

## Review
- Hook `SaveEventBus.OnSaveSystemStarted`: small, cleared at SubsystemRegistration, Rally subscribes at
  AfterAssembliesLoaded (later), so it survives. Tests fail without the code. Fine.
- Converter: values copied with DeepClone, field-by-field tests; no data loss found in the conversion itself.
- Owner decision lines: all reasonable. One note on "marker only": the marker alone was not safe enough (fix 2).
- Rally does not save the profile on quit when nothing changed, so `LastSaved` cannot be the guard (tried, failed).

## Still open
None. Not proven: Input in Play (real save has none; TEST only); a player build (NEEDS BUILD: one-level Mono player
with a v1 save copy, check the converter log line).

VERDICT: PASS
