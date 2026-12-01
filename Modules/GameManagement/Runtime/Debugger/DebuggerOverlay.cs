using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Debugging
{
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    /// <summary>The in-game debugger: one hidden object, kept across scenes, that starts closed.</summary>
    /// <remarks>
    /// - Shown and hidden by the settings' show or hide action, and in the Editor by a shortcut (F8).
    /// - Its UI is built the first time it is shown, so a game that never opens it pays only for the key listener.
    /// - It only reads the machine of <see cref="GameStates"/> and never makes one.
    /// </remarks>
    [AddComponentMenu("")]
    internal class DebuggerOverlay : MonoBehaviour
    {
        /// <summary>Set by the editor code, which loads the assets by path. A player finds the preloaded ones.</summary>
#if UNITY_6000_7_OR_NEWER
        // The Editor sets this once when it loads. A statics cleanup at the start of Play would empty it for good.
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        public static Func<DebuggerOverlayAssets> EditorAssets;

        /// <summary>The Editor shortcut's current key, set by the editor code.</summary>
#if UNITY_6000_7_OR_NEWER
        // The Editor sets this once when it loads. A statics cleanup at the start of Play would empty it for good.
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        public static Func<string> EditorKey;

        /// <summary>True in the frame the shortcut's key goes down in the Game view, where Unity runs no shortcut during Play.</summary>
#if UNITY_6000_7_OR_NEWER
        // The Editor sets this once when it loads. A statics cleanup at the start of Play would empty it for good.
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        public static Func<bool> EditorKeyPressed;

        private static DebuggerOverlay instance;

        private DebuggerSettingsLink link;
        private DebuggerOverlayView view;
        private GameStateMachine shownMachine;
        private int shownVersion;
        private string keyHint;
        private bool warnedAboutMissingSettings;

        public static DebuggerOverlay Instance
        {
            get { return instance; }
        }

        public bool IsShown { get; private set; }

        /// <summary>False until the first time it is shown.</summary>
        public bool HasBuiltView
        {
            get { return view != null; }
        }

        public void SetShown(bool _shown)
        {
            if (_shown && !BuildViewOnFirstShow())
            {
                return;
            }

            IsShown = _shown;
            if (view == null)
            {
                return;
            }

            view.Root.style.display = _shown ? DisplayStyle.Flex : DisplayStyle.None;
            if (_shown)
            {
                link.Refresh();
                WarnOnceAboutMissingSettings();
                keyHint = KeyHint();
                Redraw();
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForNewPlaySession()
        {
            instance = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateOnce()
        {
            if (instance != null)
            {
                return;
            }

            GameObject host = new GameObject("[Game State Debugger Overlay]");
            host.hideFlags = HideFlags.HideInHierarchy;
            DontDestroyOnLoad(host);
            instance = host.AddComponent<DebuggerOverlay>();
            instance.StartListening();
        }

        private static DebuggerOverlayAssets FindAssets()
        {
            if (EditorAssets != null)
            {
                return EditorAssets();
            }
            DebuggerOverlayAssets[] loaded = Resources.FindObjectsOfTypeAll<DebuggerOverlayAssets>();
            return loaded.Length == 0 ? null : loaded[0];
        }

        // Only the key listener exists from the start. The UI document and the view wait for the first show.
        private void StartListening()
        {
            link = new DebuggerSettingsLink(GameManagementSettingsSource.Find);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        // A player may load the settings after this object was made, so look again while there are none.
        private void OnSceneLoaded(Scene _scene, LoadSceneMode _mode)
        {
            if (link != null && link.Settings == null)
            {
                link.Refresh();
            }
        }

        private bool BuildViewOnFirstShow()
        {
            if (view != null)
            {
                return true;
            }

            DebuggerOverlayAssets assets = FindAssets();
            if (assets == null)
            {
                Debug.LogWarning("[Game management] The in-game debugger's UI assets were not found, so it stays closed. In a player build they are included only in a Development build, or in a release build when 'Include debugger in release builds' is on in the game management settings. In the Editor, reimport the Abstract Pixel Library package.");
                return false;
            }

            // A UIDocument makes its panel when it is enabled, so it is added with the object switched off and the panel settings set first.
            gameObject.SetActive(false);
            UIDocument document = gameObject.AddComponent<UIDocument>();
            document.panelSettings = assets.Panel;
            gameObject.SetActive(true);

            view = new DebuggerOverlayView();
            view.Root.styleSheets.Add(assets.Style);
            document.rootVisualElement.pickingMode = PickingMode.Ignore;
            document.rootVisualElement.Add(view.Root);
            return true;
        }

        private void WarnOnceAboutMissingSettings()
        {
            if (link.Settings != null || warnedAboutMissingSettings)
            {
                return;
            }
            warnedAboutMissingSettings = true;
            Debug.LogWarning("[Game management] The debugger found no game management settings, so it shows no state colors and has no key of its own. If the settings load late, close and open the debugger again once they are there.");
        }

        // Update and unscaled input: both keep running at time scale 0.
        private void Update()
        {
            if (link == null)
            {
                RebuildAfterScriptReload();
                return;
            }

            bool editorKey = EditorKeyPressed != null && EditorKeyPressed();
            if (editorKey || link.Toggle.WasPerformed())
            {
                SetShown(!IsShown);
            }
            if (IsShown && HasChanged())
            {
                Redraw();
            }
        }

        // A script recompile during Play empties the statics and the fields Unity does not save, so this object is left
        // with no listener and no view. Making a fresh one keeps the overlay alive instead of silently gone.
        private void RebuildAfterScriptReload()
        {
            Destroy(gameObject);
            CreateOnce();
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            link?.Dispose();
        }

        private static GameStateMachine CurrentMachine()
        {
            return GameStates.HasMachine ? GameStates.Machine : null;
        }

        private bool HasChanged()
        {
            GameStateMachine machine = CurrentMachine();
            return machine != shownMachine || (machine != null && machine.Journal.Version != shownVersion);
        }

        private void Redraw()
        {
            shownMachine = CurrentMachine();
            shownVersion = shownMachine != null ? shownMachine.Journal.Version : 0;
            GameStateCatalog catalog = link.Settings != null ? link.Settings.Catalog : null;
            view.Show(DebuggerSnapshot.From(shownMachine, catalog), keyHint);
        }

        private string KeyHint()
        {
            string key = EditorKey != null ? EditorKey() : null;
            if (string.IsNullOrEmpty(key) && link.Toggle.Listening != null)
            {
                key = link.Toggle.Listening.GetBindingDisplayString();
            }
            return string.IsNullOrEmpty(key) ? string.Empty : key + " hide";
        }
    }
}
