using System;
using System.Collections.Generic;
using UnityEditor;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The rules behind the "Which Settings do you want?" step: what the Registry offers, how many are ticked per Category,
    /// which packages the ticked Settings need, and writing the choice back into the Registry. No window code here.
    /// </summary>
    internal static class SettingsPicker
    {
        private const string ENABLED_FIELD = "<IsEnabled>k__BackingField";

        /// <summary>Every Setting in the Registry, in Registry order, ticked when it is Enabled now.</summary>
        internal static List<SettingChoice> Choices(SettingsRegistry registry)
        {
            List<SettingChoice> choices = new List<SettingChoice>();
            for (int groupIndex = 0; groupIndex < registry.AllSettingsList.Count; groupIndex++)
            {
                SettingsCategoryGroup group = registry.AllSettingsList[groupIndex];
                for (int settingIndex = 0; settingIndex < group.Settings.Count; settingIndex++)
                {
                    ISettingBackend setting = group.Settings[settingIndex];
                    if (setting == null)
                    {
                        continue;
                    }
                    SettingChoice choice = new SettingChoice();
                    choice.GroupIndex = groupIndex;
                    choice.SettingIndex = settingIndex;
                    choice.SettingType = setting.GetType();
                    choice.DisplayName = NameOf(setting);
                    choice.Category = group.Category;
                    choice.IsOn = setting.IsEnabled;
                    choices.Add(choice);
                }
            }
            return choices;
        }

        /// <summary>How many Settings of a Category are ticked.</summary>
        internal static int TickedIn(List<SettingChoice> choices, SettingCategory category)
        {
            int ticked = 0;
            foreach (SettingChoice choice in choices)
            {
                if (choice.Category == category && choice.IsOn)
                {
                    ticked++;
                }
            }
            return ticked;
        }

        internal static int CountIn(List<SettingChoice> choices, SettingCategory category)
        {
            int count = 0;
            foreach (SettingChoice choice in choices)
            {
                if (choice.Category == category)
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>The packages a ticked Setting needs that <paramref name="isInstalled"/> says are missing, once each, in a stable order.</summary>
        internal static List<SettingsPackage> MissingPackages(List<SettingChoice> choices, Func<SettingsPackage, bool> isInstalled)
        {
            List<SettingsPackage> missing = new List<SettingsPackage>();
            foreach (SettingChoice choice in choices)
            {
                SettingsPackage package = choice.Package;
                if (choice.IsOn && package != SettingsPackage.None && !isInstalled(package) && !missing.Contains(package))
                {
                    missing.Add(package);
                }
            }
            missing.Sort();
            return missing;
        }

        /// <summary>True when Graphics Preset is ticked, which is the only Setting that needs the Ultra quality level.</summary>
        internal static bool NeedsUltra(List<SettingChoice> choices)
        {
            foreach (SettingChoice choice in choices)
            {
                if (choice.IsOn && choice.SettingType == typeof(GraphicsPresetSetting))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Writes the choice into the Registry: ticked Settings are Enabled, the others are switched off (they stay in the
        /// Registry, so the Settings Page can bring one back). Returns how many are Enabled now. One Undo step.
        /// </summary>
        internal static int Apply(SettingsRegistry registry, List<SettingChoice> choices)
        {
            int enabledCount = 0;
            using (SerializedObject registryData = new SerializedObject(registry))
            {
                foreach (SettingChoice choice in choices)
                {
                    string path = SettingsListOrder.SettingsListPath(choice.GroupIndex) + ".Array.data[" + choice.SettingIndex + "]." + ENABLED_FIELD;
                    SerializedProperty enabled = registryData.FindProperty(path);
                    if (enabled == null)
                    {
                        throw new InvalidOperationException("[Settings] Setup could not find the Enabled box of " + choice.DisplayName + " at " + path + " in " + registry.name + ". Reimport the Abstract Pixel library and run the setup again.");
                    }
                    enabled.boolValue = choice.IsOn;
                    if (choice.IsOn)
                    {
                        enabledCount++;
                    }
                }
                Undo.SetCurrentGroupName("Pick Settings");
                registryData.ApplyModifiedProperties();
            }
            return enabledCount;
        }

        private static string NameOf(ISettingBackend setting)
        {
            string shown = setting.Metadata.DisplayName;
            string name = string.IsNullOrEmpty(shown) ? ObjectNames.NicifyVariableName(setting.GetType().Name) : shown;
            // A controller and a mouse Setting share a name, so the picker says which device each one is for.
            IDeviceSpecificSetting device = setting as IDeviceSpecificSetting;
            return device == null ? name : name + " (" + device.DeviceHeader + ")";
        }
    }
}
