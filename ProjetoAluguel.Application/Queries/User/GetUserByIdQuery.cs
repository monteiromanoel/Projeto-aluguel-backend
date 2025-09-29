using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Queries.User
{
    public class GetUserByIdQuery : IQuery<Domain.Entities.User>
    {
        public Guid Id { get; set; }
    }
}
