namespace ProjetoAluguel.Application.Documents.RenderingDocument
{
    public class RenderedDocument
    {
        public string Title { get; set; } = "";
        public List<DocumentSection> Sections { get; set; } = [];
        public FooterSection? Footer { get; set; }
    }
}
