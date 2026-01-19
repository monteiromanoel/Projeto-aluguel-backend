namespace ProjetoAluguel.Application.Documents.RenderingDocument
{
    public class HeaderSection
    {
        public string Title { get; init; } = string.Empty;
        public List<HeaderItem> Items { get; init; } = new();
    }

    public class HeaderItem
    {
        public string Label { get; init; } = string.Empty;
        public string Content { get; init; } = string.Empty;
    }
}
