using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// What the Enabled Settings need in one scene and the scene does not have. The rule for each Setting is its
    /// [NeedsApplier] attribute: nothing else decides it, so the page and the setup always agree.
    /// </summary>
    internal class SceneSetupPlan
    {
        private const string MAIN_CAMERA_TAG = "MainCamera";

        internal List<MissingPart> Missing { get; } = new List<MissingPart>();

        /// <summary>Parts that cannot be added, each with the reason in plain words (for example no Main Camera).</summary>
        internal List<string> Skipped { get; } = new List<string>();

        internal static SceneSetupPlan Find(Scene scene, IEnumerable<ISettingBackend> settings)
        {
            SceneSetupPlan plan = new SceneSetupPlan();
            HashSet<Type> seenAppliers = new HashSet<Type>();
            foreach (ISettingBackend setting in settings)
            {
                if (setting == null || !setting.IsEnabled)
                {
                    continue;
                }
                NeedsApplierAttribute needs = setting.GetType().GetCustomAttribute<NeedsApplierAttribute>(true);
                if (needs == null || needs.ApplierType == null || !seenAppliers.Add(needs.ApplierType))
                {
                    continue;
                }
                plan.AddPartsFor(scene, needs);
            }
            plan.AddPostProcessingIfNeeded(scene, settings);
            return plan;
        }

        // Brightness and Motion Blur work through a Volume. A camera with Post Processing off ignores every Volume, so the
        // Settings would do nothing while the scene looks set up.
        private void AddPostProcessingIfNeeded(Scene scene, IEnumerable<ISettingBackend> settings)
        {
            if (!AnyEnabledSettingUsesAVolume(settings))
            {
                return;
            }
            GameObject mainCamera = FindMainCamera(scene);
            if (mainCamera == null)
            {
                Skipped.Add("Post Processing not turned on: no Camera tagged MainCamera in " + scene.name + ".");
                return;
            }
            UniversalAdditionalCameraData cameraData = mainCamera.GetComponent<UniversalAdditionalCameraData>();
            if (cameraData == null || !cameraData.renderPostProcessing)
            {
                Missing.Add(MissingPart.PostProcessingOn(mainCamera));
            }
        }

        private static bool AnyEnabledSettingUsesAVolume(IEnumerable<ISettingBackend> settings)
        {
            foreach (ISettingBackend setting in settings)
            {
                bool usesVolume = setting is BrightnessSetting || setting is MotionBlurSetting;
                if (setting != null && setting.IsEnabled && usesVolume)
                {
                    return true;
                }
            }
            return false;
        }

        private void AddPartsFor(Scene scene, NeedsApplierAttribute needs)
        {
            List<GameObject> hosts = HostsIn(scene, needs);
            if (hosts.Count == 0)
            {
                // No Terrain or Input Axis Controller in the scene means nothing needs the Applier. Only a missing
                // Main Camera is a problem the developer can fix.
                if (needs.OnMainCamera)
                {
                    Skipped.Add(needs.ApplierType.Name + " not added: no Camera tagged MainCamera in " + scene.name + ".");
                }
                return;
            }
            foreach (GameObject host in hosts)
            {
                if (host.GetComponent(needs.ApplierType) == null)
                {
                    Missing.Add(new MissingPart(needs.ApplierType, host));
                }
            }
        }

        private static List<GameObject> HostsIn(Scene scene, NeedsApplierAttribute needs)
        {
            List<GameObject> hosts = new List<GameObject>();
            if (needs.OnMainCamera)
            {
                GameObject mainCamera = FindMainCamera(scene);
                if (mainCamera != null)
                {
                    hosts.Add(mainCamera);
                }
                return hosts;
            }
            Type hostType = HostTypeOf(needs.ApplierType);
            if (hostType == null)
            {
                return hosts;
            }
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (Component host in root.GetComponentsInChildren(hostType, true))
                {
                    hosts.Add(host.gameObject);
                }
            }
            return hosts;
        }

        private static GameObject FindMainCamera(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (Camera camera in root.GetComponentsInChildren<Camera>(true))
                {
                    if (camera.CompareTag(MAIN_CAMERA_TAG))
                    {
                        return camera.gameObject;
                    }
                }
            }
            return null;
        }

        // The component an Applier sits next to is the one it requires.
        private static Type HostTypeOf(Type applierType)
        {
            RequireComponent require = applierType.GetCustomAttribute<RequireComponent>(true);
            return require == null ? null : require.m_Type0;
        }
    }
}
