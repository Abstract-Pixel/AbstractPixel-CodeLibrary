# Texture Quality <!-- level 1 -->

<!-- layout new -->

A dropdown for how sharp textures are. Smaller textures use less graphics memory.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/GraphicsSetting/TextureQualitySetting.cs" "Select TextureQualitySetting.cs" -->

## What the player sees and what it changes

Full, Half, Quarter or Eighth. It sets Unity's `QualitySettings.globalTextureMipmapLimit` (0 to 3).

## Use it when, leave it out when

- **Use it when** your game has large textures and must run on graphics cards with little memory.
- **Leave it out when** your game is pixel art or uses small textures: lower options only make it blurry.

## Default and options

Default: Full.

## Scene setup

None.

## Rules

None.

## What it needs

Textures with mipmaps. A texture without mipmaps doesn't change.

## Steam Deck

Full or Half.

## Add or remove it

Press **+ Add Setting** on the Settings Page, or call `SettingsRegistryEditing.Add<TextureQualitySetting>` from an Editor script. To leave it out, untick it on the Settings Page. To remove it, use its **⋯** menu. Saved values stay in the save file either way. Steps: [Add or remove a Setting](add-and-remove.md).

## Related

- [Graphics Preset](graphics-preset.md)
- [Settings catalog](catalog.md)
