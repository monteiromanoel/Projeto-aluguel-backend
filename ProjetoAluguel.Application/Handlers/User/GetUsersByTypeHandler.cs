using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Application.Queries.User;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Handlers.User
{
    public class GetUsersByTypeHandler : IQueryHandler<GetUsersByTypeQuery, List<Domain.Entities.User>>
    {
        private readonly IUserRepository _userRepository;

        public GetUsersByTypeHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<List<Domain.Entities.User>> Handle(GetUsersByTypeQuery request, CancellationToken cancellationToken)
        {
            return await _userRepository.GetByTypeAsync(request.UserType);
        }
    }
}
