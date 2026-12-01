# A2 bug list
## BUG-1 (DECIDED by orchestrator 2026-12-01, kept per-object; owner may reverse, then rerun rows 2 and 4): a failed data upgrade step resets one object, not the whole file
- What: DECISIONS.md round 2 and the ticket say a failed step means "that file starts from defaults". The build resets only the one saved object whose step failed. Other objects in the same file load. The old file stays untouched and that object is never saved over (this part matches).
- Where: Runtime/Upgrades/DataUpgrades.cs TryUpgrade, Runtime/Core/LoadedSaveData.cs.
- Steps: save file with `torch` (data version 1, TorchData step 1 to 2 throws) and `potion` (current). Load both.
- Expected by the words: both start from defaults. Actual: only torch starts from defaults; potion loads.
- Verdict on the owner's decisions: does NOT match the letter. It is safer for the player and keeps every promise about not losing data, but the owner never chose it. The owner decides: keep per-object, or change to whole-file. Format-version failures do reset the whole file (matches).
- Rows to rerun if changed: 2, 4.
- Small note: the data-upgrade backup folder is `Backups/before-<Class>-v1-to-v2/`, not `before-v<old>-to-v<new>/` as ticket row 3 says. Only the library format upgrade uses the exact name. Add this to the same owner decision.
