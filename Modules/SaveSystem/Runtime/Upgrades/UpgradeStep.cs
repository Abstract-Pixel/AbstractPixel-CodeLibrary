namespace AbstractPixel.SaveSystem
{
    /// <summary>
    /// One upgrade step for the saved data class <typeparamref name="TData"/>. It turns the saved JSON of one object
    /// from data version <see cref="FromDataVersion"/> to the next one. The save system finds every step by itself and
    /// runs them in order, oldest first, before the JSON becomes <typeparamref name="TData"/>. Name the class for what
    /// it upgrades, such as <c>PlayerDataUpgradeStepFrom1To2</c>.
    /// </summary>
    public abstract class UpgradeStep<TData> : IUpgradeStep
    {
        /// <summary>The data version this step upgrades from. It upgrades to the next one.</summary>
        public abstract int FromDataVersion { get; }

        /// <summary>Returns the JSON of one saved <typeparamref name="TData"/> at data version <see cref="FromDataVersion"/> + 1.</summary>
        public abstract string Upgrade(string json);

        int IUpgradeStep.FromVersion => FromDataVersion;
    }
}
