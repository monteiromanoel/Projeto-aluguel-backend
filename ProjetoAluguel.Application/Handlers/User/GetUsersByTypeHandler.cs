using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.DTOs.User;
using ProjetoAluguel.Application.Interfaces.Respository;
using ProjetoAluguel.Application.Queries.User;

namespace ProjetoAluguel.Application.Handlers.User
{
    public class GetUsersByTypeHandler : IQueryHandler<GetUsersByTypeQuery, List<ResponseGetUserDTO>>
    {
        private readonly IUserRepository _userRepository;

        public GetUsersByTypeHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<List<ResponseGetUserDTO>> Handle(GetUsersByTypeQuery request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByTypeAsync(request.UserType);

            List<ResponseGetUserDTO> userList = [];
            foreach (var u in user)
            {
                userList.Add(await new ResponseGetUserDTO().FromEntity(u));
            }

            return userList;
        }
    }
}
