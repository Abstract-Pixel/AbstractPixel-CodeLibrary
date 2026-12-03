# Save docs: first-time reader report

Scope: every page in Contents order (Home, Contents, 15 guide pages, 8 samples, Problems, Glossary, 27 API pages), the package README, and the stills. Stills checked: guide_migration-1 to -12, api_UpgradeStep-1 to -3, api_DataVersionAttribute-1 to -3 (18 of 164). The other stills were not opened, so layout claims for those pages rest on the text only.

Quotes are exact.

---

## 1. Per page

### Home
- Almost empty. "Looking up a type: the API section in the sidebar." The only link to upgrades is one line: "Old saves must still load: [Migration]." Nothing says that data versions exist.

### Contents
- Terms list uses anchors ("format-version: guide/migration.md#two-version-numbers") that the reader never sees. Fine for tools, noise for a reader.

### Guide: Quick start
- "By the end of this page one saved field keeps its value after you stop and press Play again." Good.
- The "Three steps" section and "Your first saved value" repeat the same steps and the same Health script. Pick one.
- Level tags ("Choices", "Full Control", "level 0 to 3") appear on headings and are never explained on the page. "The ladder" table is the only key.
- "Each has a one-page README, a scene, and a PlayMode test." The README and tests are not mentioned anywhere else for users.

