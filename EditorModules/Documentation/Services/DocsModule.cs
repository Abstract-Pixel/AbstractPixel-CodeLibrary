namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// One module's documentation services, built from its <see cref="DocsModuleSettings"/>: topics, the page cache,
    /// contents, glossary, source reader, type index and search. A module keeps one instance and hands it to its host.
    /// </summary>
    public class DocsModule
    {
        public DocsModuleSettings Settings { get; private set; }
        public DocsTopics Topics { get; private set; }
        public DocsPageCache Pages { get; private set; }
        public DocsContents Contents { get; private set; }
        public DocsGlossary Glossary { get; private set; }
        public DocsSource Source { get; private set; }
        public DocsTypeIndex Types { get; private set; }
        public DocsSearch Search { get; private set; }

        public DocsModule(DocsModuleSettings _settings)
        {
            Settings = _settings;
            Topics = new DocsTopics(_settings);
            Pages = new DocsPageCache(Topics, _settings);
            Contents = new DocsContents(Topics, _settings);
            Glossary = new DocsGlossary(_settings);
            Source = new DocsSource(_settings);
            Types = new DocsTypeIndex(Topics, _settings);
            Search = new DocsSearch(_settings, Contents, Glossary, Pages);
        }
    }
}
