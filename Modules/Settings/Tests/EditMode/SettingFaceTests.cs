using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    // The non-generic face lets callers read and set any Setting without knowing its value type.
    public class SettingFaceTests
    {
        [Test]
        public void BoxedValueIsTheCurrentValue()
        {
            ISettingBackend setting = new FOVSetting();
            setting.TrySetFromBoxed(75.0f);

            Assert.AreEqual(75.0f, setting.BoxedValue);
        }

        [Test]
        public void TrySetFromBoxedRefusesTheWrongType()
        {
            ISettingBackend setting = new FOVSetting();

            bool wasSet = setting.TrySetFromBoxed(true);

            Assert.IsFalse(wasSet);
        }

        [Test]
        public void ApplyDoesNotRunWhileUnavailable()
        {
            TestToggleSetting setting = new TestToggleSetting();
            setting.SetAvailable(false);

            setting.ApplySettingLogic();

            Assert.AreEqual(0, setting.ApplyCount);
        }

        // With domain reload off, a Registry's Settings live on from one Play to the next. One left unavailable by the
        // last Play must start available again, or the next rule check sees no change and never applies the fallback
        // (Render Scale kept the URP asset's own value while the Upscaler was Off).
        [Test]
        public void InitializeMakesTheSettingAvailableAgain()
        {
            TestToggleSetting setting = new TestToggleSetting();
            setting.SetAvailable(false);

            setting.Initialize();

            Assert.IsTrue(setting.IsAvailable);
        }

        [Test]
        public void DefaultsComeFromTheConstructor()
        {
            FOVSetting fieldOfView = new FOVSetting();
            BrightnessSetting brightness = new BrightnessSetting();
            VSyncSetting verticalSync = new VSyncSetting();

            Assert.AreEqual(40.0f, fieldOfView.MinValue);
            Assert.AreEqual(120.0f, fieldOfView.MaxValue);
            Assert.AreEqual(60.0f, fieldOfView.DefaultValue);
            Assert.AreEqual(-2.0f, brightness.MinValue);
            Assert.AreEqual(2.0f, brightness.MaxValue);
            Assert.AreEqual(4, verticalSync.OptionValues.Length);
        }
    }
}