### Guide: Set up a project
- "By the end of this page the save system has its config asset, and the game reads it before the first scene loads." The config location is wrong or contradicted (see Top 10 #7).
- "Here is what the game does with the config before your first scene:" is followed by a step widget and no text. A reader without the widget gets nothing.
- No Startup Policy default is stated here. It is only in the Save files config table.

### Guide: What is saved where
- Clear table. "Every saved value lives in one of exactly three places." Good.
- "Backups of every file go in one `Backups/` folder at the top of the save folder, laid out the same way" conflicts with the upgrade page (Top 10 #4).
- The save-location table is repeated almost verbatim on Save files. Duplicate.

### Guide: Save data
- Good table of "Which way to save". Weak point: `ISaveIn<TFile>` is in the table with no definition until a later page.
- "Renaming can lose saved data in three ways. Each has its own fix." The third heading is "Moving from ISavable to [Save]", which is a migration, not a rename. The heading and the count do not match the content.
- "Destroying a GameObject ... without calling `Forget` first leaves its last saved values on disk untouched. The next time something tries to capture its data, there's no live object left to read, so the save system logs that and keeps what was already saved" is one sentence of five clauses. Split it.
- "The order matters. The save system restores saved data between two Unity calls:" then a list with "Awake", "Restore", "Start". Clear. The Try-it still and the "Show the result" JSON (`{ "current": 70, ... }`) are good.
- The "Rename without losing data" section never mentions data versions, though a rename on an ISavable class is listed as a migration case on the Migration page.
- "A MonoBehaviour placed in a scene never needs `[SaveId]`." Good, and buried. Worth a warning.

### Guide: Save objects
- "Register last, unregister when done" and "Register on the last line, because saved data may arrive inside that call." Clear.
- Dangerous advice: "for a GameObject, remove its Savable Bridge and add it again for a new ID." Problems says the same action makes "this object's save data from before no longer loads under it." The page recommends the action that loses data.
- Two rules on duplicate IDs conflict in tone: "The save system refuses to register the second one" versus the class-name numbering ("Inventory 2") described on Custom data.
- "Renaming the class would change its save ID, so put `[SaveId("Backpack")]` on it first" — the example class is `PlayerBag` and the SaveId page uses `[SaveId("Inventory")]` on the same class name. See Top 10 #10-ish note below.

### Guide: Save slots (game profiles)
- "A game profile is one playthrough. You hold a GameProfile and call its methods; you never type its ID." Good.
- Sample 03 uses `CloseCurrent()`, which is not on this page. The list of methods here is `Get`, `CreateNew`, `Open`, `Rename`, `Delete`, `LastOpened`, `All`, `Count`.
- "Watch what a scene shows after Open:" then a widget. No text follows.
- "Put your own fields, such as difficulty, in `profile.Custom`" — no example.
- "`SaveActions.GameProfiles` is never null. With no save system config it's an empty list" — correct, but it appears after the code samples, so the reader reads a null-check that is not in the code.

### Guide: Save files
- "Every game has five built-in save files" — good.
- Contradiction on renaming built-ins: "You can't remove or rename them; only their Backup box changes." The SaveFiles API page says "Every other built-in file can be renamed, moved and backed up like any row in the save file list." (Top 10 #8.)
- "Renaming a row keeps its old data, because each row remembers the name it was saved under." No explanation of how a row "remembers" a name. A reader will wonder whether renaming in the config is safe.
- Warning about "Ghost Runs" and "Ghost_Runs" is clear and useful.
- Config fields table is long and useful, but "Save file list" is the part a designer will read first and it is only one line.

### Guide: Whole files
- "`ReadText`, `WriteText`, `Delete` and `GetFilePath` all take the same four shapes: nothing, a game profile, a scene, or both." Then the code calls `SaveStorage.ReadText<SaveFiles.GameProfileData>(otherProfile, out string json);`, which puts the profile before `out`. The SaveStorage API page declares `ReadText<TFile>(out string json, SceneField scene, GameProfile profile)`. The argument order in the guide does not match the API (Top 10 #9).
- "Works in edit mode too." Good note.

### Guide: Custom data
- Clear code and a clear JSON "Show the result". "CaptureData hands the save system a copy, so later changes to `Items` never reach data that was already captured." Good sentence.
- Problems links here for "CaptureData or RestoreData throws, and nothing is saved", but this page has no such entry in "If it goes wrong". The link lands on a page with no answer.
- No mention of data versions, even though the Migration page's decision list puts ISavable classes in the upgrade path.

### Guide: Events
- "A load event is sticky: a script that subscribes after it already happened is called right away." Clear.
- "`OnSaveSystemStarted`" exists in the API page and is not in this guide. It is the only hook for importing old layouts (see API SaveEventBus).
- "If one handler throws, the others still run." Good.

### Guide: Debug and inspect
- "None of them has a button that changes your data." The same page then lists "Delete All Save Files" and "Save All, Load All" under the Tools menu. A reader will not trust the first sentence after reading the table.
- The "Saved objects" window is described but nowhere is the data version shown. A reader who wants to see `dataVersion` cannot tell where to look.
- The folder example (`SaveFiles/Backups/GameProfiles/a1b2c3/GameProfile.json`) is the clearest picture of backup layout in the docs and it contradicts the upgrade page (Top 10 #4).
- The file example's `"FormatVersion": 2` is the only place the format version appears in a real file. It is not explained here.

### Guide: Forgetting saved data for good (remove for good)
- "A coin that was picked up should stay picked up. Destroy alone isn't enough." Clear, good opening.
- "Always forget before you destroy. Destroy's own teardown unregisters the object first, so a separate, later Forget call can no longer find its entry." Correct but dense.
- No text for undoing a Forget (how to bring the coin back on purpose). A reader doing a debug reset will look for it.

### Guide: Save file format
- Clear and short. "Nothing is compressed in either format. The data is the same." Good.
- "A config from an older version that still holds "Auto" is not an error." Good.

### Guide: Platforms
- Clear. "Web builds run on one thread, so the save system waits for the file swap with short retries instead of blocking." Dense, but fine.
- "No console code ships. The storage is an adapter (`IDataStorageService`)" names an interface that appears nowhere else.
- Level tag "level 3" on a page for everyone.

### Reference: Glossary
- Clear one-line definitions. Good.
- "Save system config: ... in any folder under `Assets` (`Assets/Settings/SaveSystem` by default), kept in Player Settings > Preloaded Assets." Contradicts SaveSystemConfigSO (Top 10 #7).
- "Upgrade step: A small class that turns saved text from one version to the next (text in, text out): a game's step turns the JSON of one saved object of its data class, a library step turns a whole save file." The library step is not documented anywhere else. "The library owns it" on Migration is all there is.
- "Format version" and "Data version" are defined, but "v1" is never disambiguated (see section 2).

### Reference: Problems
- "Every message starts with `[SaveSystem]`." Several entries do not: "Saves into 'CLASS', but the save system config has no row for that class..." (Saved script's save file has no row), "PROBLEM Play mode won't start, ..." (Play mode blocked), and "PROBLEM TYPE is not registered, so it is not saved." (Type not registered).
- Placeholders in messages look like text the user must replace, but some are unexplained jargon: "NOT_LOADED", "WHAT_IS_UPGRADED", "CONSEQUENCE", "COPY_KEY".
- Internal names leak into user messages: "Keys are built by SavePathGenerator", "SaveJson". A designer cannot act on those.
- "No such save file" (from ISaveFile's "If it goes wrong") is not in Problems.
- "Two upgrade steps from one version ... Only the first is used." Does not say which is first.
- Good: each entry has "What it means", "Where you see it", "The message", "The fix". Consistent and easy to scan.

### Samples 01 to 08 (general)
- Each has a "Try it in Play mode" with numbered steps and "You should see". That is the best format on the site.
- Sample 01: "Find it in" uses Select buttons that a text reader cannot follow. No text names the scene object path in plain words.
- Sample 02: "Each step is a button that selects that object" is unclear. The sentence before it says the path "has more steps".
- Sample 03: uses `CloseCurrent`, which the guide does not document.
- Sample 04: "The config decides where each file lives: a script only names the file's class." Clear and useful.
- Sample 05: "Never use a random number as the ID." Clear.
- Sample 06: says "The class registers itself on the last line of its constructor". Good. No mention of data version, though an ISavable class is the one the upgrade path names.
- Sample 07: good, "Pasting text that is not a whole save file logs an error and changes nothing." Clear.
- Sample 08: "Values you change on an asset in Play mode stay in the Editor's memory after you stop, until the save system restores the saved ones on the next Play." Clear and useful.
- None of the eight samples covers an upgrade. The Migration page's "Try it" is the only runnable upgrade and it defaults to the non-upgrade lesson (see Migration).

### Guide: Migration (the most important page; full notes in section 2)
- Strong opening: "Players keep their save files for years." Good.
- "Why you need a step": the 3-step story (ship v1, rename, load) is the clearest explanation in the docs. Keep it.
- "Old names are written as text, such as `"health"` or `Formerly = "hp"`, because the old field no longer exists in your code." Confusing. `Formerly` is a C# attribute, not text in the file.
- "The file shows it as `"dataVersion": 1`, and leaves it out when it is 1." The sentence says the key is shown as 1 and left out when it is 1. Reword to one rule.
- "When you need a step" decision list: "No. A field was renamed on an `ISavable` data class, split in two, or changed its type, unit or meaning." Plain `[Save]` fields are not covered in the "No" branch (Top 10 #3).
- Worked example: the old and new JSON shown omit the file wrapper (`FormatVersion`, `Entries`, save-ID key). The reader cannot place the object in a real file.
- Step 1 code `[DataVersion(2)] public class PlayerData { public float healthFraction; }` is a plain class. Nothing says what makes it a saved object (Top 10 #1).
- Step 2 code: `JObject`, `Formatting` appear with no `using` lines. The text says JObject "is from the Newtonsoft JSON package, which the save system already uses." It does not say the project needs that package reference.
- "Try it": "Run the same upgrade for real." The lesson selector opens on "[Save] field" by default, which does not upgrade anything. The "good way" for [Save] shows `[Save] public int current = 70;` with no version change.
- "What happens on load" is the best part of the page: five numbered steps and a stepper widget in the still ("Step 1 of 5"). But the stepper still shows the save folder with `progress.json (data v1)`, a file name that appears nowhere else in the docs (Top 10 #4).
- "Old v1 save files" is tagged "Full Control" and gives one paragraph: "A game that shipped on v1 runs a one-time converter on first start." No instructions. Unclear whether the reader needs it.
- Every heading has a "Choices" tag. Not explained.

### API: DataVersionAttribute
- "An attribute. Sets the data version of a saved data class: the `TData` of `ISavable<TData>`, or a script with `[Save]` fields." This is the only place that says a `[Save]` script can have a data version. The Migration page does not follow it through.
- Example `[DataVersion(2)] public class PlayerData { public int Coins; }` is a different PlayerData from the Migration page (`healthFraction`) and the UpgradeStep page (`Gold` renamed to `Coins`). Same name, three shapes (Top 10 #10).
- "The `Version` property is the data version of the class today." It is on the attribute instance. No code shows how to read it.
- "The second shape of the class in `PlayerData.cs`" refers to a file that is not in the docs.
- "If it goes wrong": "Add a class that extends UpgradeStep<YourClass> with FromDataVersion N." Clear fix.

### API: UpgradeStep
- "The save system finds every step by itself and runs them in order, oldest first, before the JSON becomes your class." Good.
- "Name the class for what it upgrades." Vague. The generic `UpgradeStep<PlayerData>` is what ties the step to the class, but the page never says that the type argument is the link.
- "Before any upgrade, the save file as it was is copied to `Backups/before-<Class>-v<old>-to-v<new>/`." Folder name here, file layout on Debug. Contradiction (Top 10 #4).
- "That object keeps its new-game values, and its saved data stays in the file untouched." Conflicts with Problems (Top 10 #2).
- Example uses `data["Coins"] = data["Gold"]` (capital C, capital G). The Migration page uses lowercase keys. Keys are case-sensitive in JSON, so a reader copying the style may get it wrong.
- `data.ToString()` here, `data.ToString(Formatting.None)` on Migration. Not the same output.

### API: ISavable<TData>
- "A saved object that hands its data to the save system and takes it back." Good.
- "Use `ISavable<TData, TFile>` to pick another file." Mentioned here and in SaveFiles, but the ISaveIn page does not say it works with ISavable.
- "`RestoreData` throws. The save system logs it and keeps the previous saved data on disk untouched." Good, and consistent with Problems.
- No data-version mention. For an upgrade reader this is the missing link.

### API: IOnRestored
- Clear. "Read the `[Save]` fields or `ISavable` data you already have; don't write to them here." Good rule.
- "A value read in Start is still the new-game value. Read it in `OnRestored` instead." Good.
- The page says `OnRestored` runs "after every restore, including a restore of new-game values". Consistent with the guide.

### API: SavableBridge
- "Only one live object can hold a given save ID in a given save file at a time." Clear.
- The member list puts `SetSaveId(this MonoBehaviour savedScript, string saveId)` under the bridge's own members. It is an extension method that takes a script. The example `goblin.GetComponent<SavableBridge>().SetSaveId(...)` and the SavedScriptExtensions example `goblin.SetSaveId(...)` both appear, with no note that they are the same call.
- "Unique Id: This GameObject's part of every saved script's save ID. Read-only." Fine.

### API: SaveAttribute
- "Marks a field to save and restore automatically, keyed by its name, with no other code." Clear.
- "Former field name ... Set `Formerly` to it once, right after the rename, and leave it" — good, practical advice.
- "A **blocking mistake** is one the editor can see at a glance" — "at a glance" is a figure of speech; the rest is fine.

### API: SaveActions
- "Until the save system has started, every call is a safe no-op." "No-op" is jargon. Say "does nothing".
- "`GameProfiles`: Every game profile, plus `CreateNew`, `Current` and `Get(profileNumber)`." Describes `GameProfiles` as containing methods. It is a list object; the guide's `LastOpened`, `All`, `Count`, `CloseCurrent` are on GameProfileList, not here.
- "A second form takes an `ISavable<T>` object." Not clear what the first form is for ISavable.

### API: ISaveFile
- Clear marker-interface explanation.
- "No such save file" at runtime is in this page but not in Problems.

### API: ISaveIn<TFile>
- Clear. "It has no members. Writing `: ISaveIn<SaveFiles.Scene>` ... is the whole API." Good.
- Does not say whether ISaveIn works on an ISavable class (the answer is on the ISavable page only).

### API: SaveEventBus
- "Load events and `OnGameProfileOpened` are sticky. A script that subscribes after the event already happened is called right away." Good.
- `OnSaveSystemStarted`: "It is kept when the save system restarts, so subscribe from `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]`." Dense. The reader has no context for why an importer needs this, and it is not in the guide.

### API: SaveFiles
- "Only GameProfile's name and save location are locked. Every other built-in file can be renamed, moved and backed up" (contradicts the guide, Top 10 #8).
- Example `public class Chest : MonoBehaviour, ISavable<ChestData, SaveFiles.Scene> { }` is empty and does not compile: `ISavable` needs `CaptureData` and `RestoreData`.

### API: SaveFileDefaultsAttribute
- "Use it only when no built-in one fits." Clear rule.
- "The row keeps reappearing after the owner removes it. That's expected the first time." Confusing. Say what the owner should do.

### API: SaveFileFormat, SaveLocation, SaveStartupPolicy
- SaveLocation: "There are never more than three save locations, and developers can't add their own." Clear.
- SaveStartupPolicy: "The save system doesn't load or save anything on its own. Your game profile list screen calls `OpenGameProfile` or `NewGame` when the player chooses." Neither method exists on the save-system or GameProfileList objects. They are on MonoSaveActions.
- SaveStartupPolicy: AutoSetUp "making one if none exists" is not on the guide page.
- Name formatting: "Auto Set Up" (set-up page, glossary) versus "AutoSetUp" (API, guide). Minor, but a designer searching the inspector will not find "AutoSetUp".

### API: SaveFileReference
- Clear. "The dropdown only shows '(none)'" fix is good.

### API: SaveSystemConfigSO
- Location contradiction (Top 10 #7).
- "Two configs after a merge. Only the asset at `Assets/Resources/SaveSystemConfig.asset` is read." The guide says "Only the config in Preloaded Assets is read." Both can't be true.
- Table of fields is complete and clear.

### API: FileExtension
- "The save system writes JSON either way, so `json` and `txt` are the real choices." Implies there are other values. Name them or say "the others are obsolete".
- "A compiler warning names this enum. You (or a save file row) picked an obsolete value." Which values? Not stated.

### API: GameProfile
- "Hold it, show it on a game profile list screen, and call `Open()` or `Delete()` on it." Good.
- "`Open()` seems to do nothing." Fix is good.
- "`Delete()` removes slot 2, and slot 3 becomes slot 2. It doesn't." Good, but phrased as a wrong belief rather than a rule. Fine.

### API: GameProfileList
- Clear properties list. "`LastOpened`: ... null for a first launch or if it was deleted since." Good.
- "An overload takes a custom `displayName` instead." Not shown.

### API: MonoSaveActions
- Designer-facing table is good.
- "On Loaded never fires. It's sticky but still only fires for the chosen save file." Hard sentence. Say what "chosen" means when it changes.
- "Open Slot", "New Game" (button labels in save-slots) are not in the inspector table here. Labels and names differ.

### API: SaveActiveState
- Warning: "An object that starts inactive never runs its `Awake`, so it never registers with the save system at all." This is a major limit for a designer. It appears only inside the API page and in "If it goes wrong". Move it to the guide.
- "Skips itself for one restore right after you turn the object back on at runtime, so it can't immediately turn itself off again." Hard sentence.

### API: SaveDestroyed
- Clear. "Call `DestroyAndForget()`. It forgets this GameObject's saved data, then destroys it." Good.
- Warning is clear.

### API: SaveIdAttribute
- Example `[SaveId("Inventory")] public class PlayerBag` names the class PlayerBag with ID "Inventory". The save-objects page uses `[SaveId("Backpack")]` on `PlayerBag`. Two IDs for one class with no explanation.
- "The `Id` property is the save ID to use instead of the class name." Property not shown.

### API: SaveTransform
- Clear. "Add the component in the Inspector. Nothing else to call: it saves on every save and restores itself through `IOnRestored`." Good.
- "Something else sets `transform.position` in `Start`... Move that code to read the Transform instead of a hardcoded value." Clear fix.

### API: SavedScriptExtensions
- Clear. The spawned-copy definition ("A saved object created from a prefab while the game runs. It needs its own save ID because every copy of a prefab starts with the same one.") is the best definition in the docs.

### API: SaveStorage
- Signature ordering differs from the guide (Top 10 #9).
- `EditSavedObject<TFile, TData>(Func<TData, bool> edit, ...)` is documented here only. No guide, no sample.
- "Check `SaveSystemToolsMenu`'s Open Debug Folder" names an internal class. The menu item is the user-visible name.

### API: GameProfile / SaveSystem stills
- Not opened.

### README
- Opening: "You mark what to save, and call `SaveActions.SaveAll()` when the game should save. Loading happens by itself." Clear, good.
- "Once per project: ... It makes `Assets/Settings/SaveSystem/SaveSystemConfig.asset`" — conflicts with SaveSystemConfigSO (Top 10 #7).
- "An old config in a `Resources` folder moves with `SaveSystemConfigAssets.MoveOutOfResources()`." Good tip.
- "Continue, New Game and delete a save: each save is a game profile." Fine.
- README does not mention data versions, upgrade steps, or the Migration page. A reader who starts here never learns that upgrades exist.

---

## 2. Upgrading and data versions

### My explanation, in my own words, as to a friend

1. A save file is text. Each saved object is stored under its save ID with its fields by name, for example `"health": 100`. The file does not know what the class looked like; it knows only the names it was written with.
2. Each saved class has a data version, a number. The Migration page says a class with no number is version 1. You set the number with `[DataVersion(2)]` on the class.
3. When you change the class in a way the old names cannot cover (a split, a type change, a unit change, or an ISavable data class rename), you raise the number to 2 and write an upgrade step.
4. The step is a class: `PlayerDataUpgradeStepFrom1To2 : UpgradeStep<PlayerData>`. It says `FromDataVersion => 1`, and it has an `Upgrade(string json)` that takes the old JSON text of one object and returns new JSON text. You use JObject to edit the text.
5. When the game loads an old file and sees an object at version 1 while the class is at 2, the library: copies the file to a backup folder (the page names `Backups/before-PlayerData-v1-to-v2/`), runs your step (and any later steps, oldest first, each getting the previous one's output), turns the final text into `PlayerData` in memory, and writes nothing.
6. At the next save, the object is written with `"dataVersion": 2`, so the steps do not run again.
7. A file from a newer game is never overwritten by an older build.
8. A step that throws leaves the file alone and names the file, class and version in the Console. Fix the step, load again, and the backup is still there.

### Where my explanation was unsure, and the sentences that caused it

- How `PlayerData` is attached to a saved object. Every example uses a plain class `PlayerData`. Nothing says it must be the TData of an `ISavable<PlayerData>`, or the class of a `[Save]` MonoBehaviour, or who holds it. Sentence that caused it: "`[DataVersion(2)]` public class PlayerData { public float healthFraction; }" (Migration, Step 1).
- Whether a `[Save]` MonoBehaviour can use steps at all. The DataVersion page says yes ("or a script with `[Save]` fields"). The Migration "When you need a step" list only talks about ISavable data classes for the "No" branch. Sentence: "No. A field was renamed on an `ISavable` data class, split in two, or changed its type, unit or meaning."
- Per object or per class. The page says the step gets "the old data of one object", but does not say whether two saved objects of the same class with different IDs each get the step. I assume per object.
- Which level the step sees. "It never sees the whole file, only the `data` part." I assumed `json` is `{ "health": 100 }`. The old-file example shows `name` and `data` together, so I had to guess.
- Whether an upgraded object causes a file write. "At the next save, the object is stored at data version 2" conflicts with "`SaveAll` ... writes every save file that changed" (Save data). If nothing else changed, does the file ever become version 2? The page does not say.
- What happens to the live file after a failed step. UpgradeStep: "That object keeps its new-game values, and its saved data stays in the file untouched." Problems: "The file as it was before the upgrade is kept in 'COPY_KEY'." I could not tell whether the next save overwrites the live file. This matters a lot.
- What "v1" means. "v1" is used for format version (the library), data version (your class), and the first save system ("Old v1 save files"). The reader cannot tell which one is meant in "a game that shipped on v1".
- The file layout. The Migration page shows a bare object (`"name"`, `"data"`, `"dataVersion"`), but the Debug page's real file has `FormatVersion`, `ProfileID`, `FileName`, and `Entries` keyed by save ID. I could not place the upgraded object inside a real file.
- Backup path. Migration says the file is copied to a folder, `Backups/before-PlayerData-v1-to-v2/`. Debug says backups "sit in their own folder with the same layout" (`Backups/GameProfiles/a1b2c3/GameProfile.json`). These describe different things.
- `progress.json`. The stepper still names a file `progress.json (data v1)`. Nothing else in the docs names that file.
- Chains of steps. "It runs your step, then any later steps, oldest first" is stated, but there is no example of a second step (1 to 2 and 2 to 3), so I could not confirm the naming or the `FromDataVersion` chain.
- Imports. `Formatting` and `JObject` need `using` lines. The page says the package is already used by the save system; it does not say whether a game project needs its own reference.
- `Version` property. "The `Version` property is the data version of the class today." It is on the attribute. I do not know how to read it from code.
- Naming. "Name the class for what it upgrades." I could not tell whether the name matters or only the generic type argument matters.
- Two steps from one version. Problems says only the first is used. I do not know which is first.

### Could I write the code from the page alone?

Partly.

- What I would write first: the `[DataVersion(2)]` attribute on the class, then the step class copied from the page (`FromDataVersion => 1`, plus the `Upgrade` body with the JObject lines), then the two `using` lines for Newtonsoft (I would guess these).
- What I would guess: that the class must be the TData of an `ISavable<PlayerData>` (or the owner of `[Save]` fields); that the step needs no registration (the page says it is automatic); that `FromDataVersion` is the only override; that `Upgrade` receives the object's `data` part only; that the step must be public with a parameterless constructor (Problems says so, the page does not); and that I must save once to see version 2 on disk, which the docs do not confirm.
- What I could not write at all: the link from PlayerData to a real saved object. I would have to guess, and a wrong guess is silent: no error appears until a save file is loaded.

---

## 3. Top 10 difficulties, ranked

1. **Migration, Step 1 and worked example.** The class that gets a version is never tied to a saved object.
   Quote: "[DataVersion(2)] public class PlayerData { public float healthFraction; }"
   Fix: one complete example with the owning script or ISavable, and the saved object it belongs to.

2. **UpgradeStep and Problems: failed step, file on disk.** The docs disagree on whether the live file survives the next save.
   Quotes: "That object keeps its new-game values, and its saved data stays in the file untouched." (UpgradeStep) / "The file as it was before the upgrade is kept in 'COPY_KEY'." (Problems)
   Fix: one sentence that says what the next save does to the live file, and where the copy sits.

3. **Migration, "When you need a step": plain `[Save]` fields are not covered.**
   Quote: "No. A field was renamed on an `ISavable` data class, split in two, or changed its type, unit or meaning."
   Fix: a row for `[Save]` fields (split, type change) with its own answer, or say it is not supported.

4. **Backup location contradicts across pages.**
   Quotes: "It copies the file to `Backups/before-PlayerData-v1-to-v2/`." (Migration stepper) / "Backups sit in their own folder with the same layout." (Debug)
   Fix: state the real path once, with a real example file name, and use it on every page.

5. **The version key is described in a self-contradicting sentence, and the real file never shows it.**
   Quote: "The file shows it as `"dataVersion": 1`, and leaves it out when it is 1."
   Fix: "Each saved object has a `dataVersion` key. Files written at version 1 leave it out." Then show one real saved object from a GameProfile file with the key.

6. **Save objects recommends a data-losing step.**
   Quote: "for a GameObject, remove its Savable Bridge and add it again for a new ID." (Save objects)
   Problems says the same action makes "this object's save data from before no longer loads under it."
   Fix: remove the advice or put a warning beside it that the old data stops loading.

7. **Config location contradicts across pages.**
   Quotes: "It makes `Assets/Settings/SaveSystem/SaveSystemConfig.asset`" (README) / "in any folder under `Assets`" (Glossary) / "the asset at `Assets/Resources/SaveSystemConfig.asset` is read" (SaveSystemConfigSO)
   Fix: one path, one rule (Preloaded Assets), and say what happens to a Resources copy.

8. **Built-in save files: renaming is allowed and forbidden.**
   Quotes: "You can't remove or rename them; only their Backup box changes." (Save files) / "Every other built-in file can be renamed, moved and backed up" (SaveFiles API)
   Fix: decide the rule, then make both pages say it.

9. **SaveStorage read argument order differs from the API.**
   Quote: "`SaveStorage.ReadText<SaveFiles.GameProfileData>(otherProfile, out string json);`" (Whole files) against "`ReadText<TFile>(out string json, SceneField scene, GameProfile profile)`" (SaveStorage API)
   Fix: match the code samples to the signature; state the order once.

10. **"PlayerData" means three different classes.**
    Quotes: "healthFraction" (Migration) / "public int Coins;" (DataVersionAttribute) / "data["Coins"] = data["Gold"];" (UpgradeStep, with capital keys)
    Fix: use a different class name per page, or one shared worked class across all upgrade pages, with the same field names and casing.

Also noted, below the top 10: the "Try it" lesson on the Migration page opens on "[Save] field", which does not upgrade anything. Make the upgrade lesson the default.
