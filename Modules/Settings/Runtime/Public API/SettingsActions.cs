using System;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// The one class game code calls for Settings. Settings start themselves before the first scene, so every call
    /// works from any Awake.
    /// <example><code>
    /// float volume = SettingsActions.Get&lt;MasterVolumeSetting&gt;().CurrentValue;
    /// SettingsActions.Set&lt;MasterVolumeSetting&gt;(0.5f);   // applies, re-checks rules, updates Rows, saves
    /// SettingsActions.WhenLoaded(ShowMenu);                 // runs once the saved Settings are read
    /// </code></example>
    /// </summary>
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public static class SettingsActions
    {
        static Action waitingForLoad;

        /// <summary>Settings were read from the save, or the Defaults applied. Not sticky: use WhenLoaded to also catch a load that already happened.</summary>
        public static event Action OnSettingsLoaded = delegate { };

        /// <summary>Any Setting changed, for example from a Row, a Graphics Preset or Set. Gives the Setting.</summary>
        public static event Action<ISettingBackend> AnySettingChanged = delegate { };

        /// <summary>True once Settings were read from the save or seeded with Defaults this session.</summary>
        public static bool HasLoaded { get; private set; }

        /// <summary>The Setting of this type; read its <c>CurrentValue</c>. Before Loaded it holds its Default. Null, with an error naming the Registry, when the Registry does not list it.</summary>
        public static TSetting Get<TSetting>() where TSetting : class, ISettingBackend
        {
            return Get(typeof(TSetting)) as TSetting;
        }

        /// <summary>Like Get&lt;TSetting&gt;, for code that only knows the type at runtime (an inspector field, for example).</summary>
        public static ISettingBackend Get(Type settingType)
        {
            SettingsManager manager = RunningManager();
            if (manager == null)
            {
                return null;
            }
            return manager.Find(settingType);
        }

        /// <summary>
        /// Changes a Setting: sets the value, applies it, re-checks Dependency Rules, raises the Setting's Changed
        /// event and AnySettingChanged (Rows update from these), then saves about a second later.
        /// </summary>
        public static void Set<TSetting>(object newValue) where TSetting : class, ISettingBackend
        {
            Set(Get<TSetting>(), newValue);
        }

        /// <summary>Puts every Setting of one Category back to its Default, applies and saves.</summary>
        public static void ResetToDefaults(SettingCategory category)
        {
            SettingsManager manager = RunningManager();
            if (manager != null)
            {
                manager.ResetToDefaults(category);
            }
        }

        /// <summary>Puts every Setting back to its Default, applies and saves.</summary>
        public static void ResetToDefaults()
        {
            SettingsManager manager = RunningManager();
            if (manager != null)
            {
                manager.ResetToDefaults(null);
            }
        }

        /// <summary>Runs <paramref name="callback"/> now if Settings are Loaded, otherwise once, when they load.</summary>
        public static void WhenLoaded(Action callback)
        {
            if (callback == null)
            {
                return;
            }
            if (HasLoaded)
            {
                callback();
                return;
            }
            waitingForLoad += callback;
        }

        // The Rows' path: they hold the Setting object already.
        internal static void Set(ISettingBackend setting, object newValue)
        {
            SettingsManager manager = RunningManager();
            if (manager == null || setting == null)
            {
                return;
            }
            manager.Set(setting, newValue);
        }

        internal static void RaiseSettingsLoaded()
        {
            HasLoaded = true;
            OnSettingsLoaded?.Invoke();

            Action callbacks = waitingForLoad;
            waitingForLoad = null;
            callbacks?.Invoke();
        }

        internal static void RaiseAnySettingChanged(ISettingBackend setting)
        {
            AnySettingChanged?.Invoke(setting);
        }

        internal static void MarkNotLoaded()
        {
            HasLoaded = false;
        }

        // Called when Play mode starts: nothing from the last Play may reach the next one (domain reload off).
        internal static void ForgetListeners()
        {
            OnSettingsLoaded = delegate { };
            AnySettingChanged = delegate { };
            waitingForLoad = null;
            HasLoaded = false;
        }

        static SettingsManager RunningManager()
        {
            SettingsStartup.EnsureStarted();
            return SettingsStartup.Current;
        }
    }
}
