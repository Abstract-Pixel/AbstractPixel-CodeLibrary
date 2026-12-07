# Add or remove a Setting <!-- level 1 -->

<!-- layout new -->

Every catalog page ends with "Add or remove it". This page says how, once, and what happens to values players already saved.

## Add a Setting

On the Settings Page (**Project Settings > Abstract Pixel > Settings**):

1. Click the [Category](term:category) the Setting belongs in.
2. Press **+ Add Setting**. The list shows only Settings that are not in your [Registry](term:registry) yet.
3. Pick it. It starts with its [Default](term:default).

From an Editor script, `SettingsRegistryEditing.Add` does the same. It records Undo and saves the Registry, and returns false when the Setting is already there.

**AddFieldOfView.cs** (in an Editor folder): adding Field of View to the Gameplay Category.

```cs
using AbstractPixel.Settings;
using AbstractPixel.Settings.Editor;

public static class AddFieldOfView
{
    public static bool Run(SettingsRegistry registry)
    {
        return SettingsRegistryEditing.Add<FOVSetting>(registry, SettingCategory.Gameplay);
    }
}
```

Then press **Add its Row to your menus**, the button that shows next to **+ Add Setting**, so the menu gets a Row for it.

## Switch a Setting off

The safe choice when you are not sure. On the Settings Page, untick the box at the start of the Setting's line ("In this game").

- It is never applied, and Fill Rows makes no Row for it. Delete a Row it already has by hand.
- Its saved value stays in the save file, so switching it back on later gives players their old value.

## Remove a Setting

On the Settings Page, open the Setting's **⋯** menu and choose **Remove Setting**. Its Row leaves the menu too, and Ctrl+Z brings it back with all its values.

- Values players saved for it stay in the save file. They are never read, and they do no harm.
- If you add it back later, players get their old value back, because the [Save Key](term:save-key) is the class name.
- Game code that still calls `SettingsActions.Get` for it gets null and logs one error naming the Registry. Remove those calls too.

> [!WARNING]
> **Don't rename a Setting class after release without `[SettingSaveKey]`.** The Save Key is the class name, so a plain rename makes every player start again from the Default. See [renaming a Setting](../guide/make-your-own-setting.md#renaming-a-setting).

## Related

- [Settings catalog](catalog.md)
- [SettingsRegistryEditing](../api/SettingsRegistryEditing.md)
- [Saving and save forms](../api/Saving.md)
