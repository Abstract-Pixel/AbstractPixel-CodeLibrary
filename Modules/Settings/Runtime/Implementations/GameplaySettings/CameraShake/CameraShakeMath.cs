namespace AbstractPixel.Settings
{
    internal static class CameraShakeMath
    {
        /// <summary>A listener designed at half strength stays half as strong as one at full strength.</summary>
        internal static float ScaledGain(float designedGain, float shakeStrength)
        {
            return designedGain * shakeStrength;
        }
    }
}
