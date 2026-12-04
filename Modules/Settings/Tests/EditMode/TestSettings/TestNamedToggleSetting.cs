using System;

namespace AbstractPixel.Settings.Tests
{
    // A Setting with a name and description, so the Settings Page search has words to find.
    [Serializable]
    public sealed class TestNamedToggleSetting : BoolSetting
    {
        public TestNamedToggleSetting(string displayName, string description)
        {
            Metadata = new SettingMetadata { DisplayName = displayName, Description = description };
        }
    }
}
