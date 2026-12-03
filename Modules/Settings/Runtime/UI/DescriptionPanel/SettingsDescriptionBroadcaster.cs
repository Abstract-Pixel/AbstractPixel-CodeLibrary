namespace AbstractPixel.Settings
{
    internal static class SettingsDescriptionBroadcaster
    {
        public static void BroadcastFocusPayload(ISettingUIBinding settingBinding)
        {
            if (settingBinding == null || settingBinding.BoundSetting == null)
            {
                return;
            }

            SettingFocusPayload focusPayload = new SettingFocusPayload(settingBinding.BoundSetting.Metadata);
            SettingUIFocusEvents.RaiseFocusGained(focusPayload);
        }
    }
}
