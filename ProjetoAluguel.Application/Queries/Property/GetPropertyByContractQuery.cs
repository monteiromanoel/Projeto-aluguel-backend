using ProjetoAluguel.Application.Common;

namespace ProjetoAluguel.Application.Queries.Property
{
    public class GetPropertyByContractQuery : IQuery<List<Domain.Entities.Property>>
    {
        public Guid ContractId { get; set; }
    }
}