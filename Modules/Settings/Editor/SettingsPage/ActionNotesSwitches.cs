using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>One switch per toolbar action note, so a developer who finds the notes annoying can silence them.</summary>
    internal static class ActionNotesSwitches
    {
        internal static VisualElement Create()
        {
            VisualElement switches = new VisualElement();
            switches.Add(PageParts.Hint("Notes: a short message on the Scene view after a toolbar action. Kept for you only."));
            foreach (ActionNoteKind kind in System.Enum.GetValues(typeof(ActionNoteKind)))
            {
                ActionNoteKind noteKind = kind;
                Toggle toggle = new Toggle(ActionNotes.SwitchLabel(noteKind));
                toggle.value = ActionNotes.IsOn(noteKind);
                toggle.tooltip = "When off, this action shows no note on the Scene view.";
                toggle.RegisterValueChangedCallback(change => ActionNotes.SetOn(noteKind, change.newValue));
                switches.Add(toggle);
            }
            return switches;
        }
    }
}
