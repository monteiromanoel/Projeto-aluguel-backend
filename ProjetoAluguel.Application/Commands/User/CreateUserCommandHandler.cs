using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Commands.User
{
    public class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, Guid>
    {
        private readonly IUserRepository _userRepository;

        public CreateUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var user = new Domain.Entities.User
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Document = request.Document,
                UserType = request.UserType,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var createdUser = await _userRepository.CreateAsync(user);
            return createdUser.Id;
        }
    }
}
