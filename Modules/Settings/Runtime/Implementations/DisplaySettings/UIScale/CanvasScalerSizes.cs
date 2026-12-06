using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Remembers the reference resolution each screen-space Canvas Scaler was designed with, and sets it to that
    /// resolution divided by the UI Scale. World Space canvases and canvases with Ignore UI Scale are left alone.
    /// </summary>
    internal sealed class CanvasScalerSizes
    {
        private readonly Dictionary<CanvasScaler, Vector2> designedResolutions = new Dictionary<CanvasScaler, Vector2>();
        // Searching the scene costs one array, so spawned canvases are looked for at most 4 times a second.
        private const float SECONDS_BETWEEN_SEARCHES = 0.25f;

        private readonly HashSet<CanvasScaler> skippedScalers = new HashSet<CanvasScaler>();
        private float nextSearchTime;

        internal void ApplyToAll(float uiScale)
        {
            ForgetDestroyedScalers();
            skippedScalers.Clear();
            foreach (CanvasScaler scaler in LoadedSceneObjects.CollectAll<CanvasScaler>())
            {
                ApplyTo(scaler, uiScale);
            }
        }

        /// <summary>
        /// Runs every frame, searches at most 4 times a second. Sizes only active scalers not seen before, wherever
        /// they were spawned: at the top of a scene or under an existing object.
        /// </summary>
        internal void ApplyToSpawned(float uiScale)
        {
            if (Time.unscaledTime < nextSearchTime)
            {
                return;
            }
            nextSearchTime = Time.unscaledTime + SECONDS_BETWEEN_SEARCHES;
#if UNITY_6000_7_OR_NEWER
            CanvasScaler[] activeScalers = Object.FindObjectsByType<CanvasScaler>(FindObjectsInactive.Exclude);
#else
            CanvasScaler[] activeScalers = Object.FindObjectsByType<CanvasScaler>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
#endif
            foreach (CanvasScaler scaler in activeScalers)
            {
                bool seenBefore = designedResolutions.ContainsKey(scaler) || skippedScalers.Contains(scaler);
                if (seenBefore == false)
                {
                    ApplyTo(scaler, uiScale);
                }
            }
        }

        private void ApplyTo(CanvasScaler scaler, float uiScale)
        {
            if (IsScaled(scaler) == false)
            {
                skippedScalers.Add(scaler);
                return;
            }
            if (designedResolutions.TryGetValue(scaler, out Vector2 designedResolution) == false)
            {
                designedResolution = scaler.referenceResolution;
                designedResolutions.Add(scaler, designedResolution);
            }
            scaler.referenceResolution = UIScaleMath.ScaledReferenceResolution(designedResolution, uiScale);
        }

        private static bool IsScaled(CanvasScaler scaler)
        {
            if (scaler.GetComponentInParent<IgnoreUIScale>(true) != null)
            {
                return false;
            }
            Canvas canvas = scaler.GetComponent<Canvas>();
            return canvas != null && canvas.renderMode != RenderMode.WorldSpace;
        }

        private void ForgetDestroyedScalers()
        {
            List<CanvasScaler> destroyed = new List<CanvasScaler>();
            foreach (CanvasScaler scaler in designedResolutions.Keys)
            {
                if (scaler == null)
                {
                    destroyed.Add(scaler);
                }
            }
            foreach (CanvasScaler scaler in destroyed)
            {
                designedResolutions.Remove(scaler);
            }
        }
    }
}
