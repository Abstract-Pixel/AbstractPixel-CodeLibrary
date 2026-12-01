using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AbstractPixel.SaveSystem
{
    /// <summary>
    /// Chain of steps: runs upgrade steps in order, oldest first, from a stored version up to the current one. Each step
    /// gets the text the step before it returned. The first step that is missing or fails stops the chain.
    /// </summary>
    internal sealed class UpgradeChain
    {
        readonly Dictionary<int, IUpgradeStep> stepsByFromVersion = new Dictionary<int, IUpgradeStep>();

        /// <summary>When two steps upgrade from the same version, the first one is used.</summary>
        public UpgradeChain(IEnumerable<IUpgradeStep> steps)
        {
            foreach (IUpgradeStep step in steps)
            {
                stepsByFromVersion.TryAdd(step.FromVersion, step);
            }
        }

        /// <summary>
        /// Upgrades <paramref name="text"/> from <paramref name="storedVersion"/> to <paramref name="currentVersion"/>.
        /// False when a step is missing, throws, or returns text that isn't JSON; <paramref name="failure"/> says which.
        /// </summary>
        public bool TryRun(string text, int storedVersion, int currentVersion, out string upgradedText, out UpgradeFailure failure)
        {
            upgradedText = text;
            for (int version = storedVersion; version < currentVersion; version++)
            {
                if (!stepsByFromVersion.TryGetValue(version, out IUpgradeStep step))
                {
                    failure = new UpgradeFailure(version, null, null);
                    return false;
                }
                if (!TryRunStep(step, upgradedText, out upgradedText, out string problem))
                {
                    failure = new UpgradeFailure(version, step, problem);
                    return false;
                }
            }
            failure = null;
            return true;
        }

        // A step is game or library code, so its mistakes are caught here and named, never thrown on to the load.
        static bool TryRunStep(IUpgradeStep step, string text, out string upgradedText, out string problem)
        {
            try
            {
                upgradedText = step.Upgrade(text);
                JToken.Parse(upgradedText);
                problem = null;
                return true;
            }
            catch (JsonException)
            {
                upgradedText = null;
                problem = "it returned text that is not JSON";
                return false;
            }
            catch (Exception exception)
            {
                upgradedText = null;
                problem = exception.Message;
                return false;
            }
        }
    }
}
