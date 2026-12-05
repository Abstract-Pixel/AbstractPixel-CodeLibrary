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
    // Spatial search: picks the best neighbour in a direction, by row, by cone and by wrap-around.
    public partial class AutoSpatialNavigation
    {
        private Selectable FindBestCandidate(
            UIElementInfo _source,
            Vector2 _direction,
            List<UIElementInfo> _candidates,
            float _maxConeTangent)
        {
            bool isHorizontal = Mathf.Abs(_direction.x) > 0.5f;

            if (isHorizontal)
            {
                List<UIElementInfo> sameRowElements = new List<UIElementInfo>();
                for (int index = 0; index < _candidates.Count; ++index)
                {
                    if (_candidates[index].selectable == _source.selectable) continue;

                    if (IsSameRow(_source.screenRect, _candidates[index].screenRect))
                    {
                        sameRowElements.Add(_candidates[index]);
                    }
                }

                if (sameRowElements.Count > 0)
                {
                    UIElementInfo bestRowCandidate = default;
                    float bestDistance = float.MaxValue;
                    bool foundInDirection = false;

                    for (int index = 0; index < sameRowElements.Count; ++index)
                    {
                        UIElementInfo candidateInfo = sameRowElements[index];
                        float deltaX = candidateInfo.center.x - _source.center.x;

                        if (_direction.x > 0 && deltaX > ALIGNMENT_EPSILON)
                        {
                            if (deltaX < bestDistance)
                            {
                                bestDistance = deltaX;
                                bestRowCandidate = candidateInfo;
                                foundInDirection = true;
                            }
                        }
                        else if (_direction.x < 0 && deltaX < -ALIGNMENT_EPSILON)
                        {
                            float distance = -deltaX;
                            if (distance < bestDistance)
                            {
                                bestDistance = distance;
                                bestRowCandidate = candidateInfo;
                                foundInDirection = true;
                            }
                        }
                    }

                    if (foundInDirection)
                    {
                        return bestRowCandidate.selectable;
                    }

                    if (loopNavigation)
                    {
                        UIElementInfo wrapCandidate = default;
                        float extremeX = _direction.x > 0 ? float.MaxValue : float.MinValue;

                        for (int index = 0; index < sameRowElements.Count; ++index)
                        {
                            UIElementInfo candidateInfo = sameRowElements[index];
                            if (_direction.x > 0)
                            {
                                if (candidateInfo.center.x < extremeX)
                                {
                                    extremeX = candidateInfo.center.x;
                                    wrapCandidate = candidateInfo;
                                }
                            }
                            else
                            {
                                if (candidateInfo.center.x > extremeX)
                                {
                                    extremeX = candidateInfo.center.x;
                                    wrapCandidate = candidateInfo;
                                }
                            }
                        }

                        if (wrapCandidate.selectable != null)
                        {
                            return wrapCandidate.selectable;
                        }
                    }

                    return null;
                }
            }

            Selectable bestCandidate = null;
            float bestScore = float.MaxValue;

            for (int index = 0; index < _candidates.Count; ++index)
            {
                UIElementInfo candidate = _candidates[index];
                if (candidate.selectable == _source.selectable)
                {
                    continue;
                }

                // Left / Right only reach elements really beside the source. One that overlaps it horizontally
                // sits above or below (a stacked settings row), and moving there on Left/Right would leave the
                // row the player is changing.
                if (isHorizontal && OverlapsHorizontally(_source.screenRect, candidate.screenRect))
                {
                    continue;
                }

                Vector2 delta = candidate.center - _source.center;

                float primaryDistance = Vector2.Dot(delta, _direction);
                if (primaryDistance <= ALIGNMENT_EPSILON)
                {
                    continue;
                }

                float perpendicularDistance = Mathf.Abs(delta.x * _direction.y - delta.y * _direction.x);

                if (perpendicularDistance > primaryDistance * _maxConeTangent)
                {
                    continue;
                }

                float score = primaryDistance + (perpendicularDistance * PERPENDICULAR_WEIGHT);
                if (score < bestScore)
                {
                    bestScore = score;
                    bestCandidate = candidate.selectable;
                }
            }

            // Up / Down move one row at a time: a well-aligned element two rows away must not beat the row in
            // between just because that row's element sits off to the side (e.g. a settings slider under a
            // two-column list of rebind buttons).
            bool isVertical = isHorizontal == false;
            if (bestCandidate != null && isVertical)
            {
                bestCandidate = FindBestInNearestRow(_source, _direction, _candidates);
            }

            // Left / Right wrap only inside the source's row (handled above); wrapping here would jump to
            // another row.
            if (bestCandidate == null && loopNavigation && isVertical)
            {
                bestCandidate = FindWrapCandidate(_source, _direction, _candidates);
            }

            return bestCandidate;
        }

        private static bool OverlapsHorizontally(Rect _a, Rect _b)
        {
            float horizontalOverlap = Mathf.Min(_a.xMax, _b.xMax) - Mathf.Max(_a.xMin, _b.xMin);
            return horizontalOverlap > ALIGNMENT_EPSILON;
        }

        /// <summary>
        /// Vertical step: the nearest row in _direction (by distance along it, inside the cone), then the
        /// element in that row with the best score (closest, least sideways).
        /// </summary>
        private Selectable FindBestInNearestRow(UIElementInfo _source, Vector2 _direction, List<UIElementInfo> _candidates)
        {
            bool hasNearest = false;
            UIElementInfo nearest = default;
            float nearestDistance = float.MaxValue;
            for (int index = 0; index < _candidates.Count; ++index)
            {
                UIElementInfo candidate = _candidates[index];
                bool isInCone = IsInDirectionalCone(_source, candidate, _direction);
                if (isInCone == false)
                {
                    continue;
                }

                float primaryDistance = Vector2.Dot(candidate.center - _source.center, _direction);
                if (primaryDistance < nearestDistance)
                {
                    nearestDistance = primaryDistance;
                    nearest = candidate;
                    hasNearest = true;
                }
            }

            if (hasNearest == false)
            {
                return null;
            }

            Selectable bestInRow = null;
            float bestScore = float.MaxValue;
            for (int index = 0; index < _candidates.Count; ++index)
            {
                UIElementInfo candidate = _candidates[index];
                bool isInNearestRow = IsSameRow(nearest.screenRect, candidate.screenRect);
                bool isInCone = IsInDirectionalCone(_source, candidate, _direction);
                if (isInNearestRow == false || isInCone == false)
                {
                    continue;
                }

                Vector2 delta = candidate.center - _source.center;
                float primaryDistance = Vector2.Dot(delta, _direction);
                float perpendicularDistance = Mathf.Abs(delta.x * _direction.y - delta.y * _direction.x);
                float score = primaryDistance + (perpendicularDistance * PERPENDICULAR_WEIGHT);
                if (score < bestScore)
                {
                    bestScore = score;
                    bestInRow = candidate.selectable;
                }
            }

            return bestInRow;
        }

        /// <summary>True when _candidate lies ahead of _source in _direction, within the search cone.</summary>
        private bool IsInDirectionalCone(UIElementInfo _source, UIElementInfo _candidate, Vector2 _direction)
        {
            if (_candidate.selectable == _source.selectable)
            {
                return false;
            }

            Vector2 delta = _candidate.center - _source.center;
            float primaryDistance = Vector2.Dot(delta, _direction);
            if (primaryDistance <= ALIGNMENT_EPSILON)
            {
                return false;
            }

            float perpendicularDistance = Mathf.Abs(delta.x * _direction.y - delta.y * _direction.x);
            float maxConeTangent = Mathf.Tan(directionalConeAngle * Mathf.Deg2Rad);
            return perpendicularDistance <= primaryDistance * maxConeTangent;
        }

        private Selectable FindWrapCandidate(
            UIElementInfo _source,
            Vector2 _direction,
            List<UIElementInfo> _candidates)
        {
            Selectable wrapCandidate = null;
            float bestScore = float.MinValue;

            Vector2 oppositeDirection = -_direction;

            for (int index = 0; index < _candidates.Count; ++index)
            {
                UIElementInfo candidate = _candidates[index];
                if (candidate.selectable == _source.selectable)
                {
                    continue;
                }

                Vector2 delta = candidate.center - _source.center;

                float oppositeProjection = Vector2.Dot(delta, oppositeDirection);
                if (oppositeProjection <= ALIGNMENT_EPSILON)
                {
                    continue;
                }

                float perpendicularDistance = Mathf.Abs(delta.x * _direction.y - delta.y * _direction.x);
                float score = oppositeProjection - (perpendicularDistance * PERPENDICULAR_WEIGHT);

                if (score > bestScore)
                {
                    bestScore = score;
                    wrapCandidate = candidate.selectable;
                }
            }

            return wrapCandidate;
        }

        private bool IsSameRow(Rect _a, Rect _b)
        {
            float verticalOverlap = Mathf.Min(_a.yMax, _b.yMax) - Mathf.Max(_a.yMin, _b.yMin);
            if (verticalOverlap > 0.0f)
            {
                return true;
            }

            float centerDiffY = Mathf.Abs(_a.center.y - _b.center.y);
            float minHeight = Mathf.Min(_a.height, _b.height);
            float tolerance = Mathf.Max(15.0f, minHeight * 0.4f);
            return centerDiffY <= tolerance;
        }

        private List<Selectable> GetValidSelectables()
        {
            List<Selectable> validList = new List<Selectable>();
            Selectable[] allSelectables = GetComponentsInChildren<Selectable>(false);

            for (int index = 0; index < allSelectables.Length; ++index)
            {
                Selectable selectable = allSelectables[index];
                if (selectable != null && selectable.gameObject.activeInHierarchy && selectable.IsInteractable())
                {
                    validList.Add(selectable);
                }
            }

            return validList;
        }

        private Vector2 GetScreenCenter(RectTransform _rectTransform)
        {
            if (_rectTransform == null)
            {
                return Vector2.zero;
            }

            Vector3 worldCenter = _rectTransform.TransformPoint(_rectTransform.rect.center);
            return RectTransformUtility.WorldToScreenPoint(targetCamera, worldCenter);
        }
    }
}
