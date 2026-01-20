using ProjetoAluguel.Application.Common;

namespace ProjetoAluguel.Application.Queries.Contract
{
    public class GetActiveContractsByTenantQuery : IQuery<List<Domain.Entities.Contract>>
    {
        public Guid TenantId { get; set; }
    }
}
