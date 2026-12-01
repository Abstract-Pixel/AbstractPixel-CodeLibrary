using Newtonsoft.Json.Linq;

namespace AbstractPixel.SaveSystem.Tests
{
    /// <summary>
    /// Data version 3 counts half potions, so the count doubles, and adds a colour. It reads "Count", so it only works
    /// after the step from version 1 to 2 has run.
    /// </summary>
    internal sealed class PotionDataUpgradeStepFrom2To3 : UpgradeStep<PotionData>
    {
        public override int FromDataVersion => 2;

        public override string Upgrade(string json)
        {
            JObject data = JObject.Parse(json);
            data["Count"] = (int)data["Count"] * 2;
            data["Colour"] = "red";
            return data.ToString();
        }
    }
}
