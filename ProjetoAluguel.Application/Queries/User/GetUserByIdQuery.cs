using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.DTOs.User;

namespace ProjetoAluguel.Application.Queries.User
{
    public class GetUserByIdQuery : IQuery<ResponseGetUserDTO>
    {
        public Guid Id { get; set; }
    }
}
