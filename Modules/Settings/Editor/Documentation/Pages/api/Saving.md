# Saving and save forms

<!-- layout new -->

How Settings are saved: one settings file per player, one value per Save Key. The Settings Manager saves about a second after a change, so you never call Save.

> [!NOTE]
> Internal: read this to understand how Settings work. Game code does not call it.

<!-- type-header AbstractPixel.Settings.SettingsDTO -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Data/SettingsDTO.cs" "Select the script" -->

## When you use it

Read this to understand what is in the file, or before renaming a Setting (keep its Save Key).

## Main parts

- `SettingsDTO`: the saved file's shape: one list each of whole numbers, numbers, text and on/off values.
- **SettingSaveKey attribute**: keeps the old Save Key when you rename a Setting class.
- **Save forms**: a Setting may save in its own form. The Graphics Preset saves its entry's name, the Resolution its size and the Upscaler its id, not a list position.

## Related

- [Renaming a Setting](../guide/make-your-own-setting.md#renaming-a-setting)
- [Startup](SettingsStartup.md)

<!-- members AbstractPixel.Settings.SettingsDTO -->

<!-- members AbstractPixel.Settings.SettingSaveKeyAttribute -->
