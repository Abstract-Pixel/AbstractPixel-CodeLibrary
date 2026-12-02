# Problems <!-- level 0 -->

<!-- layout new -->

Every warning and error the save system writes has an entry here. Each entry says what it means, where you see it and the fix. Every message starts with `[SaveSystem]`. Text in capitals, such as NAME, stands for a value that changes.

Not sure which entry you need? Pick the line that matches what you're seeing.

- [One error at startup, and nothing saves](../guide/set-up-a-project.md)
- [A saved value comes back as its starting value](../guide/save-data.md#save-a-field-on-a-script)
- [Old data is lost after a rename](../guide/save-data.md#rename-without-losing-data)
- [An error names a type and "OnRestored... failed"](../guide/save-data.md#react-after-a-restore-ionrestored)
- [A warning names a spawned copy that isn't saved](../guide/save-objects.md)
- [Two plain-class instances swap data between runs](../guide/save-objects.md)
- [An error names two objects with the same save ID](../guide/save-objects.md)
- [A picked-up coin comes back after a reload](../guide/remove-for-good.md#forget-it-then-destroy-it)
- [Forget logs an error and changes nothing](../guide/remove-for-good.md#forget-it-then-destroy-it)
- [A yellow box on a script's card says its save file has no row](../guide/save-files.md)
- [Warnings on two rows in the config](../guide/save-files.md)
- [Play mode won't start, or the build fails, with a Save attribute error](../guide/debug.md#mistakes-the-editor-blocks)
- [A save file loads empty, with one error](../guide/debug.md#files-on-disk)
- [Old values stay on screen after opening another game profile](../guide/save-slots.md#open-one)
- [A Continue button does nothing on a first launch](../guide/save-slots.md#continue-open-the-most-recent)
- ["Saved" shows, but the file didn't change](../guide/events.md#hear-saves-and-failures)
- [A load listener never fires](../guide/events.md#hear-one-save-file-load)
- [Pasted save file text does nothing](../guide/whole-files.md#read-write-and-find-the-file)
- [A GameObject snaps to its old position, then moves](../api/SaveTransform.md#if-it-goes-wrong)
- [A build fails because a sample scene is still in it](../guide/quick-start.md)
- [CaptureData or RestoreData throws, and nothing is saved](../guide/custom-data.md)

Some messages name an object like this: `'Goblin' (Enemy)`. That is the object's name, then its script type. A plain class shows only its type name.

## Setup and config

### No save system config

**What it means.** A SaveStorage call found no save system config, so it did nothing.

**Where you see it.** The Console, when game code calls SaveStorage.

**The message.** `[SaveSystem] SaveStorage found no save system config, so it did nothing. Create one with MENU_PATH.`

**The fix.** Use Tools > External Project Tools > Save System > Create Config. See [Set up a project](../guide/set-up-a-project.md).

### Game profile call with no config

**What it means.** Code called SaveActions.GameProfiles, but there is no save system config, so there are no game profiles.

**Where you see it.** The Console.

**The message.** `[SaveSystem] SaveActions.GameProfiles.METHOD did nothing: there is no save system config, so there are no game profiles. Use Tools > External Project Tools > Save System > Create Config.`

**The fix.** Create the config with that menu item.

### Config already exists

**What it means.** You asked for a new config, but one exists. The game only loads the config from one fixed path.

**Where you see it.** The Console, after Create Config.

**The message.** `[SaveSystem] A save system config already exists at 'PATH', so none was created. The game only loads it from 'CONFIG_PATH'; move it there.`

**The fix.** Move the existing config asset to the path in the message.

## Save files

### Save file class not found

**What it means.** A row in the save file list points at a class that no longer exists. Its load and save events are not raised.

**Where you see it.** The Console, with the save system config as the click target.

**The message.** `[SaveSystem] The save file 'NAME' points at the class 'CLASS', which can't be found, so its load and save events aren't raised. Select the save system config and press Update save file classes.`

**The fix.** Select the config and press **Update save file classes**. See [Choose where data goes](../guide/save-files.md).

### Two rows with the same name

**What it means.** Two save file rows share a name. The first row is used.

**Where you see it.** The Console, and the config inspector.

**The message.** `[SaveSystem] DESCRIPTION OF THE CLASH The first row is used. Rename one of them in the save system config.`

**The fix.** Rename one of the rows in the config.

### Save file row removed

**What it means.** A save file class has its row removed from the list, so nothing in it is saved.

**Where you see it.** The Console.

**The message.** `[SaveSystem] The save file 'CLASS' was removed from the save file list, so nothing in it is saved. Select the save system config and press Bring back removed rows to use it again.`

**The fix.** Select the config and press **Bring back removed rows**.

### No row yet, defaults used

**What it means.** A save file class has no row yet, but its defaults are enough to save. It works for now.

**Where you see it.** The Console.

**The message.** `[SaveSystem] The save file class 'CLASS' has no row in the save system config yet, so its defaults are used (NAME, LOCATION). Select the config in the editor once to add the row, then change it there if you like.`

**The fix.** Select the config once. The row is added.

### No row, nothing saved

**What it means.** A save file class has no row and no defaults, so nothing in it is saved.

**Where you see it.** The Console, and the yellow box on a script's card in the bridge inspector.

**The message.** `[SaveSystem] The save file class 'CLASS' has no row in the save system config, so nothing in it is saved. Select the config (Tools > External Project Tools > Save System > Create Config selects it) and press Update save file classes, or add a row named 'NAME' to the save file list.`

**The fix.** Press **Update save file classes** in the config, or add a row with that name.

### Picked save file has no row

**What it means.** A pick in an inspector names a class that is not in the save file list.

**Where you see it.** The Console.

**The message.** `[SaveSystem] The save file list has no row for the class 'CLASS'. Pick the save file again in the inspector, or check the list in the save system config.`

**The fix.** Pick the save file again, or check the list in the config.

### Saved script's save file has no row

**What it means.** A saved script chooses a save file that has no row, so its data isn't saved.

**Where you see it.** A yellow box on the script's card in the bridge inspector. In the Console, the warning starts with a link to the script.

**The message.** `Saves into 'CLASS', but the save system config has no row for that class, so its data isn't saved. Select the config and press Update save file classes, or add a row named 'NAME'.`

**The fix.** Press **Update save file classes** in the config, or add the row.

### Scene save file, no scene

**What it means.** A Scene save file was used with no scene, or the scene has no name. Registering with no active scene gives the same error.

**Where you see it.** The Console. When a saved object registers, the text starts with `Save ID 'ID' (SCRIPT):`. When game code calls SaveStorage, it starts with `SaveStorage.METHOD<FILE>:`.

**The message.** `[SaveSystem] The save file 'NAME' is kept per scene, and no scene was given or the scene has no name, so nothing was done. Pass a SceneField with a scene picked, or register the saved object from inside a loaded scene.`

**The fix.** Pass a SceneField with a scene picked, or register the object from inside a loaded scene.

### Scene given to a save file that is not per scene

**What it means.** You passed a scene to a save file whose location is not Scene.

**Where you see it.** The Console, after a SaveStorage call.

**The message.** `[SaveSystem] SaveStorage.METHOD<FILE>: The save file 'NAME' is not a Scene save file (it lives in LOCATION), so nothing was done. Call it again and leave the scene out.`

**The fix.** Leave the scene out of the call.

### Game profile given to a Global save file

**What it means.** A Global save file is shared by every game profile, so you can't give it one.

**Where you see it.** The Console, after a SaveStorage call.

**The message.** `[SaveSystem] SaveStorage.METHOD<FILE>: The save file 'NAME' lives in Global, where every game profile shares it, so nothing was done. Call it again and leave the game profile out.`

**The fix.** Leave the game profile out of the call.

### Game profile save file, none open

**What it means.** A save file lives in a game profile, but none is open and none was given.

**Where you see it.** The Console, after a SaveStorage call.

**The message.** `[SaveSystem] SaveStorage.METHOD<FILE>: The save file 'NAME' lives in a game profile, and no game profile is open or was given, so nothing was done. Open a game profile first, or pass one.`

**The fix.** Open a game profile first, or pass one. See [Game profiles](../guide/save-slots.md#open-one).

### No save file picked

**What it means.** A MonoSaveActions component was asked to save or load, but no save file is picked on it.

**Where you see it.** The Console. Click the message to select the component.

**The message.** `[SaveSystem] 'NAME' was asked to METHOD, but no save file is picked. Pick one in its MonoSaveActions inspector.`

**The fix.** Pick a save file in the component's inspector.

## Saved objects and IDs

### A [Save] field that cannot hold its own value

**What it means.** The field is static, const or readonly, so it can't hold a value per instance.

**Where you see it.** The Console after a compile, and the saved object in the inspector. Play mode won't start and builds fail until it is fixed.

**The message.** `[SaveSystem] TYPE.FIELD is marked [Save] but is static, const or readonly, so it can't hold its own value per instance. Remove [Save] from it. Play mode won't start, and builds will fail, until the field is fixed.`

**The fix.** Remove `[Save]` from the field. See [Mistakes the editor blocks](../guide/debug.md#mistakes-the-editor-blocks).

### A [Save] field that holds a Unity object

**What it means.** A field holds a Unity object, which can't be saved.

**Where you see it.** The Console after a compile. Play mode won't start, and builds fail.

**The message.** `[SaveSystem] TYPE.FIELD is marked [Save] but holds a OBJECT_TYPE, which can't be saved. Save something that finds it again instead, such as its name or save ID. Play mode won't start, and builds will fail, until the field is fixed.`

**The fix.** Save a name or save ID, and look the object up again after a restore.

### A [Save] field of a type that cannot be written

**What it means.** The field is a delegate, an interface, an abstract type or `object`. None can be written and read back.

**Where you see it.** The Console after a compile. Play mode won't start, and builds fail.

**The message.** `[SaveSystem] TYPE.FIELD is marked [Save] but its type (FIELD_TYPE) can't be written and read back. Save plain data instead: numbers, text, bools, enums, Vector2, Vector3, Quaternion, Color, lists, arrays, dictionaries or your own [Serializable] class. Play mode won't start, and builds will fail, until the field is fixed.`

**The fix.** Change the field to plain data from that list.

### A class with [Save] fields and ISavable

**What it means.** A class uses both ways to save. You must pick one.

**Where you see it.** The Console after a compile. Play mode won't start, and builds fail.

**The message.** `[SaveSystem] CLASS has both [Save] fields and ISavable. Pick one: [Save] fields for plain data, or ISavable<TData> for data that needs its own CaptureData and RestoreData. Play mode won't start, and builds will fail, until the field is fixed.`

**The fix.** Keep `[Save]` fields for plain data, or keep `ISavable<TData>` for custom data. See [Save, restore and react to data](../guide/save-data.md).

### Type not registered

**What it means.** One of the four field errors above was found when the object registered at run time. The object is not saved.

**Where you see it.** The Console, in Play mode or a build.

**The message.** `PROBLEM TYPE is not registered, so it is not saved. Fix the field named above.`

**The fix.** Fix the field named in the problem text.

### Capture failed

**What it means.** Reading an object's data for saving threw an exception.

**Where you see it.** The Console.

**The message.** `[SaveSystem] Capturing WHAT 'SAVE_ID' from OWNER_TYPE failed: MESSAGE CONSEQUENCE`

**The fix.** Fix the error the exception names. For custom data, check your CaptureData. See [Saving complex data](../guide/custom-data.md).

### Restore failed

**What it means.** Putting saved data back into an object threw an exception.

**Where you see it.** The Console.

**The message.** `[SaveSystem] Restoring WHAT 'SAVE_ID' into OWNER_TYPE failed: MESSAGE CONSEQUENCE`

**The fix.** Fix the error the exception names. For custom data, check your RestoreData.

### OnRestored failed

**What it means.** The OnRestored method of a script threw. The restored data is kept.

**Where you see it.** The Console.

**The message.** `[SaveSystem] OnRestored on OWNER_TYPE (save ID 'SAVE_ID') failed: MESSAGE The restored data is kept. Fix the error in that OnRestored method.`

**The fix.** Fix the error in that method. See [React after a restore](../guide/save-data.md#react-after-a-restore-ionrestored).

### Forget with no game profile open

**What it means.** The object's data lives in a game profile, but none is open, so Forget has nothing to forget from.

**Where you see it.** The Console.

**The message.** `[SaveSystem] Forget(OBJECT) did nothing: its data lives in a game profile, and no game profile is open, so there is nowhere to forget it from. Open one first, for example SaveActions.GameProfiles.Get(1).Open(), then call Forget.`

**The fix.** Open a game profile, then call Forget. See [Forgetting saved data for good](../guide/remove-for-good.md#forget-it-then-destroy-it).

### SetSaveId with no Savable Bridge

**What it means.** SetSaveId was called on a script whose GameObject has no Savable Bridge. No ID was set.

**Where you see it.** The Console.

**The message.** `[SaveSystem] SetSaveId on 'NAME' needs a Savable Bridge on the same GameObject, so no ID was set. Add a Savable Bridge component to it.`

**The fix.** Add a Savable Bridge component to that GameObject.

### SetSaveId with an empty ID

**What it means.** SetSaveId was called with empty text. No ID was set.

**Where you see it.** The Console.

**The message.** `[SaveSystem] SetSaveId on 'NAME' needs a non-empty ID, so no ID was set. Pass a unique text, for example goblin.SetSaveId("goblin-1").`

**The fix.** Pass a unique, non-empty text.

### Spawned copy has no save ID

**What it means.** An object was spawned after its scene had loaded, and nobody gave it an ID. It isn't saved.

**Where you see it.** The Console.

**The message.** `[SaveSystem] 'NAME' was spawned after its scene was already loaded, with no SetSaveId call, so it isn't saved. Call its SetSaveId right after Instantiate, before Start: goblin.SetSaveId("a unique id")`

**The fix.** Call SetSaveId right after Instantiate. See [Save spawned copies](../guide/save-objects.md).

## Game profiles

### No game profile open

**What it means.** An action has data that lives in a game profile, but none is open, so the data was not saved.

**Where you see it.** The Console. The text names the settings path to fix it.

**The message.** `[SaveSystem] WHAT_WAS_ASKED has data that lives in a game profile, but no game profile is open, so that data was not saved. Set 'Startup Policy' to 'Auto Set Up' in the save system config (Tools > External Project Tools > Save System > Create Config selects it), or open a game profile first, for example SaveActions.GameProfiles.CreateNew().Open().`

**The fix.** Set Startup Policy to Auto Set Up, or open a game profile first.

### Every game profile ID is taken

**What it means.** A new game profile could not be made because all IDs of the current length are in use.

**Where you see it.** The Console.

**The message.** `[SaveSystem] Could not create the game profile 'NAME': every game profile ID of length LENGTH is taken. Raise GameProfileGuidLength in the save system config.`

**The fix.** Raise GameProfileGuidLength in the config.

### Game profile does not exist

**What it means.** Code tried to open a game profile ID that isn't there.

**Where you see it.** The Console.

**The message.** `[SaveSystem] Could not open the game profile 'ID' because it doesn't exist. Use SaveActions.GameProfiles.All to list existing game profiles, or CreateNew() to make one.`

**The fix.** List the existing ones with `SaveActions.GameProfiles.All`, or make one with `CreateNew()`. See [Game profiles](../guide/save-slots.md).

### Asked to open a game profile that is not there

**What it means.** A MonoSaveActions component was asked to open a game profile by number, but there is none.

**Where you see it.** The Console. Click the message to select the component.

**The message.** `[SaveSystem] 'NAME' was asked to open game profile NUMBER, but there is none. Call NewGame instead, or check SaveActions.GameProfiles.Count first.`

**The fix.** Call NewGame, or check `SaveActions.GameProfiles.Count` first. See [Continue](../guide/save-slots.md#continue-open-the-most-recent).

## Events and handlers

### A save event handler threw

**What it means.** Your handler of a SaveEventBus event threw an exception. The other handlers still ran. The save system is fine.

**Where you see it.** The Console.

**The message.** `[SaveSystem] A handler of SaveEventBus.EVENT in HANDLER threw: MESSAGE The other handlers still ran. Fix the handler; the save system itself is fine.`

**The fix.** Fix the error inside your handler. See [React to loads and saves](../guide/events.md#hear-saves-and-failures).

## Writing and reading files

### Saving null

**What it means.** SaveJson was given null.

**Where you see it.** The Console.

**The message.** `[SaveSystem] Could not turn null into a TYPE save file, so nothing was written. Pass an object with saved fields.`

**The fix.** Pass an object with saved fields.

### Saving a Unity object

**What it means.** SaveJson was given a UnityEngine.Object, which can't be written as a save file.

**Where you see it.** The Console.

**The message.** `[SaveSystem] Could not turn TYPE, a UnityEngine.Object, into a save file, so nothing was written. Save plain data instead: a class or struct with serializable fields.`

**The fix.** Save a plain class or struct with serializable fields.

### Data could not be turned into text

**What it means.** The serializer threw for this type.

**Where you see it.** The Console.

**The message.** `[SaveSystem] Could not turn TYPE into a save file, so nothing was written: MESSAGE Check that every saved field of TYPE is a serializable type. STACK_TRACE`

**The fix.** Make every saved field a serializable type.

### Could not write the file

**What it means.** The disk write failed. The previous save is untouched.

**Where you see it.** The Console.

**The message.** `[SaveSystem] Could not write the save key 'KEY' to 'PATH': MESSAGE Check that the folder is writable, the disk isn't full and no other program has the file open. The previous save is untouched.`

**The fix.** Check the folder, the free disk space and other programs holding the file.

### Could not read the file

**What it means.** The disk read failed.

**Where you see it.** The Console.

**The message.** `[SaveSystem] Could not read the save key 'KEY' from 'PATH': MESSAGE Check that no other program has the file open.`

**The fix.** Close any other program that has the file open.

### Could not delete the file

**What it means.** The disk delete failed.

**Where you see it.** The Console.

**The message.** `[SaveSystem] Could not delete the save key 'KEY' at 'PATH': MESSAGE Check that no other program has the file open.`

**The fix.** Close any other program that has the file open.

### Save key is empty

**What it means.** A storage key is empty. Keys are built from the save file name.

**Where you see it.** The Console.

**The message.** `[SaveSystem] A save key is empty. Keys are built by SavePathGenerator; check the save file name in the config.`

**The fix.** Give the save file row a name in the config.

### Save key not allowed

**What it means.** A key has characters that are not allowed.

**Where you see it.** The Console.

**The message.** `[SaveSystem] The save key 'KEY' is not allowed. Use letters, digits, '-', '_', '.' and '/' only, for example 'Global/Settings'.`

**The fix.** Use only those characters.

### Method rejected by SaveStorage

**What it means.** A SaveStorage call was given a wrong combination, such as a missing scene or game profile. The text after the colon says which. The matching entries are under Save files.

**Where you see it.** The Console.

**The message.** `[SaveSystem] SaveStorage.METHOD<FILE>: PROBLEM`

**The fix.** Follow the fix in the problem text.

### Pasted text is not a save file

**What it means.** Text given to write a whole file is not valid save file JSON.

**Where you see it.** The Console.

**The message.** `[SaveSystem] The text given for 'KEY' is not a valid save file, so nothing was written. Pass the JSON of a whole save file, such as text read with SaveStorage.ReadText.`

**The fix.** Pass the JSON of a whole save file. See [Read or write a whole file](../guide/whole-files.md#read-write-and-find-the-file).

### Data could not be turned into text for a key

**What it means.** The data for a key could not be written as text.

**Where you see it.** The Console.

**The message.** `[SaveSystem] Could not turn the data for save key 'KEY' into text, so nothing was written. Check that every saved field is serializable.`

**The fix.** Make every saved field serializable.

### Existing file could not be read before saving

**What it means.** The key exists but couldn't be read. Nothing was written, to keep what it holds.

**Where you see it.** The Console.

**The message.** `[SaveSystem] The save key 'KEY' exists but couldn't be read, so nothing was written, to keep whatever it holds. Check that no other program has the file open. The next save tries again.`

**The fix.** Close other programs that hold the file. The next save tries again.

### Unreadable file and its copy could not be kept

**What it means.** The old file can't be read as a save file, and its text couldn't be kept as a copy. Nothing was written over it.

**Where you see it.** The Console.

**The message.** `[SaveSystem] The save key 'KEY' couldn't be read as a save file, and its text couldn't be kept as 'COPY_KEY', so nothing was written over it. Check the save folder can be written to.`

**The fix.** Make sure the save folder can be written to.

### Unreadable file kept as a copy

**What it means.** The old file can't be read as a save file. Its text was kept as a copy, then it was saved over.

**Where you see it.** The Console.

**The message.** `[SaveSystem] The save key 'KEY' couldn't be read as a save file, so its text was kept as 'COPY_KEY' before saving over it. Open that copy to recover the data by hand.`

**The fix.** Open the copy and fix the JSON by hand.

### Corrupt file with no backup

**What it means.** The file is corrupt and its row has Backup unticked, so there is nothing to fall back to. Its saved data was not loaded.

**Where you see it.** The Console. See also [Files on disk](../guide/debug.md#files-on-disk).

**The message.** `[SaveSystem] The save file 'KEY' is corrupt, so its saved data was not loaded. Its save file row has Backup unticked, so there is no backup to fall back to. The next save keeps its text as 'COPY_KEY' before replacing it; fix the JSON there by hand to recover the data.`

**The fix.** Fix the JSON in the kept copy. Tick Backup on the row so this can't happen again.

### Backup loaded instead

**What it means.** The file was damaged, so its backup was loaded. The next save replaces the damaged file.

**Where you see it.** The Console.

**The message.** `[SaveSystem] The save key 'KEY' PROBLEM, so its backup was loaded instead. The next save replaces it. Check what damaged the file, for example a program closing during a save.`

**The fix.** Find out what damaged the file, for example a program closing during a save.

### File and backup both unreadable

**What it means.** Neither the file nor its backup can be read. Its saved data was not loaded.

**Where you see it.** The Console.

**The message.** `[SaveSystem] The save key 'KEY' and its backup are both unreadable, so its saved data was not loaded. The next save keeps its text as 'COPY_KEY' before replacing it; fix the JSON there by hand to recover the data.`

**The fix.** Fix the JSON in the kept copy by hand.

### Save file not saved

**What it means.** A save was skipped. The reason follows in the text.

**Where you see it.** The Console.

**The message.** `[SaveSystem] The save file 'KEY' was not saved, REASON`

**The fix.** Follow the reason in the text.

## Upgrades and backups

### Save file from a newer or unknown format version

**What it means.** The file's format version can't be upgraded: a step is missing or failed. The file is not loaded.

**Where you see it.** The Console.

**The message.** `[SaveSystem] The save file 'KEY' is at format version VERSION, but CAUSE. NOT_LOADED Update the Abstract Pixel Library, or report this file to its makers.`

The cause reads `there is no upgrade step from format version N to N+1`, or `the upgrade step STEP (format version N to N+1) failed: PROBLEM`.

**The fix.** Update the Abstract Pixel Library, or report the file to its makers.

### Upgraded file does not read

**What it means.** The format upgrade ran, but the result isn't a save file.

**Where you see it.** The Console.

**The message.** `[SaveSystem] The save file 'KEY' was upgraded from format version VERSION to CURRENT, but the result doesn't read as a save file. NOT_LOADED Report this file to the makers of the Abstract Pixel Library.`

**The fix.** Report the file to the makers of the library.

### Upgrade skipped: text could not be read

**What it means.** A file needs an upgrade. Its text couldn't be read to make a safety copy first, so it was not upgraded.

**Where you see it.** The Console.

**The message.** `[SaveSystem] The save file 'KEY' needs an upgrade, but its text couldn't be read to copy it to 'COPY_KEY' first, so it was not upgraded. Check that no other program has the file open.`

**The fix.** Close other programs that hold the file.

### Upgrade skipped: copy could not be made

**What it means.** The safety copy couldn't be written, so the file was not upgraded and is not saved over.

**Where you see it.** The Console.

**The message.** `[SaveSystem] The save file 'KEY' needs an upgrade, but its original couldn't be copied to 'COPY_KEY' first, so it was not upgraded and is not saved over. Check that the save folder can be written to.`

**The fix.** Make sure the save folder can be written to.

### File is from a newer format

**What it means.** The file was written by a newer save system. It was loaded as is and won't be saved over this session.

**Where you see it.** The Console.

**The message.** `[SaveSystem] The save key 'KEY' has FormatVersion VERSION, but this save system writes CURRENT. It was loaded as is, and it will not be saved over this session. Run the game with the newer build, or update this one.`

**The fix.** Run the game with the newer build, or update this one.

### Data is from a newer game version

**What it means.** A newer game build wrote this data, so this build can't upgrade it.

**Where you see it.** The Console.

**The message.** `[SaveSystem] WHAT_IS_UPGRADED, which is newer than this game's data version CURRENT. A newer game build wrote it. CONSEQUENCE Load it with that newer build.`

**The fix.** Load it with that newer build. See [Migration](../guide/migration.md).

### A data upgrade step failed

**What it means.** An upgrade step threw, or no step exists for that version. The file as it was before the upgrade is kept.

**Where you see it.** The Console.

**The message.** `[SaveSystem] WHAT_IS_UPGRADED, but CAUSE. CONSEQUENCE FIX The file as it was before the upgrade is kept in 'COPY_KEY'.`

The cause reads `there is no upgrade step from data version N to N+1`, or `the upgrade step STEP (data version N to N+1) failed: PROBLEM`.

**The fix.** Follow the fix in the text, then load again. The kept copy holds the original.

### Upgrade step could not be created

**What it means.** An upgrade step has no constructor without parameters, so it is not used.

**Where you see it.** The Console.

**The message.** `[SaveSystem] The upgrade step CLASS couldn't be created, so it is not used: MESSAGE Give it a constructor without parameters.`

**The fix.** Give the step a constructor without parameters.

### Two upgrade steps from one version

**What it means.** A data class has more than one upgrade step from the same data version. Only the first is used.

**Where you see it.** The Console.

**The message.** `[SaveSystem] CLASS has more than one upgrade step from data version VERSION: NAMES. Only the first is used. Delete the others, or set the right FromDataVersion on them.`

**The fix.** Delete the extra steps, or set the right FromDataVersion on them.

## Editor checks

### Play mode blocked by a bad field

**What it means.** The after-compile scan found a [Save] field error. The same text is used by the Play mode guard and the build check.

**Where you see it.** The Console after a compile, when you press Play, and when you build.

**The message.** `PROBLEM Play mode won't start, and builds will fail, until the field is fixed.`

The problem text is one of the four field entries under Saved objects and IDs.

**The fix.** Fix the field the problem names. See [Mistakes the editor blocks](../guide/debug.md#mistakes-the-editor-blocks).

### Warning on a saved script

**What it means.** The editor found a problem on a saved script, such as a save file with no row.

**Where you see it.** The Console, starting with a link to the script.

**The message.** `[SaveSystem] SCRIPT_LINK PROBLEM`

**The fix.** Follow the problem text. The entries under Save files cover the common ones.

### Game save files code not written

**What it means.** The generated GameSaveFiles.cs was not written because two rows clash.

**Where you see it.** The Console, when you press Update save file classes.

**The message.** `[SaveSystem] GameSaveFiles.cs was not written: DESCRIPTION OF THE CLASH Rename one of the rows in the save system config, then press Update save file classes.`

**The fix.** Rename one of the rows, then press **Update save file classes** again.

### Savable Bridge came back with a new ID

**What it means.** A saved script still needs its Savable Bridge, so the bridge was added again. It has a new ID, so older save data of this object no longer loads under it.

**Where you see it.** The Console, after you remove a Savable Bridge.

**The message.** `[SaveSystem] NAME still saves, so it needs its Savable Bridge. It came back with a new ID, so this object's save data from before no longer loads under it. Remove the saved scripts first if you don't want NAME saved.`

**The fix.** Remove the saved scripts first if you don't want the object saved.

### Save system guide not found

**What it means.** The editor couldn't find the docs.

**Where you see it.** The Console, when you open the guide.

**The message.** `[SaveSystem] Can't find the save system guide. It ships in the Abstract Pixel Library package under Modules/SaveSystem/Documentation/index.html. Reinstall the package, or open that file from the package folder.`

**The fix.** Reinstall the package, or open that file from the package folder.

### Docs scene button found nothing

**What it means.** A scene button in the docs couldn't find its sample scene, so nothing was selected.

**Where you see it.** The Console, after you press a scene button in the docs.

**The message.** `[SaveSystem] The docs' scene button couldn't find 'ASSET_PATH', so nothing was selected. Reinstall the Abstract Pixel Library package, or open the sample scene from the Project window.`

**The fix.** Reinstall the package, or open the sample scene from the Project window.
