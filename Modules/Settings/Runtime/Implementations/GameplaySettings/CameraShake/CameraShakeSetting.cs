using System;
#if ABSTRACTPIXEL_CINEMACHINE
using Unity.Cinemachine;
using UnityEngine.SceneManagement;
#endif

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
#if ABSTRACTPIXEL_CINEMACHINE
        private ImpulseListenerGains listenerGains = new ImpulseListenerGains();
#endif

        public CameraShakeSetting()
        {
            MinValue = 0.0f;
            MaxValue = 1.0f;
            DisplayMinValue = 0.0f;
            DisplayMaxValue = 100.0f;
            DefaultValue = 1.0f;
            Metadata = new SettingMetadata { DisplayName = "Camera Shake", Description = "How much the camera shakes on crashes and impacts. 0% turns shake off." };
        }

#if ABSTRACTPIXEL_CINEMACHINE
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

        // ApplySettingLogic checks Enabled and Available, so a Setting switched off in the Registry changes nothing.
        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplySettingLogic();
        }

        // Covers cameras spawned after the scene loaded, such as the player's car camera.
        private void HandleCameraActivated(ICinemachineCamera.ActivationEventParams activation)
        {
            ApplySettingLogic();
        }
#else
        protected override void OnInitialize()
        {
            // A Setting the developer left out of the game never needs its package, so it stays quiet.
            if (!IsEnabled)
            {
                return;
            }
            MissingPackageReport.ReportOnce(GetType().Name, MissingPackageReport.CINEMACHINE_PACKAGE, "Camera Shake keeps its value but changes nothing.");
        }
#endif
    }
}
