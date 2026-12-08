using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Which menu direction is held right now, read from the keyboard arrows and WASD, the D-pad and the left stick.
    /// It reads the devices instead of Unity's UI "Navigate" action, because that action reports the last control that
    /// changed: a controller stick that rests slightly off centre hides a key or D-pad the player is holding.
    /// </summary>
    internal static class MenuHeldDirection
    {
        private const float STICK_THRESHOLD = 0.5f;

        /// <summary>X is -1 left, +1 right. Y is -1 down, +1 up. Both 0 when nothing is held.</summary>
        public static Vector2Int Read()
        {
            int x = 0;
            int y = 0;

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                x += ToAxis(keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed, keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed);
                y += ToAxis(keyboard.downArrowKey.isPressed || keyboard.sKey.isPressed, keyboard.upArrowKey.isPressed || keyboard.wKey.isPressed);
            }

            foreach (Gamepad gamepad in Gamepad.all)
            {
                Vector2 stick = gamepad.leftStick.ReadValue();
                x += ToAxis(gamepad.dpad.left.isPressed || stick.x < -STICK_THRESHOLD, gamepad.dpad.right.isPressed || stick.x > STICK_THRESHOLD);
                y += ToAxis(gamepad.dpad.down.isPressed || stick.y < -STICK_THRESHOLD, gamepad.dpad.up.isPressed || stick.y > STICK_THRESHOLD);
            }

            return new Vector2Int(Mathf.Clamp(x, -1, 1), Mathf.Clamp(y, -1, 1));
        }

        private static int ToAxis(bool _negative, bool _positive)
        {
            if (_negative == _positive)
            {
                return 0;
            }

            if (_positive)
            {
                return 1;
            }
            return -1;
        }
    }
}
