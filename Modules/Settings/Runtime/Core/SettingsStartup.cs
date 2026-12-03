using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Starts Settings in code before the first scene loads, so no scene needs a Settings Manager and nothing can ask
    /// for a Setting too early. Finds the Registry, builds every Setting, reads the save (or applies the Defaults) and
    /// makes the hidden Settings Runner. Everything resets when Play mode starts, for domain reload off.
    /// </summary>
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal static class SettingsStartup
    {
        private static bool hasStarted;
        private static SettingsSaveDelay saveDelay;
        private static SettingsSaveAdapter saveAdapter;
        private static SettingsRunner runner;

        /// <summary>The running Settings Manager, or null when there is no Registry or Settings have not started.</summary>
        internal static SettingsManager Current { get; set; }

        /// <summary>The Don't Destroy On Load scene, reached through the runner. Not valid before Settings start.</summary>
        internal static UnityEngine.SceneManagement.Scene PersistentScene
        {
            get
            {
                if (runner == null)
                {
                    return default;
                }
                return runner.gameObject.scene;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ResetWhenPlayModeStarts()
        {
            Stop();
            // Only a new Play forgets listeners: a restart inside one Play keeps WhenLoaded callbacks waiting.
            SettingsActions.ForgetListeners();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void StartBeforeTheFirstScene()
        {
            EnsureStarted();
        }

        /// <summary>
        /// Starts Settings once per Play. SettingsActions calls it too, so code that runs before this start (another
        /// BeforeSceneLoad method) still gets the real Settings. Outside Play mode it does nothing.
        /// </summary>
        internal static void EnsureStarted()
        {
            if (hasStarted || Application.isPlaying == false)
            {
                return;
            }
            Start(SettingsRegistrySource.Find());
        }

        /// <summary>Builds the Settings of <paramref name="registry"/>, reads the save (or applies the Defaults) and makes the runner. Tests call it with their own Registry.</summary>
        internal static void Start(SettingsRegistry registry)
        {
            Stop();
            if (registry == null)
            {
                StartWith(null);
                return;
            }

            saveDelay = new SettingsSaveDelay();
            // Marked before building: a Setting that looks up another Setting while it starts (Graphics Preset)
            // calls EnsureStarted, which must not start Settings a second time.
            hasStarted = true;
            SettingsManager manager = new SettingsManager(registry, RecordChange);
            StartWith(manager);

            saveAdapter = new SettingsSaveAdapter(manager);
            saveAdapter.RegisterAndRestore(registry.SaveId);
            // Register restored the save if the Settings file had one; otherwise this is a first launch.
            if (manager.HasLoaded == false)
            {
                manager.FinishLoadingWithDefaults();
            }

            runner = SettingsRunner.Create();
        }

        /// <summary>Makes <paramref name="manager"/> the running one. Tests call it directly; null means no Registry was found.</summary>
        internal static void StartWith(SettingsManager manager)
        {
            hasStarted = true;
            Current = manager;
            if (manager == null)
            {
                SettingsLog.Error(SettingsRegistrySource.MissingRegistryMessage);
            }
        }

        internal static void Stop()
        {
            if (saveAdapter != null)
            {
                saveAdapter.Unregister();
            }
            if (Current != null)
            {
                Current.Stop();
            }
            if (runner != null)
            {
                DestroyRunner();
            }

            saveAdapter = null;
            saveDelay = null;
            runner = null;
            Current = null;
            hasStarted = false;
            SettingsActions.MarkNotLoaded();
        }

        internal static void SaveIfDue(double now)
        {
            if (saveDelay != null && saveDelay.IsSaveDueAt(now))
            {
                SettingsSaveAdapter.SaveSettingsFile();
            }
        }

        internal static void SaveIfUnsaved()
        {
            if (saveDelay != null && saveDelay.TakeUnsavedChange())
            {
                SettingsSaveAdapter.SaveSettingsFile();
            }
        }

        private static void RecordChange()
        {
            if (saveDelay != null)
            {
                saveDelay.RecordChangeAt(Time.realtimeSinceStartupAsDouble);
            }
        }

        private static void DestroyRunner()
        {
            // Tests stop Settings from edit mode, where only DestroyImmediate is allowed.
            if (Application.isPlaying)
            {
                Object.Destroy(runner.gameObject);
            }
            else
            {
                Object.DestroyImmediate(runner.gameObject);
            }
        }
    }
}
