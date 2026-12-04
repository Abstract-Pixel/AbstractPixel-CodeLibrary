using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The Saving foldout: the Save Key with the keep-it hint. Typing a different key does not rename anything;
    /// it shows what players would lose and the exact steps to rename safely (see <see cref="SavingText"/>).
    /// </summary>
    internal static class SavingFoldout
    {
        internal static VisualElement Create(ISettingBackend backend)
        {
            VisualElement box = BoxedFoldout.Create("Saving", false, out VisualElement content);
            string currentKey = SavingText.SaveKey(backend);
            TextField keyField = new TextField("Save Key");
            keyField.value = currentKey;
            keyField.tooltip = "The name players' saved values are stored under. It is the Setting's class name.";
            content.Add(keyField);
            content.Add(PageParts.Hint(SavingText.KEEP_IT_HINT));
            string oldKeys = SavingText.OldKeys(backend);
            if (oldKeys.Length > 0)
            {
                content.Add(PageParts.Hint("Also reads old saves under: " + oldKeys + "."));
            }
            HelpBox warning = new HelpBox("", HelpBoxMessageType.Warning);
            warning.style.display = DisplayStyle.None;
            content.Add(warning);
            keyField.RegisterValueChangedCallback(_change => ShowWarning(warning, currentKey, _change.newValue));
            return box;
        }

        private static void ShowWarning(HelpBox warning, string currentKey, string typedKey)
        {
            string text = SavingText.ChangeWarning(currentKey, typedKey);
            warning.text = text ?? "";
            warning.style.display = text == null ? DisplayStyle.None : DisplayStyle.Flex;
        }
    }
}
