using System;
using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>A Setting that is on or off. The menu shows a toggle.</summary>
    [Serializable]
    public abstract class BoolSetting : BaseSetting<bool>
    {
        // No additional fields required. 
        // The UI will simply read the CurrentValue (true/false) to render a Toggle.
    }
}