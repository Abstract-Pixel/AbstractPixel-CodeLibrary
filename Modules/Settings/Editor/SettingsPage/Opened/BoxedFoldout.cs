using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// One boxed group of fields inside an opened Setting, drawn like game management's state inspector panels.
    /// Open or closed is remembered per title for this Editor session, so every Setting opens the same way.
    /// </summary>
    internal static class BoxedFoldout
    {
        private const string MEMORY_PREFIX = "AbstractPixel.Settings.Page.Foldout.";

        internal static VisualElement Create(string title, bool isOpenAtFirst, out VisualElement content)
        {
            VisualElement box = new VisualElement();
            box.AddToClassList("si-panel");
            box.AddToClassList("settings-box");
            Foldout foldout = new Foldout();
            foldout.text = title;
            foldout.AddToClassList("si-panel-foldout");
            string memoryKey = MEMORY_PREFIX + title;
            foldout.SetValueWithoutNotify(SessionState.GetBool(memoryKey, isOpenAtFirst));
            foldout.RegisterValueChangedCallback(_change =>
            {
                // Inner foldouts (a rule's own foldout) send this event too; remember only our own.
                if (_change.target == foldout)
                {
                    SessionState.SetBool(memoryKey, _change.newValue);
                }
            });
            box.Add(foldout);
            content = foldout.contentContainer;
            return box;
        }
    }
}
