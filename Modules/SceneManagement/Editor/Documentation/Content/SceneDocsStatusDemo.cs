using System.Collections.Generic;
using AbstractPixel.EditorModules.Documentation;
using AbstractPixel.Core.Editor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.SceneManagement.Documentation
{
    /// <summary>The scene field's real status box, with one chip per state, so a reader can see each one.</summary>
    /// <remarks>
    /// - It is a <see cref="DocsChipPanel"/> from the docs engine; the chips and their text are all this class adds.
    /// - It draws Core's SceneStatusBox with reports from SceneStatusRules, the same code every scene field uses.
    /// - Its fix button does nothing here: the demo has no scene to fix.
    /// - Sample is the scene picker's grey state; the scene field itself never shows it.
    /// </remarks>
    public static class SceneDocsStatusDemo
    {
        private const string SceneName = "Level 1";
        private const string ScenePath = "Assets/Scenes/Level 1.unity";
        private static readonly Color SampleGrey = new Color(0.55f, 0.55f, 0.55f);

        public static VisualElement Render()
        {
            List<DocsChipChoice> choices = new List<DocsChipChoice>
            {
                State("In build", SceneStatus.InBuild, ScenePlace.BuildSettings, "The scene is in Build Settings, switched on, so a build can open it."),
                State("Addressable", SceneStatus.Addressable, ScenePlace.BuildSettings, "The scene has an Addressables entry and loads through the Addressables loader."),
                State("Not in build", SceneStatus.NotInBuild, ScenePlace.BuildSettings, "A problem: neither place has the scene, so it can't load. The fix puts it where new scenes go, here Build Settings."),
                State("Not in build (Addressables)", SceneStatus.NotInBuild, ScenePlace.Addressables, "The same problem in a project whose new scenes go to Addressables: the fix makes it Addressable."),
                State("Missing", SceneStatus.Missing, ScenePlace.BuildSettings, "A problem: the scene asset is gone. Pick the scene again."),
                State("No scene", SceneStatus.NoScene, ScenePlace.BuildSettings, "The field is empty."),
                Sample()
            };
            return DocsChipPanel.Create(choices);
        }

        private static DocsChipChoice State(string _label, SceneStatus _status, ScenePlace _place, string _explanation)
        {
            return new DocsChipChoice(_label, _panel => ShowState(_panel, _status, _place, _explanation));
        }

        private static SceneStatusBox ShowState(VisualElement _panel, SceneStatus _status, ScenePlace _place, string _explanation)
        {
            bool addressablesInstalled = true;
            SceneFix fix = SceneStatusRules.FixFor(_status, _place, addressablesInstalled);
            string message = SceneStatusRules.Message(_status, SceneName, ScenePath, addressablesInstalled);
            SceneStatusReport report = new SceneStatusReport(_status, fix, SceneName, ScenePath, string.Empty, message);
            SceneStatusBox box = new SceneStatusBox();
            box.Show(report, null);
            _panel.Add(box);
            Label meaning = new Label(_explanation);
            meaning.AddToClassList("docs-text");
            meaning.AddToClassList("docs-status-demo-meaning");
            _panel.Add(meaning);
            return box;
        }

        // The scene picker's grey sample state, drawn in the same box so it can be compared with the others.
        private static DocsChipChoice Sample()
        {
            return new DocsChipChoice("Sample (scene picker)", _panel =>
            {
                SceneStatusBox box = ShowState(_panel, SceneStatus.InBuild, ScenePlace.BuildSettings, "Shown in the scene picker, not the scene field: a sample scene is grey, because it never goes into a build.");
                box[0].style.backgroundColor = SampleGrey;
                box.Q<Label>().text = "Sample: never goes into a build";
            });
        }
    }
}
