# Shadow Quality <!-- level 1 -->

<!-- layout new -->

A dropdown for how far, how sharp and how detailed shadows are.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/GraphicsSetting/ShadowSetting/ShadowQualitySetting.cs" "Select ShadowQualitySetting.cs" -->

## What the player sees and what it changes

Low, Medium, High or Ultra. It sets the URP asset's shadow distance, cascade count, shadow map sizes and bias. It writes into the URP asset Unity uses right now. In the Editor, the URP Asset Guard puts the asset back when Play mode ends.

## Use it when, leave it out when

- **Use it when** your game has real-time shadows.
- **Leave it out when** your game has no real-time shadows, or is 2D.

## Default and options

| Option | Distance | Cascades | Shadow map size |
|---|---|---|---|
| Low | 30 m | 1 | 512 |
| Medium (Default) | 75 m | 2 | 1024 |
| High | 150 m | 4 | 2048 |
| Ultra | 250 m | 4 | 4096 |

Depth and normal bias are 1 for every option. Change the values in the Registry on the Settings Page.

## Scene setup

None.

## Rules

None.

## What it needs

URP.

## Steam Deck

Low or Medium.

## Add or remove it

Press **+ Add Setting** on the Settings Page, or call `SettingsRegistryEditing.Add<ShadowQualitySetting>` from an Editor script. To leave it out, untick it on the Settings Page. To remove it, use its **⋯** menu. Saved values stay in the save file either way. Steps: [Add or remove a Setting](add-and-remove.md).

## Related

- [Graphics Preset](graphics-preset.md)
- [Settings catalog](catalog.md)
