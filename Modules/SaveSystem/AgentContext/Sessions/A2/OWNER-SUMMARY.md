# A2 owner summary (children's four plain lines, collected by the orchestrator)

## Builder batch 1 (Opus medium), rows 1-4
WHAT YOU CAN DO NOW: A game marks a saved data class with [DataVersion(n)] and adds one UpgradeStep<TData> class per change, and old saves load upgraded. Before any upgrade the original file is copied to Backups/before-..., and the library never deletes or replaces that copy.
IT ALSO: When a data step fails, only that one saved object keeps its new-game values; its old data stays in the file and is never saved over, and the other objects in the file still load. When a library format step fails, the whole file loads defaults and saving it is refused for the session. The data backup folder names the class (before-PotionData-v1-to-v3), so two classes upgrading 1 to 2 don't overwrite each other's copy. Every upgrade writes one Info line to the Console. An old test that expected an older-format file to load as-is now tests a newer file instead.
NOT SURE ABOUT: The ticket says a failed step makes "that file" load defaults; for data steps it is per object instead, because that loses less player data. Unity 6.3 and 6.7 compiles not run. Sample 01's scene was rewritten by Unity (the orchestrator reverted it).
YOU NEED TO: Nothing.

## Builder batch 2 (rows 5-7), Sonnet high
- WHAT YOU CAN DO NOW: a save file written by a newer game build is no longer saved over by an older build. The library's own files (game profile manifest, save system meta data) are covered by upgrade tests. In Play mode a sample class at data version 2 loaded an old version 1 file, upgraded.
- IT ALSO: a newer-format file still loads, with a warning, but saving it is refused for the whole session. It pressed "Don't Save" on the "Scene(s) Have Been Modified" dialog twice.
- NOT SURE ABOUT: row 7 was driven by code, not by pressed buttons. The row 5 test was not seen failing on the old code first.
- YOU NEED TO: optionally press the sample's buttons once (Save A Field: Take 10 damage, Save, Reload scene).

## Checker (rows 1-7), Sonnet high
- WHAT YOU CAN DO NOW: put `[DataVersion(n)]` on a saved class and add one `UpgradeStep` per change; old files upgrade on load with a backup made first; newer files are never overwritten. Rows 1-6 PASS; the tests really test the code.
- IT ALSO: a newer-build file loads but cannot be saved this session; a failed format upgrade blocks saving that file this session; data-upgrade backups are named per class.
- NOT SURE ABOUT: BUG-1, a failed data step resets one object, not the whole file as DECISIONS.md said (orchestrator kept it, owner to confirm). Row 7 is OWNER: proven by script, not pressed buttons.
- YOU NEED TO: confirm or reverse BUG-1; optionally walk row 7.
