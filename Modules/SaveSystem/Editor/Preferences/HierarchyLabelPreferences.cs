using System;
using UnityEditor;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>
    /// Your own choices for the save labels in the Hierarchy, kept per person in EditorPrefs (never in the project).
    /// Preferences > Abstract Pixel > Save System shows them.
    /// </summary>
#if UNITY_6000_7_OR_NEWER
    // Hierarchy windows subscribe once when the Editor loads. A statics cleanup at the start of Play would drop them for good.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal static class HierarchyLabelPreferences
    {
        const string ShowLabelsKey = "AbstractPixel.SaveSystem.ShowHierarchyLabels";
        const string OnlyProblemsKey = "AbstractPixel.SaveSystem.ShowOnlyHierarchyProblems";

        /// <summary>Raised after either switch changed, so open Hierarchy windows redraw at once.</summary>
        internal static event Action HierarchyLabelSwitchChanged;

        /// <summary>The master switch. On by default.</summary>
        internal static bool ShowLabels
        {
            get => EditorPrefs.GetBool(ShowLabelsKey, true);
            set => WriteSwitch(ShowLabelsKey, value);
        }

        /// <summary>When on, only the red "Setup wrong" labels show. Off by default.</summary>
        internal static bool OnlyShowProblems
        {
            get => EditorPrefs.GetBool(OnlyProblemsKey, false);
            set => WriteSwitch(OnlyProblemsKey, value);
        }

        /// <summary>Whether a badge of this kind may be drawn, given both switches. Pure.</summary>
        internal static bool IsBadgeKindShown(HierarchyBadgeKind kind, bool showLabels, bool onlyShowProblems)
        {
            if (kind == HierarchyBadgeKind.None || !showLabels)
            {
                return false;
            }
            return !onlyShowProblems || kind == HierarchyBadgeKind.SetupWrong;
        }

        static void WriteSwitch(string key, bool value)
        {
            EditorPrefs.SetBool(key, value);
            HierarchyLabelSwitchChanged?.Invoke();
        }
    }
}
