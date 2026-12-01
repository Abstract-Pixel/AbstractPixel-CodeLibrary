# A2 check report (part A style, no verdict yet)
Passes: state, diff review, rows 1-7, surprises.
Found and fixed: 0. Still open: BUG-1 (owner decision, see BUG-LIST.md).
Review notes (no bug): format step list is empty on purpose (format 2 is the first real format); newer-format warning repeats on each read; data steps are found on first need, not at startup (builder said so).
## Surprises
- A newer-format file still loads, but cannot be saved this session (error says why).
- A failed format upgrade blocks saving that file for the session so a fixed step can still read the original.
- Data upgrade of one object makes a copy of the whole file before running.
- Entries carry "dataVersion" only when above 1.
## OWNER steps (row 7)
Open the Lab sample Save A Field, press Play, press Take 10 damage, press Save, press Reload. Then the same with a scratch `[DataVersion(2)]` on Health plus one step, and a file saved before the change: the Console should say "Upgraded the saved data", and `Backups/before-Health-v1-to-v2/` should hold the old file.
VERDICT: pending (BUG-1 open)
