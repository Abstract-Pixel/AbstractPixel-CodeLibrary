namespace AbstractPixel.Settings
{
    /// <summary>Finds the sensitivity and inversion Setting for one camera axis and device.</summary>
    internal static class CameraAxisSettings
    {
        internal static BaseCameraSensitivitySetting Sensitivity(CameraAxisTarget axis, bool isGamepad)
        {
            if (axis == CameraAxisTarget.HorizontalX)
            {
                if (isGamepad)
                {
                    return SettingsActions.Get<GamepadXSensitivitySetting>();
                }
                return SettingsActions.Get<MouseXSensitivitySetting>();
            }
            if (isGamepad)
            {
                return SettingsActions.Get<GamepadYSensitivitySetting>();
            }
            return SettingsActions.Get<MouseYSensitivitySetting>();
        }

        internal static BaseCameraInversionSetting Inversion(CameraAxisTarget axis)
        {
            if (axis == CameraAxisTarget.HorizontalX)
            {
                return SettingsActions.Get<HorizontalCameraInversionSetting>();
            }
            return SettingsActions.Get<VerticalCameraInversionSetting>();
        }
    }
}
