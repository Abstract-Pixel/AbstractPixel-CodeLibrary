using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Tests
{
    internal sealed class FakeClock
    {
        public double Seconds;
        public double Now() => Seconds;
    }
}
