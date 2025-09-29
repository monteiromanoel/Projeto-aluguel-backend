using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Queries.Property
{
    public class GetPropertyByIdQuery : IQuery<Domain.Entities.Property>
    {
        public Guid Id { get; set; }
    }
}
