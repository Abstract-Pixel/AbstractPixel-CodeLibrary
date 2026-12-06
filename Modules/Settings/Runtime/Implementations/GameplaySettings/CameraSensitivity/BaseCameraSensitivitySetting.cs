using System;

namespace AbstractPixel.Settings
{
    [Serializable]
#if ABSTRACTPIXEL_CINEMACHINE
    [NeedsApplier(typeof(CinemachineCameraAxisApplier), "each Cinemachine Input Axis Controller the player looks around with")]
#endif
    public abstract class BaseCameraSensitivitySetting : FloatSliderSetting, IDeviceSpecificSetting
    {
        public virtual bool ForGamepad => false;
        public string DeviceHeader => ForGamepad ? "Controller" : "Mouse";

        // EDGE CASE FIX: TargetAxis is now abstract. Designers cannot accidentally mismatch 
        // a "Mouse X" setting to a "Y Axis" in the inspector. The concrete class enforces it.
        public abstract CameraAxisTarget TargetAxis { get; }

        protected BaseCameraSensitivitySetting()
        {
            ConfigureDefaults();
        }

        private void ConfigureDefaults()
        {
            MinValue = 0.1f;
            MaxValue = 5.0f;
            DisplayMinValue = 1.0f;
            DisplayMaxValue = 10.0f;
            DefaultValue = 1.0f;
        }
    }
}