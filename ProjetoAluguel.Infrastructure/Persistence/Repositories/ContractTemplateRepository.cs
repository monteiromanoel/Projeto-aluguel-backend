using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Infrastructure.Persistence.Repositories
{
    public class ContractTemplateRepository : IContractTemplateRepository
    {
        public Task<ContractTemplate> GetById(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<ContractTemplate> GetByName(string name)
        {
            throw new NotImplementedException();
        }
    }
}
