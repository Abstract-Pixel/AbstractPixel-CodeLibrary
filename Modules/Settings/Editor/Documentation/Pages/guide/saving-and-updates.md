# Saving and game updates <!-- level 1 -->

<!-- layout new -->

Players' choices are saved for you. This page says where, when, and what happens when you change your game after release.

## Where values are saved

To [save](term:save) means writing every Setting's value to the player's settings file. The Save System's Settings file holds it, next to the game's other save files.

- The [Settings Manager](term:settings-manager) saves about one second after the last change, so dragging a slider writes the file once.
- It also saves when the game quits.
- Rows and your code never call save.

```text
Player moves a slider
   -> SettingsActions.Set: the Setting stores the value and applies it
   -> Changed: Rows and Appliers update
   -> about 1 second later: the Settings file is written
Next start
   -> the Settings file is read before the first scene
   -> every Setting gets its value back and applies it (Loaded)
```

## Reset to Defaults

[Reset to Defaults](term:reset-to-defaults) puts one Category, or every Setting, back to its [Default](term:default), applies it and saves. Each tab of the menu has a **Reset this tab** button: it resets only that tab's Settings, so a player fixing one tab never loses the others. To reset everything, call `SettingsActions.ResetToDefaults()` from your own button. From code: `SettingsActions.ResetToDefaults(SettingCategory.Audio)`, or no argument for all.

## Changing your game after release

| You change | What players get |
|---|---|
| Add a Setting | Its Default, until they change it. |
| Switch a Setting off | Nothing applies it. Their value stays in the file and comes back if you switch it on again. |
| Remove a Setting | Their value stays in the file, unread. Add it back and they get it back. |
| Rename a Setting class | Their value is lost, unless you add `[SettingSaveKey("OldName")]`. See [Renaming a Setting](make-your-own-setting.md#renaming-a-setting). |
| Change a Default | Only players who never changed that Setting see the new Default. |
| Reorder a dropdown's list | Safe for Resolution, Upscaler and Graphics Preset, which save a name. Other dropdowns save a position: add new options at the end. |

> [!WARNING]
> **Add new dropdown options at the end of the list.** Most dropdowns save the position of the choice, so inserting an option in the middle moves every later player's choice.

## A broken or odd save

- A value of the wrong type is ignored, and the Setting keeps its Default.
- A saved resolution or upscaler that this machine can't use falls back to the Default or Off.
- With no settings file (first start), every Setting starts at its Default. Resolution, Display Mode and Monitor keep what Unity chose, so the game doesn't jump on first start.

See also [Known limits](limits.md) for values outside a slider's range.

## Related

- [Add or remove a Setting](../catalog/add-and-remove.md)
- [Saving and save forms](../api/Saving.md)
