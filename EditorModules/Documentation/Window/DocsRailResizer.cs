using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>A drag handle on the left edge of a right-hand element that sets that element's own <see cref="DocsPanelWidth"/>.</summary>
    public class DocsRailResizer
    {
        private readonly VisualElement element;
        private readonly DocsPanelWidth width;
        private readonly VisualElement handle = new VisualElement();
        private bool isDragging;
        private float dragStartMouseX;
        private float dragStartWidth;

        public DocsRailResizer(VisualElement _element, DocsPanelWidth _width, string _handleClass, string _draggingClass)
        {
            element = _element;
            width = _width;
            draggingClass = _draggingClass;
            handle.AddToClassList(_handleClass);
            handle.tooltip = "Drag to resize";
            element.Add(handle);
            element.style.width = width.Current;

            element.RegisterCallback<AttachToPanelEvent>(_event => width.Changed += ApplyWidth);
            element.RegisterCallback<DetachFromPanelEvent>(_event => width.Changed -= ApplyWidth);
            handle.RegisterCallback<PointerDownEvent>(OnPointerDown);
            handle.RegisterCallback<PointerMoveEvent>(OnPointerMove);
            handle.RegisterCallback<PointerUpEvent>(OnPointerUp);
            handle.RegisterCallback<PointerCaptureOutEvent>(_event => EndDrag());
        }

        private readonly string draggingClass;

        private void ApplyWidth()
        {
            element.style.width = width.Current;
        }

        private void OnPointerDown(PointerDownEvent _event)
        {
            if (_event.button != 0)
            {
                return;
            }
            isDragging = true;
            handle.AddToClassList(draggingClass);
            dragStartMouseX = _event.position.x;
            dragStartWidth = element.resolvedStyle.width;
            handle.CapturePointer(_event.pointerId);
            _event.StopPropagation();
        }

        // The element sits on the right, so dragging left makes it wider.
        private void OnPointerMove(PointerMoveEvent _event)
        {
            if (!isDragging)
            {
                return;
            }
            width.Preview(dragStartWidth - (_event.position.x - dragStartMouseX));
        }

        private void OnPointerUp(PointerUpEvent _event)
        {
            if (!isDragging)
            {
                return;
            }
            handle.ReleasePointer(_event.pointerId);
            EndDrag();
        }

        // Also runs when the capture is lost (the window loses focus, a re-layout), so a drag never stays stuck.
        private void EndDrag()
        {
            if (!isDragging)
            {
                return;
            }
            isDragging = false;
            handle.RemoveFromClassList(draggingClass);
            width.Commit();
        }
    }
}
