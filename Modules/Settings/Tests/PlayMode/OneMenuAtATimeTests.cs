using System.Collections;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AbstractPixel.Settings.PlayModeTests
{
    /// <summary>Two Settings menus on screen at once draw every Row twice; the library says so instead of staying silent.</summary>
    internal class OneMenuAtATimeTests
    {
        private GameObject firstMenu;
        private GameObject secondMenu;

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(firstMenu);
            Object.Destroy(secondMenu);
        }

        [UnityTest]
        public IEnumerator SecondOpenMenuWarns()
        {
            firstMenu = new GameObject("First menu", typeof(TabController));
            yield return null;
            LogAssert.Expect(LogType.Warning, new Regex("Two Settings menus.*First menu.*Second menu"));

            secondMenu = new GameObject("Second menu", typeof(TabController));
            yield return null;
        }

        [UnityTest]
        public IEnumerator OneMenuStaysQuiet()
        {
            firstMenu = new GameObject("First menu", typeof(TabController));
            yield return null;
            firstMenu.SetActive(false);
            yield return null;

            secondMenu = new GameObject("Second menu", typeof(TabController));
            yield return null;

            LogAssert.NoUnexpectedReceived();
        }
    }
}
