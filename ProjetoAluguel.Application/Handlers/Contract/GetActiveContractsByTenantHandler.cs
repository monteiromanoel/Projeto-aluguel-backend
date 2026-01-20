using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces.Respository;
using ProjetoAluguel.Application.Queries.Contract;

namespace ProjetoAluguel.Application.Handlers.Contract
{
    public class GetActiveContractsByTenantHandler : IQueryHandler<GetActiveContractsByTenantQuery, List<Domain.Entities.Contract>>
    {
        private readonly IContractRepository _contractRepository;

        public GetActiveContractsByTenantHandler(IContractRepository contractRepository)
        {
            _contractRepository = contractRepository;
        }

        public async Task<List<Domain.Entities.Contract>> HandleAsync(GetActiveContractsByTenantQuery query, CancellationToken cancellationToken = default)
        {
            return await _contractRepository.GetActiveByTenantIdAsync(query.TenantId);
        }
    }
}
