using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>
    /// The group "Input maps": which input asset the state works on (Project default or Own),
    /// then each map of that asset as Leave / On / Off. It only decides which maps are switched; it never opens or closes the state.
    /// </summary>
    internal class StateInputMapsPanel : VisualElement
    {
        internal const string GroupTitle = "Input maps";
        internal const string Explanation = "Choose what this state does to each input map while it is on top. "
            + "Leave keeps the map as it is. The game never changes a map you do not turn On or Off here.";

        private readonly SerializedObject data;
        private readonly StateSO state;
        private readonly Action changed;
        private readonly StateListPanel panel = new StateListPanel(GroupTitle,
            Explanation, "gm-state-input-maps");
        private readonly RadioButtonGroup assetChoice = new RadioButtonGroup("Input asset");
        private readonly Label assetLine = new Label();
        private readonly VisualElement ownAssetHolder = new VisualElement();
        private readonly VisualElement notice = new VisualElement();
        private readonly VisualElement mapRows = new VisualElement();

        public StateInputMapsPanel(SerializedObject _data, Action _changed)
        {
            data = _data;
            state = (StateSO)_data.targetObject;
            changed = _changed;

            Label explanation = new Label(Explanation);
            explanation.AddToClassList("si-inherited");
            panel.Body.Add(explanation);

            assetChoice.choices = new List<string> { "Project default", "Own" };
            assetChoice.AddToClassList("si-switch");
            assetChoice.AddToClassList("si-field");
            assetChoice.tooltip = "Project default: the input asset chosen in Setup. Own: an input asset dragged into this state.";
            assetChoice.RegisterValueChangedCallback(_change =>
            {
                if (_change.newValue < 0)
                {
                    return;
                }
                SerializedProperty choice = data.FindProperty(ChoicePath);
                choice.enumValueIndex = _change.newValue;
                data.ApplyModifiedProperties();
                changed();
            });
            panel.Body.Add(assetChoice);

            assetLine.AddToClassList("si-inherited");
            panel.Body.Add(assetLine);

            PropertyField ownAsset = new PropertyField(data.FindProperty(OwnAssetPath), "Own input asset");
            ownAsset.AddToClassList("si-property");
            ownAsset.BindProperty(data);
            ownAsset.RegisterCallback<SerializedPropertyChangeEvent>(_event => changed());
            ownAssetHolder.Add(ownAsset);
            panel.Body.Add(ownAssetHolder);

            panel.Body.Add(notice);
            mapRows.AddToClassList("si-map-rules");
            panel.Body.Add(mapRows);
            Add(panel);
        }

        private static string ChoicePath
        {
            get { return nameof(StateSO.Effects) + "." + nameof(StateEffectSettings.InputAssetChoice); }
        }

        private static string OwnAssetPath
        {
            get { return nameof(StateSO.Effects) + "." + nameof(StateEffectSettings.OwnInputAsset); }
        }

        /// <summary>Rebuilds what depends on the asset: its name, the notice and the map rows. Runs after every change and every Undo.</summary>
        public void Refresh(GameManagementSettings _settings)
        {
            StateEffectSettings effects = state.Effects;
            bool isOwn = effects.InputAssetChoice == InputAssetChoice.Own;
            assetChoice.SetValueWithoutNotify(isOwn ? 1 : 0);
            ownAssetHolder.style.display = isOwn ? DisplayStyle.Flex : DisplayStyle.None;
            InputActionAsset projectAsset = InputSourceFactory.ProjectAssetOf(_settings);
            InputActionAsset asset = InputMapRuleResolver.AssetOf(effects, projectAsset);

            assetLine.style.display = isOwn ? DisplayStyle.None : DisplayStyle.Flex;
            assetLine.text = projectAsset != null ? "Using the project input asset: " + projectAsset.name : string.Empty;

            notice.Clear();
            mapRows.Clear();
            panel.ShowCount(effects.InputMapRules.Count);
            if (asset == null)
            {
                notice.Add(NoAssetNotice(isOwn));
                ShowRulesWithoutAsset(effects);
                return;
            }
            if (asset.actionMaps.Count == 0)
            {
                Label empty = new Label("This input asset has no maps yet, so there is nothing to list. Add a map to " + asset.name + ".");
                empty.AddToClassList("si-inherited");
                mapRows.Add(empty);
            }
            foreach (InputActionMap map in asset.actionMaps)
            {
                mapRows.Add(MapRow(map));
            }
            foreach (InputMapRule rule in effects.InputMapRules)
            {
                if (!IsInAsset(asset, rule))
                {
                    mapRows.Add(MissingRuleRow(rule));
                }
            }
        }

        private HelpBox NoAssetNotice(bool _isOwn)
        {
            if (_isOwn)
            {
                return new HelpBox("No input asset is chosen, so no maps can be listed. Drag an Input Action Asset into the field above.", HelpBoxMessageType.Warning);
            }
            return new HelpBox("No project input asset is set, so no maps can be listed. Pick Own above, or set one in Setup / Project Settings (Game Management).", HelpBoxMessageType.Warning);
        }

        private void ShowRulesWithoutAsset(StateEffectSettings _effects)
        {
            foreach (InputMapRule rule in _effects.InputMapRules)
            {
                mapRows.Add(MissingRuleRow(rule));
            }
        }

        private static bool IsInAsset(InputActionAsset _asset, InputMapRule _rule)
        {
            foreach (InputActionMap map in _asset.actionMaps)
            {
                bool sameId = !string.IsNullOrEmpty(_rule.MapId) && _rule.MapId == map.id.ToString();
                bool sameName = string.IsNullOrEmpty(_rule.MapId) && _rule.MapName == map.name;
                if (sameId || sameName)
                {
                    return true;
                }
            }
            return false;
        }

        // One map: its name (cut at the end with the full name as a tooltip) and its three-way choice.
        private VisualElement MapRow(InputActionMap _map)
        {
            VisualElement row = new VisualElement();
            row.AddToClassList("si-map-rule");
            Label name = new Label(_map.name) { tooltip = _map.name };
            name.AddToClassList("si-map-rule-name");
            row.Add(name);

            RadioButtonGroup choice = new RadioButtonGroup { choices = new List<string> { "Leave", "On", "Off" } };
            choice.AddToClassList("si-switch");
            choice.AddToClassList("si-map-rule-choice");
            choice.tooltip = "Leave: keep " + _map.name + " as it is. On: turn it on while this state is active. Off: turn it off.";
            InputMapSwitch? current = StateInputMapRuleEditing.SwitchOf(state.Effects, _map);
            choice.SetValueWithoutNotify(current.HasValue ? (current.Value == InputMapSwitch.On ? 1 : 2) : 0);
            choice.RegisterValueChangedCallback(_change =>
            {
                if (_change.newValue < 0)
                {
                    return;
                }
                InputMapSwitch? chosen = _change.newValue == 0 ? (InputMapSwitch?)null : (_change.newValue == 1 ? InputMapSwitch.On : InputMapSwitch.Off);
                StateInputMapRuleEditing.SetSwitch(state, _map, chosen);
                data.Update();
                changed();
            });
            row.Add(choice);
            return row;
        }

        // A rule for a map the asset in use does not have: say so and offer to remove it.
        private VisualElement MissingRuleRow(InputMapRule _rule)
        {
            VisualElement row = new VisualElement();
            row.AddToClassList("si-map-rule");
            Label name = new Label(_rule.MapName + " (" + _rule.Switch + ", not in this asset)") { tooltip = "No map named " + _rule.MapName + " is in the asset in use, so this rule is skipped." };
            name.AddToClassList("si-map-rule-name");
            name.AddToClassList("si-map-rule-missing");
            row.Add(name);
            Button remove = new Button(() =>
            {
                Undo.RecordObject(state, "Remove input map rule");
                state.Effects.InputMapRules.Remove(_rule);
                EditorUtility.SetDirty(state);
                data.Update();
                changed();
            })
            { text = "Remove" };
            remove.AddToClassList("si-map-rule-remove");
            row.Add(remove);
            return row;
        }
    }
}
