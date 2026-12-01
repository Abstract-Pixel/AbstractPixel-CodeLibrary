namespace AbstractPixel.SaveSystem.Tests
{
    /// <summary>A saved data class at data version 3, with an upgrade step for each earlier version.</summary>
    [DataVersion(3)]
    internal sealed class PotionData
    {
        public int Count;
        public string Colour;
    }
}
