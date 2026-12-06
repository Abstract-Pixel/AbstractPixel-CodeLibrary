# Ticket 18 progress (builder)

Start: ctx 181k (above START_MAX 80k: this session carried ticket 19 context).

| Row | State | Notes | ctx |
|---|---|---|---|
| 1 Copy window (LOOK) | PARTLY: menu, Row type, Registry shown; Setting choices not built | copy-window.png (Row type, Lab) | 226k |
| 2 Copy the menu (PLAY) | TEST pass; PLAY open | MenuCopy_* tests (4) | 225k |
| 3 Copy a Row type (TEST+PLAY) | TEST pass; PLAY open; Fill Rows uses it: not checked | RowCopy_* tests (2) | 225k |
| 4 New Setting from FOV (TEST+PLAY) | NOT STARTED | see Handover | 226k |
| 5 Copy the Registry (TEST) | PASS | RegistryCopy_IsSecond, RegistryCopy_Warns | 225k |
| 6 Duplicate Save Key (TEST) | Logic PASS (SaveKeyCheck tests); page flag NOT built | | 225k |
| 7 Code quality | lint 0 errors on Settings | | 226k |

## Handover (batch 2)
Done: row 4 code and tests (204/204), Setting Copy button, window Start clash fix, still, FOV Play value check.
Staged but NOT committed (commit denied): run `git commit` in the library for the staged Settings files.
Next: 1. commit. 2. Sync GmStrangerTest clone to main, compile 6.7, run tests. 3. Play of a copied menu (warning, headers, padding, stick navigation) + Fill Rows with a copied Row. 4. Duplicate Save Key flag on card 1. 5. Registry right-click entry. 6. Lint --since 5f32b6b3.
