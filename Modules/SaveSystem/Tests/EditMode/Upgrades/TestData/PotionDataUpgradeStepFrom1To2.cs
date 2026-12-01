using Newtonsoft.Json.Linq;

namespace AbstractPixel.SaveSystem.Tests
{
    /// <summary>Data version 1 called the count "Amount"; version 2 calls it "Count".</summary>
    internal sealed class PotionDataUpgradeStepFrom1To2 : UpgradeStep<PotionData>
    {
        public override int FromDataVersion => 1;

        public override string Upgrade(string json)
        {
            JObject data = JObject.Parse(json);
            data["Count"] = data["Amount"];
            data.Remove("Amount");
            return data.ToString();
        }
    }
}
