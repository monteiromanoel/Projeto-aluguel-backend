using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Queries.Contract
{
    public class GetContractByIdQuery : IQuery<Domain.Entities.Contract>
    {
        public Guid Id { get; set; }
    }
}
