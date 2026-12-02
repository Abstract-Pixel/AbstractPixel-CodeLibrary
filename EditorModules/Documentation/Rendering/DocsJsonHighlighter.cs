using System.Text;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// Colours one line of JSON: keys, string values, numbers, true/false/null and brackets. One line at a time, like
    /// <see cref="DocsCodeHighlighter"/>, so a code block can use either.
    /// </summary>
    public static class DocsJsonHighlighter
    {
        public static string Highlight(string _line)
        {
            StringBuilder result = new StringBuilder();
            int index = 0;
            while (index < _line.Length)
            {
                index = AppendToken(_line, index, result);
            }
            return result.ToString();
        }

        private static int AppendToken(string _line, int _index, StringBuilder _result)
        {
            char character = _line[_index];
            if (character == '"')
            {
                int end = StringEnd(_line, _index);
                bool isKey = NextNonSpace(_line, end) == ':';
                AppendColoured(_result, _line.Substring(_index, end - _index), isKey ? DocsTheme.Variable : DocsTheme.String);
                return end;
            }
            if (char.IsDigit(character) || character == '-')
            {
                int end = _index + 1;
                while (end < _line.Length && (char.IsDigit(_line[end]) || ".eE+-".IndexOf(_line[end]) >= 0))
                {
                    end++;
                }
                AppendColoured(_result, _line.Substring(_index, end - _index), DocsTheme.Number);
                return end;
            }
            if (char.IsLetter(character))
            {
                int end = _index;
                while (end < _line.Length && char.IsLetter(_line[end]))
                {
                    end++;
                }
                AppendColoured(_result, _line.Substring(_index, end - _index), DocsTheme.Keyword);
                return end;
            }
            if ("{}[]".IndexOf(character) >= 0)
            {
                AppendColoured(_result, character.ToString(), DocsTheme.Interface);
                return _index + 1;
            }
            _result.Append(character == '<' ? "<noparse><</noparse>" : character.ToString());
            return _index + 1;
        }

        private static char NextNonSpace(string _line, int _from)
        {
            for (int index = _from; index < _line.Length; index++)
            {
                if (_line[index] != ' ')
                {
                    return _line[index];
                }
            }
            return '\0';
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
            _result.Append("<color=").Append(_colour).Append(">").Append(_text.Replace("<", "<noparse><</noparse>")).Append("</color>");
        }
    }
}
