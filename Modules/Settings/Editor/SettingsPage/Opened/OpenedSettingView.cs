using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The opened Setting under its row: five boxed foldouts (What the player sees, Value, Saving, When it can be
    /// changed, In scenes), then Reset to Default, Copy… and Open the script. Full width and joined to the row.
    /// </summary>
    internal class OpenedSettingView : VisualElement
    {
        private readonly SerializedObject registryData;
        private readonly SerializedProperty setting;
        private readonly ISettingBackend backend;
        private readonly Action registryChanged;

        public OpenedSettingView(SettingsRegistry registry, int groupIndex, int settingIndex, Action registryChanged)
        {
            AddToClassList("settings-opened");
            this.registryChanged = registryChanged;
            registryData = new SerializedObject(registry);
            setting = registryData.FindProperty(SettingProperties.SettingPath(groupIndex, settingIndex));
            backend = registry.AllSettingsList[groupIndex].Settings[settingIndex];
            if (setting == null)
            {
                Add(PageParts.Hint("This Setting could not be found in " + registry.name + ". Reopen the page; if it stays, reimport the library."));
                return;
            }
            Add(PlayerSeesBox());
            Add(ValueBox());
            AddLearnMoreLink();
            if (backend is GraphicsPresetSetting)
            {
                VisualElement presetBox = BoxedFoldout.Create("Preset table", true, out VisualElement presetContent);
                presetContent.Add(new PresetTableView(setting, registry, registryChanged).Create());
                Add(presetBox);
            }
            Add(SavingFoldout.Create(backend));
            Add(RulesBox());
            Add(InScenesBox());
            Add(OpenedSettingButtons.Create(setting, backend, registryChanged));
            this.Bind(registryData);
        }

        // Only Settings that have a page get a link, so a link never opens a page that is not about this Setting.
        private void AddLearnMoreLink()
        {
            string topic = SettingsDocTopics.ForSetting(backend.GetType());
            if (topic == null)
            {
                return;
            }
            Add(SettingsHelp.LearnMore(topic));
        }

        private VisualElement PlayerSeesBox()
        {
            VisualElement box = BoxedFoldout.Create("What the player sees", true, out VisualElement content);
            SerializedProperty metadata = SettingProperties.Field(setting, "Metadata");
            PropertyField nameField = new PropertyField(metadata.FindPropertyRelative("DisplayName"), "Name");
            nameField.tooltip = "The name on the Setting's Row in the menu.";
            content.Add(nameField);
            PropertyField descriptionField = new PropertyField(metadata.FindPropertyRelative("Description"), "Description");
            descriptionField.tooltip = "Shown in the menu's description panel while the Row is selected.";
            content.Add(descriptionField);
            return box;
        }

        private VisualElement ValueBox()
        {
            VisualElement box = BoxedFoldout.Create("Value", true, out VisualElement content);
            ValueFoldout.Fill(content, setting, backend, registryChanged);
            return box;
        }

        private VisualElement RulesBox()
        {
            VisualElement box = BoxedFoldout.Create("When it can be changed", false, out VisualElement content);
            content.Add(PageParts.Hint("Rules that switch this Setting off while another Setting has a certain value. Add one with + below."));
            SerializedProperty rules = setting.FindPropertyRelative("dependencyRulesList");
            if (rules != null)
            {
                PropertyField rulesField = new PropertyField(rules, "Dependency Rules");
                content.Add(rulesField);
            }
            return box;
        }

        private VisualElement InScenesBox()
        {
            VisualElement box = BoxedFoldout.Create("In scenes", false, out VisualElement content);
            string needs = SettingRowText.NeedsInOpenScene(backend);
            bool isNothingNeeded = needs == SettingRowText.NO_SCENE_SETUP;
            string statusText = isNothingNeeded ? "Works in every scene with no setup." : "Needs a " + needs + ".";
            content.Add(PageParts.StatusLine(isNothingNeeded || SettingRowText.IsOkInOpenScene(needs), statusText));
            return box;
        }
    }
}
