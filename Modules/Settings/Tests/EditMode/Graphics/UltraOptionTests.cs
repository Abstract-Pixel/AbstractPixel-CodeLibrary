using System;
using System.Reflection;
using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    // Shadow, Lighting and Terrain get an "Ultra" option at the END of their lists, so option numbers saved by older
    // games (Low 0, Medium 1, High 2) still mean the same option.
    [Serializable]
    public class UltraOptionTests
    {
        [Test]
        public void NewListsEndWithUltra()
        {
            Assert.AreEqual("Ultra", new ShadowQualitySetting().OptionDisplayNames[UltraOptions.ULTRA_OPTION]);
            Assert.AreEqual("Ultra", new LightingQualitySetting().OptionDisplayNames[UltraOptions.ULTRA_OPTION]);
            Assert.AreEqual("Ultra", new TerrainQualitySetting().OptionDisplayNames[UltraOptions.ULTRA_OPTION]);
        }

        [Test]
        public void UltraShadowsAboveHigh()
        {
            ShadowQualitySetting shadows = new ShadowQualitySetting();
            ShadowOptionData high = shadows.OptionValues[2];
            ShadowOptionData ultra = shadows.OptionValues[UltraOptions.ULTRA_OPTION];

            Assert.AreEqual(4096, ultra.MainLightShadowResolution);
            Assert.AreEqual(4096, ultra.AdditionalLightShadowAtlasResolution);
            Assert.Greater(ultra.MaxShadowDistance, high.MaxShadowDistance);
        }

        [Test]
        public void UltraLightingAboveHigh()
        {
            LightingQualitySetting lighting = new LightingQualitySetting();
            int high = lighting.OptionValues[2].MaxAdditionalLightsPerObject;
            int ultra = lighting.OptionValues[UltraOptions.ULTRA_OPTION].MaxAdditionalLightsPerObject;

            Assert.Greater(ultra, high);
        }

        [Test]
        public void OldListGetsUltraOnce()
        {
            ShadowQualitySetting shadows = ThreeOptionShadows();

            Assert.IsTrue(UltraOptions.AddTo(shadows));
            Assert.IsFalse(UltraOptions.AddTo(shadows), "a second Ultra");

            CollectionAssert.AreEqual(new[] { "Low", "Medium", "High", "Ultra" }, shadows.OptionDisplayNames);
            Assert.AreEqual(4, shadows.OptionValues.Length);
        }

        [Test]
        public void OldHighSaveStillHigh()
        {
            ShadowQualitySetting shadows = ThreeOptionShadows();
            UltraOptions.AddTo(shadows);
            SettingsDTO savedData = new SettingsDTO();
            savedData.IntegerSettings[shadows.SaveKey] = 2;

            shadows.LoadFromSaveData(savedData);

            Assert.AreEqual("High", shadows.OptionDisplayNames[(int)shadows.BoxedValue]);
        }

        [Test]
        public void OtherSettingsUntouched()
        {
            Assert.IsFalse(UltraOptions.AddTo(new MotionBlurSetting()));
        }

        private static ShadowQualitySetting ThreeOptionShadows()
        {
            ShadowQualitySetting shadows = new ShadowQualitySetting();
            PropertyInfo values = typeof(OptionsSetting<ShadowOptionData>).GetProperty("OptionValues");
            PropertyInfo names = typeof(OptionsSetting<ShadowOptionData>).GetProperty("OptionDisplayNames");
            values.SetValue(shadows, new[] { shadows.OptionValues[0], shadows.OptionValues[1], shadows.OptionValues[2] });
            names.SetValue(shadows, new[] { "Low", "Medium", "High" });
            return shadows;
        }
    }
}
