namespace ProjetoAluguel.Application.Documents.RenderingDocument
{
    public class RenderedDocument
    {
        public string Title { get; set; } = "";
        public HeaderSection Header { get; set; } = new HeaderSection();
        public List<DocumentSection> Sections { get; set; } = [];
        public FooterSection? Footer { get; set; }
    }
}
