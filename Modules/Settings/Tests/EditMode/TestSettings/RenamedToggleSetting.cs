using System;

namespace AbstractPixel.Settings.Tests
{
    // Stands for a Setting whose class was renamed after players already had saves.
    [Serializable]
    [SettingSaveKey("OldToggleSetting")]
    public sealed class RenamedToggleSetting : BoolSetting
    {
    }
}
