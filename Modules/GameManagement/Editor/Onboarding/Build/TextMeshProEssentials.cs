using TMPro;
using UnityEngine;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Tells whether TextMesh Pro's essential resources are in the project. Without them its text does not show.</summary>
    internal static class TextMeshProEssentials
    {
        // TextMesh Pro keeps its settings asset in a Resources folder under this name; Resources.Load has no side effects, unlike TMP_Settings.instance.
        private const string SettingsResourceName = "TMP Settings";

        internal static bool AreMissing()
        {
            return Resources.Load<TMP_Settings>(SettingsResourceName) == null;
        }
    }
}
