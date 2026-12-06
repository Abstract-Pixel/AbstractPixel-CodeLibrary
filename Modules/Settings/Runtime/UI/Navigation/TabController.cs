// Still reads the retired AutoVerticalNavigation so menus that keep it go on working.
#pragma warning disable CS0618
using AbstractPixel.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using AbstractPixel.Core.UI;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace AbstractPixel.Settings
{
    public class TabController : MonoBehaviour
    {
        [SerializeField] private List<TabData> allTabsList = new List<TabData>();
        [SerializeField] private int startTabIndex = 0;

        [SerializeField, ReadOnly] private TabData currentTabData;

        [Header("Controller Navigation (Decoupled)")]
        [Tooltip("Configure the binding for the Previous Tab (e.g., <Gamepad>/leftShoulder)")]
        [SerializeField] private InputActionReference previousTabControllerAction;
        [SerializeField] private InputActionReference nextTabControllerAction;
        // Every menu that is on screen now. Two on top of each other look like every Row twice.
        private static readonly List<TabController> OpenMenus = new List<TabController>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOpenMenus()
        {
            OpenMenus.Clear();
        }

        private bool isInitialized;
        private TabData pendingTabData;
        private Coroutine pendingSwitchRoutine;
        private void OnEnable()
        {
            ListenTo(previousTabControllerAction, HandlePreviousTab);
            ListenTo(nextTabControllerAction, HandleNextTab);
            WarnIfAnotherMenuIsOpen();
            OpenMenus.Add(this);

            if (allTabsList.Count == 0)

            {

                return;

            }

            foreach (TabData tab in allTabsList)
            {
                TabData tabData = tab;
                if (!isInitialized)
                {
                    tab.TabButton.SetTabButtonActionOnSelected(() => OnTabSelected(tabData));
                }

                tab.TabPanel.HidePanelImmediate(true);
                tab.TabButton.SetVisualState(false);
            }

            // Reopening the menu keeps the tab the player last had; the first time it is the start tab.
            if (currentTabData == null || allTabsList.Contains(currentTabData) == false)
            {
                currentTabData = allTabsList[Mathf.Clamp(startTabIndex, 0, allTabsList.Count - 1)];
            }
            currentTabData.TabPanel.ShowPanel();
            currentTabData.TabButton.SetVisualState(true);
            LeaveListUpToTabButton(currentTabData);
            isInitialized = true;
        }

        private void OnDisable()
        {
            StopListening(previousTabControllerAction, HandlePreviousTab);
            StopListening(nextTabControllerAction, HandleNextTab);
            OpenMenus.Remove(this);

            // A switch still waiting for its frame is dropped with the menu.
            pendingSwitchRoutine = null;
            pendingTabData = null;
        }

        private void WarnIfAnotherMenuIsOpen()
        {
            foreach (TabController other in OpenMenus)
            {
                if (other == null)
                {
                    continue;
                }
                SettingsLog.Warning($"[Settings UI] Two Settings menus are open at once: '{other.name}' and '{name}'. Their Rows draw on top of each other, so every Setting looks doubled. Show only one menu, for example by turning the other off while this one is open.");
                return;
            }
        }

        /// <summary>
        /// Switches to the tab one frame later. A tab button presses itself when the D-pad selects it
        /// (AutoPressOnSelect), so this runs inside Unity's selection callback; showing the panel there
        /// makes its navigation scripts select from inside that callback, which Unity rejects
        /// ("Attempting to select ... while already selecting an object").
        /// </summary>
        public void OnTabSelected(TabData _selectedTabData)
        {
            if (_selectedTabData == currentTabData && pendingTabData == null)
            {
                return;
            }

            pendingTabData = _selectedTabData;
            if (pendingSwitchRoutine == null)
            {
                pendingSwitchRoutine = StartCoroutine(SwitchTabNextFrame());
            }
        }

        private IEnumerator SwitchTabNextFrame()
        {
            yield return null;
            pendingSwitchRoutine = null;
            TabData targetTabData = pendingTabData;
            pendingTabData = null;
            SwitchTab(targetTabData);
        }

        private void SwitchTab(TabData _selectedTabData)
        {
            if (_selectedTabData == null || _selectedTabData == currentTabData)
            {
                return;
            }

            if (currentTabData != null)
            {
                currentTabData.TabPanel.HidePanel(true);
                currentTabData.TabButton.SetVisualState(false);
            }

            // ShowPanel also selects the panel's first option for a controller (TabPanel.SetFirstElementSelected).
            currentTabData = _selectedTabData;
            currentTabData.TabPanel.ShowPanel();
            currentTabData.TabButton.SetVisualState(true);
            LeaveListUpToTabButton(currentTabData);
        }

        // Up from the first Row goes back to the shown tab's button, not to whichever tab button sits above it.
        private static void LeaveListUpToTabButton(TabData _tabData)
        {
            AutoVerticalNavigation rowList = _tabData.TabPanel.GetComponent<AutoVerticalNavigation>();
            Selectable tabButton = _tabData.TabButton.GetComponent<Selectable>();
            if (rowList != null)
            {
                rowList.SetUpExit(tabButton);
            }
        }

        // The tab actions are optional: a menu copied into a game without them still works with mouse and D-pad.
        private static void ListenTo(InputActionReference actionReference, Action<InputAction.CallbackContext> handler)
        {
            if (actionReference == null || actionReference.action == null)
            {
                return;
            }
            actionReference.action.Enable();
            actionReference.action.performed += handler;
        }

        private static void StopListening(InputActionReference actionReference, Action<InputAction.CallbackContext> handler)
        {
            if (actionReference == null || actionReference.action == null)
            {
                return;
            }
            actionReference.action.performed -= handler;
        }

        // =========================================================
        // INPUT ACTION CALLBACKS
        // =========================================================

        private void HandlePreviousTab(InputAction.CallbackContext context)
        {
            if (allTabsList.Count <= 1)
            {
                return;
            }

            int currentIndex = allTabsList.IndexOf(currentTabData);
            int newIndex = currentIndex - 1;

            // Loop back to the end if we go past the first tab
            if (newIndex < 0)
            {
                newIndex = allTabsList.Count - 1;
            }

            OnTabSelected(allTabsList[newIndex]);
        }

        private void HandleNextTab(InputAction.CallbackContext context)
        {
            if (allTabsList.Count <= 1)
            {
                return;
            }

            int currentIndex = allTabsList.IndexOf(currentTabData);
            int newIndex = currentIndex + 1;

            // Loop back to the beginning if we go past the last tab
            if (newIndex >= allTabsList.Count)
            {
                newIndex = 0;
            }

            OnTabSelected(allTabsList[newIndex]);
        }

        [Serializable]
        public class TabData
        {
            [SerializeField, ReadOnly(true)] private string name;
            [SerializeField] public TabButton TabButton;
            [SerializeField] public TabPanel TabPanel;
        }
    }
}