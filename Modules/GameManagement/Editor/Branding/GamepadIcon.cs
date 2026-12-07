using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Game Management's controller icon, drawn in code so it stays sharp at any size and needs no image file.</summary>
    internal sealed class GamepadIcon : VisualElement
    {
        private readonly Color bodyColor;

        internal GamepadIcon(Color _bodyColor, float _size)
        {
            bodyColor = _bodyColor;
            name = "gamepad-icon";
            style.width = _size;
            style.height = _size;
            style.flexShrink = 0;
            generateVisualContent += Draw;
        }

        private void Draw(MeshGenerationContext _context)
        {
            float size = contentRect.width;
            Painter2D painter = _context.painter2D;

            // The body: a wide rounded bar with a grip hanging down on each side.
            painter.fillColor = bodyColor;
            painter.BeginPath();
            painter.MoveTo(new Vector2(size * 0.22f, size * 0.25f));
            painter.LineTo(new Vector2(size * 0.78f, size * 0.25f));
            painter.ArcTo(new Vector2(size, size * 0.25f), new Vector2(size, size * 0.5f), size * 0.2f);
            painter.LineTo(new Vector2(size, size * 0.82f));
            painter.ArcTo(new Vector2(size, size * 0.95f), new Vector2(size * 0.85f, size * 0.95f), size * 0.12f);
            painter.LineTo(new Vector2(size * 0.66f, size * 0.68f));
            painter.LineTo(new Vector2(size * 0.34f, size * 0.68f));
            painter.LineTo(new Vector2(size * 0.15f, size * 0.95f));
            painter.ArcTo(new Vector2(0, size * 0.95f), new Vector2(0, size * 0.82f), size * 0.12f);
            painter.LineTo(new Vector2(0, size * 0.5f));
            painter.ArcTo(new Vector2(0, size * 0.25f), new Vector2(size * 0.22f, size * 0.25f), size * 0.2f);
            painter.ClosePath();
            painter.Fill();

            // The d-pad on the left and two buttons on the right, cut out in a dark colour.
            painter.fillColor = new Color(0.1f, 0.12f, 0.14f, 0.85f);
            float bar = size * 0.08f;
            Rectangle(painter, size * 0.14f, size * 0.47f - bar * 0.5f, size * 0.22f, bar);
            Rectangle(painter, size * 0.25f - bar * 0.5f, size * 0.36f, bar, size * 0.22f);
            Circle(painter, new Vector2(size * 0.72f, size * 0.52f), size * 0.06f);
            Circle(painter, new Vector2(size * 0.82f, size * 0.42f), size * 0.06f);
        }

        private static void Rectangle(Painter2D _painter, float _x, float _y, float _width, float _height)
        {
            _painter.BeginPath();
            _painter.MoveTo(new Vector2(_x, _y));
            _painter.LineTo(new Vector2(_x + _width, _y));
            _painter.LineTo(new Vector2(_x + _width, _y + _height));
            _painter.LineTo(new Vector2(_x, _y + _height));
            _painter.ClosePath();
            _painter.Fill();
        }

        private static void Circle(Painter2D _painter, Vector2 _centre, float _radius)
        {
            _painter.BeginPath();
            _painter.Arc(_centre, _radius, 0f, 360f);
            _painter.ClosePath();
            _painter.Fill();
        }
    }
}
