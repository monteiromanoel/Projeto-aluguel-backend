namespace ProjetoAluguel.Application.Documents.Contract.Blocks
{
    public class ClauseBlock
    {
        public string Title { get; set; }
        public int Order { get; set; }
        public List<ParagraphBlock> Paragraphs { get; set; }
    }
}
