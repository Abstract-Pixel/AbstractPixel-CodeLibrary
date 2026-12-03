using System;
using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Shows a frame counter in a screen corner: Off, FPS, or FPS and frame time. Settings draws it on its own
    /// overlay, so a game needs no setup.
    /// </summary>
    [Serializable]
#pragma warning disable UAC1002 // Left as is on purpose: marking BaseSetting<T> Serializable could change what is stored in settings assets and prefabs
    public class FpsCounterSetting : OptionsSetting<FpsCounterMode>
#pragma warning restore UAC1002
    {
        [Tooltip("The screen corner the counter is drawn in.")]
        [SerializeField]
        private TextAnchor corner = TextAnchor.UpperRight;

        [Tooltip("Text size of the counter, in pixels at 1080p.")]
        [SerializeField]
        private float textSize = 28f;

        public FpsCounterSetting()
        {
            SetOptions(
                new[] { FpsCounterMode.Off, FpsCounterMode.FramesPerSecond, FpsCounterMode.FramesAndFrameTime },
                new[] { "Off", "FPS", "FPS and frame time" });
            DefaultValue = 0;
        }

        protected override void Apply()
        {
            FpsCounterMode mode = HasSelectedOption ? SelectedOption : FpsCounterMode.Off;
            FpsCounterOverlay.Show(mode, corner, textSize);
        }

        public override void Deconstruct()
        {
            FpsCounterOverlay.Remove();
            base.Deconstruct();
        }
    }
}
