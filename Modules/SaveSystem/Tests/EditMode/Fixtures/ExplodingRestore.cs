using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Tests
{
    internal sealed class ExplodingRestore : ISavable<int, TestGameFile>
    {
        public int CaptureData() => 1;
        public void RestoreData(int _loadedData) => throw new InvalidOperationException("restore exploded");
    }
}
