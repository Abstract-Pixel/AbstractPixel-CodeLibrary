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

## Handover
Commit 64bcde4a (library main), tests 200/200 on Unity 7. Not run on 6.7 (clone not synced yet).
Built: `Editor/Copy/` (MenuCopier, MenuRowTypes, RegistryCopier, RegistryCopyResult, SaveKeyCheck) and
`Editor/Copy/Window/` (window, runner, request). Card 5 "Copy the menu" and "Copy a Row type" open the window.
Next, in this order:
1. New Setting from this one (row 4). KEY FACT: `SaveKey` is the class name (`BaseSetting.SaveKey => GetType().Name`),
   so a new Save Key needs a new class. Plan: generate `class <Name> : <OldType> { }` in the chosen folder, store a pending
   job in SessionState (registry path, source index, new type name), and after the compile finishes (InitializeOnLoad)
   add an instance under the original with the data copied (JsonUtility.ToJson / FromJsonOverwrite). Use
   `SaveKeyCheck.CanAdd`. Show the two choices in the window for a Setting; menu/Row/Registry stay "Change how it looks".
2. Entry points: Setting's ⋯ menu ("Copy…" is a LaterButton in `Opened/OpenedSettingButtons.cs`), Registry right-click.
3. Page flag for duplicate keys: use `SaveKeyCheck.Duplicates` in card 1 (SetupCard).
4. PLAY checks: copied menu opens in Play with the 17d warning, headers, padding, navigation; stills; Fill Rows uses a copied Row;
   FOV copy: change it in Play, the old FOV save value is unchanged (save file diff).
5. Sync GmStrangerTest clone, compile 6.7, run Core + Settings tests. Lint --since 5f32b6b3.
Small finding: window title says "BaseSettingsMenu" for a Row copy; make it follow the picked Row. Undo cannot undo a made
asset copy; the window says where it is (asset can be deleted).
