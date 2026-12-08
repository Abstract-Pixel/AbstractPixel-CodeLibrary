using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace AbstractPixel.Settings.PlayModeTests
{
    /// <summary>The opener's rules: starts closed, Open shows and selects a Row, Close hides and returns focus to the open button.</summary>
    public class SettingsMenuOpenerTests
    {
        private GameObject root;
        private GameObject eventSystem;
        private Button openButton;
        private Button backButton;
        private Button firstRow;
        private SettingsMenuOpener opener;

        [SetUp]
        public void SetUp()
        {
            eventSystem = new GameObject("EventSystem", typeof(EventSystem));

            GameObject canvas = new GameObject("Canvas", typeof(Canvas));
            root = new GameObject("Menu");
            root.transform.SetParent(canvas.transform, false);
            GameObject content = new GameObject("Content");
            content.transform.SetParent(root.transform, false);
            firstRow = MakeButton("Row", content.transform);
            backButton = MakeButton("Back Button", content.transform);
            openButton = MakeButton("Open", canvas.transform);

            opener = root.AddComponent<SettingsMenuOpener>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(root.transform.parent.gameObject);
            Object.Destroy(eventSystem);
        }

        private static Button MakeButton(string _name, Transform _parent)
        {
            GameObject made = new GameObject(_name, typeof(RectTransform), typeof(Image), typeof(Button));
            made.transform.SetParent(_parent, false);
            return made.GetComponent<Button>();
        }

        private void Wire()
        {
            SetField(opener, "openButton", openButton);
            SetField(opener, "backButton", backButton);
            SetField(opener, "content", root.transform.Find("Content").gameObject);
            opener.SendMessage("Awake");
        }

        private static void SetField(object _target, string _name, object _value)
        {
            System.Reflection.FieldInfo field = typeof(SettingsMenuOpener).GetField(_name, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            field.SetValue(_target, _value);
        }

        [UnityTest]
        public IEnumerator TheMenuStartsClosed()
        {
            Wire();
            yield return null;

            Assert.IsFalse(opener.IsOpen);
        }

        [UnityTest]
        public IEnumerator OpenButton_ShowsTheMenu_AndSelectsTheFirstRowNotBack()
        {
            Wire();

            openButton.onClick.Invoke();
            yield return null;
            yield return null;

            Assert.IsTrue(opener.IsOpen);
            Assert.AreEqual(firstRow.gameObject, EventSystem.current.currentSelectedGameObject);
        }

        [UnityTest]
        public IEnumerator BackButton_ClosesTheMenu_AndFocusReturnsToTheOpenButton()
        {
            Wire();
            openButton.onClick.Invoke();
            yield return null;
            yield return null;

            backButton.onClick.Invoke();
            yield return null;

            Assert.IsFalse(opener.IsOpen);
            Assert.AreEqual(openButton.gameObject, EventSystem.current.currentSelectedGameObject);
        }

        [UnityTest]
        public IEnumerator CloseCalledTwice_IsHarmless()
        {
            Wire();
            opener.Open();
            yield return null;

            opener.Close();
            opener.Close();

            Assert.IsFalse(opener.IsOpen);
        }

        [Test]
        public void OpenWithNoContent_SaysWhatToFix()
        {
            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("no Content to show"));

            opener.Open();
        }
    }
}
