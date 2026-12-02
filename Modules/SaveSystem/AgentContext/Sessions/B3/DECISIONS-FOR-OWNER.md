# B3 decisions for the owner (choice / alternative / why)
- Steam may stay open during B3 / close Steam as the ticket says / owner rule 2026-12-01: closing Steam can close Rally; the guard blocks writes in dev builds.
- Player ran on the real save folder, restored from the new backup after each run / separate copy / the player always uses LocalLow RallyShift/SaveFiles and has no path option; hashes matched after.
- Steam stayed closed / as ticket / Steam closed made SteamAPI_Init fail so no write was even attempted; the guard was not exercised.
- Compact files not shown / build a release player / release builds are forbidden.
- (checker) Stopped BX4 and BX2 after the Steam Cloud upload / kept going with Steam closed / every further player run with Steam open adds cloud syncs; BX2 with Steam closed would break "leave Steam open" and the owner must first decide about the cloud files. CHECKS.md "Steam incident".
- (checker) Left Steam Cloud as it is / delete the extra cloud files myself / deleting needs a write to the owner's Steam account and I cannot undo it; the owner decides (Steam > Rally Shift > Properties, or launch once with the restored local v1 save and pick "local" in a conflict dialog).
- (checker) Force-closed Steam before the store build / let the store build exit normally / a normal exit makes Steam upload the converted test files at once; the forced close only delayed that upload to the next Steam start.
- (checker) Reverted Rally churn "UniStorm Volumetric Clouds.mat" (HIGH->ULTRA, coverage 0.538->0.53) made by the Editor during my test run / keep / not an owner file, not part of the task.
- (owner, 2026-12-02, answer to the checker) Agents launch Rally players only with Steam CLOSED. BX4 with Steam open goes to the owner walk sheet. The prompt's 'leave Steam open' is replaced by this.
