# Gap 1 build notes: upgraded file is written back

## Built
- `SaveFileStore` remembers keys whose read upgraded the format (`keysUpgradedWhenRead`) and says so through
  `IsStoredInOlderFormat(key)`. A successful write of the key (in `WriteOver`, the one place all writes pass) clears it.
- `LoadedSaveData.GetOrRead` sets `Changed` from that answer, so the next Save writes the file at the current format.
- The before-upgrade copy (`Backups/before-v<old>-to-v<new>/...`) is the existing code in `TryUpgradeFormat`; not copied.

## Tests (new file `Tests/EditMode/Upgrades/FormatUpgradeWriteBackTests.cs`, 6 tests)
- Before the fix: 3 failed (marked changed, stored at current format, no step on next load), 3 passed (backup kept,
  current-format file not changed, missing file not changed). Output: 485 run, 3 failed.
- After the fix: 485/485 pass (`unity command test run --mode editor --filter AbstractPixel.SaveSystem.Tests --filter-type Assembly`).

## Checked
- Compile: clean for the touched files (other CS0618 warnings exist in untouched files).
- Not checked: Rally Play mode (the checker does that).

## Surprises
- The upgrade write moves the old text into the normal backup (`Backups/<key>`) too, like any save over a good file.

## Decided without you
See DECISIONS-FOR-OWNER.md (gap 1).

## Repo state
Docs touched: SaveSystem GLOSSARY.md, CHANGELOG.md. `Modules/GameManagement/AgentContext/Tools/TRAPS.md` was
already modified by someone else; left alone.
