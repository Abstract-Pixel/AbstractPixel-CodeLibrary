using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Picks the URP upscaler: Off, FSR 1 and STP everywhere, plus DLSS 4 and FSR 2 to 4 on Unity 6.7 and later when
    /// their packages are installed. Saved by id, so a list that differs per machine still reads back right.
    /// </summary>
    [Serializable]
#pragma warning disable UAC1002 // Left as is on purpose: marking BaseSetting<T> Serializable could change what is stored in settings assets and prefabs
    [SettingSubheading("Upscaling")]
    public class UpscalerSetting : OptionsSetting<string>
#pragma warning restore UAC1002
    {
        private UpscalerChoices choices;
        private bool listIsFinal;
        private string savedIdWaiting;
        private bool hadSavedValue;

        public UpscalerSetting()
        {
            // A placeholder until OnInitialize: Unity APIs cannot be called while an asset is being loaded.
            SetChoices(UpscalerChoices.ForOldUnity(true));
            DefaultValue = 0;
        }

        /// <summary>True when any upscaler is picked (not Off).</summary>
        public bool IsUpscaling
        {
            get
            {
                return HasSelectedOption && SelectedOption != UpscalerChoices.OFF_ID;
            }
        }

        /// <summary>True while STP, FSR 2 to 4 or DLSS runs. These need MSAA off.</summary>
        public bool IsTemporalSelected
        {
            get
            {
                return HasSelectedOption && UpscalerChoices.IsTemporal(SelectedOption);
            }
        }

        /// <summary>Picks the upscaler that suits this graphics card (DLSS on NVIDIA, FSR on AMD, else STP).</summary>
        public void UseBestForCard()
        {
            SettingsActions.Set<UpscalerSetting>(choices.PositionOf(BestForCard()));
        }

        internal bool IsBestForCard()
        {
            return HasSelectedOption && SelectedOption == BestForCard();
        }

        private string BestForCard()
        {
            return UpscalerForCard.Pick(SystemInfo.graphicsDeviceVendorID, choices.Ids);
        }

        protected override void OnInitialize()
        {
            // With domain reload off this object outlives a Play; a Play stopped before its first frame must not leave
            // an old waiting id behind for the next Play to save.
            listIsFinal = false;
            savedIdWaiting = null;
            hadSavedValue = false;
            RenderPipelineManager.beginContextRendering -= FinishListAtFirstFrame;
            RenderPipelineManager.beginContextRendering -= KeepPickApplied;

            if (TryBuildFinalList())
            {
                SettingsActions.WhenLoaded(PickForCardOnFirstStart);
                return;
            }
            // Unity 6.7: URP lists its upscalers only once it renders, so the list is finished at the first frame.
            RenderPipelineManager.beginContextRendering += FinishListAtFirstFrame;
        }

        protected override void Apply()
        {
            if (HasSelectedOption)
            {
                UrpUpscaler.Use(SelectedOption);
            }
        }

        protected override object ValueForSave()
        {
            if (savedIdWaiting != null)
            {
                return savedIdWaiting;
            }
            return HasSelectedOption ? SelectedOption : UpscalerChoices.OFF_ID;
        }

        protected override bool TryReadSavedValue(object savedValue, out int loadedValue)
        {
            loadedValue = 0;
            string savedId = savedValue as string;
            if (savedId == null)
            {
                return false;
            }
            hadSavedValue = true;

            if (listIsFinal == false)
            {
                savedIdWaiting = savedId;
                return true;
            }
            loadedValue = PositionOrOff(savedId);
            return true;
        }

        public override void Deconstruct()
        {
            RenderPipelineManager.beginContextRendering -= FinishListAtFirstFrame;
            RenderPipelineManager.beginContextRendering -= KeepPickApplied;
            base.Deconstruct();
        }

        private void FinishListAtFirstFrame(ScriptableRenderContext context, List<Camera> cameras)
        {
            if (TryBuildFinalList() == false)
            {
                return;
            }
            RenderPipelineManager.beginContextRendering -= FinishListAtFirstFrame;

            if (savedIdWaiting != null)
            {
                string savedId = savedIdWaiting;
                savedIdWaiting = null;
                SettingsActions.Set<UpscalerSetting>(PositionOrOff(savedId));
            }
            SettingsActions.WhenLoaded(PickForCardOnFirstStart);
        }

        // First start only: a saved pick, even Off, is the player's and stays.
        private void PickForCardOnFirstStart()
        {
            if (hadSavedValue)
            {
                return;
            }
            GraphicsPresetSetting preset = PresetUpscaling.ListedSetting<GraphicsPresetSetting>();
            if (preset != null)
            {
                preset.ApplyUpscalingOnly();
                return;
            }
            UseBestForCard();
        }

        private bool TryBuildFinalList()
        {
            if (UrpUpscaler.TryReadRegistered(out IReadOnlyList<string> registeredIds) == false)
            {
                return false;
            }
            SetChoices(UpscalerChoices.FromRegistered(registeredIds, UrpUpscaler.StpCanRun()));
            listIsFinal = true;
            RenderPipelineManager.beginContextRendering -= KeepPickApplied;
            RenderPipelineManager.beginContextRendering += KeepPickApplied;
            return true;
        }

        private void KeepPickApplied(ScriptableRenderContext context, List<Camera> cameras)
        {
            if (HasSelectedOption)
            {
                UrpUpscaler.ApplyAgainIfLost(SelectedOption);
            }
        }

        private int PositionOrOff(string savedId)
        {
            int position = choices.PositionOf(savedId);
            if (position >= 0)
            {
                return position;
            }
            SettingsLog.Info($"[Settings] The saved Upscaler '{savedId}' cannot run on this machine, so the Upscaler is Off.");
            return 0;
        }

        private void SetChoices(UpscalerChoices newChoices)
        {
            choices = newChoices;
            SetOptions(newChoices.Ids, newChoices.DisplayNames);
        }
    }
}
