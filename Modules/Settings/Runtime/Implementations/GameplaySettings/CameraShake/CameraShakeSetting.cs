using System;
using Unity.Cinemachine;
using UnityEngine.SceneManagement;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// How strong camera shake is, 0 to 100%. Multiplies the designed Gain of every Cinemachine Impulse Listener when
    /// a scene loads, when the value changes and when a Cinemachine Camera turns on. No component needed.
    /// </summary>
    [Serializable]
#pragma warning disable UAC1002 // Left as is on purpose: marking BaseSetting<T> Serializable could change what is stored in settings assets and prefabs
    public class CameraShakeSetting : FloatSliderSetting
#pragma warning restore UAC1002
    {
        private ImpulseListenerGains listenerGains = new ImpulseListenerGains();

        public CameraShakeSetting()
        {
            MinValue = 0.0f;
            MaxValue = 1.0f;
            DisplayMinValue = 0.0f;
            DisplayMaxValue = 100.0f;
            DefaultValue = 1.0f;
            Metadata = new SettingMetadata { DisplayName = "Camera Shake", Description = "How much the camera shakes on crashes and impacts. 0% turns shake off." };
        }

        protected override void OnInitialize()
        {
            listenerGains = new ImpulseListenerGains();
            SceneManager.sceneLoaded += HandleSceneLoaded;
            CinemachineCore.CameraActivatedEvent.AddListener(HandleCameraActivated);
        }

        protected override void Apply()
        {
            listenerGains.ApplyToAll(CurrentValue);
        }

        public override void Deconstruct()
        {
            base.Deconstruct();
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            CinemachineCore.CameraActivatedEvent.RemoveListener(HandleCameraActivated);
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            listenerGains.ApplyToAll(CurrentValue);
        }

        // Covers cameras spawned after the scene loaded, such as the player's car camera.
        private void HandleCameraActivated(ICinemachineCamera.ActivationEventParams activation)
        {
            listenerGains.ApplyToAll(CurrentValue);
        }
    }
}
