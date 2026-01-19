using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.DTOs.User;

namespace ProjetoAluguel.Application.Queries.User
{
    public class GetUserByDocumentQuery : IQuery<ResponseGetUserDTO>
    {
        public string Document { get; set; }
    }
}
