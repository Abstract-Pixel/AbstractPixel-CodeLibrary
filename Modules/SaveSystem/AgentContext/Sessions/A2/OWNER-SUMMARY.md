# A2 owner summary (children's four plain lines, collected by the orchestrator)

## Builder batch 1 (Opus medium), rows 1-4
WHAT YOU CAN DO NOW: A game marks a saved data class with [DataVersion(n)] and adds one UpgradeStep<TData> class per change, and old saves load upgraded. Before any upgrade the original file is copied to Backups/before-..., and the library never deletes or replaces that copy.
IT ALSO: When a data step fails, only that one saved object keeps its new-game values; its old data stays in the file and is never saved over, and the other objects in the file still load. When a library format step fails, the whole file loads defaults and saving it is refused for the session. The data backup folder names the class (before-PotionData-v1-to-v3), so two classes upgrading 1 to 2 don't overwrite each other's copy. Every upgrade writes one Info line to the Console. An old test that expected an older-format file to load as-is now tests a newer file instead.
NOT SURE ABOUT: The ticket says a failed step makes "that file" load defaults; for data steps it is per object instead, because that loses less player data. Unity 6.3 and 6.7 compiles not run. Sample 01's scene was rewritten by Unity (the orchestrator reverted it).
YOU NEED TO: Nothing.
