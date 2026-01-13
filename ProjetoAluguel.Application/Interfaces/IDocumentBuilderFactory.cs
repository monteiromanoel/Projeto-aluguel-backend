using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.Interfaces
{
    public interface IDocumentBuilderFactory
    {
        IDocumentBuilder Get(RenderingTypeEnum type);
    }
}
