using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Tests
{
    internal sealed class VolumeSetting : ISavable<int, SaveFiles.Settings>
    {
        public int Volume = 5;
        public int CaptureData() => Volume;
        public void RestoreData(int _loadedData) => Volume = _loadedData;
    }
}
