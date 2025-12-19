using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.DTOs.User;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.Commands.User
{
    public class CreateUserCommand : ICommand<Guid>
    {
        public CreateUserDTO CreateUserDTO { get; set; }
        public CreateUserCommand(CreateUserDTO createUserDTO)
        {
            CreateUserDTO = createUserDTO;
        }
    }
}
