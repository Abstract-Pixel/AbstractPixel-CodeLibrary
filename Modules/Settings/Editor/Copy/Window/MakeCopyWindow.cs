using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The small "Make a copy" window. It asks one thing: how the copy is used. A menu or a Row type is always
    /// "Change how it looks". Name and folder are filled in and can be changed.
    /// </summary>
    internal class MakeCopyWindow : EditorWindow
    {
        private CopyRequest request;
        private string sourcePath;
        private TextField nameField;
        private TextField folderField;
        private Label resultLine;

        internal static MakeCopyWindow Open(CopyRequest request)
        {
            MakeCopyWindow window = GetWindow<MakeCopyWindow>(true, "Make a copy");
            window.minSize = new Vector2(420, 330);
            window.Begin(request);
            return window;
        }

        private void Begin(CopyRequest newRequest)
        {
            request = newRequest;
            sourcePath = newRequest.SourcePath;
            Build();
        }

        private void Build()
        {
            VisualElement root = rootVisualElement;
            root.Clear();
            root.style.paddingLeft = 12;
            root.style.paddingRight = 12;
            root.style.paddingTop = 10;
            Label title = new Label("Make a copy of " + SourceName());
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            title.style.fontSize = 14;
            root.Add(title);
            if (request.Kind == CopyKind.Setting)
            {
                root.Add(TwoChoices());
            }
            else
            {
                root.Add(ChoiceBox());
            }
            if (request.Kind == CopyKind.RowType || (request.Kind == CopyKind.Setting && request.MakeNewSetting == false))
            {
                root.Add(RowTypePicker());
            }
            nameField = new TextField("Name");
            nameField.value = DefaultName();
            folderField = new TextField("Folder");
            folderField.value = DefaultFolder();
            root.Add(nameField);
            root.Add(folderField);
            Button make = new Button(MakeCopy);
            make.text = "Make copy";
            make.style.marginTop = 8;
            root.Add(make);
            resultLine = new Label("");
            resultLine.style.whiteSpace = WhiteSpace.Normal;
            root.Add(resultLine);
        }

        private VisualElement ChoiceBox()
        {
            VisualElement box = new VisualElement();
            box.style.marginTop = 8;
            box.style.marginBottom = 8;
            box.style.paddingLeft = 10;
            box.style.paddingTop = 6;
            box.style.paddingBottom = 6;
            box.style.borderLeftWidth = 3;
            box.style.borderLeftColor = new Color(0.45f, 0.4f, 0.8f);
            Label choice = new Label("Change how it looks");
            choice.style.unityFontStyleAndWeight = FontStyle.Bold;
            box.Add(choice);
            Label sentence = new Label(ChoiceSentence());
            sentence.style.whiteSpace = WhiteSpace.Normal;
            box.Add(sentence);
            return box;
        }

        /// <summary>The two big choices for a Setting. The picked one is marked; clicking the other rebuilds the window.</summary>
        private VisualElement TwoChoices()
        {
            VisualElement box = new VisualElement();
            box.style.marginTop = 8;
            box.style.marginBottom = 8;
            box.Add(Choice("Change how it looks", "Same Setting, same saved value. You only restyle the copy, and the menu starts using it.", false));
            box.Add(Choice("Make a new Setting from this one", "A separate Setting with its own saved value. The old one stays.", true));
            return box;
        }

        private VisualElement Choice(string title, string sentence, bool makesNewSetting)
        {
            bool picked = request.MakeNewSetting == makesNewSetting;
            Button button = new Button(() => PickChoice(makesNewSetting));
            button.text = (picked ? "● " : "○ ") + title + System.Environment.NewLine + sentence;
            button.style.whiteSpace = WhiteSpace.Normal;
            button.style.unityTextAlign = TextAnchor.MiddleLeft;
            button.style.paddingTop = 6;
            button.style.paddingBottom = 6;
            button.style.borderLeftWidth = 3;
            button.style.borderLeftColor = picked ? new Color(0.45f, 0.4f, 0.8f) : Color.clear;
            return button;
        }

        private void PickChoice(bool makesNewSetting)
        {
            request.MakeNewSetting = makesNewSetting;
            sourcePath = makesNewSetting ? request.RegistryPath : null;
            Build();
        }

        private string DefaultName()
        {
            if (request.Kind == CopyKind.Setting && request.MakeNewSetting)
            {
                return request.SettingSaveKey + "Copy";
            }
            return SourceFileName() + " Copy";
        }

        private string ChoiceSentence()
        {
            switch (request.Kind)
            {
                case CopyKind.Menu:
                    return "Same Settings, same saved values. You only restyle the copy, and the page starts using it.";
                case CopyKind.RowType:
                    return "Same Settings, same saved values. You only restyle the copy, and the menu's Row slot starts using it.";
                default:
                    return "A second Registry with the same Settings. Preloaded Assets still points at the first one until you swap it.";
            }
        }

        private VisualElement RowTypePicker()
        {
            if (string.IsNullOrEmpty(request.MenuPath))
            {
                return new Label("There is no Settings Menu yet. Pick your Settings Menu on card 5 first.");
            }
            List<KeyValuePair<string, string>> types = MenuRowTypes.In(request.MenuPath);
            List<string> labels = types.ConvertAll(type => type.Key);
            if (labels.Count == 0)
            {
                return new Label("The menu has no Row types to copy. Pick your Settings Menu on card 5 first.");
            }
            DropdownField picker = new DropdownField("Row type", labels, 0);
            sourcePath = types[0].Value;
            picker.RegisterValueChangedCallback(change => sourcePath = types[labels.IndexOf(change.newValue)].Value);
            return picker;
        }

        private void MakeCopy()
        {
            try
            {
                string path = MakeCopyRunner.Run(request, sourcePath, folderField.value, nameField.value);
                resultLine.text = "Made " + path;
            }
            catch (System.Exception problem)
            {
                resultLine.text = problem.Message;
                Debug.LogError("[Settings] " + problem.Message);
            }
        }

        private string SourceName()
        {
            if (request.Kind == CopyKind.Setting)
            {
                return request.SettingSaveKey;
            }
            return string.IsNullOrEmpty(sourcePath) ? "the menu" : "'" + SourceFileName() + "'";
        }

        private string SourceFileName()
        {
            return System.IO.Path.GetFileNameWithoutExtension(sourcePath ?? "Settings");
        }

        private string DefaultFolder()
        {
            string folder = string.IsNullOrEmpty(sourcePath) ? "Assets" : System.IO.Path.GetDirectoryName(sourcePath).Replace('\\', '/');
            return folder.StartsWith("Assets") ? folder : "Assets";
        }
    }
}
