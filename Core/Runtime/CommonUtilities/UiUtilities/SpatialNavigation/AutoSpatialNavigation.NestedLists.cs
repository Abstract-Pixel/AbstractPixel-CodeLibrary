// Still reads the retired AutoVerticalNavigation so menus that keep it go on working.
#pragma warning disable CS0618
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace AbstractPixel.Core.UI
{
    // Nested lists: a child AutoVerticalNavigation (for example a scrolling list of settings Rows) keeps its own order.
    public partial class AutoSpatialNavigation
    {
        /// <summary>A child AutoVerticalNavigation (a scrolling list) and its items, top to bottom.</summary>
        private sealed class NestedList
        {
            public AutoVerticalNavigation list;
            public List<Selectable> members;
        }

        // A child AutoVerticalNavigation keeps its own Row to Row order. A spatial search cannot: Rows hidden by a
        // scroll mask still have screen positions, on top of other buttons, so Down would skip Rows or jump out.
        private Dictionary<Selectable, NestedList> CollectNestedLists()
        {
            Dictionary<Selectable, NestedList> listOfMember = new Dictionary<Selectable, NestedList>();
            AutoVerticalNavigation[] lists = GetComponentsInChildren<AutoVerticalNavigation>(false);
            foreach (AutoVerticalNavigation list in lists)
            {
                NestedList nestedList = new NestedList { list = list, members = list.BuildNavigation() };
                foreach (Selectable member in nestedList.members)
                {
                    listOfMember[member] = nestedList;
                }
            }
            return listOfMember;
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

        // Exits are searched from the list's visible area (its scroll mask), not from Rows that may be scrolled away.
        private void LinkNestedListExits(Dictionary<Selectable, NestedList> _listOfMember, List<UIElementInfo> _elementInfos)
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
                RectMask2D mask = nestedList.list.GetComponentInParent<RectMask2D>();
                RectTransform visibleArea = mask != null ? mask.rectTransform : nestedList.list.transform as RectTransform;
                UIElementInfo area = new UIElementInfo { selectable = null, screenRect = ScreenRectOf(visibleArea) };
                Selectable upExit = FindBestCandidate(area, Vector2.up, outsiders, maxConeTangent);
                Selectable downExit = FindBestCandidate(area, Vector2.down, outsiders, maxConeTangent);
                nestedList.list.SetFoundExits(upExit, downExit);
                nestedList.list.BuildNavigation();
            }
        }

        private Rect ScreenRectOf(RectTransform _rectTransform)
        {
            Vector3[] corners = new Vector3[4];
            _rectTransform.GetWorldCorners(corners);
            Vector2 p0 = RectTransformUtility.WorldToScreenPoint(targetCamera, corners[0]);
            Vector2 p2 = RectTransformUtility.WorldToScreenPoint(targetCamera, corners[2]);
            return Rect.MinMaxRect(Mathf.Min(p0.x, p2.x), Mathf.Min(p0.y, p2.y), Mathf.Max(p0.x, p2.x), Mathf.Max(p0.y, p2.y));
        }
    }
}
