using System;

namespace AbstractPixel.Settings
{
    [Serializable] 
    public class GamepadXSensitivitySetting : BaseCameraSensitivitySetting 
    { 
        public override bool ForGamepad => true;
        public override CameraAxisTarget TargetAxis => CameraAxisTarget.HorizontalX; 
    }
}