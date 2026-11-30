using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// Which inline code names a documented type or one of its members, so it can link to the type's page. The
    /// documented types are the ones with a page under types/, found by that page's members line. Built once per
    /// domain load.
    /// </summary>
    public class DocsTypeIndex
    {
        public const string Scheme = "type:";
        private const BindingFlags AnyMember = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
        private static readonly Regex MembersLine = new Regex(@"<!--\s*members\s+(\S+)\s*-->");
        private static readonly Regex Identifier = new Regex(@"^[A-Za-z_]\w*$");
        private Dictionary<string, Type> types;
        private int builtAtVersion = -1;
        private readonly DocsTopics topics;
        private readonly DocsModuleSettings settings;

        public DocsTypeIndex(DocsTopics _topics, DocsModuleSettings _settings)
        {
            topics = _topics;
            settings = _settings;
            Colours = new DocsTypeColours(_settings.TypeNamespaces);
        }

        /// <summary>The kind colours of type names for this module (its own namespaces are searched first).</summary>
        public DocsTypeColours Colours { get; private set; }

        /// <summary>The documented type with this short name ("Inventory"), or null.</summary>
        public Type TypeNamed(string _shortName)
        {
            Type type;
            return Types().TryGetValue(_shortName ?? "", out type) ? type : null;
        }

        /// <summary>
        /// The link target for a code span: "type:Inventory" or "type:Inventory.Count", or null when it
        /// names nothing documented. A call's arguments are ignored ("Inventory.Add(item)"). A bare member
        /// name links when <paramref name="_currentType"/> (the type page it is written on) has that member.
        /// </summary>
        public string TargetFor(string _code, string _currentType = null)
        {
            string code = (_code ?? "").Trim();
            int call = code.IndexOf('(');
            if (call >= 0)
            {
                code = code.Substring(0, call);
            }
            string[] parts = code.Split('.');
            foreach (string part in parts)
            {
                if (!Identifier.IsMatch(part))
                {
                    return null;
                }
            }
            string last = parts[parts.Length - 1];
            if (TypeNamed(last) != null)
            {
                return Scheme + last;
            }
            string owner = parts.Length >= 2 ? parts[parts.Length - 2] : _currentType;
            Type ownerType = TypeNamed(owner);
            if (ownerType == null || !HasMember(ownerType, last))
            {
                return null;
            }
            return Scheme + owner + "." + last;
        }

        /// <summary>Splits "type:Inventory.Count" into its type and member (empty when none).</summary>
        public static void Split(string _target, out string _typeName, out string _memberName)
        {
            string body = _target.StartsWith(Scheme) ? _target.Substring(Scheme.Length) : _target;
            int dot = body.IndexOf('.');
            _typeName = dot < 0 ? body : body.Substring(0, dot);
            _memberName = dot < 0 ? "" : body.Substring(dot + 1);
        }

        private static bool HasMember(Type _type, string _name)
        {
            if (_type.IsEnum)
            {
                return Array.IndexOf(Enum.GetNames(_type), _name) >= 0;
            }
            return _type.GetMember(_name, AnyMember).Length > 0;
        }

        private Dictionary<string, Type> Types()
        {
            if (types != null && builtAtVersion == DocsAssetWatcher.Version)
            {
                return types;
            }
            types = new Dictionary<string, Type>();
            builtAtVersion = DocsAssetWatcher.Version;
            foreach (string path in topics.AllPagePaths())
            {
                bool isTypePage = path.StartsWith(settings.PagesRoot + "types/");
                if (!isTypePage)
                {
                    continue;
                }
                Match line = MembersLine.Match(DocsFiles.Read(path) ?? "");
                Type type = line.Success ? DocsTypeFinder.FindType(line.Groups[1].Value) : null;
                if (type != null)
                {
                    types[type.Name] = type;
                }
            }
            return types;
        }
    }
}
