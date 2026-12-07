using TMPro;
using UnityEngine;

namespace AbstractPixel.Core.Editor
{
    /// <summary>
    /// Whether TextMesh Pro's essential resources are in the project, and a way to import them. Without them, TextMesh Pro
    /// text does not show at all. From Unity 7 they ship inside the package, so nothing is ever missing there.
    /// </summary>
    public static class TextMeshProEssentials
    {
        // TextMesh Pro keeps its settings asset in a Resources folder under this name; Resources.Load has no side effects, unlike TMP_Settings.instance.
        private const string SETTINGS_RESOURCE_NAME = "TMP Settings";

        public static bool AreMissing()
        {
#if UNITY_7000_0_OR_NEWER
            return false;
#else
            return Resources.Load<TMP_Settings>(SETTINGS_RESOURCE_NAME) == null;
#endif
        }

        /// <summary>Imports the essential resources into Assets/TextMesh Pro, without asking. Unity 7 needs no import.</summary>
        public static void Import()
        {
#if !UNITY_7000_0_OR_NEWER
            TMP_PackageResourceImporter.ImportResources(true, false, false);
#endif
        }
    }
}
