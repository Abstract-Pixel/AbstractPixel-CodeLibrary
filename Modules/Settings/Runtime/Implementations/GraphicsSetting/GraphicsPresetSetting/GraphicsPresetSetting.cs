using System;
using UnityEngine;
using System.Collections.Generic;

namespace AbstractPixel.Settings
{
    [Serializable]
#pragma warning disable UAC1002 // Left as is on purpose: marking BaseSetting<T> Serializable could change what is stored in settings assets and prefabs
    public partial class GraphicsPresetSetting : OptionsSetting<QualityPresetTier>
#pragma warning restore UAC1002
    {
        [Header("Preset Configuration")]
        [Tooltip("The index in the OptionValues array that represents 'Custom'.")]
        [SerializeField] private int customTierIndex = -1;

        // Where the Add Ultra action put Ultra. Old saves hold a list position from before it, so they are shifted.
        [SerializeField, HideInInspector] private int ultraAddedAtIndex = -1;

        // Locks to prevent infinite loops between the Preset and its child settings.
        private bool isPushingPresetToChildren = false;
        private bool isSilentlyUpdatingPresetUI = false;

        // The tiers come from the project's Unity quality levels, which only exist at runtime.
        protected override void OnInitialize()
        {
            if (OptionValues == null || OptionValues.Length == 0)
            {
                GenerateDefaultTiers();
            }
            else
            {
                // Sync display names with the tier names configured in the inspector
                SyncDisplayNames();
            }

            // Wait for all saved data to load before we check the state of the children
            SettingsActions.OnSettingsLoaded -= HandleSettingsLoaded;
            SettingsActions.OnSettingsLoaded += HandleSettingsLoaded;

            SubscribeToChildSettings();
            SettingsActions.AnySettingChanged -= OnAnySettingChanged;
            SettingsActions.AnySettingChanged += OnAnySettingChanged;
        }

        private void GenerateDefaultTiers()
        {
            string[] unityQualityNames = QualitySettings.names;
            int totalTiers = unityQualityNames.Length + 1; // +1 for the "Custom" tier

            OptionValues = new QualityPresetTier[totalTiers];
            OptionDisplayNames = new string[totalTiers];

            // Generate a tier for every native Unity Quality Level
            for (int i = 0; i < unityQualityNames.Length; i++)
            {
                OptionValues[i] = new QualityPresetTier
                {
                    TierName = unityQualityNames[i],
                    UnityQualityIndex = i,
                    Mappings = new List<SettingOverrideMapping>()
                };
                OptionDisplayNames[i] = unityQualityNames[i];
            }

            // Append the "Custom" tier at the very end
            customTierIndex = unityQualityNames.Length;
            OptionValues[customTierIndex] = new QualityPresetTier
            {
                TierName = "Custom",
                UnityQualityIndex = unityQualityNames.Length - 1, // Baseline to the highest quality
                Mappings = new List<SettingOverrideMapping>()
            };
            OptionDisplayNames[customTierIndex] = "Custom";

            // Set a sensible default (e.g., Index 2 is usually "High", fallback to 0 if not enough tiers)
            DefaultValue = unityQualityNames.Length > 2 ? 2 : 0;
        }

        private void SyncDisplayNames()
        {
            if (OptionValues != null && OptionValues.Length > 0)
            {
                OptionDisplayNames = new string[OptionValues.Length];
                for (int i = 0; i < OptionValues.Length; i++)
                {
                    OptionDisplayNames[i] = OptionValues[i].TierName;
                }
            }
        }

        private void HandleSettingsLoaded()
        {
            SubscribeToChildSettings();
            ShowPresetOfChildren();
        }

        public override void Deconstruct()
        {
            base.Deconstruct();
            SettingsActions.OnSettingsLoaded -= HandleSettingsLoaded;
            SettingsActions.AnySettingChanged -= OnAnySettingChanged;
        }

        // =========================================================
        // TOP-DOWN FLOW (User selects a Preset, we push it to children)
        // =========================================================
        protected override void Apply()
        {
            // If we are just changing the UI to say "Custom", do NOT push data down to the children!
            if (isSilentlyUpdatingPresetUI == true)
            {
                return;
            }

            // Safety check
            if (OptionValues == null || CurrentValue < 0 || CurrentValue >= OptionValues.Length)
            {
                return;
            }

            // If the user selected "Custom", we don't force any values down. Let them tweak freely.
            if (CurrentValue == customTierIndex)
            {
                return;
            }

            // Lock the system so children don't try to talk back to us while we are updating them
            isPushingPresetToChildren = true;

            QualityPresetTier selectedTier = OptionValues[CurrentValue];

            // 1. Apply Unity's Baseline First
            QualitySettings.SetQualityLevel(selectedTier.UnityQualityIndex, true);

            // 2. Apply Custom Overrides Second (Our settings are the Ultimate Authority)
            PushTierMappings(selectedTier);

            PresetUpscaling.Apply(CurrentValue, PresetCount);

            // Unlock the system now that we are done pushing values
            isPushingPresetToChildren = false;
        }

        private static void PushTierMappings(QualityPresetTier selectedTier)
        {
            foreach (SettingOverrideMapping mapping in selectedTier.Mappings)
            {
                if (mapping.TargetSettingType == null || mapping.TargetSettingType.TBaseType == null)
                {
                    continue;
                }

                ISettingBackend backend = SettingsActions.Get(mapping.TargetSettingType.TBaseType);
                if (backend == null)
                {
                    continue;
                }

                backend.TrySetFromBoxed(mapping.ValueMatching(backend.BoxedValue));
                backend.ApplySettingLogic();
            }
        }

        // =========================================================
        // BOTTOM-UP FLOW (User changes a child setting, we update the Preset UI)
        // =========================================================
        private void SubscribeToChildSettings()
        {
            if (OptionValues == null)
            {
                return;
            }

            foreach (QualityPresetTier tier in OptionValues)
            {
                foreach (SettingOverrideMapping mapping in tier.Mappings)
                {
                    if (mapping.TargetSettingType == null || mapping.TargetSettingType.TBaseType == null)
                    {
                        continue;
                    }

                    ISettingBackend backend = SettingsActions.Get(mapping.TargetSettingType.TBaseType);

                    if (backend != null)
                    {
                        backend.BoxedValueChanged -= OnChildSettingChanged;
                        backend.BoxedValueChanged += OnChildSettingChanged;
                    }
                }
            }
        }

        private void OnChildSettingChanged(ISettingBackend changedSetting)
        {
            ShowPresetOfChildren();
        }

        // The Upscaler rows are not tier mappings, so they are watched here.
        private void OnAnySettingChanged(ISettingBackend changedSetting)
        {
            if (changedSetting is UpscalerSetting || changedSetting is UpscalerQualitySetting)
            {
                ShowPresetOfChildren();
            }
        }

        /// <summary>First start: sets the Upscaler and its Quality the current preset asks for on this card.</summary>
        internal void ApplyUpscalingOnly()
        {
            if (CurrentValue == customTierIndex || CurrentValue < 0)
            {
                SettingsActions.Get<UpscalerSetting>().UseBestForCard();
                return;
            }
            isPushingPresetToChildren = true;
            PresetUpscaling.Apply(CurrentValue, PresetCount);
            isPushingPresetToChildren = false;
        }

        internal int CustomTierIndex
        {
            get
            {
                return customTierIndex;
            }
        }

        internal void ReplaceTiers(QualityPresetTier[] tiers, int newCustomTierIndex)
        {
            OptionValues = tiers;
            customTierIndex = newCustomTierIndex;
            SyncDisplayNames();
        }

        // Every tier but Custom.
        internal int PresetCount
        {
            get
            {
                return customTierIndex >= 0 ? OptionValues.Length - 1 : OptionValues.Length;
            }
        }

        /// <summary>
        /// Looks at all the individual child settings (Shadows, Textures, etc.) and checks if their 
        /// current combination matches "Low", "Medium", "High", or if it should be changed to "Custom".
        /// </summary>
        private void ShowPresetOfChildren()
        {
            // If we are currently pushing a preset down, ignore the events echoing back up to us.
            if (isPushingPresetToChildren == true)
            {
                return;
            }

            int newPresetIndex = MatchingTierIndex();

            // If the preset dropdown needs to change (e.g., to "Custom")
            if (CurrentValue != newPresetIndex)
            {
                // Lock the Top-Down flow so we don't accidentally overwrite the child settings
                isSilentlyUpdatingPresetUI = true;

                // DYNAMIC BASELINE MATCHING:
                // If transitioning to "Custom", swap Unity's underlying URP Asset to match 
                // the user's average choices so hidden engine settings scale properly!
                if (newPresetIndex == customTierIndex)
                {
                    int dominantBaselineIndex = DominantBaselineTier();
                    QualitySettings.SetQualityLevel(dominantBaselineIndex, true);

                    // Swapping the QualityLevel resets URP overrides back to asset defaults.
                    // We must re-apply the live custom settings on top of the new baseline asset!
                    ReapplyLiveSettings();
                }

                // Update the UI Dropdown visually to "Custom"
                SetValue(newPresetIndex);

                // Unlock
                isSilentlyUpdatingPresetUI = false;
            }
        }

        // The first tier whose values all match the live Settings, or Custom.
        private int MatchingTierIndex()
        {
            for (int i = 0; i < OptionValues.Length; i++)
            {
                if (i == customTierIndex)
                {
                    continue;
                }
                if (TierMatchesChildren(OptionValues[i]) && PresetUpscaling.Matches(i, PresetCount))
                {
                    return i;
                }
            }
            return customTierIndex;
        }

        /// <summary>
        /// Calculates the average quality level of all mapped child settings (0 = Low, 1 = Med, 2 = High).
        /// Returns the nearest QualityLevel index so Unity's URP asset matches the user's overall intent.
        /// </summary>
        private int DominantBaselineTier()
        {
            if (OptionValues == null || OptionValues.Length == 0)
            {
                return 0;
            }

            int totalScore = 0;
            int settingCount = 0;

            // Look at the first valid non-custom tier to inspect mapped settings
            QualityPresetTier sampleTier = OptionValues[0];

            foreach (SettingOverrideMapping mapping in sampleTier.Mappings)
            {
                if (mapping.TargetSettingType == null || mapping.TargetSettingType.TBaseType == null)
                {
                    continue;
                }

                ISettingBackend backend = SettingsActions.Get(mapping.TargetSettingType.TBaseType);

                // Check option settings (0 = Low, 1 = Medium, 2 = High, etc.)
                if (backend != null && backend.BoxedValue is int optionIndex)
                {
                    totalScore += optionIndex;
                    settingCount++;
                }
            }

            if (settingCount == 0)
            {
                return 0;
            }

            // Round the average to the nearest integer index
            float averageScore = (float)totalScore / settingCount;
            int roundedIndex = Mathf.RoundToInt(averageScore);

            int maxUnityQualityIndex = QualitySettings.names.Length - 1;
            return Mathf.Clamp(roundedIndex, 0, maxUnityQualityIndex);
        }

        /// <summary>
        /// Re-applies the live custom values of all mapped child settings.
        /// Called right after swapping QualitySettings.SetQualityLevel() to preserve custom tweaks.
        /// </summary>
        private void ReapplyLiveSettings()
        {
            if (OptionValues == null || OptionValues.Length == 0)
            {
                return;
            }

            QualityPresetTier sampleTier = OptionValues[0];

            foreach (SettingOverrideMapping mapping in sampleTier.Mappings)
            {
                if (mapping.TargetSettingType == null || mapping.TargetSettingType.TBaseType == null)
                {
                    continue;
                }

                ISettingBackend backend = SettingsActions.Get(mapping.TargetSettingType.TBaseType);

                if (backend != null)
                {
                    backend.ApplySettingLogic();
                }
            }
        }

        private bool TierMatchesChildren(QualityPresetTier tier)
        {
            foreach (SettingOverrideMapping mapping in tier.Mappings)
            {
                if (mapping.TargetSettingType == null || mapping.TargetSettingType.TBaseType == null)
                {
                    continue;
                }

                ISettingBackend backend = SettingsActions.Get(mapping.TargetSettingType.TBaseType);

                if (backend != null && mapping.MatchesCurrentValue(backend) == false)
                {
                    return false;
                }
            }

            return true;
        }
    }
}