using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Tests
{
    internal sealed class ChestState : ISavable<bool, TestChestsFile>
    {
        public bool IsOpen;
        public bool CaptureData() => IsOpen;
        public void RestoreData(bool _loadedData) => IsOpen = _loadedData;
    }
}
