using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>A thin drag handle on the separator left of the history row. Dragging sets how wide the history row is; the width is kept in EditorPrefs.</summary>
    public class DocsTrailResizer
    {
        public const float MinWidth = 150f;
        public const float DefaultWidth = 560f;
        private const string WidthKey = "AbstractPixel.Docs.TrailWidth";

        private readonly VisualElement trail;
        private readonly VisualElement handle = new VisualElement();
        private bool isDragging;
        private float dragStartMouseX;
        private float dragStartWidth;
        private float draggedWidth;

        public DocsTrailResizer(VisualElement _trail)
        {
            trail = _trail;
            handle.AddToClassList("docs-trail-handle");
            handle.tooltip = "Drag to change how much history shows";
            trail.Add(handle);
            trail.style.width = Mathf.Max(MinWidth, EditorPrefs.GetFloat(WidthKey, DefaultWidth));
            handle.RegisterCallback<PointerDownEvent>(OnPointerDown);
            handle.RegisterCallback<PointerMoveEvent>(OnPointerMove);
            handle.RegisterCallback<PointerUpEvent>(OnPointerUp);
        }

        private void OnPointerDown(PointerDownEvent _event)
        {
            if (_event.button != 0)
            {
                return;
            }
            isDragging = true;
            handle.AddToClassList("docs-trail-handle-dragging");
            dragStartMouseX = _event.position.x;
            dragStartWidth = trail.resolvedStyle.width;
            draggedWidth = dragStartWidth;
            handle.CapturePointer(_event.pointerId);
            _event.StopPropagation();
        }

        // The row sits on the right, so dragging left makes it wider.
        private void OnPointerMove(PointerMoveEvent _event)
        {
            if (isDragging)
            {
                draggedWidth = Mathf.Max(MinWidth, dragStartWidth - (_event.position.x - dragStartMouseX));
                trail.style.width = draggedWidth;
            }
        }

        private void OnPointerUp(PointerUpEvent _event)
        {
            if (!isDragging)
            {
                return;
            }
            isDragging = false;
            handle.RemoveFromClassList("docs-trail-handle-dragging");
            handle.ReleasePointer(_event.pointerId);
            EditorPrefs.SetFloat(WidthKey, draggedWidth);
        }
    }
}
