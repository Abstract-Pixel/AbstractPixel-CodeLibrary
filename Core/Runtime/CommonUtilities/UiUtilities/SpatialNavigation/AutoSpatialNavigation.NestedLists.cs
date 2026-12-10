using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AbstractPixel.Core.UI
{
    // Scroll lists: the items inside a vertical ScrollRect (for example a scrolling list of settings Rows) keep their
    // own top to bottom order, and an item selected outside the view is scrolled into it.
    public partial class AutoSpatialNavigation
    {
        /// <summary>A vertical ScrollRect under this menu and its usable items, in hierarchy order (top to bottom).</summary>
        private sealed class NestedList
        {
            public ScrollRect scrollRect;
            public List<Selectable> members;
        }

        private GameObject lastRevealedSelection;
        private readonly Vector3[] cornersBuffer = new Vector3[4];

        // LateUpdate runs after the EventSystem moved the selection this frame, so the item is shown in the same frame.
        private void LateUpdate()
        {
            EventSystem currentEventSystem = EventSystem.current;
            if (currentEventSystem == null)
            {
                return;
            }

            GameObject selected = currentEventSystem.currentSelectedGameObject;
            if (selected == lastRevealedSelection)
            {
                return;
            }

            lastRevealedSelection = selected;
            if (selected != null && selected.transform.IsChildOf(transform))
            {
                RevealInScrollList(selected);
            }
        }

        /// <summary>Scrolls the ScrollRect that holds the item, if any, just enough to show it.</summary>
        internal void RevealInScrollList(GameObject _selected)
        {
            ScrollRect scrollRect = _selected.GetComponentInParent<ScrollRect>();
            if (scrollRect == null || scrollRect.content == null)
            {
                return;
            }

            if (_selected.transform.IsChildOf(scrollRect.content) == false)
            {
                return;
            }

            ScrollRectReveal.ScrollToShowSelection(scrollRect, _selected.transform);
        }

        // A spatial search cannot order the items of a scroll list: items hidden by the scroll mask still have screen
        // positions, on top of other buttons, so Down would skip items or jump out of the list.
        private Dictionary<Selectable, NestedList> CollectNestedLists(List<Selectable> _validSelectables)
        {
            Dictionary<Selectable, NestedList> listOfMember = new Dictionary<Selectable, NestedList>();
            ScrollRect[] scrollRects = GetComponentsInChildren<ScrollRect>(false);
            foreach (ScrollRect scrollRect in scrollRects)
            {
                if (IsVerticalScrollList(scrollRect) == false)
                {
                    continue;
                }

                NestedList nestedList = new NestedList { scrollRect = scrollRect, members = new List<Selectable>() };
                foreach (Selectable selectable in _validSelectables)
                {
                    bool isInsideList = selectable.transform.IsChildOf(scrollRect.content);
                    if (isInsideList && listOfMember.ContainsKey(selectable) == false)
                    {
                        nestedList.members.Add(selectable);
                        listOfMember[selectable] = nestedList;
                    }
                }
            }
            return listOfMember;
        }

        // Horizontal and two-way scroll areas keep the spatial search. A ScrollRect inside a Selectable is a
        // dropdown's open list, which links its own options.
        private static bool IsVerticalScrollList(ScrollRect _scrollRect)
        {
            if (_scrollRect.content == null || _scrollRect.vertical == false || _scrollRect.horizontal)
            {
                return false;
            }
            return _scrollRect.GetComponentInParent<Selectable>() == null;
        }

        // Up into a list lands on its last item, any other way in lands on its first.
        private static void EnterListsAtEnds(ref Navigation _navigation, Dictionary<Selectable, NestedList> _listOfMember)
        {
            _navigation.selectOnUp = ListEnd(_navigation.selectOnUp, _listOfMember, true);
            _navigation.selectOnDown = ListEnd(_navigation.selectOnDown, _listOfMember, false);
            _navigation.selectOnLeft = ListEnd(_navigation.selectOnLeft, _listOfMember, false);
            _navigation.selectOnRight = ListEnd(_navigation.selectOnRight, _listOfMember, false);
        }

        private static Selectable ListEnd(Selectable _target, Dictionary<Selectable, NestedList> _listOfMember, bool _isLast)
        {
            if (_target == null || _listOfMember.TryGetValue(_target, out NestedList nestedList) == false)
            {
                return _target;
            }
            return _isLast ? nestedList.members[nestedList.members.Count - 1] : nestedList.members[0];
        }

        // Exits are searched from the list's visible area (its viewport), not from items that may be scrolled away.
        private void LinkNestedLists(Dictionary<Selectable, NestedList> _listOfMember, List<UIElementInfo> _elementInfos)
        {
            List<UIElementInfo> outsiders = new List<UIElementInfo>();
            foreach (UIElementInfo info in _elementInfos)
            {
                if (_listOfMember.ContainsKey(info.selectable) == false)
                {
                    outsiders.Add(info);
                }
            }

            float maxConeTangent = Mathf.Tan(directionalConeAngle * Mathf.Deg2Rad);
            HashSet<NestedList> linkedLists = new HashSet<NestedList>();
            foreach (NestedList nestedList in _listOfMember.Values)
            {
                if (linkedLists.Add(nestedList) == false)
                {
                    continue;
                }

                ScrollRect scrollRect = nestedList.scrollRect;
                RectTransform visibleArea = scrollRect.viewport != null ? scrollRect.viewport : (RectTransform)scrollRect.transform;
                UIElementInfo area = new UIElementInfo { selectable = null, screenRect = ScreenRectOf(visibleArea) };
                Selectable upExit = FindBestCandidate(area, Vector2.up, outsiders, maxConeTangent);
                Selectable downExit = FindBestCandidate(area, Vector2.down, outsiders, maxConeTangent);
                LinkListMembers(nestedList.members, upExit, downExit);
            }
        }

        // Up/Down step one item at a time; an exit wins over looping. Left/Right stay free for the item's own value.
        private void LinkListMembers(List<Selectable> _members, Selectable _upExit, Selectable _downExit)
        {
            int count = _members.Count;
            for (int index = 0; index < count; ++index)
            {
                Navigation listNavigation = new Navigation();
                listNavigation.mode = Navigation.Mode.Explicit;
                listNavigation.selectOnUp = index > 0 ? _members[index - 1] : ListExitOrLoop(_upExit, _members[count - 1]);
                listNavigation.selectOnDown = index < count - 1 ? _members[index + 1] : ListExitOrLoop(_downExit, _members[0]);
                _members[index].navigation = listNavigation;
            }
        }

        private Selectable ListExitOrLoop(Selectable _exit, Selectable _otherEnd)
        {
            if (_exit != null)
            {
                return _exit;
            }
            return loopNavigation ? _otherEnd : null;
        }

        // At least one pixel wide and tall, so a zero-size control still has a direction to search from.
        private Rect ScreenRectOf(RectTransform _rectTransform)
        {
            _rectTransform.GetWorldCorners(cornersBuffer);
            Vector2 p0 = RectTransformUtility.WorldToScreenPoint(targetCamera, cornersBuffer[0]);
            Vector2 p2 = RectTransformUtility.WorldToScreenPoint(targetCamera, cornersBuffer[2]);
            float xMin = Mathf.Min(p0.x, p2.x);
            float yMin = Mathf.Min(p0.y, p2.y);
            float width = Mathf.Max(1.0f, Mathf.Max(p0.x, p2.x) - xMin);
            float height = Mathf.Max(1.0f, Mathf.Max(p0.y, p2.y) - yMin);
            return new Rect(xMin, yMin, width, height);
        }
    }
}
