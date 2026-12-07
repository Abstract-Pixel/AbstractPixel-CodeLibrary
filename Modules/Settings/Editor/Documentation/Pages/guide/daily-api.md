# Daily API <!-- level 0 -->

<!-- layout new -->

Five calls cover daily use. They work from any `Awake`, because the Settings Manager starts first.

## The five calls

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Samples/01 Settings Menu/Scripts/DailyApiExample.cs" "Select DailyApiExample.cs" -->

```csharp
using AbstractPixel.Settings;

public class DailyApiExample : UnityEngine.MonoBehaviour
{
    private void Awake()
    {
        // 1. Read. Before it is Loaded, a Setting holds its Default.
        float volume = SettingsActions.Get<MasterVolumeSetting>().CurrentValue;

        // 2. Write: applies, updates Rows, saves about a second later.
        SettingsActions.Set<MasterVolumeSetting>(0.5f);

        // 3. React to one Setting's changes.
        SettingsActions.Get<MasterVolumeSetting>().OnValueChanged += newValue => UnityEngine.Debug.Log(newValue);

        // 4. Run when the saved values are read (now, if already read).
        SettingsActions.WhenLoaded(() => UnityEngine.Debug.Log("Settings ready"));
    }

    public void ResetAudio()
    {
        // 5. Back to Defaults: one Category, or all with no argument.
        SettingsActions.ResetToDefaults(SettingCategory.Audio);
    }
}
```

- **Loaded** is the moment every Setting has its player's value back and has been applied. Game code that reads Settings waits for it.
- **Save** writes every value to the player's settings file. Only the Settings Manager saves, so you never call it.
- **Reset to Defaults** puts one Category, or all of them, back to the Default, applies and saves.

## How a change travels

```text
SettingsActions.Set (or a Row)
   -> the Setting stores the value and applies it
   -> Changed: Rows, Appliers and your listeners update
   -> about 1 second later: the Settings Manager saves
```

Game code listens to `Changed` or uses an [Applier](appliers.md). It never needs to poll.

## More

`SettingsActions.AnySettingChanged` (any Setting; gives the Setting), `SettingsActions.HasLoaded` and `SettingsActions.OnSettingsLoaded`.

Both `Get` and `Set` find the Setting by class, so the Registry must list it. If it does not, the Console error names the Registry.

> [!NOTE]
> A number outside a dropdown's list falls back to the Default. See [Graphics Preset](picture-settings.md#graphics-preset).
