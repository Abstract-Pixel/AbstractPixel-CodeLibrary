using System;
using System.Collections.Generic;
using System.Text;

namespace AbstractPixel.GameManagement.Debugging
{
    /// <summary>Who asked, as the overlay and the debugger window both write it: the name first, then what kind of component it was.</summary>
    /// <remarks>The name is what tells requesters apart, so it always comes first and is never shortened by this type.</remarks>
#if UNITY_6000_7_OR_NEWER
    // The cache holds only type names, so it is still right after a script reload.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal readonly struct RequesterLabel
    {
        private const string Suffix = "Requester";
        private static readonly Dictionary<Type, string> Origins = new Dictionary<Type, string>();

        public readonly string Name;
        public readonly string Origin;

        public RequesterLabel(string _name, string _origin)
        {
            Name = _name ?? string.Empty;
            Origin = _origin ?? string.Empty;
        }

        /// <summary>Name and origin together, for tooltips and the detail view.</summary>
        public string Full
        {
            get
            {
                if (Origin.Length == 0)
                {
                    return Name;
                }
                return Name.Length == 0 ? Origin : $"{Name} ({Origin})";
            }
        }

        public static RequesterLabel From(TransitionRecord _record)
        {
            return new RequesterLabel(_record.Requester, OriginOf(_record.RequesterType));
        }

        /// <summary>"StateButtonRequester" reads "State Button". Words are cached, so repeat asks allocate nothing.</summary>
        public static string OriginOf(Type _type)
        {
            if (_type == null)
            {
                return string.Empty;
            }

            string origin;
            if (!Origins.TryGetValue(_type, out origin))
            {
                origin = Humanize(_type.Name);
                Origins[_type] = origin;
            }
            return origin;
        }

        private static string Humanize(string _typeName)
        {
            string name = _typeName;
            if (name.EndsWith(Suffix, StringComparison.Ordinal) && name.Length > Suffix.Length)
            {
                name = name.Substring(0, name.Length - Suffix.Length);
            }

            StringBuilder words = new StringBuilder();
            for (int i = 0; i < name.Length; i++)
            {
                if (i > 0 && char.IsUpper(name[i]) && !char.IsUpper(name[i - 1]))
                {
                    words.Append(' ');
                }
                words.Append(name[i]);
            }
            return words.ToString();
        }
    }
}
