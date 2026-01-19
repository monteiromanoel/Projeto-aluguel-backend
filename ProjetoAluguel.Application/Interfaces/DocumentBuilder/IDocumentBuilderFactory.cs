using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.Interfaces.DocumentBuilder
{
    public interface IDocumentBuilderFactory
    {
        IDocumentBuilder Get(RenderingTypeEnum type);
    }
}
