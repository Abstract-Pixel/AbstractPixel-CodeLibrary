using System;
using UnityEngine;

namespace AbstractPixel.Settings
{
    [Serializable]
#if ABSTRACTPIXEL_CINEMACHINE
    [NeedsApplier(typeof(CinemachineCameraAxisApplier), "each Cinemachine Input Axis Controller the player looks around with")]
#endif
#pragma warning disable UAC1002 // Left as is on purpose: marking BaseSetting<T> Serializable could change what is stored in settings assets and prefabs
    public abstract class BaseCameraInversionSetting : BoolSetting
#pragma warning restore UAC1002
    {
        // EDGE CASE FIX: Same as sensitivity, the axis is hardcoded by the concrete class.
        public abstract CameraAxisTarget TargetAxis { get; }

        [field: Header("Hardware Defaults")]
        [field: Tooltip("True if the input system natively reports this axis inverted for Mouse.")]
        [field: SerializeField] public bool InvertMouseByDefault { get; private set; } = false;
        
        [field: Tooltip("True if the input system natively reports this axis inverted for Gamepad.")]
        [field: SerializeField] public bool InvertGamepadByDefault { get; private set; } = true;
    }
}