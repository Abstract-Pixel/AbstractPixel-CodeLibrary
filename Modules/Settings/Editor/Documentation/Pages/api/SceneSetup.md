# Scene setup

<!-- layout new -->

Scene setup adds the components some Settings need in a scene: the FOV Setting Applier on the camera, the Terrain Setting Applier on terrains, and camera sensitivity Appliers on Cinemachine cameras.

> [!NOTE]
> Internal: read this to understand how Settings work. Game code does not call it.

<!-- type-header AbstractPixel.Settings.Editor.SceneSetupRunner -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Editor/SceneSetup/SceneSetupRunner.cs" "Select the script" -->

## When you use it

From card "4. Scenes" on the Settings Page (Set up this scene now), or on every scene save when Set up scenes on save is ticked.

## Main parts

- **Set up this scene now**: adds what the open scene is missing and says so in the Console.
- **Set up scenes on save**: does the same each time you save a scene.

## Related

- [Settings Page guide: scenes](../guide/settings-page.md#scenes-what-the-settings-need)

<!-- members AbstractPixel.Settings.Editor.SceneSetupRunner -->
