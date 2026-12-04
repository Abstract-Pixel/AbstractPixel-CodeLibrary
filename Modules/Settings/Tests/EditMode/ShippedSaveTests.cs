using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    // Loads a copy of the settings file Rally players have today. If a Save Key changes, a value here comes back wrong.
    [System.Serializable]
    public class ShippedSaveTests
    {
        private const string SHIPPED_SAVE_PATH = "Packages/com.abstractpixel.library/Modules/Settings/Tests/EditMode/Data/RallyShippedSettingsProfile.json";

        // The resolution is left out on purpose: its old list position is converted, see ResolutionSaveTests.
        private static IEnumerable<ISettingBackend> ShippedLibrarySettings()
        {
            yield return new GraphicsPresetSetting();
            yield return new LightingQualitySetting();
            yield return new ShadowQualitySetting();
            yield return new TextureQualitySetting();
            yield return new HardwareAntiAliasingSetting();
            yield return new SoftwareAntiAliasingSetting();
            yield return new TerrainQualitySetting();
            yield return new ScreenModeSetting();
            yield return new DisplayOutputSetting();
            yield return new FrameRateLimitSetting();
            yield return new VSyncSetting();
            yield return new RenderScaleSetting();
            yield return new MotionBlurSetting();
            yield return new FOVSetting();
            yield return new BrightnessSetting();
            yield return new MasterVolumeSetting();
            yield return new AmbienceVolumeSetting();
            yield return new MusicVolumeSetting();
            yield return new SFXVolumeSetting();
            yield return new UIVolumeSetting();
            yield return new MouseXSensitivitySetting();
            yield return new MouseYSensitivitySetting();
            yield return new GamepadXSensitivitySetting();
            yield return new GamepadYSensitivitySetting();
            yield return new HorizontalCameraInversionSetting();
            yield return new VerticalCameraInversionSetting();
        }

        [Test]
        public void ShippedSettingsLoadSame()
        {
            SettingsDTO shippedData = ReadShippedSettings();

            foreach (ISettingBackend setting in ShippedLibrarySettings())
            {
                setting.LoadFromSaveData(shippedData);

                object expectedValue = FindSavedValue(shippedData, setting.SaveKey);
                Assert.IsNotNull(expectedValue, $"{setting.SaveKey} is not in the shipped save, so its Save Key changed.");
                Assert.AreEqual(expectedValue, setting.BoxedValue, $"{setting.SaveKey} came back with a different value.");
            }
        }

        [Test]
        public void SavingAgainWritesSame()
        {
            SettingsDTO shippedData = ReadShippedSettings();
            SettingsDTO savedAgain = new SettingsDTO();

            foreach (ISettingBackend setting in ShippedLibrarySettings())
            {
                setting.LoadFromSaveData(shippedData);
                setting.SaveToSaveData(savedAgain);

                Assert.AreEqual(FindSavedValue(shippedData, setting.SaveKey), FindSavedValue(savedAgain, setting.SaveKey), setting.SaveKey);
            }
        }

        private static SettingsDTO ReadShippedSettings()
        {
            JObject file = JObject.Parse(File.ReadAllText(Path.GetFullPath(SHIPPED_SAVE_PATH)));
            JObject dataMap = (JObject)file["DataMap"];
            JObject bridge = (JObject)((JProperty)dataMap.First).Value;
            JObject settings = (JObject)((JProperty)bridge.First).Value;
            return settings.ToObject<SettingsDTO>();
        }

        private static object FindSavedValue(SettingsDTO data, string saveKey)
        {
            if (data.IntegerSettings.TryGetValue(saveKey, out int integerValue))
            {
                return integerValue;
            }

            if (data.FloatSettings.TryGetValue(saveKey, out float floatValue))
            {
                return floatValue;
            }

            if (data.BooleanSettings.TryGetValue(saveKey, out bool booleanValue))
            {
                return booleanValue;
            }

            if (data.StringSettings.TryGetValue(saveKey, out string stringValue))
            {
                return stringValue;
            }

            return null;
        }
    }
}
