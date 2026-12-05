using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.DualShock;
// The Input System leaves its Switch Pro support out of builds for other platforms (WebGL), so this uses its guard.
#if UNITY_EDITOR || UNITY_STANDALONE_WIN || UNITY_STANDALONE_OSX || UNITY_STANDALONE_LINUX || UNITY_WSA
using UnityEngine.InputSystem.Switch;
#endif
using UnityEngine.InputSystem.XInput;

namespace AbstractPixel.Core
{
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class InputDeviceTracker
    {
        public static InputDevice LastUsedDevice { get; private set; }
        public static DeviceFamily CurrentDeviceFamily { get; private set; }

        public static event Action<InputDevice> OnCurrentInputDeviceChanged;
        public static event Action<DeviceFamily> OnDeviceFamilyChanged;

        private const float MINIMUM_COMPOSITE_INPUT_REQUIRED = 0.04f;

        // With domain reload off these statics keep their values into the next Play session. A key-driven session would
        // then leave the keyboard as the last used device, and the next session would start as if the player still used keys.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ResetForNewPlaySession()
        {
            LastUsedDevice = null;
            CurrentDeviceFamily = DeviceFamily.Unknown;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            InputSystem.onActionChange -= ChangeLastUsedDeviceIfChanged;
            InputSystem.onActionChange += ChangeLastUsedDeviceIfChanged;

            if (LastUsedDevice == null)
            {
                if (Gamepad.current != null)
                {
                    SetActiveDevice(Gamepad.current);
                }
                else if (Keyboard.current != null)
                {
                    SetActiveDevice(Keyboard.current);
                }
            }
        }

        public static void SetActiveDevice(InputDevice _device)
        {
            if (_device == null)
            {
                return;
            }

            LastUsedDevice = _device;
            CurrentDeviceFamily = GetDeviceFamily(_device);

            OnCurrentInputDeviceChanged?.Invoke(LastUsedDevice);
            OnDeviceFamilyChanged?.Invoke(CurrentDeviceFamily);
        }

        private static void ChangeLastUsedDeviceIfChanged(object _obj, InputActionChange _change)
        {
            if (_change != InputActionChange.ActionPerformed)
            {
                return;
            }

            InputAction action = _obj as InputAction;
            if (action == null)
            {
                return;
            }

            InputControl control = action.activeControl;
            if (control == null)
            {
                return;
            }

            if (string.Equals(control.name, "position", StringComparison.OrdinalIgnoreCase) ||
                control.path.IndexOf("/position", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return;
            }

            if (control.device is Mouse)
            {
                if (control is DeltaControl || string.Equals(control.name, "delta", StringComparison.OrdinalIgnoreCase))
                {
                    if (control.EvaluateMagnitude() <= MINIMUM_COMPOSITE_INPUT_REQUIRED)
                    {
                        return;
                    }
                }
                else if (control is ButtonControl buttonControl)
                {
                    if (!buttonControl.isPressed && buttonControl.ReadValue() <= MINIMUM_COMPOSITE_INPUT_REQUIRED)
                    {
                        return;
                    }
                }
                else if (control.EvaluateMagnitude() <= MINIMUM_COMPOSITE_INPUT_REQUIRED)
                {
                    return;
                }
            }
            else
            {
                if (action.activeValueType == typeof(Vector2))
                {
                    Vector2 inputValue = action.ReadValue<Vector2>();
                    if (inputValue.sqrMagnitude < MINIMUM_COMPOSITE_INPUT_REQUIRED)
                    {
                        return;
                    }
                }

                // Use the action's magnitude, not activeControl's. Composite parts that share state memory
                // (stick up/down share the Y axis, a HID hat D-pad shares one field) can report the wrong part
                // as activeControl, e.g. "leftStick/up" with magnitude 0 on a down push.
                float actionMagnitude = action.GetControlMagnitude();
                if (actionMagnitude <= MINIMUM_COMPOSITE_INPUT_REQUIRED)
                {
                    return;
                }
            }

            InputDevice device = control.device;
            if (device != null && device != LastUsedDevice)
            {
                SetActiveDevice(device);
            }
        }

        /// <summary>Which controller family a device belongs to (PlayStation, Xbox, Steam, Nintendo, generic, keyboard/mouse).</summary>
        public static DeviceFamily GetDeviceFamily(InputDevice _device)
        {
            if (_device == null)
            {
                return DeviceFamily.Unknown;
            }

            if (_device is Keyboard || _device is Mouse)
            {
                return DeviceFamily.KeyboardMouse;
            }

            string productName = _device.description.product?.ToLowerInvariant() ?? string.Empty;
            string manufacturerName = _device.description.manufacturer?.ToLowerInvariant() ?? string.Empty;

            if (productName.Contains("steam") || productName.Contains("valve") || manufacturerName.Contains("valve"))
            {
                return DeviceFamily.SteamDevice;
            }

            if (_device is DualShockGamepad)
            {
                return DeviceFamily.PlayStation;
            }

            if (_device is XInputController)
            {
                return DeviceFamily.Xbox;
            }

#if UNITY_EDITOR || UNITY_STANDALONE_WIN || UNITY_STANDALONE_OSX || UNITY_STANDALONE_LINUX || UNITY_WSA
            if (_device is SwitchProControllerHID)
            {
                return DeviceFamily.Nintendo;
            }
#endif

            if (productName.Contains("playstation") || productName.Contains("dualshock") || productName.Contains("dualsense") || manufacturerName.Contains("sony"))
            {
                return DeviceFamily.PlayStation;
            }

            if (productName.Contains("xbox") || manufacturerName.Contains("microsoft"))
            {
                return DeviceFamily.Xbox;
            }

            if (productName.Contains("nintendo") || productName.Contains("pro controller") || productName.Contains("joy-con") || manufacturerName.Contains("nintendo"))
            {
                return DeviceFamily.Nintendo;
            }

            if (_device is Gamepad || _device is Joystick)
            {
                return DeviceFamily.GenericGamepad;
            }

            return DeviceFamily.Unknown;
        }

        #region Public Device Checking Utility Methods
        public static bool IsLastUsedDeviceGamepadOrJoystick()
        {
            if (LastUsedDevice is Gamepad || LastUsedDevice is Joystick)
            {
                return true;
            }

            return CurrentDeviceFamily != DeviceFamily.KeyboardMouse && CurrentDeviceFamily != DeviceFamily.Unknown;
        }

        /// <summary>
        /// True for the devices that move through a menu one button at a time: a gamepad, a joystick or the keyboard's
        /// arrow keys. Menus keep a button selected for these. Only the mouse leaves a menu with nothing selected.
        /// </summary>
        public static bool IsMenuNavigationDevice()
        {
            if (LastUsedDevice is Keyboard)
            {
                return true;
            }
            return IsLastUsedDeviceGamepadOrJoystick();
        }

        public static bool IsLastUsedDeviceOnlyGamepad()
        {
            return LastUsedDevice is Gamepad;
        }

        public static bool IsLastUsedDeviceOnlyJoystick()
        {
            return LastUsedDevice is Joystick;
        }

        public static bool IsLastUsedDeviceKeyboardOrMouse()
        {
            return LastUsedDevice is Keyboard || LastUsedDevice is Mouse;
        }

        public static bool IsLastUsedDeviceOnlyKeyboard()
        {
            return LastUsedDevice is Keyboard;
        }

        public static bool IsLastUsedDeviceOnlyMouse()
        {
            return LastUsedDevice is Mouse;
        }
        #endregion
    }
}