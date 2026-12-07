# API

<!-- layout new -->

One page per important script: its job, when you use it, its main parts and a short example. Start with **Daily**: most games need nothing else.

## Daily

What game code calls every day.

- [SettingsActions](SettingsActions.md): The one door game code uses to read, write, reset and listen to Settings.
- [SettingsRegistry](SettingsRegistry.md): The asset that lists your game's Settings, grouped by Category.
- [BaseSetting](BaseSetting.md): The base of every Setting.
- [Changed event](Changed.md): The Changed event tells you a Setting got a new value.

## Built-in Settings

The Settings the library ships. Add them on the Settings Page.

- [GraphicsPresetSetting](GraphicsPresetSetting.md): The Preset: one dropdown (for example Low, Medium, High, Ultra, Custom) that sets several graphics Settings at once and picks the Unity quality level.
- [UpscalerSetting](UpscalerSetting.md): The Upscaler Setting picks the URP upscaler: Off, or for example STP or FSR, by Unity version.
- [RenderScaleSetting](RenderScaleSetting.md): Render scale sets how big the 3D picture is drawn compared to the screen, as a slider.
- [ResolutionSetting](ResolutionSetting.md): Resolution lists the screen sizes the monitor supports and sets the one the player picks.
- [ScreenModeSetting (display mode)](ScreenModeSetting.md): Display mode: full screen, borderless window or window, as a dropdown.
- [BrightnessSetting](BrightnessSetting.md): Brightness adds a Brightness Offset to each level's own exposure, through the Settings Volume.
- [Volume Settings](AudioVolumeSetting.md): The volume Settings: Master, Music, SFX, Ambience and UI.
- [FpsCounterSetting](FpsCounterSetting.md): The FPS counter: off, frames per second, or frames plus frame time, drawn in a corner of the screen.
- [UIScaleSetting](UIScaleSetting.md): UI scale makes every Canvas bigger or smaller, as a slider.

## Making your own

The bases you inherit to make your own Setting or Applier.

- [Value Setting bases](ValueSettings.md): The value bases you inherit to make your own Setting.
- [SettingApplier](SettingApplier.md): An Applier is a component that puts one Setting's value onto its own object.

## Menu and UI

The scripts on the menu prefab.

- [SettingsMenuRows (Rows)](SettingsMenuRows.md): Holds the menu's Row prefabs, one for each Row type.
- [TabController and TabPanel](TabController.md): Switches the menu's tabs: one `TabButton` and one `TabPanel` per Category.
- [DeviceFamilyVisibilityToggler](DeviceFamilyVisibilityToggler.md): Shows or hides objects by the device the player used last (keyboard and mouse, or gamepad), and moves the selection if the selected object hides.
- [Back handling](BackHandling.md): How the player leaves the menu: the Back button, and Escape or the gamepad's cancel button.

## Editor tools

Windows and Editor code for setting up.

- [Settings Page](SettingsPage.md): The Settings Page, in Project Settings.
- [SettingsRegistryEditing](SettingsRegistryEditing.md): Adds a Setting to a Registry from Editor code, with Undo, the same way the Settings Page's add button does.
- [Scene setup](SceneSetup.md): Scene setup adds the components some Settings need in a scene: the FOV Setting Applier on the camera, the Terrain Setting Applier on terrains, and camera sensitivity Appliers on Cinemachine cameras.
- [Make a copy](MakeACopy.md): Make a copy copies a Setting, a Row type, the menu or a whole Registry into your project, so you can change the copy.

## Good to know (internal)

Read these to understand how it works. Don't call them.

- [Dependency Rules](DependencyRules.md): A Dependency Rule decides whether a Setting is Available, from other Settings' values.
- [Saving and save forms](Saving.md): How Settings are saved: one settings file per player, one value per Save Key.
- [SettingsStartup (startup)](SettingsStartup.md): Starts the Settings Manager before any scene's `Awake`, loads the saved values, and saves when a save is due.
- [SettingsVolume](SettingsVolume.md): The Settings Volume: one hidden global post-processing Volume the Settings Manager makes at startup.
- [UrpAssetGuard](UrpAssetGuard.md): Keeps your URP asset unchanged in the Editor: graphics Settings change it during Play mode, and the guard puts the old values back when Play stops.
