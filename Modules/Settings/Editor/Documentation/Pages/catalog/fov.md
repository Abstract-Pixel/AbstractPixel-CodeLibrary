# Field of View <!-- level 1 -->

<!-- layout new -->

A slider for how wide the camera sees.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/DisplaySettings/FOVSetting.cs" "Select FOVSetting.cs" -->

## What the player sees and what it changes

A slider. It sets the field of view of each camera that has a **FOV Setting Applier**. On an object with a Cinemachine Camera, it sets the Cinemachine lens; otherwise the Unity Camera.

## Use it when, leave it out when

- **Use it when** your game is first-person or third-person 3D. Wider views help players who feel motion sick.
- **Leave it out when** your game is 2D, top-down, or uses an orthographic camera.

## Default and options

Stored from 40 to 120 degrees, shown from 30 to 120. Default 60.

## Scene setup

Add **FOV Setting Applier** to each camera whose view the player sets: the GameObject with the Camera or the Cinemachine Camera. Without one, the slider moves but no camera changes. The Scene setup can add it to your main camera for you: see [Scene setup](../api/SceneSetup.md).

## Rules

None.

## What it needs

A Camera, or Cinemachine 3 for a Cinemachine Camera.

## Steam Deck

Nothing special.

## Add or remove it

Press **+ Add Setting** on the Settings Page, or call `SettingsRegistryEditing.Add<FOVSetting>` from an Editor script. To leave it out, untick it on the Settings Page. To remove it, use its **⋯** menu. Saved values stay in the save file either way. Steps: [Add or remove a Setting](add-and-remove.md).

## Related

- [Appliers](../guide/appliers.md)
- [SettingApplier](../api/SettingApplier.md)
- [Settings catalog](catalog.md)
