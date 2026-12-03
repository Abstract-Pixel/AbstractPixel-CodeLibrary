using System;
using UnityEngine;

namespace AbstractPixel.SaveSystem
{
    /// <summary>
    /// Starts the save system before the first scene loads, so nothing needs to be placed in a scene.
    /// It also resets everything when play mode starts and stops, which keeps play mode working
    /// with domain reload turned off (and with Unity 7's code reload).
    /// </summary>
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal static class SaveStartup
    {
        static bool saveOnQuit;
        static bool saveOnFocusLoss;
        static AutosaveTicker autosaveTicker;
        static bool hasTriedToStart;

        /// <summary>The running autosave ticker, or null when autosave is off. For tests; game code never needs it.</summary>
        internal static AutosaveTicker CurrentAutosaveTicker => autosaveTicker;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ResetWhenPlayModeStarts()
        {
            Stop();
            hasTriedToStart = false;
            SaveEventBus.ClearSaveSystemStartedListeners();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void StartBeforeTheFirstScene()
        {
            EnsureStarted();
        }

        /// <summary>
        /// Starts the save system once per Play. Other modules that start before the first scene (Settings) call it
        /// too, because Unity does not promise which BeforeSceneLoad method runs first.
        /// </summary>
        internal static void EnsureStarted()
        {
            if (hasTriedToStart)
            {
                return;
            }
            StartFromConfig();
        }

        /// <summary>Starts the save system with the project's config and real save files on disk.</summary>
        internal static void StartFromConfig()
        {
            hasTriedToStart = true;
            SaveSystemConfigSO config = SaveSystemConfigSource.FindSaveSystemConfig();
            IDataStorageService storage = config == null ? null : new DiskStorageService(config);
            Start(config, storage, new UnitySceneInfo(), () => Time.realtimeSinceStartupAsDouble);
        }

        /// <summary>Builds the save system's parts and starts it. With no config it logs one line of information and stays inactive.</summary>
        internal static bool Start(SaveSystemConfigSO config, IDataStorageService storage, ISceneInfo sceneInfo, Func<double> unscaledTime)
        {
            Stop();
            if (config == null)
            {
                // Only information: a game that does not use saving has no config. A save call without one still logs its own error.
                SaveLog.Info(SaveSystemConfigMessages.NoConfigFound);
                return false;
            }

            SaveSession session = new SaveSession(config, storage, new SaveJson(config.FileFormat), sceneInfo, unscaledTime);
            SaveActions.Start(session);
            session.ReadGlobalSaveFiles();
            SaveEventBus.RaiseSaveSystemStarted();
            ApplyStartupPolicy(config.StartupPolicy, session.ProfileManager);

            saveOnQuit = config.SaveOnQuit;
            saveOnFocusLoss = config.SaveOnFocusLoss;
            // Static Unity events, so no MonoBehaviour is needed. Stop removes them again.
            Application.quitting += HandleQuitting;
            Application.focusChanged += HandleFocusChanged;
            StartAutosaveTickerIfConfigured(config.AutosaveIntervalMinutes);
            return true;
        }

        /// <summary>Stops the save system and lets go of every object and handler, so nothing outlives play mode.</summary>
        internal static void Stop()
        {
            Application.quitting -= HandleQuitting;
            Application.focusChanged -= HandleFocusChanged;
            StopAutosaveTicker();
            SaveActions.Stop();
        }

        static void StartAutosaveTickerIfConfigured(float intervalMinutes)
        {
            if (intervalMinutes <= 0f)
            {
                return;
            }
            GameObject tickerObject = new GameObject("Save System Autosave Ticker") { hideFlags = HideFlags.HideAndDontSave };
            autosaveTicker = tickerObject.AddComponent<AutosaveTicker>();
            autosaveTicker.IntervalSeconds = intervalMinutes * 60f;
        }

        static void StopAutosaveTicker()
        {
            if (autosaveTicker != null)
            {
                // Tests stop the save system from edit mode, where only DestroyImmediate is allowed.
                if (Application.isPlaying)
                {
                    UnityEngine.Object.Destroy(autosaveTicker.gameObject);
                }
                else
                {
                    UnityEngine.Object.DestroyImmediate(autosaveTicker.gameObject);
                }
            }
            autosaveTicker = null;
        }

        internal static void HandleFocusChanged(bool hasFocus)
        {
            if (!hasFocus && saveOnFocusLoss)
            {
                SaveActions.Session?.SaveAll();
            }
        }

        // In the Editor this also runs when play mode stops.
        static void HandleQuitting()
        {
            if (saveOnQuit)
            {
                SaveActions.Session?.SaveAll();
            }
            Stop();
        }

        static void ApplyStartupPolicy(SaveStartupPolicy policy, SaveProfileManager gameProfiles)
        {
            // Manual waits for the game to open a game profile, for example from a game profile list screen.
            if (policy != SaveStartupPolicy.AutoSetUp)
            {
                return;
            }

            if (gameProfiles.TryGetLastOpened(out string lastOpenedId))
            {
                gameProfiles.Open(lastOpenedId);
                return;
            }
            gameProfiles.Open(gameProfiles.CreateNew());
        }
    }
}
