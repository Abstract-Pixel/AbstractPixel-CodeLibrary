using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json.Linq;

namespace AbstractPixel.SaveSystem
{
    /// <summary>
    /// Brings one saved object's data up to the data version of its class before it restores, using the game's
    /// <see cref="UpgradeStep{TData}"/> classes. The steps are found by reflection the first time old data needs them,
    /// so a game with nothing to upgrade never pays for the search.
    /// </summary>
    internal sealed class DataUpgrades
    {
        readonly SaveFileStore store;
        readonly Dictionary<Type, int> dataVersionsByClass = new Dictionary<Type, int>();
        Dictionary<Type, UpgradeChain> chainsByClass;

        public DataUpgrades(SaveFileStore store)
        {
            this.store = store;
        }

        /// <summary>The data version set by <see cref="DataVersionAttribute"/> on the class, or 1 when it has none.</summary>
        public int DataVersionOf(Type dataClass)
        {
            if (!dataVersionsByClass.TryGetValue(dataClass, out int version))
            {
                DataVersionAttribute mark = dataClass.GetCustomAttribute<DataVersionAttribute>();
                version = mark != null ? mark.Version : 1;
                dataVersionsByClass.Add(dataClass, version);
            }
            return version;
        }

        /// <summary>
        /// The stored data of the entry at the current data version of its class. False, with one error, when it can't
        /// be upgraded: the stored data then stays as it is, in memory and in the file.
        /// </summary>
        public bool TryUpgrade(SavedObjectEntry entry, SaveFileEntry stored, string key, out JToken data)
        {
            data = stored.Data;
            Type dataClass = entry.DataClass;
            int currentVersion = DataVersionOf(dataClass);
            if (stored.DataVersion == currentVersion)
            {
                return true;
            }

            string whatIsUpgraded = $"The saved data of '{entry.SaveId}' in the save file '{key}' is at data version {stored.DataVersion} of {dataClass.Name}";
            string consequence = $"The object keeps its new-game values, and its saved data is kept in the file and isn't saved over.";
            if (stored.DataVersion > currentVersion)
            {
                SaveLog.Error($"[SaveSystem] {whatIsUpgraded}, which is newer than this game's data version {currentVersion}. A newer game build wrote it. {consequence} Load it with that newer build.");
                return false;
            }

            string folderName = $"before-{SavePathGenerator.CleanKeyPart(dataClass.Name)}-v{stored.DataVersion}-to-v{currentVersion}";
            if (!store.TryKeepBeforeUpgradeCopy(key, folderName, out string copyKey))
            {
                return false;
            }

            UpgradeChain chain = ChainFor(dataClass);
            if (!chain.TryRun(stored.Data.ToString(Newtonsoft.Json.Formatting.None), stored.DataVersion, currentVersion, out string upgradedText, out UpgradeFailure failure))
            {
                string fix = failure.IsStepMissing
                    ? $"Add a class that extends UpgradeStep<{dataClass.Name}> with FromDataVersion {failure.FromVersion}."
                    : $"Fix {failure.Step.GetType().Name}.";
                SaveLog.Error($"[SaveSystem] {whatIsUpgraded}, but {failure.Describe("data version")}. {consequence} {fix} The file as it was before the upgrade is kept in '{copyKey}'.");
                return false;
            }

            data = JToken.Parse(upgradedText);
            SaveLog.Info($"[SaveSystem] Upgraded the saved data of '{entry.SaveId}' in '{key}' from data version {stored.DataVersion} to {currentVersion} of {dataClass.Name}. The file as it was is kept in '{copyKey}'.");
            return true;
        }

        UpgradeChain ChainFor(Type dataClass)
        {
            chainsByClass ??= FindAllChains();
            if (chainsByClass.TryGetValue(dataClass, out UpgradeChain chain))
            {
                return chain;
            }
            return new UpgradeChain(Array.Empty<IUpgradeStep>());
        }

        static Dictionary<Type, UpgradeChain> FindAllChains()
        {
            Dictionary<Type, UpgradeChain> chains = new Dictionary<Type, UpgradeChain>();
            foreach (IGrouping<Type, IUpgradeStep> stepsOfOneClass in FindAllSteps().GroupBy(UpgradedClassOf))
            {
                ReportStepsWithTheSameVersion(stepsOfOneClass.Key, stepsOfOneClass);
                chains.Add(stepsOfOneClass.Key, new UpgradeChain(stepsOfOneClass));
            }
            return chains;
        }

        static IEnumerable<IUpgradeStep> FindAllSteps()
        {
            string saveSystemAssemblyName = typeof(UpgradeStep<>).Assembly.GetName().Name;
            foreach (Assembly assembly in LoadedAssemblies())
            {
                // Only an assembly that uses the save system can hold a step, so the others are skipped unread.
                bool canHoldSteps = assembly.GetName().Name == saveSystemAssemblyName
                    || assembly.GetReferencedAssemblies().Any(reference => reference.Name == saveSystemAssemblyName);
                if (!canHoldSteps)
                {
                    continue;
                }
                foreach (Type type in LoadableTypesOf(assembly))
                {
                    bool isStep = !type.IsAbstract && !type.ContainsGenericParameters && UpgradedClassOf(type) != null;
                    if (isStep && TryCreateStep(type, out IUpgradeStep step))
                    {
                        yield return step;
                    }
                }
            }
        }

        static IEnumerable<Assembly> LoadedAssemblies()
        {
#if UNITY_6000_7_OR_NEWER
            // AppDomain can still list assemblies Unity has unloaded; this one can't.
            return UnityEngine.Assemblies.CurrentAssemblies.GetLoadedAssemblies();
#else
            return AppDomain.CurrentDomain.GetAssemblies();
#endif
        }

        static Type[] LoadableTypesOf(Assembly assembly)
        {
            try
            {
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException exception)
            {
                return exception.Types.Where(type => type != null).ToArray();
            }
        }

        static bool TryCreateStep(Type stepClass, out IUpgradeStep step)
        {
            try
            {
                step = (IUpgradeStep)Activator.CreateInstance(stepClass);
                return true;
            }
            catch (Exception exception)
            {
                SaveLog.Error($"[SaveSystem] The upgrade step {stepClass.FullName} couldn't be created, so it is not used: {exception.Message} Give it a constructor without parameters.");
                step = null;
                return false;
            }
        }

        static Type UpgradedClassOf(IUpgradeStep step)
        {
            return UpgradedClassOf(step.GetType());
        }

        // The TData of the UpgradeStep<TData> the class extends, or null when it isn't a step.
        static Type UpgradedClassOf(Type type)
        {
            for (Type baseType = type.BaseType; baseType != null; baseType = baseType.BaseType)
            {
                if (baseType.IsGenericType && baseType.GetGenericTypeDefinition() == typeof(UpgradeStep<>))
                {
                    return baseType.GetGenericArguments()[0];
                }
            }
            return null;
        }

        static void ReportStepsWithTheSameVersion(Type dataClass, IEnumerable<IUpgradeStep> steps)
        {
            foreach (IGrouping<int, IUpgradeStep> sameVersion in steps.GroupBy(step => step.FromVersion).Where(group => group.Count() > 1))
            {
                string names = string.Join(", ", sameVersion.Select(step => step.GetType().FullName));
                SaveLog.Error($"[SaveSystem] {dataClass.Name} has more than one upgrade step from data version {sameVersion.Key}: {names}. Only the first is used. Delete the others, or set the right FromDataVersion on them.");
            }
        }
    }
}
