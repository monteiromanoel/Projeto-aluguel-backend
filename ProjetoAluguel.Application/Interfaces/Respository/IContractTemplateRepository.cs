using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Interfaces.Respository
{
    public interface IContractTemplateRepository
    {
        Task<ContractTemplate?> GetByIdAsync(Guid id);
        Task<ContractTemplate?> GetByNameAsync(string name);
        Task<bool> AddAsync(ContractTemplate template, CancellationToken cancellationToken);
    }
}
