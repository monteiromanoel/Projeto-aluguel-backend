using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.Interfaces
{
    public interface IDocumentBuilder
    {
        RenderingTypeEnum Type { get; }
        Task<string> BuildAsync(string json);
    }
}
