using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Interfaces
{
    public interface IContractTemplateRepository
    {
        Task<ContractTemplate> GetById(Guid id);
        Task<ContractTemplate> GetByName (string name);

    }
}
