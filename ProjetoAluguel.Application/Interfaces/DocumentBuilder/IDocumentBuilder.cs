using ProjetoAluguel.Application.Documents.RenderingDocument;
using ProjetoAluguel.Application.DTOs.Contract;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.Interfaces.DocumentBuilder
{
    public interface IDocumentBuilder
    {
        RenderingTypeEnum Type { get; }
        Task<RenderedDocumentResultDto> BuildAsync(RenderedDocument document);
    }
}
