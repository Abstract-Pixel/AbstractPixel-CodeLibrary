# Sample 07: Whole files with SaveStorage <!-- level 3 -->

<!-- layout new -->

A debug screen that reads, copies, pastes and deletes the open game profile's save file as JSON text. `SaveStorage` is for tools and debug buttons: look inside a save, copy a player's save to reproduce a bug, reset one file.

## Find it in <!-- level 3 -->

Open the scene, then use Select to find the object in the Hierarchy.

<!-- locate "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/07 Whole Files With SaveStorage/Whole Files With SaveStorage.unity" "Save File Viewer" "SaveFileViewer" -->

## Try it in Play mode <!-- level 3 -->

Open `07 Whole Files With SaveStorage/Whole Files With SaveStorage.unity` and press Play.

1. Press Count a visit, then Save. The file's text shows the visit count under visits.
2. Press Copy the file's text. Count two more visits.
3. Press Paste text into the file. The visits go back to what the copied text says, in the running game.
4. Press Delete the file to start this game profile's file over.

You should see: Pasting text that is not a whole save file logs an error and changes nothing.

## What to look at in the code <!-- level 3 -->

`SaveFileViewer.cs` calls `SaveStorage.ReadText`, `WriteText`, `Delete` and `GetFilePath` for the GameProfile file. `VisitCounter.cs` is an ordinary `[Save]` script, there to give the file something to show.

```cs source=lib:Modules/SaveSystem/Samples/07 Whole Files With SaveStorage/Scripts/VisitCounter.cs
```

`SaveStorage` also works in edit mode, so an editor window can read and fix save files without pressing Play.

## Read more

The guide: [Whole files](../guide/whole-files.md).

Previous: [Sample 06: Custom data with ISavable](custom-data-with-isavable.md) · Next: [Sample 08: ScriptableObject](scriptableobject.md)
