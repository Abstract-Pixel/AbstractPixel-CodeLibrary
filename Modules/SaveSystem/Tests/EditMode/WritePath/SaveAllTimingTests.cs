using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using NUnit.Framework;

namespace AbstractPixel.SaveSystem.Tests
{
    // Explicit: run it by hand to compare how long one SaveAll takes. It writes real files into a temporary folder.
    // The same test ran on the code before the write-once change, so the two medians can be compared.
    public class SaveAllTimingTests
    {
        const int ChangedFileCount = 10;
        const int RunCount = 5;

        class File0 : ISaveFile { }
        class File1 : ISaveFile { }
        class File2 : ISaveFile { }
        class File3 : ISaveFile { }
        class File4 : ISaveFile { }
        class File5 : ISaveFile { }
        class File6 : ISaveFile { }
        class File7 : ISaveFile { }
        class File8 : ISaveFile { }
        class File9 : ISaveFile { }

        class Counter
        {
            public int Count;
        }

        class Counter<TFile> : Counter, ISavable<int, TFile> where TFile : ISaveFile
        {
            public int CaptureData() => Count;
            public void RestoreData(int _loadedData) => Count = _loadedData;
        }

        static Counter Register<TFile>() where TFile : ISaveFile
        {
            Counter<TFile> counter = new Counter<TFile>();
            SaveActions.Register(counter);
            return counter;
        }

        [Test, Explicit("Timing only: run by hand.")]
        public void SaveAll_WithTenChangedFiles_MedianOfFiveRuns()
        {
            string folder = Path.Combine(Path.GetTempPath(), "SaveAllTiming_" + Guid.NewGuid().ToString("N"));
            try
            {
                Type[] fileTypes =
                {
                    typeof(File0), typeof(File1), typeof(File2), typeof(File3), typeof(File4),
                    typeof(File5), typeof(File6), typeof(File7), typeof(File8), typeof(File9),
                };
                List<SaveFileDefinition> rows = new List<SaveFileDefinition>();
                for (int index = 0; index < ChangedFileCount; index++)
                {
                    rows.Add(SaveFileDefinition.ForClass(fileTypes[index], "File" + index, SaveLocation.Global));
                }
                SaveSystemConfigSO config = SaveSystemTestKit.CreateConfig();
                config.ReplaceSaveFileList(rows);

                SaveStartup.Start(config, new DiskStorageService(folder, FileExtension.json), new FakeSceneInfo(), () => 0d);
                List<Counter> counters = new List<Counter>();
                counters.Add(Register<File0>());
                counters.Add(Register<File1>());
                counters.Add(Register<File2>());
                counters.Add(Register<File3>());
                counters.Add(Register<File4>());
                counters.Add(Register<File5>());
                counters.Add(Register<File6>());
                counters.Add(Register<File7>());
                counters.Add(Register<File8>());
                counters.Add(Register<File9>());
                SaveActions.SaveAll();

                List<double> milliseconds = new List<double>();
                for (int run = 1; run <= RunCount; run++)
                {
                    foreach (Counter counter in counters)
                    {
                        counter.Count = run;
                    }
                    Stopwatch stopwatch = Stopwatch.StartNew();
                    SaveActions.SaveAll();
                    stopwatch.Stop();
                    milliseconds.Add(stopwatch.Elapsed.TotalMilliseconds);
                }
                milliseconds.Sort();
                UnityEngine.Debug.Log($"[SaveAllTiming] {ChangedFileCount} changed files, runs sorted ms: {string.Join(", ", milliseconds)}; MEDIAN {milliseconds[RunCount / 2]:F2} ms");
            }
            finally
            {
                SaveStartup.Stop();
                if (Directory.Exists(folder))
                {
                    Directory.Delete(folder, true);
                }
            }
        }
    }
}
