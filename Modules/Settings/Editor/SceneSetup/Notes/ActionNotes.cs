using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The short notes shown on the Scene view after a toolbar action, so the developer sees what it did. Each kind has its
    /// own switch, kept per user in the Editor's preferences (a note is a personal taste, not a team rule). On by default.
    /// </summary>
    internal static class ActionNotes
    {
        private const string KEY_PREFIX = "AbstractPixel.Settings.ActionNote.";
        private const double SECONDS_SHOWN = 4.0;

        internal static bool IsOn(ActionNoteKind kind)
        {
            return EditorPrefs.GetBool(KEY_PREFIX + kind, true);
        }

        internal static void SetOn(ActionNoteKind kind, bool isOn)
        {
            EditorPrefs.SetBool(KEY_PREFIX + kind, isOn);
        }

        /// <summary>The switch's label on the Settings Page.</summary>
        internal static string SwitchLabel(ActionNoteKind kind)
        {
            switch (kind)
            {
                case ActionNoteKind.SetUpOnSaveSwitch:
                    return "Note when I switch \"Set up scenes on save\"";
                default:
                    return "Note after \"Set up this scene now\"";
            }
        }

        /// <summary>Shows the text on the Scene view, unless this kind of note is switched off.</summary>
        internal static void Show(ActionNoteKind kind, string text)
        {
            if (IsOn(kind) == false)
            {
                return;
            }
            SceneView sceneView = SceneView.lastActiveSceneView;
            if (sceneView == null)
            {
                return;
            }
            sceneView.ShowNotification(new GUIContent(text), SECONDS_SHOWN);
        }
    }
}
