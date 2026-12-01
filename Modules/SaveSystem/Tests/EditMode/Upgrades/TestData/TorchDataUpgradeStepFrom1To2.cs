using System;

namespace AbstractPixel.SaveSystem.Tests
{
    /// <summary>A step with a bug in it, as a game might ship by mistake.</summary>
    internal sealed class TorchDataUpgradeStepFrom1To2 : UpgradeStep<TorchData>
    {
        public override int FromDataVersion => 1;

        public override string Upgrade(string json)
        {
            throw new InvalidOperationException("torch step exploded");
        }
    }
}
