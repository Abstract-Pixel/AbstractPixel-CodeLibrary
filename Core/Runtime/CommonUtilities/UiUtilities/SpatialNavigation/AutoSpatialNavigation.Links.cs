using System.Collections;
using System.Collections.Generic;
using AbstractPixel.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UI;

namespace AbstractPixel.Core.UI
{
    // Links: sets each Selectable's Up/Down/Left/Right neighbours, as a list or by spatial search.
    public partial class AutoSpatialNavigation
    {
        /// <summary>Raised after every build, so a script that adds its own exits can set them again.</summary>
        public event System.Action NavigationBuilt;

        public void BuildNavigation()
        {
            BuildNavigationLinks();
            NavigationBuilt?.Invoke();
        }

        private void BuildNavigationLinks()
        {
            ResolveCanvasAndCamera();

            List<Selectable> validSelectables = GetValidSelectables();
            int count = validSelectables.Count;

            if (count == 1)
            {
                // Clear navigation left from a previous build, which may point at buttons that are not usable yet.
                ClearExplicitNavigation(validSelectables[0]);
                return;
            }

            if (count == 0)
            {
                return;
            }

            if (navigationAxis == SpatialNavigationAxis.VerticalList)
            {
                BuildListNavigation(validSelectables, true);
                return;
            }

            if (navigationAxis == SpatialNavigationAxis.HorizontalList)
            {
                BuildListNavigation(validSelectables, false);
                return;
            }

            List<UIElementInfo> elementInfos = new List<UIElementInfo>(count);
            Vector3[] corners = new Vector3[4];

            for (int index = 0; index < count; ++index)
            {
                Selectable currentSelectable = validSelectables[index];
                RectTransform rectTransform = currentSelectable.transform as RectTransform;
                if (rectTransform == null) continue;

                rectTransform.GetWorldCorners(corners);
                Vector2 p0 = RectTransformUtility.WorldToScreenPoint(targetCamera, corners[0]);
                Vector2 p2 = RectTransformUtility.WorldToScreenPoint(targetCamera, corners[2]);

                float xMin = Mathf.Min(p0.x, p2.x);
                float xMax = Mathf.Max(p0.x, p2.x);
                float yMin = Mathf.Min(p0.y, p2.y);
                float yMax = Mathf.Max(p0.y, p2.y);

                elementInfos.Add(new UIElementInfo
                {
                    selectable = currentSelectable,
                    screenRect = new Rect(xMin, yMin, Mathf.Max(1.0f, xMax - xMin), Mathf.Max(1.0f, yMax - yMin))
                });
            }

            float maxConeTangent = Mathf.Tan(directionalConeAngle * Mathf.Deg2Rad);
            Dictionary<Selectable, NestedList> listOfMember = CollectNestedLists(validSelectables);

            for (int index = 0; index < elementInfos.Count; ++index)
            {
                UIElementInfo current = elementInfos[index];
                if (listOfMember.ContainsKey(current.selectable))
                {
                    continue;
                }

                Navigation customNavigation = new Navigation();
                customNavigation.mode = Navigation.Mode.Explicit;

                customNavigation.selectOnRight = FindBestCandidate(current, Vector2.right, elementInfos, maxConeTangent);
                customNavigation.selectOnLeft = FindBestCandidate(current, Vector2.left, elementInfos, maxConeTangent);
                customNavigation.selectOnUp = FindBestCandidate(current, Vector2.up, elementInfos, maxConeTangent);
                customNavigation.selectOnDown = FindBestCandidate(current, Vector2.down, elementInfos, maxConeTangent);
                KeepSideAxisForSliderValue(current.selectable, ref customNavigation);
                KeepSideMovesInLine(current, elementInfos, ref customNavigation);
                EnterListsAtEnds(ref customNavigation, listOfMember);

                current.selectable.navigation = customNavigation;
            }

            LinkNestedLists(listOfMember, elementInfos);
        }

