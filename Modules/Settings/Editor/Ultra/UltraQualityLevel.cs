using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Makes sure a project has an "Ultra" Unity quality level and that the Registry's Graphics Preset has an Ultra
    /// tier. A missing level is copied from the highest one, with its own copy of the URP asset raised to Ultra.
    /// Onboarding and the Settings Page both call <see cref="AddWhereMissing"/>.
    /// </summary>
    internal static class UltraQualityLevel
    {
        private const string QUALITY_SETTINGS_PATH = "ProjectSettings/QualitySettings.asset";

        /// <summary>One plain line on what changed, or null when Ultra was already there.</summary>
        internal static string AddWhereMissing(SettingsRegistry registry)
        {
            bool levelAdded = false;
            int ultraIndex = Array.IndexOf(QualitySettings.names, UltraTier.NAME);
            if (ultraIndex < 0)
            {
                ultraIndex = AddQualityLevel();
                levelAdded = ultraIndex >= 0;
            }
            bool tierAdded = ultraIndex >= 0 && AddPresetTier(registry, ultraIndex);
            if (!levelAdded && !tierAdded)
            {
                return null;
            }
            return "Added Ultra" + (levelAdded ? " to the project's quality levels" : "") + (levelAdded && tierAdded ? " and" : "") + (tierAdded ? " to the Graphics Preset" : "") + ".";
        }

        /// <summary>True when the project has the Ultra quality level and the Graphics Preset (if any) has its Ultra tier.</summary>
        internal static bool IsSetUp(SettingsRegistry registry)
        {
            if (Array.IndexOf(QualitySettings.names, UltraTier.NAME) < 0)
            {
                return false;
            }
            GraphicsPresetSetting preset = FindPreset(registry);
            return preset == null || GraphicsPresetUltra.Has(preset);
        }

        private static int AddQualityLevel()
        {
            UnityEngine.Object qualityAsset = AssetDatabase.LoadAllAssetsAtPath(QUALITY_SETTINGS_PATH)[0];
            Undo.RecordObject(qualityAsset, "Add Ultra quality level");
            SerializedObject quality = new SerializedObject(qualityAsset);
            SerializedProperty levels = quality.FindProperty("m_QualitySettings");
            if (levels == null || levels.arraySize == 0)
            {
                Debug.LogError("[Settings] Could not add the Ultra quality level: " + QUALITY_SETTINGS_PATH + " has no quality levels. Add one in Project Settings > Quality.");
                return -1;
            }
            int highestIndex = levels.arraySize - 1;
            // Inserting duplicates the highest level, so Ultra starts as a copy of it.
            levels.InsertArrayElementAtIndex(highestIndex);
            int ultraIndex = highestIndex + 1;
            SerializedProperty ultra = levels.GetArrayElementAtIndex(ultraIndex);
            ultra.FindPropertyRelative("name").stringValue = UltraTier.NAME;
            RaiseLevel(ultra);
            quality.ApplyModifiedProperties();
            return ultraIndex;
        }

        private static void RaiseLevel(SerializedProperty ultra)
        {
            SetIntAtLeast(ultra.FindPropertyRelative("shadowResolution"), 3);
            SetIntAtLeast(ultra.FindPropertyRelative("shadowCascades"), 4);
            SetIntAtLeast(ultra.FindPropertyRelative("pixelLightCount"), 8);
            SetIntAtLeast(ultra.FindPropertyRelative("anisotropicTextures"), 2);
            SetFloatAtLeast(ultra.FindPropertyRelative("lodBias"), 2f);
            SerializedProperty textureLimit = ultra.FindPropertyRelative("globalTextureMipmapLimit");
            if (textureLimit != null)
            {
                textureLimit.intValue = 0;
            }
            SerializedProperty pipeline = ultra.FindPropertyRelative("customRenderPipeline");
            if (pipeline != null && pipeline.objectReferenceValue is RenderPipelineAsset source)
            {
                pipeline.objectReferenceValue = UltraPipelineAsset.CopyOf(source);
            }
        }

        private static bool AddPresetTier(SettingsRegistry registry, int ultraIndex)
        {
            GraphicsPresetSetting preset = FindPreset(registry);
            if (preset == null)
            {
                return false;
            }
            Undo.RecordObject(registry, "Add Ultra Graphics Preset tier");
            bool optionsAdded = AddUltraOptions(registry);
            // An Ultra tier from before the Ultra options still points at High: move it up.
            bool changed = GraphicsPresetUltra.Has(preset) ? GraphicsPresetUltra.PickUltraOptions(preset) : GraphicsPresetUltra.Add(preset, ultraIndex);
            if (optionsAdded || changed)
            {
                EditorUtility.SetDirty(registry);
            }
            return optionsAdded || changed;
        }

        // The Ultra tier picks the Ultra option of Shadow, Lighting and Terrain, so a Registry from before Ultra needs it.
        private static bool AddUltraOptions(SettingsRegistry registry)
        {
            bool added = false;
            foreach (SettingsCategoryGroup group in registry.AllSettingsList)
            {
                foreach (ISettingBackend setting in group.Settings)
                {
                    added |= UltraOptions.AddTo(setting);
                }
            }
            return added;
        }

        private static GraphicsPresetSetting FindPreset(SettingsRegistry registry)
        {
            if (registry == null)
            {
                return null;
            }
            foreach (SettingsCategoryGroup group in registry.AllSettingsList)
            {
                foreach (ISettingBackend setting in group.Settings)
                {
                    if (setting is GraphicsPresetSetting preset)
                    {
                        return preset;
                    }
                }
            }
            return null;
        }

        internal static void SetIntAtLeast(SerializedProperty number, int lowest)
        {
            if (number != null)
            {
                number.intValue = Mathf.Max(number.intValue, lowest);
            }
        }

        internal static void SetFloatAtLeast(SerializedProperty number, float lowest)
        {
            if (number != null)
            {
                number.floatValue = Mathf.Max(number.floatValue, lowest);
            }
        }
    }
}
