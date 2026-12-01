using UnityEngine;
using UnityEngine.SceneManagement;

namespace AbstractPixel.GameManagement
{
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    /// <summary>The one MonoBehaviour that runs the machine: Tick each frame, LeaveOnSceneChange on scene changes, and the time ease.</summary>
    /// <remarks>
    /// - Made on its own (hidden, kept across scenes) the first time <see cref="GameStates"/> builds or is given a machine.
    /// - <see cref="GameStates"/> checks on each use that the driver still exists, and makes it again if something destroyed it.
    /// - After a script reload during Play it finds its machine gone, sets the world to what an empty stack wants and says so.
    /// - Nothing is made while no code uses <see cref="GameStates"/>, so a game on the old components is untouched.
    /// </remarks>
    [AddComponentMenu("")]
    public class GameStateDriver : MonoBehaviour
    {
        private static GameStateDriver instance;
        private static DrivenMachine driven;
        private static IInputSource customInputSource;
        private static bool hasCustomInputSource;
        private static bool hasLoggedMissingDriver;

        /// <summary>Tests only: makes the driver in Edit mode too, where it is normally left out.</summary>
        internal static bool DriveOutsidePlayMode;

        // Serialized, so it survives a script reload while the plain fields below do not.
        [SerializeField, HideInInspector] private bool hasDriven;
        private GameStateMachine machine;
        private UnityEffectSink sink;

        internal static GameStateDriver Current
        {
            get { return instance; }
        }

        /// <summary>True when this driver drove a machine before a script reload took it away.</summary>
        internal bool LostItsMachine
        {
            get { return hasDriven && machine == null; }
        }

        private static bool ShouldDrive
        {
            get { return Application.isPlaying || DriveOutsidePlayMode; }
        }

        /// <summary>Builds a machine with the Unity sink and starts driving it.</summary>
        public static GameStateMachine CreateMachine(GameManagementSettings _settings)
        {
            IInputSource inputSource = hasCustomInputSource ? customInputSource : InputSourceFactory.FromSettings(_settings);
            UnityEffectSink unitySink = new UnityEffectSink(new UnityTimeScaleTarget(), inputSource);
            GameStateMachine newMachine = new GameStateMachine(_settings, new RealtimeGameClock(), unitySink);
            KeepDriving(newMachine);
            return newMachine;
        }

        /// <summary>Uses a custom input source instead of the one in the settings. Null leaves input alone. Works before the machine exists too.</summary>
        public static void UseInputSource(IInputSource _source)
        {
            customInputSource = _source;
            hasCustomInputSource = true;
            if (driven != null && driven.Sink != null)
            {
                driven.Sink.InputSource = _source;
            }
        }

        /// <summary>Makes sure a driver is running this machine (and no other). Does nothing outside Play mode.</summary>
        internal static void KeepDriving(GameStateMachine _machine)
        {
            if (_machine == null || !ShouldDrive)
            {
                return;
            }
            if (instance != null && instance.machine == _machine)
            {
                return;
            }

            UnityEffectSink unitySink = driven != null && driven.Machine == _machine ? driven.Sink : _machine.Sink as UnityEffectSink;
            driven = new DrivenMachine(_machine, unitySink);
            GameStateDriver driver = Ensure();
            if (driver == null)
            {
                LogMissingDriver();
                return;
            }
            driver.Drive(_machine, unitySink, _machine.Settings);
        }

        /// <summary>Runs the machine each frame and applies its effects through the sink. GameStates does this for you.</summary>
        /// <param name="_settings">Optional. With settings, the Editor and Development Builds also run the warn-only watchdog.</param>
        public void Drive(GameStateMachine _machine, UnityEffectSink _sink, GameManagementSettings _settings = null)
        {
            machine = _machine;
            sink = _sink;
            hasDriven = true;
            StartStateToggleKeys(_settings);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            StopWatchdog();
            if (_settings != null)
            {
                watchdogWorld = new UnityWatchdogWorld(_sink);
                watchdog = new GameWatchdog(_machine, _settings, watchdogWorld);
                StartWatchdog();
            }
#endif
        }

        // The "Toggle input actions" and "Leave State input actions" keys of each state in the catalog. Plain field: lost on a script reload, like the machine.
        private StateToggleInput toggleKeys;

