using AbstractPixel.Core;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    // Builds a small Registry in memory: Display has Field of View and Brightness, Audio has Master Volume.
    internal static class TestRegistryBuilder
    {
        internal static SettingsRegistry Create()
        {
            SettingsRegistry registry = ScriptableObject.CreateInstance<SettingsRegistry>();
            registry.AllSettingsList.Add(Group(SettingCategory.Display,
                new TestNamedToggleSetting("Field of View", "How wide the camera sees."),
                new TestNamedToggleSetting("Brightness", "How light the picture is.")));
            registry.AllSettingsList.Add(Group(SettingCategory.Audio,
                new TestNamedToggleSetting("Master Volume", "How loud everything is.")));
            return registry;
        }

        private static SettingsCategoryGroup Group(SettingCategory category, params ISettingBackend[] settings)
        {
            SettingsCategoryGroup group = new SettingsCategoryGroup();
            group.GroupName = category.ToString();
            group.Category = category;
            group.Settings = new PolymorphicList<ISettingBackend>();
            group.Settings.List.AddRange(settings);
            return group;
        }
    }
}
