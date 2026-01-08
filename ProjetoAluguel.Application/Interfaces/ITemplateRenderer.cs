using ProjetoAluguel.Application.DTOs.Contract;

namespace ProjetoAluguel.Application.Interfaces
{
    public interface ITemplateRenderer
    {
        string BuildDocument(ContractRenderingDto dto);
    }
}
