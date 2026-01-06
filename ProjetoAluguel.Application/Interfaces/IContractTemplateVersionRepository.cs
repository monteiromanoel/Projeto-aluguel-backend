using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Interfaces
{
    public interface IContractTemplateVersionRepository
    {
        Task<ContractTemplateVersion?> GetByIdAsync(Guid id);
        Task<ContractTemplateVersion?> GetCurrentByTemplateIdAsync(Guid templateId);
        Task<ContractTemplateVersion?> GetByTemplateAndVersionAsync(Guid templateId, int version);
        Task<bool> AddAsync(ContractTemplateVersion templateVersion, CancellationToken cancellationToken);
    }
}
