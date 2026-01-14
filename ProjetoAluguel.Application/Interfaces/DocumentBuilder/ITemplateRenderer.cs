using ProjetoAluguel.Application.Documents.RenderingDocument;
using ProjetoAluguel.Application.DTOs.Contract;

namespace ProjetoAluguel.Application.Interfaces.DocumentBuilder
{
    public interface ITemplateRenderer
    {
        RenderedDocument BuildDocument(ContractRenderingDto dto);
    }
}
