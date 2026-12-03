using System;

namespace AbstractPixel.Settings.PlayModeTests
{
    // A Setting that only stores its value, so the test checks saving and nothing else.
    [Serializable]
    public sealed class TestToggleSetting : BoolSetting
    {
    }
}
