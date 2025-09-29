using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.Queries.User
{
    public class GetUsersByTypeQuery : IQuery<List<Domain.Entities.User>>
    {
        public UserTypeEnum UserType { get; set; }
    }
}
