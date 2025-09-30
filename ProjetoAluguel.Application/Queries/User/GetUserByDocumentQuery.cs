using ProjetoAluguel.Application.Common;

namespace ProjetoAluguel.Application.Queries.User
{
    public class GetUserByDocumentQuery : IQuery<Domain.Entities.User>
    {
        public string Document { get; set; }
    }
}
