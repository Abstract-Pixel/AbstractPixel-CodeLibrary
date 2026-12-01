# A4 check report (checker, one session, rows 1-5)

## Passes
1. State: library main 48e1199e. Compile 0 errors. Lint 0 (257 files). EditMode 469/469 after my edits. PlayMode 34/34, samples 13/13.
2. Row 4 PLAY: samples 01 and 03 with the config in `Assets/Settings/SaveSystem/`. Started from an empty save folder (backed up first, restored afterwards, hash the same).
   - Sample 01: new game 100/100 health. Then 3x damage, Find an item, Save. Stop Play, Play: 70/100, "Wooden Sword, Gem", "Read in Start: 70".
   - Sample 03: created and opened a game profile, +200 points, Save. Stop Play, Play: 200 points, profile 2 still open.
   - LIMIT: the buttons were NOT clicked with a mouse. The OS mouse cannot be moved from this session (SetCursorPos returns true, the cursor stays put, with or without the sandbox). Queued Input System clicks and SendEvent clicks do not reach the IMGUI buttons. I called the same public methods the buttons call (TakeDamage, Backpack.Add, SaveActions.SaveAll, CreateGameProfile, OpenGameProfile, AddPoints, Save). A real mouse click is NOT proven; the save, restore and config lookup are.
3. Row 5 LOOK: a scene with a saved object plus a temp object with a missing Savable Bridge. I flipped both switches through the real toggles on the Preferences page (their change callback, no mouse).
   - Default: red "Setup wrong" and blue "Saved" show.
   - "Only show problems": only red stays.
   - Labels off: nothing shows.
   - Clean scene with problems-only: nothing shows. Default again: "Saved" is back.
   - Page at 480 and 1200: nothing clipped. With labels off, "Only show problems" is greyed out but stays ticked.
4. Preloaded Assets: ProjectSettings.asset has the save config once (guid 8e91af49). It adds only that entry. Every other entry (DebugDataBase, Scene system settings, Game Management sample settings, Input actions) is untouched, before and after my test runs. `PreloadedAssetsList.WithOnly` only drops empty entries and other save configs.
5. Saved data: the Lab config GUID is 8e91af49f5fe4145b534e9b73bd19699 in Lab commit 62fc92a~1 (Resources) and now (Assets/Settings/SaveSystem). Same. (147353a5 is a library commit; the config lives in the Lab.)

## Surprises
- A config left in `Resources` is not an error in the Editor or in a build: the Editor finds it and puts it into Preloaded Assets by itself, also before a build. The ticket's "one clear error until moved" can then only happen in a player built some other way. Safer for the developer, but it differs from the ticket text.
- The Editor edits ProjectSettings.asset on load (one entry). The builder wrote this down.
- "Only show problems" also hides the grey children dot. Labels off hides red problems too.
- A second script of the same type with no bridge turns every object with that type red (matches by script type). Old behaviour, not A4's.
- The Create Config menu is back at the same path and selects the existing config if there is one.

## Found and fixed
- Create Config menu back: `SaveSystemConfigCreator.CreateConfig` carries the MenuItem. README Quick start, glossary and glossary-data.js say pick it. Extra to the brief (a few one-line texts, because they told a novice to "call" a method): the no-config error, the no-game-profile error in `GameProfileList.cs`, the config summary and Samples/README.html. One test regex followed the message.
- Warnings: `HierarchyBadgeCache.cs` and `HierarchySavedBadge.cs` (edited by the builder) had 12 UAL0010/0013 warnings. Fixed with `NoAutoStaticsCleanup` behind the 6.7 guard. Now 0 in those files.
- Left, with reason (not in this diff, rule 6): UAL warnings in HeldSavedObjectsHeader, SavableBridgeAdder, SavedObjectCard, SavedFieldScan, SetupCheck, SaveSystemGuide, SaveSystemScenePingServer and four test files; CS0618 in `SavableBridgeSceneBuildGuard.cs` (obsolete `IProcessSceneWithReport`).

## Still open
- A4-N1 (BUG-LIST.md): bare names, rename only.
- Row 6 BUILD: mega A exit checker (AX4).
- Not proven: a real mouse click on the sample buttons.

## Asmdef diff
Two new references, both to `AbstractPixel.Core.Editor` (SaveSystem.Editor and SaveSystem.Tests), for the shared preload helper. Allowed (save to Core). The reason is in BUILD-NOTES.

VERDICT: pending (rows 1-5 PASS, A4-N1 open, row 6 goes to the exit checker)
