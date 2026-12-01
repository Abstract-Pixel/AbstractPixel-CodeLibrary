using System.Collections.Generic;
using System;
using System.Text.RegularExpressions;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;

[assembly: AbstractPixel.SaveSystem.Samples.Tests.CheckExpectedSaveLogs]

namespace AbstractPixel.SaveSystem.Samples.Tests
{
    // Fails a test whose expected save system message never came, as LogAssert.Expect does.
    [AttributeUsage(AttributeTargets.Assembly)]
    sealed class CheckExpectedSaveLogsAttribute : Attribute, ITestAction
    {
        public ActionTargets Targets => ActionTargets.Test;

        public void BeforeTest(ITest test) => SaveLog.TakeUnmet();

        public void AfterTest(ITest test)
        {
            List<string> unmet = SaveLog.TakeUnmet();
            if (unmet.Count > 0)
            {
                throw new AssertionException("Expected save system message never came: " + string.Join("; ", unmet));
            }
        }
    }
}
