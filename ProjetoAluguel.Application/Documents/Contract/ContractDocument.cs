using ProjetoAluguel.Application.Documents.Contract.Blocks;

namespace ProjetoAluguel.Application.Documents.Contract
{
    public class ContractDocument
    {
        public TitleBlock Title { get; set; }
        public HeaderBlock Header { get; set; }
        public BodyBlock Body { get; set; }
        public FooterBlock Footer { get; set; }
    }
}
