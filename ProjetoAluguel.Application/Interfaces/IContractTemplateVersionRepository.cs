using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Interfaces
{
    public interface IContractTemplateVersionRepository
    {
        Task<ContractTemplateVersion> GetDefaultTemplateAsync();
        Task<ContractTemplateVersion> GetContractVersionAsync(int version);
        Task<ContractTemplateVersion> GetContractVersionByIdAsync(Guid id);
    }
}
