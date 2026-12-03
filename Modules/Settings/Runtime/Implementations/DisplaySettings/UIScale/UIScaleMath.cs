using UnityEngine;

namespace AbstractPixel.Settings
{
    internal static class UIScaleMath
    {
        /// <summary>A smaller reference resolution makes a Scale With Screen Size canvas draw everything bigger.</summary>
        internal static Vector2 ScaledReferenceResolution(Vector2 designedResolution, float uiScale)
        {
            if (uiScale <= 0f)
            {
                return designedResolution;
            }
            return designedResolution / uiScale;
        }
    }
}
