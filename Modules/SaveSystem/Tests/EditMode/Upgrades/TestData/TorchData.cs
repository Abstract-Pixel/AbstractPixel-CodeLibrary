namespace AbstractPixel.SaveSystem.Tests
{
    /// <summary>A saved data class at data version 2 whose only upgrade step throws.</summary>
    [DataVersion(2)]
    internal sealed class TorchData
    {
        public int Flame;
    }
}
