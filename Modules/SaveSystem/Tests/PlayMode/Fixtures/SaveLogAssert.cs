using System.Collections.Generic;
using System;
using System.Text.RegularExpressions;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;

namespace AbstractPixel.SaveSystem.PlayModeTests
{
    // A test that makes a mistake on purpose expects the save system's message with SaveLogAssert.Expect instead
    // of LogAssert.Expect. The message is checked the same way but not printed, so a test run leaves the Console
    // clean and a real error stands out.
    static class SaveLogAssert
    {
        public static void Expect(LogType type, Regex pattern) => SaveLog.Expect(type, pattern);
    }
}
