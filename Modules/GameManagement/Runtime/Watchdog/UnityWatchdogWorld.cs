#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace AbstractPixel.GameManagement
{
    /// <summary>The real game, read for the watchdog. Scene events come from Unity's SceneManager, so no scene system is needed.</summary>
    public class UnityWatchdogWorld : IWatchdogWorld
    {
        private readonly UnityEffectSink sink;
        private bool isSceneChanging;
        private int activeSceneChangedFrame;
        private float lastSceneEventTime;

        public UnityWatchdogWorld(UnityEffectSink _sink)
        {
            sink = _sink;
        }

        /// <summary>Raised when a scene is loaded, unloaded or made active.</summary>
        public event Action SceneEventHappened;

        /// <summary>Real time in seconds.</summary>
        public float Now
        {
            get { return Time.unscaledTime; }
        }

        /// <summary>Unity's Time.timeScale.</summary>
        public float TimeScale
        {
            get { return Time.timeScale; }
        }

        /// <summary>True when the cursor is shown.</summary>
        public bool IsCursorVisible
        {
            get { return Cursor.visible; }
        }

        /// <summary>True when the cursor is locked.</summary>
        public bool IsCursorLocked
        {
            get { return Cursor.lockState == CursorLockMode.Locked; }
        }

        /// <summary>True when the HUD is shown.</summary>
        public bool IsHudVisible
        {
            get { return GameHud.IsVisible; }
        }

        /// <summary>True while a time scale ease is running.</summary>
        public bool IsEasing
        {
            get { return sink != null && sink.IsEasing; }
        }

        /// <summary>True while a scene is loading, unloading or becoming active.</summary>
        public bool IsSceneChanging
        {
            get
            {
                if (isSceneChanging && activeSceneChangedFrame > 0 && Time.frameCount > activeSceneChangedFrame)
                {
                    isSceneChanging = false;
                }
                // A load that never changes the active scene (an additive one) must not silence the watchdog for good.
                if (isSceneChanging && Now - lastSceneEventTime > WatchdogRule.DefaultGraceSeconds)
                {
                    isSceneChanging = false;
                }
                return isSceneChanging;
            }
        }

        /// <summary>Starts listening to scene events.</summary>
        public void Hook()
        {
            Unhook();
            SceneManager.sceneLoaded += HandleSceneLoaded;
            SceneManager.sceneUnloaded += HandleSceneUnloaded;
            SceneManager.activeSceneChanged += HandleActiveSceneChanged;
        }

        /// <summary>Stops listening to scene events.</summary>
        public void Unhook()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            SceneManager.sceneUnloaded -= HandleSceneUnloaded;
            SceneManager.activeSceneChanged -= HandleActiveSceneChanged;
        }

        /// <summary>Gives the cursor the game should show for this mode on the device in use now.</summary>
        public void GetExpectedCursor(GameCursorMode _mode, out bool _isVisible, out bool _isLocked)
        {
            GameCursorController.GetExpectedCursor(_mode, out _isVisible, out _isLocked);
        }

        /// <summary>True when exactly these maps are on, or null when the input source cannot be read.</summary>
        public bool? AreOnlyTheseMapsEnabled(IReadOnlyList<InputActionMap> _wanted)
        {
            InputActionAssetSource source = sink != null ? sink.InputSource as InputActionAssetSource : null;
            if (source == null || source.Asset == null)
            {
                return null;
            }

            foreach (InputActionMap map in source.Asset.actionMaps)
            {
                bool isWanted = false;
                for (int i = 0; i < _wanted.Count; i++)
                {
                    if (_wanted[i] == map)
                    {
                        isWanted = true;
                    }
                }
                if (map.enabled != isWanted)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Says in words which input maps are on now.</summary>
        public string DescribeEnabledMaps()
        {
            InputActionAssetSource source = sink != null ? sink.InputSource as InputActionAssetSource : null;
            if (source == null || source.Asset == null)
            {
                return "unknown";
            }

            StringBuilder names = new StringBuilder();
            foreach (InputActionMap map in source.Asset.actionMaps)
            {
                if (map.enabled)
                {
                    names.Append(names.Length == 0 ? map.name : "+" + map.name);
                }
            }
            return names.Length == 0 ? "none" : names.ToString();
        }

        /// <summary>Says in words which maps were wanted on or off but are not.</summary>
        public string DescribeBrokenMapRules(IReadOnlyList<InputActionMap> _on, IReadOnlyList<InputActionMap> _off)
        {
            List<string> broken = new List<string>();
            for (int i = 0; i < _on.Count; i++)
            {
                if (_on[i] != null && !_on[i].enabled)
                {
                    broken.Add(_on[i].name + " is off");
                }
            }
            for (int i = 0; i < _off.Count; i++)
            {
                if (_off[i] != null && _off[i].enabled)
                {
                    broken.Add(_off[i].name + " is on");
                }
            }
            return broken.Count == 0 ? null : string.Join(", ", broken);
        }

        private void HandleSceneLoaded(Scene _scene, LoadSceneMode _mode)
        {
            NoteSceneEvent();
        }

        private void HandleSceneUnloaded(Scene _scene)
        {
            NoteSceneEvent();
        }

        private void HandleActiveSceneChanged(Scene _previous, Scene _next)
        {
            activeSceneChangedFrame = Time.frameCount;
            NoteSceneEvent();
        }

        private void NoteSceneEvent()
        {
            if (!isSceneChanging)
            {
                activeSceneChangedFrame = 0;
            }
            isSceneChanging = true;
            lastSceneEventTime = Now;
            SceneEventHappened?.Invoke();
        }
    }
}
#endif
