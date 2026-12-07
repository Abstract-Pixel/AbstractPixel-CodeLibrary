// The code example of the API page SettingApplier.md, copied here so it must compile (SettingsApiCoverageTests checks they match).
using AbstractPixel.Settings;
using UnityEngine;

namespace AbstractPixel.Settings.Tests.ApiExamples
{
    public class CameraFovApplier : SettingApplier<FOVSetting>
    {
        [SerializeField] private Camera targetCamera;

        protected override void Apply(FOVSetting setting)
        {
            targetCamera.fieldOfView = setting.CurrentValue;
        }
    }
}
