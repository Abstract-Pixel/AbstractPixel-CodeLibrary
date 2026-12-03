using AbstractPixel.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>
    /// Opens a module's onboarding window by itself, once per Editor session, while the project is not set up. Never in batch
    /// mode, in Play mode or while tests run. "Don't show again" is per project (UserSettings/), so another project still
    /// gets its own window.
    /// </summary>
    public class OnboardingOpenOnce
    {
        private readonly string shownThisSessionKey;
        private readonly string turnedOffKey;

        /// <summary>The prefix keeps one module's flags apart from another's, for example "AbstractPixel.GameManagement.Onboarding".</summary>
        public OnboardingOpenOnce(string _keyPrefix)
        {
            shownThisSessionKey = _keyPrefix + "Shown";
            turnedOffKey = _keyPrefix + "TurnedOff";
        }

        /// <summary>Raised when the value changes, so every page showing the switch stays in step.</summary>
        public event System.Action TurnedOffChanged;

        public bool IsTurnedOff
        {
            get { return EditorUserSettings.GetConfigValue(turnedOffKey) == "1"; }
            set
            {
                if (IsTurnedOff == value)
                {
                    return;
                }
                EditorUserSettings.SetConfigValue(turnedOffKey, value ? "1" : null);
                TurnedOffChanged?.Invoke();
            }
        }

        /// <summary>The rule, apart from the Editor state it is read from, so it can be tested.</summary>
        public static bool ShouldOpen(bool _isBatchMode, bool _isPlaying, bool _testsAreRunning, bool _shownThisSession, bool _turnedOff, bool _projectIsSetUp)
        {
            return !_isBatchMode && !_isPlaying && !_testsAreRunning && !_shownThisSession && !_turnedOff && !_projectIsSetUp;
        }

        /// <summary>
        /// Call from an [InitializeOnLoad] static constructor. It only queues the check: a window restored after a domain
        /// reload runs that constructor from inside a ScriptableObject constructor, where Unity forbids most API calls.
        /// </summary>
        public void OpenWhenIdle(System.Func<bool> _projectIsSetUp, System.Action _open)
        {
            EditorApplication.delayCall += () =>
            {
                if (Application.isBatchMode)
                {
                    return;
                }
                EditorIdleQueue.Run(() => OpenIfNeeded(_projectIsSetUp, _open));
            };
        }

        private void OpenIfNeeded(System.Func<bool> _projectIsSetUp, System.Action _open)
        {
            bool shouldOpen = ShouldOpen(
                Application.isBatchMode,
                EditorApplication.isPlayingOrWillChangePlaymode,
                TestRunDetector.TestsAreRunning(),
                SessionState.GetBool(shownThisSessionKey, false),
                IsTurnedOff,
                _projectIsSetUp());
            if (!shouldOpen)
            {
                return;
            }
            SessionState.SetBool(shownThisSessionKey, true);
            _open();
        }
    }
}
