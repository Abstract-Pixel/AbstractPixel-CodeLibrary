using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>A drag handle on the left edge of a right-hand element that sets the shared width of the "On this page" rail and the history row.</summary>
    /// <remarks>
    /// - Both elements use <see cref="DocsSharedWidth"/>, so dragging either one moves both and their edges line up.
    /// - The width stays between the shared minimum and maximum, so the page column never disappears.
    /// </remarks>
    public class DocsRailResizer
    {
        private readonly VisualElement element;
        private readonly VisualElement handle = new VisualElement();
        private bool isDragging;
        private float dragStartMouseX;
        private float dragStartWidth;

        public DocsRailResizer(VisualElement _element, string _handleClass, string _draggingClass)
        {
            element = _element;
            draggingClass = _draggingClass;
            handle.AddToClassList(_handleClass);
            handle.tooltip = "Drag to resize";
            element.Add(handle);
            element.style.width = DocsSharedWidth.Current;

            element.RegisterCallback<AttachToPanelEvent>(_event => DocsSharedWidth.Changed += ApplyWidth);
            element.RegisterCallback<DetachFromPanelEvent>(_event => DocsSharedWidth.Changed -= ApplyWidth);
            handle.RegisterCallback<PointerDownEvent>(OnPointerDown);
            handle.RegisterCallback<PointerMoveEvent>(OnPointerMove);
            handle.RegisterCallback<PointerUpEvent>(OnPointerUp);
        }

        private readonly string draggingClass;

        private void ApplyWidth()
        {
            element.style.width = DocsSharedWidth.Current;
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
            DocsSharedWidth.Preview(dragStartWidth - (_event.position.x - dragStartMouseX));
        }

        private void OnPointerUp(PointerUpEvent _event)
        {
            if (!isDragging)
            {
                return;
            }
            isDragging = false;
            handle.RemoveFromClassList(draggingClass);
            handle.ReleasePointer(_event.pointerId);
            DocsSharedWidth.Commit();
        }
    }
}
