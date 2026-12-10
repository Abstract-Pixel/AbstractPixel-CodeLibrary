using System;
using System.Collections.Generic;
using AbstractPixel.Core.Editor.UI;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.SceneManagement.Editor
{
    /// <summary>
    /// One card on the Scene Sets step: a scene set to make, with its name, manager scenes, shared scenes and Reset shared
    /// scenes. A change that adds or removes a row asks the page to draw again; any other change only rechecks the answer.
    /// </summary>
    internal sealed class SceneSetDraftCard
    {
        private readonly SceneSystemSetupChoices choices;
        private readonly Action redraw;
        private readonly Action answerChanged;

        public SceneSetDraftCard(SceneSystemSetupChoices _choices, Action _redraw, Action _answerChanged)
        {
            choices = _choices;
            redraw = _redraw;
            answerChanged = _answerChanged;
        }

        public VisualElement Create(int _index)
        {
            SceneSetDraft draft = choices.SceneSets[_index];
            VisualElement card = EditorUI.Card();
            card.style.marginBottom = 6;

            AddName(card, draft, _index);

            card.Add(SceneList("Manager scenes", SceneSystemTerms.Tooltip(SceneSystemTerms.ManagerScene), draft.ManagerScenes, draft.IncludeStarterManagers, () =>
            {
                draft.IncludeStarterManagers = false;
                redraw();
            }));
            card.Add(SceneList("Shared scenes", SceneSystemTerms.Tooltip(SceneSystemTerms.SharedScene), draft.SharedScenes, false, null));

            Toggle reset = new Toggle("Reset shared scenes");
            reset.tooltip = "Closes and reopens every shared scene on each scene change, so state kept in them starts fresh.";
            reset.SetValueWithoutNotify(draft.ResetSharedScenes);
            reset.RegisterValueChangedCallback(_change => draft.ResetSharedScenes = _change.newValue);
            card.Add(reset);
            return card;
        }

        // The name field, the Default badge or a Remove button, and the line that says why a name can't be used.
        private void AddName(VisualElement _card, SceneSetDraft _draft, int _index)
        {
            VisualElement nameRow = EditorUI.Row();
            TextField name = new TextField("Name");
            name.value = _draft.Name;
            name.tooltip = "The scene set's asset name.";
            name.style.flexGrow = 1;
            name.style.marginLeft = 0;
            nameRow.Add(name);
            if (_index == 0)
            {
                nameRow.Add(EditorUI.Badge("Default", false, "The first scene set is the default: scene groups use it unless they pick another."));
            }
            else
            {
                nameRow.Add(EditorUI.Button("Remove", "Removes this scene set from the list. Nothing is made for it.", () =>
                {
                    choices.SceneSets.RemoveAt(_index);
                    redraw();
                }));
            }
            _card.Add(nameRow);
            Label nameProblem = new Label();
            nameProblem.style.color = EditorUI.Red;
            nameProblem.style.fontSize = 11;
            nameProblem.style.whiteSpace = WhiteSpace.Normal;
            _card.Add(nameProblem);
            ShowNameProblem(nameProblem, _index);
            name.RegisterValueChangedCallback(_change =>
            {
                _draft.Name = _change.newValue;
                ShowNameProblem(nameProblem, _index);
                answerChanged();
            });
        }

        private void ShowNameProblem(Label _label, int _index)
        {
            List<string> others = new List<string>();
            for (int index = 0; index < choices.SceneSets.Count; index++)
            {
                if (index != _index)
                {
                    others.Add(choices.SceneSets[index].Name);
                }
            }
            string problem = SceneSetNames.Problem(choices.SceneSets[_index].Name, others);
            _label.text = problem;
            _label.style.display = string.IsNullOrEmpty(problem) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        // A titled list of scene fields with Remove buttons and "Add scene"; the starter Managers scene comes first.
        private VisualElement SceneList(string _title, string _tooltip, List<SceneAsset> _scenes, bool _withStarter, Action _removeStarter)
        {
            VisualElement list = new VisualElement();
            list.style.marginTop = 6;
            Label title = new Label(_title);
            title.tooltip = _tooltip;
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            title.style.marginBottom = 2;
            list.Add(title);
            if (_withStarter)
            {
                VisualElement starterRow = EditorUI.Row();
                Label starter = new Label("Managers (new, made by setup)");
                starter.tooltip = "An empty manager scene setup makes in the settings folder, holding a copy of the library's basic fade. Remove it if your own manager scenes are enough.";
                starter.style.flexGrow = 1;
                starter.style.paddingLeft = 3;
                starterRow.Add(starter);
                starterRow.Add(EditorUI.Button("Remove", "Setup will not make the starter Managers scene for this scene set.", _removeStarter));
                list.Add(starterRow);
            }
            for (int index = 0; index < _scenes.Count; index++)
            {
                list.Add(SceneRow(_scenes, index));
            }
            Button add = EditorUI.Button("Add scene", "Adds a row to pick a scene from this project.", () =>
            {
                _scenes.Add(null);
                redraw();
            });
            add.style.alignSelf = Align.FlexStart;
            list.Add(add);
            return list;
        }

        private VisualElement SceneRow(List<SceneAsset> _scenes, int _index)
        {
            VisualElement row = EditorUI.Row();
            ObjectField field = new ObjectField();
            field.objectType = typeof(SceneAsset);
            field.allowSceneObjects = false;
            field.SetValueWithoutNotify(_scenes[_index]);
            field.style.flexGrow = 1;
            field.style.marginLeft = 0;
            field.RegisterValueChangedCallback(_change =>
            {
                _scenes[_index] = _change.newValue as SceneAsset;
                answerChanged();
            });
            row.Add(field);
            row.Add(EditorUI.Button("Remove", "Removes this scene from the list.", () =>
            {
                _scenes.RemoveAt(_index);
                redraw();
            }));
            return row;
        }
    }
}
