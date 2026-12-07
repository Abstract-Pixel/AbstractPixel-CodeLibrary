using System;
using System.Text;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// The top of a type page in the new layout: the declaration as written ("public static class Inventory"), then
    /// its namespace, assembly and file as fact rows.
    /// </summary>
    public static class DocsTypeHeader
    {
        public static VisualElement Render(string _fullName, DocsRenderContext _context)
        {
            VisualElement header = new VisualElement();
            header.AddToClassList("docs-type-header");
            Type type = DocsTypeFinder.FindType(_fullName);
            if (type == null)
            {
                header.Add(new Label("No loaded type named " + _fullName));
                return header;
            }
            DocsSource source = _context.Host.Module.Source;
            Label declaration = new Label(DeclarationRich(DocsDeclarations.TypeDeclaration(type, source), DocsDeclarations.ReadableName(type), _context.Host.Module.Types.Colours));
            declaration.enableRichText = true;
            declaration.selection.isSelectable = true;
            declaration.AddToClassList("docs-type-declaration");
            DocsCodeBlock.ApplyMonoFont(declaration);
            header.Add(declaration);
            VisualElement facts = new VisualElement();
            facts.AddToClassList("docs-facts");
            facts.Add(DocsFactRows.Row("Namespace", "`" + type.Namespace + "`", _context));
            facts.Add(DocsFactRows.Row("Assembly", "`" + type.Assembly.GetName().Name + "`", _context));
            string file = source.FileDeclaring(DocsDeclarations.SourceName(type));
            if (file != null)
            {
                facts.Add(DocsFactRows.Row("File", "`" + file.Substring(_context.Host.Module.Settings.LibraryRoot.Length) + "`", _context));
            }
            header.Add(facts);
            return header;
        }

        // Every word but the name takes the keyword colour.
        private static string DeclarationRich(string _declaration, string _name, DocsTypeColours _colours)
        {
            StringBuilder text = new StringBuilder();
            foreach (string word in _declaration.Split(' '))
            {
                if (text.Length > 0)
                {
                    text.Append(' ');
                }
                if (word == _name)
                {
                    // The declared name takes its kind's colour: light green for an enum, teal for a class, and so on.
                    int typeParameters = word.IndexOf('<');
                    string plainName = typeParameters < 0 ? word : word.Substring(0, typeParameters);
                    string kindColour = _colours.For(plainName) ?? DocsTheme.Class;
                    // noparse: the "<T>" of a generic name must show, not be read as a rich text tag.
                    text.Append("<color=").Append(kindColour).Append("><b><noparse>").Append(word).Append("</noparse></b></color>");
                    continue;
                }
                text.Append("<color=").Append(DocsTheme.Keyword).Append(">").Append(word).Append("</color>");
            }
            return text.ToString();
        }
    }
}
