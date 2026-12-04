using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Drag a Setting row by its ≡ handle onto another row of the same Category to take its place.</summary>
    internal class SettingRowDrag
    {
        private readonly Action<SettingRowView, SettingRowView> dropped;
        private readonly List<SettingRowView> rows = new List<SettingRowView>();
        private SettingRowView dragged;
        private SettingRowView target;

        public SettingRowDrag(Action<SettingRowView, SettingRowView> droppedOnRow)
        {
            dropped = droppedOnRow;
        }

        public void Register(SettingRowView row)
        {
            rows.Add(row);
            VisualElement handle = row.Handle;
            handle.RegisterCallback<PointerDownEvent>(_event => StartDrag(row, _event));
            handle.RegisterCallback<PointerMoveEvent>(_event =>
            {
                if (dragged == row)
                {
                    SetTarget(FindTarget(_event.position));
                }
            });
            handle.RegisterCallback<PointerUpEvent>(_event => EndDrag(row, _event));
            handle.RegisterCallback<PointerCaptureOutEvent>(_event => Finish());
        }

        private void StartDrag(SettingRowView row, PointerDownEvent pointer)
        {
            if (pointer.button != 0)
            {
                return;
            }
            dragged = row;
            row.Handle.CapturePointer(pointer.pointerId);
            row.AddToClassList("gm-dragged");
            pointer.StopPropagation();
        }

        private void EndDrag(SettingRowView row, PointerUpEvent pointer)
        {
            if (dragged != row)
            {
                return;
            }
            SettingRowView dropOn = target;
            row.Handle.ReleasePointer(pointer.pointerId);
            Finish();
            if (dropOn != null)
            {
                dropped(row, dropOn);
            }
        }

        // Only rows of the same Category: the order is kept per Category, like the menu's tabs.
        private SettingRowView FindTarget(Vector2 position)
        {
            foreach (SettingRowView row in rows)
            {
                bool sameCategory = row != dragged && row.GroupIndex == dragged.GroupIndex;
                if (sameCategory && row.worldBound.Contains(position))
                {
                    return row;
                }
            }
            return null;
        }

        private void SetTarget(SettingRowView newTarget)
        {
            target?.RemoveFromClassList("gm-drop-target");
            target = newTarget;
            target?.AddToClassList("gm-drop-target");
        }

        private void Finish()
        {
            dragged?.RemoveFromClassList("gm-dragged");
            dragged = null;
            SetTarget(null);
        }
    }
}
