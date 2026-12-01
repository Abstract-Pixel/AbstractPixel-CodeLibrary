namespace AbstractPixel.SaveSystem
{
    /// <summary>One upgrade step: turns saved JSON from <see cref="FromVersion"/> to the next version (text in, text out).</summary>
    internal interface IUpgradeStep
    {
        int FromVersion { get; }

        string Upgrade(string text);
    }
}
