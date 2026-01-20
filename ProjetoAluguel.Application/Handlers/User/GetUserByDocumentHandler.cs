using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.DTOs.User;
using ProjetoAluguel.Application.Interfaces.Respository;
using ProjetoAluguel.Application.Queries.User;

namespace ProjetoAluguel.Application.Handlers.User
{
    public class GetUserByDocumentHandler : IQueryHandler<GetUserByDocumentQuery, ResponseGetUserDTO>
    {
        private readonly IUserRepository _userRepository;
        private readonly IAddressRepository _addressRepository;

        public GetUserByDocumentHandler(IUserRepository userRepository, IAddressRepository addressRepository)
        {
            _userRepository = userRepository;
            _addressRepository = addressRepository;
        }

        public async Task<ResponseGetUserDTO> HandleAsync(GetUserByDocumentQuery query, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetUserByDocumentAsync(query.Document);

            ResponseGetUserDTO userDTO = new();
            userDTO = await userDTO.FromEntity(user!);

            return userDTO;
        }
    }
}
