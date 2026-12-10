using System;
using AbstractPixel.Core;
using AbstractPixel.Settings.Editor;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    [Serializable]
    public class DeviceRowTests
    {
        private GameObject panel;
        private GameObject mouseRow;
        private GameObject padRow;

        [SetUp]
        public void MakePanel()
        {
            panel = new GameObject("Panel");
            mouseRow = new GameObject("MouseRow");
            padRow = new GameObject("PadRow");
            mouseRow.transform.SetParent(panel.transform);
            padRow.transform.SetParent(panel.transform);
            DeviceRowSetup.Show(panel.transform, mouseRow, false);
            DeviceRowSetup.Show(panel.transform, padRow, true);
        }

        [TearDown]
        public void RemovePanel()
        {
            UnityEngine.Object.DestroyImmediate(panel);
        }

        [TestCase(DeviceFamily.KeyboardMouse, true, false)]
        [TestCase(DeviceFamily.Unknown, true, false)]
        [TestCase(DeviceFamily.Xbox, false, true)]
        [TestCase(DeviceFamily.PlayStation, false, true)]
        [TestCase(DeviceFamily.GenericGamepad, false, true)]
        public void DeviceDecidesWhichShows(DeviceFamily family, bool mouseShown, bool padShown)
        {
            foreach (DeviceFamilyVisibilityToggler toggler in panel.GetComponents<DeviceFamilyVisibilityToggler>())
            {
                toggler.Apply(family);
            }
            Assert.AreEqual(mouseShown, mouseRow.activeSelf);
            Assert.AreEqual(padShown, padRow.activeSelf);
        }

        [Test]
        public void SwitchBackBringsRowBack()
        {
            foreach (DeviceFamilyVisibilityToggler toggler in panel.GetComponents<DeviceFamilyVisibilityToggler>())
            {
                toggler.Apply(DeviceFamily.Xbox);
                toggler.Apply(DeviceFamily.KeyboardMouse);
            }
            Assert.IsTrue(mouseRow.activeSelf);
            Assert.IsFalse(padRow.activeSelf);
        }

        [Test]
        public void ShowTwice_OneToggler()
        {
            DeviceRowSetup.Show(panel.transform, mouseRow, false);
            Assert.AreEqual(2, panel.GetComponents<DeviceFamilyVisibilityToggler>().Length);
        }

        // Fill Rows deletes a Row and makes it again; the toggler of the deleted Row is left with no target.
        [Test]
        public void RowMadeAgain_LeavesNoEmptyToggler()
        {
            UnityEngine.Object.DestroyImmediate(mouseRow);
            mouseRow = new GameObject("MouseRow");
            mouseRow.transform.SetParent(panel.transform);

            DeviceRowSetup.Show(panel.transform, mouseRow, false);

            Assert.AreEqual(2, panel.GetComponents<DeviceFamilyVisibilityToggler>().Length);
        }

        [Test]
        public void ClosestRow_ByHeight()
        {
            UnityEngine.UI.Selectable high = MakeSelectable("High", 300f);
            UnityEngine.UI.Selectable low = MakeSelectable("Low", 100f);
            UnityEngine.UI.Selectable result = DeviceFamilyVisibilityToggler.ClosestTo(new Vector3(0f, 120f, 0f), new[] { high, low });
            Assert.AreSame(low, result);
        }

        // The menu's navigation picks its first button when the selection is unusable, so the partner Row must be
        // selected in the same call that hides the selected Row, even before the partner's own toggler has run.
        [Test]
        public void HidingTheSelectedRow_SelectsThePartnerAtOnce()
        {
            GameObject eventSystemObject = new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem));
            UnityEngine.EventSystems.EventSystem eventSystem = eventSystemObject.GetComponent<UnityEngine.EventSystems.EventSystem>();
            try
            {
                UnityEngine.UI.Selectable mouseButton = MakeSelectable("MouseButton", 100f);
                UnityEngine.UI.Selectable padButton = MakeSelectable("PadButton", 100f);
                MakeSelectable("OtherRow", 300f);
                mouseButton.transform.SetParent(mouseRow.transform, true);
                padButton.transform.SetParent(padRow.transform, true);
                ApplyToAll(DeviceFamily.Xbox);
                eventSystem.SetSelectedGameObject(padButton.gameObject);

                TogglerOf(padRow).Apply(DeviceFamily.KeyboardMouse, eventSystem);

                Assert.AreSame(mouseButton.gameObject, eventSystem.currentSelectedGameObject);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(eventSystemObject);
            }
        }

        private void ApplyToAll(DeviceFamily family)
        {
            foreach (DeviceFamilyVisibilityToggler toggler in panel.GetComponents<DeviceFamilyVisibilityToggler>())
            {
                toggler.Apply(family);
            }
        }

        private DeviceFamilyVisibilityToggler TogglerOf(GameObject row)
        {
            foreach (DeviceFamilyVisibilityToggler toggler in panel.GetComponents<DeviceFamilyVisibilityToggler>())
            {
                if (new UnityEditor.SerializedObject(toggler).FindProperty("targetUIGameObject").objectReferenceValue == row)
                {
                    return toggler;
                }
            }
            return null;
        }

        private UnityEngine.UI.Selectable MakeSelectable(string name, float height)
        {
            GameObject row = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Button));
            row.transform.SetParent(panel.transform);
            row.transform.position = new Vector3(0f, height, 0f);
            return row.GetComponent<UnityEngine.UI.Selectable>();
        }
    }
}
