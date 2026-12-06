using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// How big the whole UI is, 80 to 130%. Divides the reference resolution of every screen-space Canvas Scaler when
    /// a scene loads, when the value changes and when a canvas appears later. No component needed; an Ignore UI Scale
    /// component opts a canvas out.
    /// </summary>
    [Serializable]
#pragma warning disable UAC1002 // Left as is on purpose: marking BaseSetting<T> Serializable could change what is stored in settings assets and prefabs
    public class UIScaleSetting : FloatSliderSetting
#pragma warning restore UAC1002
    {
        private CanvasScalerSizes scalerSizes = new CanvasScalerSizes();

        public UIScaleSetting()
        {
            MinValue = 0.8f;
            MaxValue = 1.3f;
            DisplayMinValue = 80.0f;
            DisplayMaxValue = 130.0f;
            DefaultValue = 1.0f;
            Metadata = new SettingMetadata { DisplayName = "UI Scale", Description = "How big menus and the HUD are on screen." };
        }

        protected override void OnInitialize()
        {
            scalerSizes = new CanvasScalerSizes();
            SceneManager.sceneLoaded += HandleSceneLoaded;
            Canvas.preWillRenderCanvases += HandleBeforeCanvasesDraw;
        }

        protected override void Apply()
        {
            scalerSizes.ApplyToAll(CurrentValue);
        }

        public override void Deconstruct()
        {
            base.Deconstruct();
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            Canvas.preWillRenderCanvases -= HandleBeforeCanvasesDraw;
        }

        // ApplySettingLogic checks Enabled and Available, so a Setting switched off in the Registry changes nothing.
        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplySettingLogic();
        }

        // A canvas spawned later gets its size before its first frame is drawn. At 100% every canvas
        // already has its designed size, so the search is skipped. Settings keep running after Play mode ends, and
        // this event also fires in Edit mode: changing canvases there would save the change into the scene.
        private void HandleBeforeCanvasesDraw()
        {
            if (Application.isPlaying == false || Mathf.Approximately(CurrentValue, 1.0f))
            {
                return;
            }
            scalerSizes.ApplyToSpawned(CurrentValue);
        }
    }
}
