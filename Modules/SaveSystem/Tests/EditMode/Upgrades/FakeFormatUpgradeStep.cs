using System;

namespace AbstractPixel.SaveSystem.Tests
{
    /// <summary>A format upgrade step made from a function, so a test can build any chain of format steps.</summary>
    internal sealed class FakeFormatUpgradeStep : IUpgradeStep
    {
        readonly Func<string, string> upgrade;

        public int FromVersion { get; }

        public FakeFormatUpgradeStep(int fromVersion, Func<string, string> upgrade)
        {
            FromVersion = fromVersion;
            this.upgrade = upgrade;
        }

        public string Upgrade(string text)
        {
            return upgrade(text);
        }
    }
}