        // A Unity slider only changes its value on Left/Right when it has no neighbour on that side.
        // A spatial search can find a button diagonally beside it, and then the D-pad moves the focus
        // instead of the value. So a horizontal slider keeps Left/Right for itself (Up/Down still move on).
        private static void KeepSideAxisForSliderValue(Selectable _selectable, ref Navigation _navigation)
        {
            Slider slider = _selectable as Slider;
            if (slider == null)
            {
                return;
            }

            bool isHorizontal = slider.direction == Slider.Direction.LeftToRight || slider.direction == Slider.Direction.RightToLeft;
            if (isHorizontal == false)
            {
                return;
            }

            _navigation.selectOnLeft = null;
            _navigation.selectOnRight = null;
        }

        // A button marked StayInLineOnLeftRight drops a Left/Right target that is not on its own line.
        private void KeepSideMovesInLine(UIElementInfo _source, List<UIElementInfo> _elementInfos, ref Navigation _navigation)
        {
            if (_source.selectable.GetComponent<StayInLineOnLeftRight>() == null)
            {
                return;
            }

            if (IsOnSameLine(_source, _navigation.selectOnLeft, _elementInfos) == false)
            {
                _navigation.selectOnLeft = null;
            }

            if (IsOnSameLine(_source, _navigation.selectOnRight, _elementInfos) == false)
            {
                _navigation.selectOnRight = null;
            }
        }

        private bool IsOnSameLine(UIElementInfo _source, Selectable _target, List<UIElementInfo> _elementInfos)
        {
            if (_target == null)
            {
                return true;
            }

            for (int index = 0; index < _elementInfos.Count; ++index)
            {
                if (_elementInfos[index].selectable == _target)
                {
                    return IsSameRow(_source.screenRect, _elementInfos[index].screenRect);
                }
            }

            return false;
        }

        // Links the buttons as one ordered list on a single axis. Staggered or diagonal layouts still step
        // one button at a time, and the other axis stays unlinked.
        private void BuildListNavigation(List<Selectable> _selectables, bool _isVertical)
        {
            if (_isVertical)
            {
                // Top of the screen first.
                _selectables.Sort((_first, _second) =>
                {
                    float firstY = GetScreenCenter(_first.transform as RectTransform).y;
                    float secondY = GetScreenCenter(_second.transform as RectTransform).y;
                    return secondY.CompareTo(firstY);
                });
            }
            else
            {
                // Left of the screen first.
                _selectables.Sort((_first, _second) =>
                {
                    float firstX = GetScreenCenter(_first.transform as RectTransform).x;
                    float secondX = GetScreenCenter(_second.transform as RectTransform).x;
                    return firstX.CompareTo(secondX);
                });
            }

            int count = _selectables.Count;
            for (int index = 0; index < count; ++index)
            {
                Selectable previous = GetListNeighbour(_selectables, index - 1);
                Selectable next = GetListNeighbour(_selectables, index + 1);

                Navigation listNavigation = new Navigation();
                listNavigation.mode = Navigation.Mode.Explicit;

                if (_isVertical)
                {
                    listNavigation.selectOnUp = previous;
                    listNavigation.selectOnDown = next;
                }
                else
                {
                    listNavigation.selectOnLeft = previous;
                    listNavigation.selectOnRight = next;
                }

                _selectables[index].navigation = listNavigation;
            }
        }

        // The list entry at _index, wrapping around the ends when loopNavigation is on.
        private Selectable GetListNeighbour(List<Selectable> _selectables, int _index)
        {
            int count = _selectables.Count;

            if (_index >= 0 && _index < count)
            {
                return _selectables[_index];
            }

            if (!loopNavigation)
            {
                return null;
            }

            int wrappedIndex = (_index + count) % count;
            return _selectables[wrappedIndex];
        }

        private void ClearExplicitNavigation(Selectable _selectable)
        {
            Navigation emptyNavigation = new Navigation();
            emptyNavigation.mode = Navigation.Mode.Explicit;
            _selectable.navigation = emptyNavigation;
        }
    }
}
