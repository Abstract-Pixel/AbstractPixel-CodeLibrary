using UnityEngine;
using Unity.Cinemachine;

namespace AbstractPixel.Settings.Gameplay
{
    /// <summary>Sets the field of view of the Cinemachine Camera or Camera on this object.</summary>
    public class FOVSettingApplier : SettingApplier<FOVSetting>
    {
        protected override void Apply(FOVSetting setting)
        {
            // A Cinemachine Camera drives its Unity Camera, so it wins when an object has both.
            if (TryGetComponent(out CinemachineCamera cinemachineCamera))
            {
                cinemachineCamera.Lens.FieldOfView = setting.CurrentValue;
                return;
            }
            if (TryGetComponent(out Camera unityCamera))
            {
                unityCamera.fieldOfView = setting.CurrentValue;
                return;
            }
            SettingsLog.Error($"[Settings] FOV Setting Applier on '{name}' found no Camera or Cinemachine Camera. Add one to this object, or remove the Applier.");
        }
    }
}
