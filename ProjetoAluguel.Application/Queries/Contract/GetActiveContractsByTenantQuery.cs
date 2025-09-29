using MediatR;

namespace ProjetoAluguel.Application.Queries.Contract
{
    public class GetActiveContractsByTenantQuery : IRequest<List<Domain.Entities.Contract>>
    {
        public Guid TenantId { get; set; }
    }
}
