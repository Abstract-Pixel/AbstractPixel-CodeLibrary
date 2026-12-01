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

        class Counter<TFile> : ISavable<int, TFile> where TFile : ISaveFile
        {
            public int Count;
            public int CaptureData() => Count;
            public void RestoreData(int _loadedData) => Count = _loadedData;
        }

        [Test, Explicit("Timing only: run by hand.")]
        public void SaveAll_WithTenChangedFiles_MedianOfFiveRuns()
        {
            string folder = Path.Combine(Path.GetTempPath(), "SaveAllTiming_" + Guid.NewGuid().ToString("N"));
            try
            {
                Type[] fileTypes = { typeof(File0), typeof(File1), typeof(File2), typeof(File3), typeof(File4), typeof(File5), typeof(File6), typeof(File7), typeof(File8), typeof(File9) };
                List<SaveFileDefinition> rows = new List<SaveFileDefinition>();
                for (int index = 0; index < ChangedFileCount; index++)
                {
                    rows.Add(SaveFileDefinition.ForClass(fileTypes[index], "File" + index, SaveLocation.Global));
                }
                SaveSystemConfigSO config = SaveSystemTestKit.CreateConfig();
                config.ReplaceSaveFileList(rows);

                SaveStartup.Start(config, new DiskStorageService(folder, FileExtension.json), new FakeSceneInfo(), () => 0d);
                Counter<File0> c0 = new Counter<File0>(); Counter<File1> c1 = new Counter<File1>(); Counter<File2> c2 = new Counter<File2>();
                Counter<File3> c3 = new Counter<File3>(); Counter<File4> c4 = new Counter<File4>(); Counter<File5> c5 = new Counter<File5>();
                Counter<File6> c6 = new Counter<File6>(); Counter<File7> c7 = new Counter<File7>(); Counter<File8> c8 = new Counter<File8>();
                Counter<File9> c9 = new Counter<File9>();
                SaveActions.Register(c0); SaveActions.Register(c1); SaveActions.Register(c2); SaveActions.Register(c3); SaveActions.Register(c4);
                SaveActions.Register(c5); SaveActions.Register(c6); SaveActions.Register(c7); SaveActions.Register(c8); SaveActions.Register(c9);
                SaveActions.SaveAll();

                List<double> milliseconds = new List<double>();
                for (int run = 1; run <= RunCount; run++)
                {
                    c0.Count = c1.Count = c2.Count = c3.Count = c4.Count = c5.Count = c6.Count = c7.Count = c8.Count = c9.Count = run;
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
