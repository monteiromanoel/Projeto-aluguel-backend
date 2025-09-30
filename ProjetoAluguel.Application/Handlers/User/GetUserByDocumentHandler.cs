using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Application.Queries.User;

namespace ProjetoAluguel.Application.Handlers.User
{
    public class GetUserByDocumentHandler : IQueryHandler<GetUserByDocumentQuery, Domain.Entities.User>
    {
        private readonly IUserRepository _userRepository;

        public GetUserByDocumentHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Domain.Entities.User> Handle(GetUserByDocumentQuery request, CancellationToken cancellationToken)
        {
            return await _userRepository.GetUserByDocumentAsync(request.Document);
        }
    }
}
