# Graphics Preset <!-- level 1 -->

<!-- layout new -->

One dropdown that sets many Graphics Settings at once: Low, Medium, High, Ultra, then Custom.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/GraphicsSetting/GraphicsPresetSetting/GraphicsPresetSetting.cs" "Select GraphicsPresetSetting.cs" -->

## What the player sees and what it changes

- A dropdown with one entry per row of your Preset table, then **Custom**.
- Picking an entry sets Unity's quality level (`QualitySettings.SetQualityLevel`) to the one that row names, then sets each Setting in that row to its value.
- It also picks the [Upscaler](upscaler.md) and the [Upscaler Quality](upscaler.md#upscaler-quality) for the entry: the lowest entry gets Performance, the highest Native.
- When the player changes one of those Settings by hand, the Preset shows the entry that matches, or Custom.

## Use it when, leave it out when

- **Use it when** your game has more than three or four Graphics Settings. Most players pick a Preset and never open the rest.
- **Leave it out when** your game has almost no Graphics Settings, or one fixed look.

## Default and options

- The entries come from your Preset table on the Settings Page. With an empty table it makes one entry per Unity quality level, plus Custom.
- The Default is the third entry (usually High) when there are more than two, else the first.
- The save holds the entry's name, so reordering the table doesn't change what players picked.

## Scene setup

None.

## Rules

No [Dependency Rule](term:dependency-rule) of its own. Custom never changes other Settings.

## What it needs

URP and at least one Unity quality level (Project Settings > Quality).

## Steam Deck

Low or Medium usually holds 60 FPS on the Steam Deck. Use the Preset table to set what each entry means for your game.

## Add or remove it

Press **+ Add Setting** on the Settings Page, or call `SettingsRegistryEditing.Add<GraphicsPresetSetting>` from an Editor script. To leave it out, untick it on the Settings Page. To remove it, use its **⋯** menu. Saved values stay in the save file either way. Steps: [Add or remove a Setting](add-and-remove.md).

## Related

- [Picture Settings: Graphics Preset](../guide/picture-settings.md#graphics-preset)
- [GraphicsPresetSetting](../api/GraphicsPresetSetting.md)
- [Settings catalog](catalog.md)
