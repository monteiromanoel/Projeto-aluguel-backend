using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.DTOs.User;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.Queries.User
{
    public class GetUsersByTypeQuery : IQuery<List<ResponseGetUserDTO>>
    {
        public UserTypeEnum UserType { get; set; }
    }
}
