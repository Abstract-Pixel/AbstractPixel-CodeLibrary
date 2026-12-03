namespace AbstractPixel.Settings
{
    /// <summary>What one global Volume of a level says about Post Exposure, read every frame before rendering.</summary>
    internal readonly struct ExposureSource
    {
        internal ExposureSource(float priority, float weight, bool overridesExposure, float exposure)
        {
            Priority = priority;
            Weight = weight;
            OverridesExposure = overridesExposure;
            Exposure = exposure;
        }

        internal float Priority { get; }
        internal float Weight { get; }
        internal bool OverridesExposure { get; }
        internal float Exposure { get; }
    }
}
