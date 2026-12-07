#if UNITY_6000_7_OR_NEWER
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Unity strips STP's shaders from a build when no URP asset lists STP in its upscaler priority list. The Upscaler
    /// Setting offers STP to the player, so without its shaders STP vanished in release builds. While a build runs,
    /// this adds STP at the end of each URP asset's list (after the developer's own picks, so the default upscaler
    /// does not change), and puts every list back when the build ends, even a failed one, and saves them again so the files on disk end unchanged.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal class KeepStpInBuild : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        private const string STP_ID = "unity.stp";
        private const string STP_NAME = "Spatial-Temporal Post-Processing";
        private const string PRIORITY_LIST = "m_UpscalerPriority";

        private static readonly List<RenderPipelineAsset> changedAssets = new List<RenderPipelineAsset>();

        // Before URP collects the build's pipeline assets (int.MinValue + 50), so its STP stripper sees the change.
        public int callbackOrder
        {
            get
            {
                return int.MinValue;
            }
        }

        public void OnPreprocessBuild(BuildReport _report)
        {
            PutListsBack();
            if (GameOffersUpscaler() == false)
            {
                return;
            }
            foreach (RenderPipelineAsset asset in AssetsInBuild())
            {
                if (AddStpIfMissing(asset))
                {
                    changedAssets.Add(asset);
                }
            }
            // Covers a failed build, which never calls OnPostprocessBuild.
            EditorApplication.delayCall += PutListsBack;
        }

        public void OnPostprocessBuild(BuildReport _report)
        {
            PutListsBack();
        }

        private static bool GameOffersUpscaler()
        {
            SettingsRegistry registry = SettingsRegistryLookup.FindPreloaded();
            if (registry == null)
            {
                return false;
            }
            foreach (SettingsCategoryGroup group in registry.AllSettingsList)
            {
                foreach (ISettingBackend setting in group.Settings)
                {
                    if (setting is UpscalerSetting)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static HashSet<RenderPipelineAsset> AssetsInBuild()
        {
            HashSet<RenderPipelineAsset> assets = new HashSet<RenderPipelineAsset>();
            if (GraphicsSettings.defaultRenderPipeline is RenderPipelineAsset defaultAsset)
            {
                assets.Add(defaultAsset);
            }
            for (int level = 0; level < QualitySettings.count; level++)
            {
                if (QualitySettings.GetRenderPipelineAssetAt(level) is RenderPipelineAsset levelAsset)
                {
                    assets.Add(levelAsset);
                }
            }
            return assets;
        }

        private static bool AddStpIfMissing(RenderPipelineAsset _asset)
        {
            SerializedObject data = new SerializedObject(_asset);
            SerializedProperty list = data.FindProperty(PRIORITY_LIST);
            if (list == null || PositionOfStp(list) >= 0)
            {
                return false;
            }
            list.arraySize++;
            SerializedProperty entry = list.GetArrayElementAtIndex(list.arraySize - 1);
            entry.FindPropertyRelative("upscalerId").stringValue = STP_ID;
            entry.FindPropertyRelative("upscalerName").stringValue = STP_NAME;
            data.ApplyModifiedPropertiesWithoutUndo();
            return true;
        }

        private static void PutListsBack()
        {
            foreach (RenderPipelineAsset asset in changedAssets)
            {
                if (asset == null)
                {
                    continue;
                }
                SerializedObject data = new SerializedObject(asset);
                SerializedProperty list = data.FindProperty(PRIORITY_LIST);
                int position = PositionOfStp(list);
                if (position >= 0)
                {
                    list.DeleteArrayElementAtIndex(position);
                    data.ApplyModifiedPropertiesWithoutUndo();
                    // The build saves dirty assets, so STP reached the file: save again to take it back out.
                    AssetDatabase.SaveAssetIfDirty(asset);
                }
            }
            changedAssets.Clear();
        }

        private static int PositionOfStp(SerializedProperty _list)
        {
            for (int i = 0; i < _list.arraySize; i++)
            {
                if (_list.GetArrayElementAtIndex(i).FindPropertyRelative("upscalerId").stringValue == STP_ID)
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
#endif
