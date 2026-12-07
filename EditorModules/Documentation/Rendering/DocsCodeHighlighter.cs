using System.Collections.Generic;
using System.Text;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// A small C# tokenizer that wraps keywords, type names (words starting with a capital), strings, comments and
    /// numbers in &lt;color&gt; tags. One line at a time, so a block comment is coloured per line.
    /// </summary>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class DocsCodeHighlighter
    {
        private static readonly HashSet<string> Keywords = new HashSet<string>
        {
            "using", "namespace", "public", "private", "protected", "internal", "static", "class", "struct", "enum",
            "interface", "void", "return", "if", "else", "for", "foreach", "in", "while", "new", "null", "true", "false",
            "var", "int", "float", "bool", "string", "async", "await", "this", "base", "readonly", "const", "override",
            "virtual", "abstract", "sealed", "out", "ref", "break", "continue", "switch", "case", "default", "try",
            "catch", "finally", "throw", "get", "set", "is", "as", "typeof", "yield", "event", "delegate", "params"
        };

        public static string Highlight(string _line, DocsTypeColours _colours)
        {
            StringBuilder result = new StringBuilder();
            int index = 0;
            while (index < _line.Length)
            {
                index = AppendToken(_line, index, result, _colours);
            }
            return result.ToString();
        }

        // Appends the token that starts at this index and returns the index after it.
        private static int AppendToken(string _line, int _index, StringBuilder _result, DocsTypeColours _colours)
        {
            char character = _line[_index];
            bool startsComment = character == '/' && _index + 1 < _line.Length && _line[_index + 1] == '/';
            if (startsComment)
            {
                AppendColoured(_result, _line.Substring(_index), DocsTheme.Comment);
                return _line.Length;
            }
            if (character == '"')
            {
                int end = StringEnd(_line, _index);
                AppendColoured(_result, _line.Substring(_index, end - _index), DocsTheme.String);
                return end;
            }
            if (char.IsLetter(character) || character == '_')
            {
                int end = _index;
                while (end < _line.Length && (char.IsLetterOrDigit(_line[end]) || _line[end] == '_'))
                {
                    end++;
                }
                string word = _line.Substring(_index, end - _index);
                bool isMethodCall = IsCallAt(_line, end) && !Keywords.Contains(word);
                if (isMethodCall)
                {
                    AppendColoured(_result, word, DocsTheme.Method);
                    return end;
                }
                bool afterDot = _index > 0 && _line[_index - 1] == '.';
                AppendWord(_result, word, afterDot, _colours);
                return end;
            }
            if (char.IsDigit(character))
            {
                int end = _index;
                while (end < _line.Length && (char.IsLetterOrDigit(_line[end]) || _line[end] == '.'))
                {
                    end++;
                }
                AppendColoured(_result, _line.Substring(_index, end - _index), DocsTheme.Number);
                return end;
            }
            AppendPlain(_result, character.ToString());
            return _index + 1;
        }

        // A call follows the name: "(" at once, or a type argument list "<...>" and then "(", as in Get<T>().
        private static bool IsCallAt(string _line, int _index)
        {
            if (_index < _line.Length && _line[_index] == '(')
            {
                return true;
            }
            if (_index >= _line.Length || _line[_index] != '<')
            {
                return false;
            }
            int depth = 0;
            for (int position = _index; position < _line.Length; position++)
            {
                char character = _line[position];
                if (character == '<')
                {
                    depth++;
                }
                else if (character == '>')
                {
                    depth--;
                    if (depth == 0)
                    {
                        return position + 1 < _line.Length && _line[position + 1] == '(';
                    }
                }
                else if (!char.IsLetterOrDigit(character) && character != '_' && character != '.' && character != ',' && character != ' ')
                {
                    return false;
                }
            }
            return false;
        }

        // Keywords, then type names by kind (class, struct, enum, interface), then members after a dot (plain, as an IDE
        // shows properties and fields), then locals and parameters.
        private static void AppendWord(StringBuilder _result, string _word, bool _afterDot, DocsTypeColours _colours)
        {
            if (Keywords.Contains(_word))
            {
                AppendColoured(_result, _word, DocsTheme.Keyword);
                return;
            }
            string typeColour = char.IsUpper(_word[0]) ? _colours.For(_word) : null;
            if (typeColour != null)
            {
                AppendColoured(_result, _word, typeColour);
                return;
            }
            if (_afterDot)
            {
                AppendColoured(_result, _word, DocsTheme.Member);
                return;
            }
            if (char.IsUpper(_word[0]))
            {
                AppendColoured(_result, _word, DocsTheme.Class);
                return;
            }
            AppendColoured(_result, _word, DocsTheme.Variable);
        }

        private static int StringEnd(string _line, int _start)
        {
            int index = _start + 1;
            while (index < _line.Length)
            {
                if (_line[index] == '\\')
                {
                    index += 2;
                    continue;
                }
                if (_line[index] == '"')
                {
                    return index + 1;
                }
                index++;
            }
            return _line.Length;
        }

        private static void AppendColoured(StringBuilder _result, string _text, string _colour)
        {
            _result.Append("<color=").Append(_colour).Append(">");
            AppendPlain(_result, _text);
            _result.Append("</color>");
        }

        // "<" would start a rich-text tag, so it goes inside noparse.
        private static void AppendPlain(StringBuilder _result, string _text)
        {
            _result.Append(_text.Replace("<", "<noparse><</noparse>"));
        }
    }
}
