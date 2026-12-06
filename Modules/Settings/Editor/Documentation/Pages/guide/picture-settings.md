# Picture Settings <!-- level 1 -->

<!-- layout new -->

Picture Settings change how the game looks: brightness, motion blur and the Graphics Preset. They need nothing in your scenes.

## Settings Volume

The [Settings Volume](term:settings-volume) is one hidden global post-processing Volume. The Settings Manager creates it when Play starts. It lives across scenes and has the highest priority, so its overrides win in every level.

Your scenes and their Volume profile assets are never changed. Picture Settings such as brightness and motion blur write only into the Settings Volume.

## Brightness

Brightness adds a [Brightness Offset](term:brightness-offset) to the exposure the level was designed with. A dark level stays darker than a bright one at every brightness.

- The range is -2 to 2, and the Default is 0.
- A local Volume, such as a tunnel, sets its own exposure. The global Settings Volume would hide it, so each such Volume gets a twin at runtime: same shape, blend distance and weight, with the local exposure plus the Brightness Offset. The twins go away with their scene.

## Graphics Preset

The [Preset](term:preset) is the Graphics Preset Setting. Choosing Low, Medium, High or Ultra sets several other Settings at once.

- Its value is the position in the Preset table (for example Low, Medium, High, Ultra, then Custom as the last entry). It is not a Unity quality level.
- A named entry sets the Unity quality level you gave it in the table, and pushes that row's values to the other graphics Settings.
- **Custom** changes nothing by itself. Changing one of the other graphics Settings by hand makes the Preset read Custom.
- The Preset is not stored as typed. After a load it shows the entry whose values match the other Settings, or Custom if none does.
- A number outside the table falls back to the Default.

To try it, change one graphics Setting and watch the Preset follow. Fill the Preset table on the [Settings Page](settings-page.md#the-settings-page).

> [!NOTE]
> The Upscaler Quality and Render Scale are part of the match: see [Upscaler](upscaler.md).
