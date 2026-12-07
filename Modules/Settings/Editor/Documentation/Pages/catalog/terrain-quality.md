# Terrain Quality <!-- level 1 -->

<!-- layout new -->

A dropdown for how detailed Unity Terrains are: ground detail, grass and tree distances.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/GraphicsSetting/TerrainQuality/TerrainQualitySetting.cs" "Select TerrainQualitySetting.cs" -->
<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/GraphicsSetting/TerrainQuality/TerrainSettingApplier.cs" "Select TerrainSettingApplier.cs" -->

## What the player sees and what it changes

Low, Medium, High or Ultra. For each Terrain it sets pixel error, base map distance, detail density and distance, tree distance, billboard start, fade length and the most full-detail trees. The values per option are in `TerrainQualityPresets.cs`.

## Use it when, leave it out when

- **Use it when** your game uses Unity Terrains.
- **Leave it out when** your game has no Terrain.

## Default and options

Default: Medium.

## Scene setup

- Terrains that are on when the value is applied change by themselves.
- A Terrain that turns on later (in a scene loaded after the start, or switched on by a trigger) needs a **Terrain Setting Applier** on its GameObject.

## Rules

None.

## What it needs

Nothing beyond the package.

## Steam Deck

Low or Medium.

## Add or remove it

Press **+ Add Setting** on the Settings Page, or call `SettingsRegistryEditing.Add<TerrainQualitySetting>` from an Editor script. To leave it out, untick it on the Settings Page. To remove it, use its **⋯** menu. Saved values stay in the save file either way. Steps: [Add or remove a Setting](add-and-remove.md).

## Related

- [Appliers](../guide/appliers.md)
- [SettingApplier](../api/SettingApplier.md)
- [Settings catalog](catalog.md)
