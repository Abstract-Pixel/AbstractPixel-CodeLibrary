# Volume Settings

<!-- layout new -->

The volume Settings: Master, Music, SFX, Ambience and UI. Each sets an exposed Audio Mixer parameter (plain Unity audio), and a BroAudio category when BroAudio is installed.

<!-- type-header AbstractPixel.Settings.AudioVolumeSetting -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/AudioSettings/AudioVolumeSetting.cs" "Select the script" -->

## When you use it

Add the ones your game has sounds for. Without BroAudio, point each one at your Audio Mixer groups.

## Main parts

- `CurrentValue`: the volume from 0 to 1. The Row shows 0 to 100%.
- `NavigationStep`: how far one gamepad or key press moves the slider.

## Example

```csharp
using AbstractPixel.Settings;

public static class MusicFader
{
    public static void HalfMusic()
    {
        SettingsActions.Set<MusicVolumeSetting>(0.5f);
    }
}
```

## Related

- [Troubleshooting: sound](../guide/troubleshooting.md#sound)
- [Value Setting bases](ValueSettings.md)

<!-- members AbstractPixel.Settings.AudioVolumeSetting -->

<!-- members AbstractPixel.Settings.MasterVolumeSetting -->

<!-- members AbstractPixel.Settings.MusicVolumeSetting -->

<!-- members AbstractPixel.Settings.SFXVolumeSetting -->

<!-- members AbstractPixel.Settings.AmbienceVolumeSetting -->

<!-- members AbstractPixel.Settings.UIVolumeSetting -->
