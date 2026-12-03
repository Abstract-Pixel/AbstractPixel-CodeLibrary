# C4 bugs (fix round)

## B1 OPEN: no non-save page uses the try-it or step-through block (row 16)
Where: Scenes and Game Management docs.
Steps: `grep -rln "DocsTryIt\|DocsStepThrough" --include=*.cs Modules EditorModules | grep -v "SaveSystem\|/Tests/"` lists only engine files.
Expected (ticket row 16): at least one Scenes or Game Management page uses the step-through or try-it block, to prove a second module can use it with no engine change.
Actual: the Scenes status demo uses `DocsChipPanel`, which is neither.
Fix idea: a small Scenes step-through (for example a scene change: loading screen in, old group out, new group in) with its step set in Scenes docs Content and one host case. More than one file, so not fixed by the checker.
Rows to rerun: 16.

## B2 OPEN: API pages name a sample but do not link to its sample page (row 23)
Where: 14 pages in `Modules/SaveSystem/Editor/Documentation/Pages/api/` (GameProfile, GameProfileList, ISavable, ISaveIn, MonoSaveActions, SavableBridge, SaveActions, SaveActiveState, SaveAttribute, SaveDestroyed and 4 more): line 11 "Used in sample NN Name."
Steps: `grep -rn "Used in sample" Modules/SaveSystem/Editor/Documentation/Pages`.
Expected (row 23): every page that mentions a sample links to its sample page, e.g. `Used in [Sample 01: Save a field](../samples/save-a-field.md).`
Actual: plain text. 14 files, so over the checker's one-file limit.
Rows to rerun: 23 (links resolve in the window).

## B3 OPEN: a closed docs window opens on the last page read, not the topic asked for (row 5)
Where: `EditorModules/Documentation/Window/DocsWindowBase.cs` OpenAtTopic (line 86) and CreateGUI (line 99); seen with `SaveSystemDocsWindow.OpenAt`.
Steps: Lab Editor. Open Save System docs at Platforms. Close the window. Call `SaveSystemDocsWindow.OpenAt("guide/events")` (what a "?" help button does). Read `CurrentTopic`.
Expected: guide/events. Actual: guide/platforms (the page open when the window was closed), shown on screen too. A second OpenAt then works.
Likely cause: Unity gives the new window its saved fields (the serialized `history`) after `Navigate` ran, which puts the old history back. I tried `EditorApplication.delayCall` -> Navigate again: did not help (still platforms on the next command), reverted. Fix idea: keep the asked topic in a non-serialized pending field and apply it in CreateGUI/OnEnable, or check how GetWindow restores state in Unity 7.
Rows to rerun: 5 (help buttons and menu with the window closed first).
