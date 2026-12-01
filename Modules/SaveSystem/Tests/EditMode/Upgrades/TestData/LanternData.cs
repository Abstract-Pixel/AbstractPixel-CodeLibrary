namespace AbstractPixel.SaveSystem.Tests
{
    /// <summary>A saved data class at data version 3 whose game forgot the step from version 2 to 3.</summary>
    [DataVersion(3)]
    internal sealed class LanternData
    {
        public int Oil;
    }
}
