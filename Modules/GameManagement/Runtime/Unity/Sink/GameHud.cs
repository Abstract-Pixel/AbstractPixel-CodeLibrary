using System;
using UnityEngine;

namespace AbstractPixel.GameManagement
{
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    /// <summary>Whether the game's HUD should show. The sink sets it; HUD toggles listen to <see cref="VisibilityChanged"/>.</summary>
    public static class GameHud
    {
        /// <summary>True while the HUD is shown. It starts as true each Play session.</summary>
        public static bool IsVisible { get; private set; } = true;

        /// <summary>Raised with the new value whenever the HUD is shown or hidden.</summary>
        public static event Action<bool> VisibilityChanged;

        /// <summary>Shows or hides the HUD and raises VisibilityChanged when the value changes.</summary>
        public static void SetVisible(bool _isVisible)
        {
            if (IsVisible == _isVisible)
            {
                return;
            }
            IsVisible = _isVisible;
            VisibilityChanged?.Invoke(_isVisible);
        }

        /// <summary>Shows the HUD again. It runs by itself at the start of every Play session.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetForNewPlaySession()
        {
            IsVisible = true;
            VisibilityChanged = null;
        }
    }
}
