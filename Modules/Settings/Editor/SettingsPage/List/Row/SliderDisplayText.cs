using System.Globalization;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// A slider's stored number as the player sees it in the menu: its place between the stored lowest and highest
    /// values, moved onto the display range. Render Scale stores 1 and shows 100.
    /// </summary>
    internal static class SliderDisplayText
    {
        // Each range is (lowest, highest).
        internal static string For(Vector2 storedRange, Vector2 displayRange, float storedValue)
        {
            float share = Mathf.InverseLerp(storedRange.x, storedRange.y, storedValue);
            float shown = Mathf.Lerp(displayRange.x, displayRange.y, share);
            return shown.ToString("0.#", CultureInfo.InvariantCulture);
        }
    }
}
