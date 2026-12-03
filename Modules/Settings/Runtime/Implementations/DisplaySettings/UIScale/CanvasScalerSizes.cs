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
        private int lastRootObjectCount;

        internal void ApplyToAll(float uiScale)
        {
            ForgetDestroyedScalers();
            lastRootObjectCount = LoadedSceneObjects.RootObjectCount();
            foreach (CanvasScaler scaler in LoadedSceneObjects.CollectAll<CanvasScaler>())
            {
                ApplyTo(scaler, uiScale);
            }
        }

        /// <summary>
        /// Runs every frame. Only when an object was spawned at the top of a scene does it search again; canvases
        /// that were inactive were already sized by the last search.
        /// </summary>
        internal void ApplyToSpawned(float uiScale)
        {
            if (LoadedSceneObjects.RootObjectCount() != lastRootObjectCount)
            {
                ApplyToAll(uiScale);
            }
        }

        private void ApplyTo(CanvasScaler scaler, float uiScale)
        {
            if (IsScaled(scaler) == false)
            {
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
