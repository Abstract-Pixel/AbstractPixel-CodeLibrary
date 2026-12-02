using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// A screenshot with numbered marks drawn over it by the window (sharp at any size, themed), and beside it the mark
    /// labels and the alt text as a caption. The image keeps its aspect ratio and never grows past its own width.
    /// </summary>
    public static class DocsImage
    {
        // A picture whose file name ends in "@2x" was taken at twice the size so it stays sharp. It is drawn at half
        // its pixel size, so it takes the same room on the page as a 1x picture would.
        private const string DoubleSizeMarker = "@2x";

        public static VisualElement Create(DocsBlock _block, DocsRenderContext _context)
        {
            VisualElement box = new VisualElement();
            box.AddToClassList("docs-figure");
            Texture2D texture = _context.Host.LoadImage(_block.ImagePath, _context.Page.Path);
            if (texture == null)
            {
                Label missing = new Label("Missing image: " + _block.ImagePath);
                missing.AddToClassList("docs-image-missing");
                box.Add(missing);
                return box;
            }
            VisualElement frame = new VisualElement();
            frame.AddToClassList("docs-image-frame");
            Image image = new Image();
            image.image = texture;
            image.scaleMode = ScaleMode.ScaleToFit;
            image.AddToClassList("docs-image");
            image.tooltip = _block.Text;
            frame.Add(image);
            foreach (DocsMark mark in _block.Marks)
            {
                if (mark.IsRectangle)
                {
                    frame.Add(MarkRectangle(mark));
                }
                frame.Add(MarkCircle(mark));
            }
            // Width and height follow the texture; positions are shares of the frame. USS cannot express either.
            float drawWidth = DrawWidth(_block.ImagePath, texture);
            frame.style.maxWidth = drawWidth;
            frame.style.flexBasis = drawWidth;
            frame.RegisterCallback<GeometryChangedEvent>(_event => KeepAspect(frame, texture));
            box.AddToClassList("docs-figure-row");
            box.Add(frame);

            // The explanation sits beside the image, where the page has room; a narrow page wraps it underneath.
            VisualElement side = new VisualElement();
            side.AddToClassList("docs-figure-side");
            if (_block.Marks.Count > 0)
            {
                side.Add(MarkLabels(_block));
            }
            Label caption = new Label(_block.Text);
            caption.AddToClassList("docs-caption");
            side.Add(caption);
            box.Add(side);
            return box;
        }

        private static float DrawWidth(string _imagePath, Texture2D _texture)
        {
            string name = System.IO.Path.GetFileNameWithoutExtension(_imagePath);
            return name.EndsWith(DoubleSizeMarker, System.StringComparison.Ordinal) ? _texture.width / 2f : _texture.width;
        }

        private static void KeepAspect(VisualElement _frame, Texture2D _texture)
        {
            float width = _frame.resolvedStyle.width;
            if (float.IsNaN(width) || width <= 0f)
            {
                return;
            }
            float height = width * _texture.height / _texture.width;
            if (Mathf.Abs(_frame.resolvedStyle.height - height) > 0.5f)
            {
                _frame.style.height = height;
            }
        }

        // An outlined area of the image, such as a tab or a name, that the numbered mark at its corner explains.
        private static VisualElement MarkRectangle(DocsMark _mark)
        {
            VisualElement area = new VisualElement();
            area.AddToClassList("docs-mark-area");
            area.pickingMode = PickingMode.Ignore;
            area.style.left = Length.Percent(_mark.X * 100f);
            area.style.top = Length.Percent(_mark.Y * 100f);
            area.style.width = Length.Percent(_mark.Width * 100f);
            area.style.height = Length.Percent(_mark.Height * 100f);
            return area;
        }

        private static VisualElement MarkCircle(DocsMark _mark)
        {
            Label circle = new Label(_mark.Number.ToString());
            circle.AddToClassList("docs-mark");
            circle.tooltip = _mark.Label;
            circle.style.left = Length.Percent(_mark.X * 100f);
            circle.style.top = Length.Percent(_mark.Y * 100f);
            return circle;
        }

        // "The scene picker, Scenes tab" gives "Scenes tab"; alt text with no comma is used whole.
        private static string TagOf(string _altText)
        {
            if (string.IsNullOrEmpty(_altText))
            {
                return string.Empty;
            }
            int comma = _altText.LastIndexOf(", ", System.StringComparison.Ordinal);
            string tag = comma >= 0 ? _altText.Substring(comma + 2) : _altText;
            return char.ToUpperInvariant(tag[0]) + tag.Substring(1);
        }

        // A box with one row per mark: its number, the name of the thing, and one line on what it is or does.
        // A mark label written "Name: what it does" splits at the first ": ".
        private static VisualElement MarkLabels(DocsBlock _block)
        {
            VisualElement list = new VisualElement();
            list.AddToClassList("docs-mark-list");
            list.AddToClassList("docs-mark-table");
            VisualElement headerRow = new VisualElement();
            headerRow.AddToClassList("docs-mark-table-header-row");
            Label header = new Label("Tool Anatomy");
            header.AddToClassList("docs-mark-table-header");
            headerRow.Add(header);
            // A tag names which view the image shows ("Scenes tab"), so two anatomies on a page read apart.
            string tag = TagOf(_block.Text);
            if (tag.Length > 0)
            {
                Label tagLabel = new Label(tag);
                tagLabel.AddToClassList("docs-mark-table-tag");
                headerRow.Add(tagLabel);
            }
            list.Add(headerRow);
            foreach (DocsMark mark in _block.Marks)
            {
                VisualElement row = new VisualElement();
                row.AddToClassList("docs-mark-row");
                row.EnableInClassList("docs-mark-row-alt", list.childCount % 2 == 0);
                Label number = new Label(mark.Number.ToString());
                number.AddToClassList("docs-mark-number");
                row.Add(number);

                string name = mark.Label;
                string meaning = string.Empty;
                int split = mark.Label.IndexOf(": ", System.StringComparison.Ordinal);
                if (split > 0)
                {
                    name = mark.Label.Substring(0, split);
                    meaning = mark.Label.Substring(split + 2);
                    // Each meaning reads as a sentence.
                    meaning = char.ToUpperInvariant(meaning[0]) + meaning.Substring(1);
                }
                Label nameLabel = new Label(name);
                nameLabel.AddToClassList("docs-text");
                nameLabel.AddToClassList("docs-mark-name");
                row.Add(nameLabel);
                if (meaning.Length > 0)
                {
                    Label meaningLabel = new Label(meaning);
                    meaningLabel.AddToClassList("docs-text");
                    meaningLabel.AddToClassList("docs-mark-meaning");
                    row.Add(meaningLabel);
                }
                list.Add(row);
            }
            return list;
        }
    }
}
