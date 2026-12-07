# FpsCounterSetting

<!-- layout new -->

The FPS counter: off, frames per second, or frames plus frame time, drawn in a corner of the screen.

<!-- type-header AbstractPixel.Settings.FpsCounterSetting -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/DisplaySettings/FpsCounter/FpsCounterSetting.cs" "Select the script" -->

## When you use it

Add it if players want to see performance. It makes its own overlay, so nothing goes in your scenes.

## Main parts

- `SelectedOption`: the chosen `FpsCounterMode`.
- `FpsCounterMode`: Off, FramesPerSecond or FramesAndFrameTime.

## Example

```csharp
using AbstractPixel.Settings;

public static class FpsToggle
{
    public static void ShowFps()
    {
        SettingsActions.Set<FpsCounterSetting>((int)FpsCounterMode.FramesPerSecond);
    }
}
```

## Related

- [Value Setting bases](ValueSettings.md)

<!-- members AbstractPixel.Settings.FpsCounterSetting -->

<!-- members AbstractPixel.Settings.FpsCounterMode -->
