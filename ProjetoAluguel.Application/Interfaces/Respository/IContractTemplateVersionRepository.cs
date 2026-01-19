using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Interfaces.Respository
{
    public interface IContractTemplateVersionRepository
    {
        Task<ContractTemplateVersion?> GetByIdAsync(Guid id);
        Task<ContractTemplateVersion?> GetCurrentByTemplateIdAsync(Guid templateId);
        Task<ContractTemplateVersion?> GetByTemplateAndVersionAsync(Guid templateId, int version);
        Task<int> GetNextVersionNumberAsync(Guid templateId);
        Task SetAllAsNotCurrentAsync(Guid templateId);
        Task<bool> AddAsync(ContractTemplateVersion templateVersion, CancellationToken cancellationToken);
    }
}
