namespace AbstractPixel.SaveSystem
{
    /// <summary>Where an upgrade chain stopped: the version it could not upgrade from, and the step that failed there.</summary>
    internal sealed class UpgradeFailure
    {
        /// <summary>The version the failed or missing step upgrades from.</summary>
        public int FromVersion { get; }

        /// <summary>The step that failed, or null when no step upgrades from <see cref="FromVersion"/>.</summary>
        public IUpgradeStep Step { get; }

        /// <summary>What went wrong in <see cref="Step"/>, such as the message of the exception it threw.</summary>
        public string Problem { get; }

        public bool IsStepMissing => Step == null;

        public UpgradeFailure(int fromVersion, IUpgradeStep step, string problem)
        {
            FromVersion = fromVersion;
            Step = step;
            Problem = problem;
        }

        /// <summary>The cause for an error message, such as "the upgrade step X (data version 1 to 2) failed: ...".</summary>
        public string Describe(string versionName)
        {
            string versions = $"{versionName} {FromVersion} to {FromVersion + 1}";
            if (IsStepMissing)
            {
                return $"there is no upgrade step from {versions}";
            }
            return $"the upgrade step {Step.GetType().Name} ({versions}) failed: {Problem}";
        }
    }
}
