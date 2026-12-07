namespace AbstractPixel.Core
{
    /// <summary>
    /// The rules behind [ListItemName]: the label text, and where to find an item's position and the names list
    /// from its serialized path.
    /// </summary>
    public static class ListItemLabel
    {
        private const string ARRAY_PART = ".Array.data[";

        /// <summary>"[1] Low" for the first item named Low; "[1]" when it has no name.</summary>
        public static string Text(int _index, string _name)
        {
            string number = "[" + (_index + 1) + "]";
            if (string.IsNullOrEmpty(_name))
            {
                return number;
            }
            return number + " " + _name;
        }

        /// <summary>The item's position from a path such as "OptionValues.Array.data[2]", or -1 if it is not a list item.</summary>
        public static int IndexFromPath(string _path)
        {
            int start = _path.LastIndexOf(ARRAY_PART);
            if (start < 0 || !_path.EndsWith("]"))
            {
                return -1;
            }
            start += ARRAY_PART.Length;
            int index;
            if (!int.TryParse(_path.Substring(start, _path.Length - 1 - start), out index))
            {
                return -1;
            }
            return index;
        }

        /// <summary>The path of the names list that sits beside the list this item belongs to.</summary>
        public static string NamesPath(string _itemPath, string _namesField)
        {
            string listPath = _itemPath.Substring(0, _itemPath.LastIndexOf(ARRAY_PART));
            int lastDot = listPath.LastIndexOf('.');
            if (lastDot < 0)
            {
                return _namesField;
            }
            return listPath.Substring(0, lastDot + 1) + _namesField;
        }
    }
}
