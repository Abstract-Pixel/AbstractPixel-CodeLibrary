namespace AbstractPixel.Settings
{
    /// <summary>The gain a Cinemachine input axis gets from a sensitivity and two inversion switches.</summary>
    internal static class CameraAxisGain
    {
        /// <param name="deviceInvertsByDefault">The device reports this axis upside down (most gamepads on Y).</param>
        /// <param name="playerInverts">The player's Invert Setting. It flips whatever the device does.</param>
        internal static float Calculate(float sensitivity, bool deviceInvertsByDefault, bool playerInverts)
        {
            bool isInverted = deviceInvertsByDefault != playerInverts;
            if (isInverted)
            {
                return -sensitivity;
            }
            return sensitivity;
        }
    }
}
