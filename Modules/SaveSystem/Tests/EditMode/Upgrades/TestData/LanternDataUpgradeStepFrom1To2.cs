namespace AbstractPixel.SaveSystem.Tests
{
    /// <summary>The only lantern step; the one from data version 2 to 3 is missing on purpose.</summary>
    internal sealed class LanternDataUpgradeStepFrom1To2 : UpgradeStep<LanternData>
    {
        public override int FromDataVersion => 1;

        public override string Upgrade(string json)
        {
            return json;
        }
    }
}
