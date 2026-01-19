using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.Documents.RenderingDocument
{
    public class FooterSection
    {
        public string? Title { get; set; }
        public List<FooterItem> Items { get; set; } = [];
    }

    public class FooterItem
    {
        public List<FooterContentPart> Parts { get; set; } = [];
        public FooterItemStyle Style { get; set; } = new();
    }

    public abstract class FooterContentPart { }

    public class TextPart : FooterContentPart
    {
        public string Text { get; set; } = string.Empty;
    }

    public class UnderlinePart : FooterContentPart
    {
        public UnderlineSize Size { get; set; }
    }

    public class FooterItemStyle
    {
        public bool Bold { get; set; }
        public bool Underline { get; set; }
        public string Align { get; set; } = "left";
        public string Object { get; set; } = "text"; 
    }

}
