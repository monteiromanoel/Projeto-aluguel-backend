using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Queries.User
{
    public class GetUsersByTypeQueryHandler : IQueryHandler<GetUsersByTypeQuery, List<Domain.Entities.User>>
    {
        private readonly IUserRepository _userRepository;

        public GetUsersByTypeQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<List<Domain.Entities.User>> Handle(GetUsersByTypeQuery request, CancellationToken cancellationToken)
        {
            return await _userRepository.GetByTypeAsync(request.UserType);
        }
    }
}
