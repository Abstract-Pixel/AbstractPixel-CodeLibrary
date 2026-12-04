// Needs Cinemachine 3: without it this component does not exist, and objects that held it show a Missing Script.
#if ABSTRACTPIXEL_CINEMACHINE
using UnityEngine;
using Unity.Cinemachine;
using AbstractPixel.Core;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Sets the look gain of the Cinemachine input axes on this object from the camera sensitivity and inversion
    /// Settings of the device the player last used.
    /// </summary>
    [RequireComponent(typeof(CinemachineInputAxisController))]
    public class CinemachineCameraAxisApplier : MonoBehaviour
    {
        private void OnEnable()
        {
            SettingsActions.AnySettingChanged += HandleSettingChanged;
            InputDeviceTracker.OnDeviceFamilyChanged += HandleDeviceFamilyChanged;
            SettingsActions.WhenLoaded(ApplyBothAxes);
        }

        private void OnDisable()
        {
            SettingsActions.AnySettingChanged -= HandleSettingChanged;
            InputDeviceTracker.OnDeviceFamilyChanged -= HandleDeviceFamilyChanged;
        }

        private void HandleSettingChanged(ISettingBackend setting)
        {
            if (setting is BaseCameraSensitivitySetting || setting is BaseCameraInversionSetting)
            {
                ApplyBothAxes();
            }
        }

        private void HandleDeviceFamilyChanged(DeviceFamily deviceFamily)
        {
            ApplyBothAxes();
        }

        private void ApplyBothAxes()
        {
            // WhenLoaded may run after this object was disabled or destroyed.
            if (this == null || isActiveAndEnabled == false)
            {
                return;
            }
            bool isGamepad = InputDeviceTracker.IsLastUsedDeviceOnlyGamepad();
            CinemachineInputAxisController axisController = GetComponent<CinemachineInputAxisController>();
            axisController.Controllers[(int)CameraAxisTarget.HorizontalX].Input.Gain = GainFor(CameraAxisTarget.HorizontalX, isGamepad);
            axisController.Controllers[(int)CameraAxisTarget.VerticalY].Input.Gain = GainFor(CameraAxisTarget.VerticalY, isGamepad);
        }

        private static float GainFor(CameraAxisTarget axis, bool isGamepad)
        {
            BaseCameraSensitivitySetting sensitivity = CameraAxisSettings.Sensitivity(axis, isGamepad);
            BaseCameraInversionSetting inversion = CameraAxisSettings.Inversion(axis);
            float sensitivityValue = sensitivity == null ? 1f : sensitivity.CurrentValue;
            if (inversion == null)
            {
                return CameraAxisGain.Calculate(sensitivityValue, false, false);
            }
            bool deviceInverts = isGamepad ? inversion.InvertGamepadByDefault : inversion.InvertMouseByDefault;
            return CameraAxisGain.Calculate(sensitivityValue, deviceInverts, inversion.CurrentValue);
        }
    }
}
#endif
