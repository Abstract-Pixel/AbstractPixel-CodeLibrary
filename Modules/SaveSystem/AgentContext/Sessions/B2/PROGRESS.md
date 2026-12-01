# B2 progress (builder)
START-READ: pass 1 100k; pass 2 96k (above START_MAX 80k: system prompt, tools, skills ~62k)
- [x] 1 six data kinds convert, values equal (TEST): 6 EachDataKind_ConvertsWithEveryValueEqual_* pass. ctx 150k
- [x] 2 runs once, marker (TEST): SecondStart_WithTheMarker_DoesNothing pass
- [x] 3 originals copied to Backups/v1-original (TEST): Originals_AreCopiedWholeToTheBackup_AndTheOldFilesAreUntouched pass
- [x] 4 one unreadable v1 file (TEST): OneUnreadableFile_IsSkipped_TheOthersConvert_AndTheErrorNamesTheFileAndTheBackup pass (fixed in pass 2: path slashes)
- [x] 5 no v1 files: nothing, no log (TEST): NoV1Files_DoesNothing_AndLogsNothing pass
- [x] 6 Rally Play with copy of real v1 save (PLAY): converted, level select + leaderboard show v1 progress, second start does nothing, real save restored, 6/6 hashes OK. ctx 176k

## Extra owner rules (via Mega B, after pass 1)
Never ask; on ambiguity pick the safest, smallest, most reversible option and add one line to DECISIONS-FOR-OWNER.md. Nothing destructive. Row 6: move the real save aside, restore, confirm by hash match; never overwrite it.
