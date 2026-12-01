using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Tests
{
    internal sealed class PlayerHealth : ISavable<int, TestGameFile>
    {
        public int Current = 100;
        public int CaptureData() => Current;
        public void RestoreData(int _loadedData) => Current = _loadedData;
    }
}