        private void StartStateToggleKeys(GameManagementSettings _settings)
        {
            if (toggleKeys != null)
            {
                toggleKeys.Stop();
                toggleKeys = null;
            }
            if (_settings == null || _settings.Catalog == null)
            {
                return;
            }
            toggleKeys = new StateToggleInput(_settings.Catalog.States);
            toggleKeys.Start();
        }

        private void OnDestroy()
        {
            if (toggleKeys != null)
            {
                toggleKeys.Stop();
            }
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        // A script reload with domain reload off keeps this component but loses these plain fields: null means no watchdog, quietly.
        private GameWatchdog watchdog;
        private UnityWatchdogWorld watchdogWorld;

        private void StartWatchdog()
        {
            if (watchdog == null || !isActiveAndEnabled)
            {
                return;
            }
            watchdogWorld.Hook();
            watchdog.Start();
        }

        private void StopWatchdog()
        {
            if (watchdog == null)
            {
                return;
            }
            watchdog.Stop();
            watchdogWorld.Unhook();
        }
#endif

        private static GameStateDriver Ensure()
        {
            if (instance == null)
            {
                GameObject host = new GameObject("[Game State Driver]");
                host.hideFlags = HideFlags.HideInHierarchy;
                if (Application.isPlaying)
                {
                    DontDestroyOnLoad(host);
                }
                instance = host.AddComponent<GameStateDriver>();
            }
            return instance;
        }

        private static void LogMissingDriver()
        {
            if (hasLoggedMissingDriver)
            {
                return;
            }
            hasLoggedMissingDriver = true;
            Debug.LogError("[Game management] The hidden '[Game State Driver]' object is missing and could not be made again, so delays, scene-change leaves and time easing do not run. Do not destroy that object. To restore it, leave Play mode and start again.");
        }

        private void OnEnable()
        {
            SceneManager.activeSceneChanged += HandleActiveSceneChanged;
            if (LostItsMachine)
            {
                RecoverFromReload();
            }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            StartWatchdog();
#endif
        }

        private void OnDisable()
        {
            SceneManager.activeSceneChanged -= HandleActiveSceneChanged;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            StopWatchdog();
#endif
        }

        /// <summary>
        /// A script reload kept this object but not its machine. The world is reset and the loss is logged, even when a reactor already
        /// built a new machine and a new driver first. Then this object becomes the driver, or goes away if another one already is.
        /// </summary>
        internal void RecoverFromReload()
        {
            hasDriven = false;
            GameManagementSettings settings = GameManagementSettingsSource.Find();
            UnityEffectSink unitySink = new UnityEffectSink(new UnityTimeScaleTarget(), InputSourceFactory.FromSettings(settings));
            GameStateReloadRecovery.Run(unitySink, settings);
            if (instance != null && instance != this)
            {
                DestroySelf();
                return;
            }
            instance = this;
        }

        private void DestroySelf()
        {
            if (Application.isPlaying)
            {
                Destroy(gameObject);
                return;
            }
            DestroyImmediate(gameObject);
        }

        private void Update()
        {
            Step(Time.unscaledDeltaTime);
        }

        /// <summary>One frame of driving: ticks the machine, then moves the time ease on. Does nothing before <see cref="Drive"/>.</summary>
        public void Step(float _unscaledSeconds)
        {
            if (machine == null)
            {
                return;
            }
            machine.Tick();
            sink?.Step(_unscaledSeconds);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            watchdog?.Step();
#endif
        }

        private void HandleActiveSceneChanged(Scene _previous, Scene _next)
        {
            HandleSceneChanged();
        }

        internal void HandleSceneChanged()
        {
            machine?.LeaveOnSceneChange();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForNewPlaySession()
        {
            ResetForTests();
        }

        /// <summary>Forgets every static, as a new Play session does.</summary>
        internal static void ResetForTests()
        {
            instance = null;
            driven = null;
            customInputSource = null;
            hasCustomInputSource = false;
            hasLoggedMissingDriver = false;
        }

        /// <summary>Tests only: removes the driver object.</summary>
        internal static void DestroyForTests()
        {
            if (instance != null)
            {
                DestroyImmediate(instance.gameObject);
            }
            instance = null;
        }

        private class DrivenMachine
        {
            public readonly GameStateMachine Machine;
            public readonly UnityEffectSink Sink;

            public DrivenMachine(GameStateMachine _machine, UnityEffectSink _sink)
            {
                Machine = _machine;
                Sink = _sink;
            }
        }
    }
}
