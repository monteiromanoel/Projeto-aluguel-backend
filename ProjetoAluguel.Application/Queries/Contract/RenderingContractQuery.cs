using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.Queries.Contract
{
    public class RenderingContractQuery : IQuery<string> //TO-DO: transformar em pdf, docx, html, etc...
    {
        public Guid Id { get; }
        public List<RenderingTypeEnum> RenderingType { get; }
        public RenderingContractQuery(Guid id, List<RenderingTypeEnum> renderingType)
        {
            Id = id;
            RenderingType = renderingType;
        }
    }
}
