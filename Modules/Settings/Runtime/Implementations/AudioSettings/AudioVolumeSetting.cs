using UnityEngine;
using UnityEngine.Audio;
#if ABSTRACTPIXEL_BROAUDIO
using Ami.BroAudio;
#endif
using System;
using System.Collections.Generic;
using AbstractPixel.Core;

namespace AbstractPixel.Settings
{
    [Serializable]
#pragma warning disable UAC1002 // Left as is on purpose: marking BaseSetting<T> Serializable could change what is stored in settings assets and prefabs
    public abstract class AudioVolumeSetting : FloatSliderSetting
#pragma warning restore UAC1002
    {
        [Header("Audio Configuration")]
#if ABSTRACTPIXEL_BROAUDIO
        [Tooltip("Which BroAudio category should this control?")]
        [SerializeField, HideInInspector] protected BroAudioType targetBroAudioType = BroAudioType.All;
#endif

        [Tooltip("The exact string name of the exposed parameter in the Unity AudioMixer (e.g., 'Master', 'SFX')")]
        [SerializeField,ReadOnly(true)] protected string exposedParameterName = "Master";

        [Tooltip("Any standard Unity AudioMixerGroups that need this volume applied.")]
        [SerializeField] private List<AudioMixerGroup> targetMixerGroups = new List<AudioMixerGroup>();

        [Tooltip("How long it takes for the volume to fade to the new value in BroAudio.")]
        [SerializeField, HideInInspector] private float volumeFadeDuration = 1f;

        /// <summary>The current value limited to this setting's configured range, so a corrupt save cannot play too loud.</summary>
        public float SafeVolume
        {
            get
            {
                return AudioVolumeMath.Sanitize(CurrentValue, MaxValue);
            }
        }

        [NonSerialized] private bool warnedMissingParameter;

        private const float DEFAULT_LINEAR_VOLUME = AudioVolumeMath.NormalVolume; // 0 dB. Above this is a boost.
        private const float NO_FADE_SECONDS = 0.0f;

        // Only a starting point for a brand-new setting. Unity overwrites it with the values saved in the asset.
        protected AudioVolumeSetting()
        {
            DefaultValue = DEFAULT_LINEAR_VOLUME;
            // Volume steps in 5% (linear 0.05), so multiples land exactly on 100%. The step itself lives on FloatSliderSetting.
            navigationStep = new AcceleratingStep(0.05f, 1f, 0.1f);
        }

        /// <summary>
        /// Raised after this volume is pushed to BroAudio and the mixers, including applies that do not change the value.
        /// Lets volume controllers re-apply their own multipliers only when this setting overwrote them.
        /// </summary>
        public event Action OnVolumeApplied;

        protected override void Apply()
        {
            ApplyVolume(volumeFadeDuration);
        }

        // A fade here would play the start of the game at full volume on its way down to the saved value.
        protected override void ApplyInstantly()
        {
            ApplyVolume(NO_FADE_SECONDS);
        }

        private void ApplyVolume(float _fadeSeconds)
        {
            SetVolumeForAllGroups(SafeVolume, _fadeSeconds);
            OnVolumeApplied?.Invoke();
        }

#if ABSTRACTPIXEL_BROAUDIO
        private static bool BroAudioPrefabExists()
        {
            return Resources.Load<GameObject>(nameof(Ami.BroAudio.Runtime.SoundManager)) != null;
        }
#endif

        // One warning per Setting, not one per slider step.
        private void WarnMissingParameterOnce(AudioMixer _mixer)
        {
            if (warnedMissingParameter)
            {
                return;
            }
            warnedMissingParameter = true;
            SettingsLog.Warning($"[Settings] '{GetType().Name}' could not set the parameter '{exposedParameterName}' on the Audio Mixer '{_mixer.name}', so this slider does not change that mixer. In the Audio Mixer window, right-click the group's Volume, choose Expose, and rename the exposed parameter to '{exposedParameterName}'.");
        }

        private void SetVolumeForAllGroups(float linearVolume, float _fadeSeconds)
        {
            // 1. Send the linear value directly to BroAudio, which accepts values above 1 as a boost
#if ABSTRACTPIXEL_BROAUDIO
            // Settings load before BroAudio starts itself, and BroAudio drops a volume sent before then.
            // Without BroAudio's prefab, Init only logs an error, so a game that has not set BroAudio up is left alone.
            if (Application.isPlaying && Ami.BroAudio.Runtime.SoundManager.HasInstance == false && BroAudioPrefabExists())
            {
                Ami.BroAudio.Runtime.SoundManager.Init();
            }
            BroAudio.SetVolume(targetBroAudioType, linearVolume, _fadeSeconds);
#else
            MissingPackageReport.ReportOnce(GetType().Name, MissingPackageReport.BROAUDIO_PACKAGE, "Volume Settings still set the Unity Audio Mixer Groups listed on them.");
#endif

            // 2. Convert to Decibels for standard Unity Mixers, which also accept values above 0 dB
            float decibelVolume = AudioVolumeMath.ToDecibels(linearVolume);

            // Unity logs its own error on every SetFloat for a name the mixer does not expose, so a mixer that failed once is left alone.
            if (warnedMissingParameter)
            {
                return;
            }

            foreach (AudioMixerGroup mixerGroup in targetMixerGroups)
            {
                if (mixerGroup != null && mixerGroup.audioMixer != null)
                {
                    bool parameterFound = mixerGroup.audioMixer.SetFloat(exposedParameterName, decibelVolume);
                    if (parameterFound == false)
                    {
                        WarnMissingParameterOnce(mixerGroup.audioMixer);
                    }
                }
            }
        }


    }
}