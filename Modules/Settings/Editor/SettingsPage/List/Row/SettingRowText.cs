using System;
using System.Globalization;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>The words one Setting row shows: its kind, its Default and what a scene needs for it.</summary>
    internal static class SettingRowText
    {
        internal const string NO_SCENE_SETUP = "No scene setup needed";

        internal static string Kind(ISettingBackend setting)
        {
            if (setting is FloatSliderSetting || setting is IntSliderSetting)
            {
                return "Slider";
            }
            if (setting is BoolSetting)
            {
                return "On/off";
            }
            if (setting is IOptionsSetting)
            {
                return "List";
            }
            return ObjectNames.NicifyVariableName(setting.GetType().Name);
        }

        // The Default as the player sees it: the option's name, or a slider's menu number (Render Scale 100, not 1).
        // The opened Setting's "Default" marker uses the same SliderDisplayText, so the two always agree.
        internal static string DefaultValue(ISettingBackend setting)
        {
            if (setting is IOptionsSetting options)
            {
                return OptionName(options, setting);
            }
            if (setting is FloatSliderSetting slider)
            {
                return SliderDisplayText.For(new Vector2(slider.MinValue, slider.MaxValue), new Vector2(slider.DisplayMinValue, slider.DisplayMaxValue), slider.DefaultValue);
            }
            PropertyInfo defaultProperty = setting.GetType().GetProperty("DefaultValue", BindingFlags.Public | BindingFlags.Instance);
            object value = defaultProperty != null ? defaultProperty.GetValue(setting) : null;
            if (value == null)
            {
                return "-";
            }
            if (value is bool isOn)
            {
                return isOn ? "On" : "Off";
            }
            if (value is float number)
            {
                return number.ToString("0.##", CultureInfo.InvariantCulture);
            }
            return value.ToString();
        }

        // Lists built from the machine (resolutions, monitors) have no names until the game runs.
        private static string OptionName(IOptionsSetting options, ISettingBackend setting)
        {
            int index = setting is BaseSetting<int> intSetting ? intSetting.DefaultValue : 0;
            string[] names = options.OptionDisplayNames;
            if (names != null && index >= 0 && index < names.Length && !string.IsNullOrEmpty(names[index]))
            {
                return names[index];
            }
            return "Choice " + (index + 1);
        }

        internal static string NeedsInScene(ISettingBackend setting)
        {
            NeedsApplierAttribute needs = setting.GetType().GetCustomAttribute<NeedsApplierAttribute>(true);
            if (needs == null || needs.ApplierType == null)
            {
                return NO_SCENE_SETUP;
            }
            return ObjectNames.NicifyVariableName(needs.ApplierType.Name) + " on " + needs.PlaceOnWhat;
        }

        /// <summary>What the Setting needs, and whether the open scene has it. Uses the same rule as scene setup.</summary>
        internal static string NeedsInOpenScene(ISettingBackend setting)
        {
            string needs = NeedsInScene(setting);
            if (needs == NO_SCENE_SETUP)
            {
                return needs;
            }
            Scene scene = SceneManager.GetActiveScene();
            SceneSetupPlan plan = SceneSetupPlan.Find(scene, new[] { setting });
            if (plan.Missing.Count > 0)
            {
                return needs + " (missing in " + scene.name + ")";
            }
            return plan.Skipped.Count > 0 ? needs + " (no place for it in " + scene.name + ")" : needs + " (OK in " + scene.name + ")";
        }

        internal static bool IsOkInOpenScene(string needsInOpenScene)
        {
            return needsInOpenScene.Contains("(OK in ");
        }

        internal static string Name(ISettingBackend setting)
        {
            string displayName = setting.Metadata.DisplayName;
            if (string.IsNullOrEmpty(displayName))
            {
                return ObjectNames.NicifyVariableName(setting.GetType().Name);
            }
            return displayName;
        }
    }
}
