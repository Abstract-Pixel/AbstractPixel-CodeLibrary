using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>
    /// The one note box every setup window uses for a must-read hint: an icon, a tinted background and text. It fades in when it
    /// appears. Put it at the bottom of the page. Anything that is only nice to know belongs in a tooltip instead.
    /// </summary>
    public static class OnboardingNote
    {
        public static VisualElement Create(string _text, OnboardingNoteKind _kind = OnboardingNoteKind.Info)
        {
            VisualElement note = new VisualElement();
            note.AddToClassList("ob-note");
            note.AddToClassList(_kind == OnboardingNoteKind.Warning ? "ob-note--warning" : "ob-note--info");

            Image icon = new Image();
            icon.AddToClassList("ob-note__icon");
            icon.image = EditorGUIUtility.IconContent(_kind == OnboardingNoteKind.Warning ? "console.warnicon.sml" : "console.infoicon.sml").image;
            note.Add(icon);

            Label text = new Label(_text);
            text.AddToClassList("ob-note__text");
            note.Add(text);

            // The fade needs one frame at opacity 0 first, so it waits for the panel.
            note.RegisterCallback<AttachToPanelEvent>(_event => note.schedule.Execute(() => note.AddToClassList("ob-note--shown")).ExecuteLater(30));
            return note;
        }
    }
}
