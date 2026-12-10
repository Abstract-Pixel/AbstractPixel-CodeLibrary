using AbstractPixel.Core;
using AbstractPixel.Core.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace AbstractPixel.Settings
{
    // Statics are reset by hand, so Unity must not clear them too.
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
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
        private bool pendingMoveIntoPanel = true;
        private InputAction defaultPreviousTab;
        private InputAction defaultNextTab;
        private AutoSpatialNavigation navigation;

        // Every navigation script that links this menu's buttons: the menu's own and any on a single tab panel.
        private readonly List<AutoSpatialNavigation> watchedNavigations = new List<AutoSpatialNavigation>();
        private Coroutine pendingSwitchRoutine;
        private void OnEnable()
        {
            ListenTo(PreviousTabAction(), HandlePreviousTab);
            ListenTo(NextTabAction(), HandleNextTab);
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
                    tab.TabButton.SetTabButtonActionOnSelected(() => OnTabSelected(tabData, false));
                }

                tab.TabPanel.HidePanelImmediate();
                tab.TabButton.SetVisualState(false);
            }

            // Reopening the menu keeps the tab the player last had; the first time it is the start tab.
            if (currentTabData == null || allTabsList.Contains(currentTabData) == false)
            {
                currentTabData = allTabsList[Mathf.Clamp(startTabIndex, 0, allTabsList.Count - 1)];
            }
            currentTabData.TabPanel.ShowPanel();
            currentTabData.TabButton.SetVisualState(true);
            ListenForNavigationBuilt();
            ApplyShownTabExits();
            isInitialized = true;
        }

        private void OnDisable()
        {
            StopListening(PreviousTabAction(), HandlePreviousTab);
            StopListening(NextTabAction(), HandleNextTab);
            defaultPreviousTab?.Disable();
            defaultNextTab?.Disable();
            foreach (AutoSpatialNavigation watched in watchedNavigations)
            {
                if (watched != null)
                {
                    watched.NavigationBuilt -= ApplyShownTabExits;
                }
            }
            watchedNavigations.Clear();
            navigation = null;
            OpenMenus.Remove(this);

            // A switch still waiting for its frame is dropped with the menu.
            pendingSwitchRoutine = null;
            pendingTabData = null;
        }

        // The tab bar objects have the same name in every menu, so the warning names the menu's own root object instead.
        private static string MenuName(TabController controller)
        {
            SettingsMenuRows menu = controller.GetComponentInParent<SettingsMenuRows>(true);
            if (menu == null)
            {
                return controller.name;
            }
            return menu.name;
        }

        private void WarnIfAnotherMenuIsOpen()
        {
            foreach (TabController other in OpenMenus)
            {
                if (other == null)
                {
                    continue;
                }
                SettingsLog.Warning($"[Settings UI] Two Settings menus are open at once: '{MenuName(other)}' and '{MenuName(this)}'. Their Rows draw on top of each other, so every Setting looks doubled. Show only one menu, for example by turning the other off while this one is open.");
                return;
            }
        }

        /// <summary>
        /// Switches to the tab one frame later. A tab button presses itself when the D-pad selects it
        /// (AutoPressOnSelect), so this runs inside Unity's selection callback; showing the panel there
        /// makes its navigation scripts select from inside that callback, which Unity rejects
        /// ("Attempting to select ... while already selecting an object").
        /// </summary>
        /// <param name="_moveIntoPanel">True (the shoulder buttons) selects the new tab's first Row. False (a tab button was
        /// selected) keeps the selection on the tab bar, so Left and Right only walk the tab buttons.</param>
        public void OnTabSelected(TabData _selectedTabData, bool _moveIntoPanel = true)
        {
            if (_selectedTabData == currentTabData && pendingTabData == null)
            {
                return;
            }

            pendingTabData = _selectedTabData;
            pendingMoveIntoPanel = _moveIntoPanel;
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
            SwitchTab(targetTabData, pendingMoveIntoPanel);
        }

        private void SwitchTab(TabData _selectedTabData, bool _moveIntoPanel)
        {
            if (_selectedTabData == null || _selectedTabData == currentTabData)
            {
                return;
            }

            if (currentTabData != null)
            {
                currentTabData.TabPanel.HidePanel();
                currentTabData.TabButton.SetVisualState(false);
            }

            // ShowPanel also selects the panel's first option for a controller (TabPanel.SetFirstElementSelected).
            currentTabData = _selectedTabData;
            currentTabData.TabPanel.ShowPanel(_moveIntoPanel);
            currentTabData.TabButton.SetVisualState(true);
            ApplyShownTabExits();
        }

        private void ListenForNavigationBuilt()
        {
            if (navigation != null)
            {
                return;
            }
            // The parent search also finds a script on this object, which the child search finds again: listen once each.
            AutoSpatialNavigation menuNavigation = GetComponentInParent<AutoSpatialNavigation>(true);
            if (menuNavigation != null)
            {
                watchedNavigations.Add(menuNavigation);
            }
            foreach (AutoSpatialNavigation panelNavigation in GetComponentsInChildren<AutoSpatialNavigation>(true))
            {
                if (watchedNavigations.Contains(panelNavigation) == false)
                {
                    watchedNavigations.Add(panelNavigation);
                }
            }
            if (watchedNavigations.Count > 0)
            {
                navigation = watchedNavigations[0];
            }
            foreach (AutoSpatialNavigation watched in watchedNavigations)
            {
                watched.NavigationBuilt += ApplyShownTabExits;
            }
        }

        // A navigation script rebuilds its links often (buttons switching on, layout moving), and the rebuild
        // replaces these two exits, so they are set again after every build.
        private void ApplyShownTabExits()
        {
            SendBackDownToShownTab();
            LeaveListUpToTabButton(currentTabData);
        }

        // Down from the Back button (the button marked StayInLineOnLeftRight) goes to the shown tab's button on every tab.
        // Without this the spatial search wraps to the first tab button, which switches the tab.
        private void SendBackDownToShownTab()
        {
            if (navigation == null || currentTabData == null)
            {
                return;
            }
            Selectable shownTabButton = currentTabData.TabButton.GetComponent<Selectable>();
            foreach (StayInLineOnLeftRight marker in navigation.GetComponentsInChildren<StayInLineOnLeftRight>(true))
            {
                Selectable back = marker.GetComponent<Selectable>();
                Navigation links = back.navigation;
                links.mode = Navigation.Mode.Explicit;
                links.selectOnDown = shownTabButton;
                back.navigation = links;
            }
        }

        // Up from the top Row goes back to the shown tab's button, not to whichever tab button sits above the list.
        private static void LeaveListUpToTabButton(TabData _tabData)
        {
            if (_tabData == null)
            {
                return;
            }
            Selectable topRow = FindTopControl(_tabData.TabPanel.transform);
            if (topRow == null)
            {
                return;
            }
            Navigation links = topRow.navigation;
            links.mode = Navigation.Mode.Explicit;
            links.selectOnUp = _tabData.TabButton.GetComponent<Selectable>();
            topRow.navigation = links;
        }

        // The usable control highest on screen; on a tie, the first in the hierarchy.
        private static Selectable FindTopControl(Transform _panel)
        {
            Selectable topControl = null;
            float topHeight = float.MinValue;
            foreach (Selectable control in _panel.GetComponentsInChildren<Selectable>(false))
            {
                if (control.IsInteractable() == false)
                {
                    continue;
                }
                float height = control.transform.position.y;
                if (height > topHeight)
                {
                    topHeight = height;
                    topControl = control;
                }
            }
            return topControl;
        }

        // The tab actions are optional: a menu copied into a game without them still works with mouse and D-pad.
        private static void ListenTo(InputAction action, Action<InputAction.CallbackContext> handler)
        {
            action.Enable();
            action.performed += handler;
        }

        private static void StopListening(InputAction action, Action<InputAction.CallbackContext> handler)
        {
            action.performed -= handler;
        }

        private InputAction PreviousTabAction()
        {
            return ActionOrDefault(previousTabControllerAction, ref defaultPreviousTab, "PreviousTab", "<Keyboard>/1", "<Gamepad>/leftShoulder");
        }

        private InputAction NextTabAction()
        {
            return ActionOrDefault(nextTabControllerAction, ref defaultNextTab, "NextTab", "<Keyboard>/2", "<Gamepad>/rightShoulder");
        }

        // The game's own action wins. When none is set, the menu makes its own on the gamepad shoulder and a number key.
        internal static InputAction ActionOrDefault(InputActionReference gameAction, ref InputAction fallback, string name, params string[] bindings)
        {
            if (gameAction != null && gameAction.action != null)
            {
                return gameAction.action;
            }
            if (fallback == null)
            {
                fallback = new InputAction(name, InputActionType.Button);
                foreach (string binding in bindings)
                {
                    fallback.AddBinding(binding);
                }
            }
            return fallback;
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