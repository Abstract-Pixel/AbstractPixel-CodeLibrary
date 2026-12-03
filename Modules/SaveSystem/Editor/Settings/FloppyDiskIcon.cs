using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>The Save System's floppy disk icon, drawn in code so it stays sharp at any size and needs no image file.</summary>
    internal sealed class FloppyDiskIcon : VisualElement
    {
        readonly Color bodyColor;

        internal FloppyDiskIcon(Color bodyColor, float size)
        {
            this.bodyColor = bodyColor;
            name = "floppy-disk-icon";
            style.width = size;
            style.height = size;
            style.flexShrink = 0;
            generateVisualContent += Draw;
        }

        void Draw(MeshGenerationContext context)
        {
            float size = contentRect.width;
            Painter2D painter = context.painter2D;

            // The disk body, with its top right corner cut off.
            painter.fillColor = bodyColor;
            painter.BeginPath();
            painter.MoveTo(new Vector2(0, 0));
            painter.LineTo(new Vector2(size * 0.78f, 0));
            painter.LineTo(new Vector2(size, size * 0.22f));
            painter.LineTo(new Vector2(size, size));
            painter.LineTo(new Vector2(0, size));
            painter.ClosePath();
            painter.Fill();

            // The metal shutter at the top and the label at the bottom, both cut out in a dark colour.
            painter.fillColor = new Color(0.1f, 0.12f, 0.14f, 0.85f);
            painter.BeginPath();
            painter.MoveTo(new Vector2(size * 0.22f, 0));
            painter.LineTo(new Vector2(size * 0.7f, 0));
            painter.LineTo(new Vector2(size * 0.7f, size * 0.32f));
            painter.LineTo(new Vector2(size * 0.22f, size * 0.32f));
            painter.ClosePath();
            painter.Fill();

            painter.fillColor = new Color(1f, 1f, 1f, 0.9f);
            painter.BeginPath();
            painter.MoveTo(new Vector2(size * 0.16f, size * 0.55f));
            painter.LineTo(new Vector2(size * 0.84f, size * 0.55f));
            painter.LineTo(new Vector2(size * 0.84f, size));
            painter.LineTo(new Vector2(size * 0.16f, size));
            painter.ClosePath();
            painter.Fill();
        }
    }
}
