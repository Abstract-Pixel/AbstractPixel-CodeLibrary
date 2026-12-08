using System.Reflection;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace AbstractPixel.Settings.Tests
{
    /// <summary>A Setting the developer left out in the setup picker must not warn about its missing package in Play.</summary>
    internal class LeftOutSettingQuietTests
    {
        [Test]
        public void OffShakeStaysQuiet()
        {
            CameraShakeSetting shake = new CameraShakeSetting();
            typeof(BaseSetting<float>)
                .GetField("<IsEnabled>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(shake, false);

            shake.Initialize();

            LogAssert.NoUnexpectedReceived();
        }
    }
}
