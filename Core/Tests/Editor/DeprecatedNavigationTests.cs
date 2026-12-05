using System;
using AbstractPixel.Core.UI;
using NUnit.Framework;

namespace AbstractPixel.Core.Tests
{
    /// <summary>AutoVerticalNavigation is retired: it must tell developers which script to use instead.</summary>
    internal class DeprecatedNavigationTests
    {
        [Test]
        public void ObsoleteNamesReplacement()
        {
#pragma warning disable CS0618 // This test reads the obsolete type on purpose.
            Type retiredType = typeof(AutoVerticalNavigation);
#pragma warning restore CS0618
            ObsoleteAttribute obsolete = (ObsoleteAttribute)Attribute.GetCustomAttribute(retiredType, typeof(ObsoleteAttribute));

            Assert.IsNotNull(obsolete, "AutoVerticalNavigation should carry [Obsolete].");
            Assert.IsFalse(obsolete.IsError, "Scenes and prefabs still using it must keep compiling.");
            StringAssert.Contains("AutoSpatialNavigation", obsolete.Message);
        }
    }
}
