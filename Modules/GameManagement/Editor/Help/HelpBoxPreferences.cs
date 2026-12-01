using System;
using UnityEditor;

namespace AbstractPixel.GameManagement.Editor
{
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    /// <summary>
    /// What the developer chose about help boxes, kept per user in EditorPrefs: one switch "Show help" (on by default) and the
    /// list of boxes the developer closed. Turning the switch on again shows every box, closed ones too.
    /// </summary>
    internal static class HelpBoxPreferences
    {
        internal const string ShowKey = "AbstractPixel.GameManagement.ShowHelpBoxes";
        internal const string ClosedKey = "AbstractPixel.GameManagement.ClosedHelpBoxes";
        private const char Separator = '|';

        /// <summary>Raised after any change, so every box and switch on screen can update itself.</summary>
        internal static event Action Changed;

        internal static bool ShowHelp
        {
            get { return EditorPrefs.GetBool(ShowKey, true); }
            set
            {
                EditorPrefs.SetBool(ShowKey, value);
                if (value)
                {
                    EditorPrefs.DeleteKey(ClosedKey);
                }
                Changed?.Invoke();
            }
        }

        /// <summary>The "Show closed help boxes again" button: switch on, every closed box back.</summary>
        internal static void ShowAgain()
        {
            ShowHelp = true;
        }

        /// <summary>True when the switch is on and the developer did not close this box. The key must never change between versions.</summary>
        internal static bool IsVisible(string _key)
        {
            return ShowHelp && !IsClosed(_key);
        }

        internal static void Close(string _key)
        {
            if (!IsClosed(_key))
            {
                string closed = EditorPrefs.GetString(ClosedKey, string.Empty);
                EditorPrefs.SetString(ClosedKey, closed.Length == 0 ? _key : closed + Separator + _key);
            }
            Changed?.Invoke();
        }

        private static bool IsClosed(string _key)
        {
            string closed = EditorPrefs.GetString(ClosedKey, string.Empty);
            foreach (string entry in closed.Split(Separator))
            {
                if (entry == _key)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
